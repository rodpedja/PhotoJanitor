using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using log4net;

namespace PhotoJanitor
{
    public enum DuplicateFileType
    {
        Photos,
        Videos,
        PhotosAndVideos,
        All
    }

    public class DuplicateProgress
    {
        /// <summary>
        /// 1: the beginning and end of the files are compared. 2: the files still equal are read completely.
        /// </summary>
        public int Step { get; set; }
        public int FilesDone { get; set; }
        public int FilesTotal { get; set; }
        public long BytesDone { get; set; }
        public long BytesTotal { get; set; }
        public string File { get; set; }
    }

    /// <summary>
    /// Finds files with the same content reading as little as possible, because reading is what is slow (NAS):
    /// only files with the same size are compared, and they are read completely only if their beginning and end
    /// are also equal.
    /// </summary>
    internal static class DuplicateFinder
    {
        public const int SampleSize = 64 * 1024;

        // Small reads are very slow on network folders: every one is a round trip to the server
        private const int BlockSize = 1024 * 1024;

        private static readonly ILog Log = LogManager.GetLogger(typeof(DuplicateFinder));

        /// <summary>
        /// Files of the folder with one of the extensions, or all of them if extensions is null.
        /// </summary>
        public static List<FileInfo> GetFiles(string folder, IEnumerable<string> extensions, bool subdirectories, Func<bool> cancel)
        {
            var wanted = extensions == null
                ? null
                : new HashSet<string>(extensions.Select(e => "." + e.Trim().TrimStart('*', '.')), StringComparer.OrdinalIgnoreCase);
            var option = subdirectories ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;

            return new DirectoryInfo(folder).EnumerateFiles("*", option)
                .TakeWhile(f => !cancel())
                .Where(f => wanted == null || wanted.Contains(f.Extension))
                .ToList();
        }

        /// <summary>
        /// Groups of identical files. If it is cancelled, the groups already confirmed are returned.
        /// </summary>
        public static List<DupFile> Find(IEnumerable<FileInfo> files, Action<DuplicateProgress> progress, Func<bool> cancel, List<FileError> errors)
        {
            var result = new List<DupFile>();
            var candidates = CompareSamples(files.GroupBy(f => f.Length).Where(g => g.Count() > 1).ToList(), progress, cancel, errors);

            var state = new DuplicateProgress
            {
                Step = 2,
                FilesTotal = candidates.Sum(c => c.Count),
                BytesTotal = candidates.Sum(c => c.Sum(f => f.Length))
            };
            long bytesBefore = 0;
            // Smallest first: if it is cancelled, as many groups as possible are already confirmed
            foreach (var candidate in candidates.OrderBy(c => c[0].Length))
            {
                var hashes = new List<KeyValuePair<string, FileInfo>>();
                foreach (var file in candidate)
                {
                    if (cancel())
                    {
                        break;
                    }

                    state.File = file.FullName;
                    state.BytesDone = bytesBefore;
                    progress(state);
                    try
                    {
                        var hash = ComputeHash(file.FullName, read =>
                        {
                            state.BytesDone += read;
                            progress(state);
                        }, cancel);
                        if (hash != null)
                        {
                            hashes.Add(new KeyValuePair<string, FileInfo>(file.Length + "-" + hash, file));
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Error($"Could not read {file.FullName}", ex);
                        errors.Add(new FileError(file.FullName, ex.Message));
                    }
                    bytesBefore += file.Length;
                    state.FilesDone++;
                }

                result.AddRange(hashes.GroupBy(h => h.Key)
                    .Where(g => g.Count() > 1)
                    .Select(g => new DupFile { HashSha1 = g.Key, FilesInfos = g.Select(h => h.Value).ToList() }));
                if (cancel())
                {
                    break;
                }
            }
            return result;
        }

        private static List<List<FileInfo>> CompareSamples(List<IGrouping<long, FileInfo>> sizeGroups,
            Action<DuplicateProgress> progress, Func<bool> cancel, List<FileError> errors)
        {
            // Files this small are read completely in the next step, there is nothing to save
            const long smallFile = 2 * SampleSize;
            var candidates = sizeGroups.Where(g => g.Key <= smallFile).Select(g => g.ToList()).ToList();
            var bigGroups = sizeGroups.Where(g => g.Key > smallFile).ToList();
            var state = new DuplicateProgress { Step = 1, FilesTotal = bigGroups.Sum(g => g.Count()) };

            foreach (var group in bigGroups)
            {
                var samples = new List<KeyValuePair<string, FileInfo>>();
                foreach (var file in group)
                {
                    if (cancel())
                    {
                        return new List<List<FileInfo>>();
                    }

                    state.File = file.FullName;
                    progress(state);
                    try
                    {
                        samples.Add(new KeyValuePair<string, FileInfo>(ComputeSampleHash(file.FullName), file));
                    }
                    catch (Exception ex)
                    {
                        Log.Error($"Could not read {file.FullName}", ex);
                        errors.Add(new FileError(file.FullName, ex.Message));
                    }
                    state.FilesDone++;
                }
                candidates.AddRange(samples.GroupBy(s => s.Key)
                    .Where(g => g.Count() > 1)
                    .Select(g => g.Select(s => s.Value).ToList()));
            }
            return candidates;
        }

        /// <summary>
        /// SHA-1 of the whole file.
        /// </summary>
        public static string ComputeHash(string path)
        {
            return ComputeHash(path, read => { }, () => false);
        }

        // Null if cancelled
        private static string ComputeHash(string path, Action<int> onRead, Func<bool> cancel)
        {
            using (var stream = Open(path, FileOptions.SequentialScan))
            using (var sha1 = SHA1.Create())
            {
                var buffer = new byte[BlockSize];
                int read;
                while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    sha1.TransformBlock(buffer, 0, read, null, 0);
                    onRead(read);
                    if (cancel())
                    {
                        return null;
                    }
                }
                sha1.TransformFinalBlock(buffer, 0, 0);
                return BitConverter.ToString(sha1.Hash);
            }
        }

        private static string ComputeSampleHash(string path)
        {
            using (var stream = Open(path, FileOptions.RandomAccess))
            using (var sha1 = SHA1.Create())
            {
                var buffer = new byte[2 * SampleSize];
                var read = Fill(stream, buffer, 0, SampleSize);
                stream.Seek(-SampleSize, SeekOrigin.End);
                read += Fill(stream, buffer, read, SampleSize);
                return BitConverter.ToString(sha1.ComputeHash(buffer, 0, read));
            }
        }

        private static int Fill(Stream stream, byte[] buffer, int offset, int count)
        {
            var total = 0;
            int read;
            while (total < count && (read = stream.Read(buffer, offset + total, count - total)) > 0)
            {
                total += read;
            }
            return total;
        }

        private static FileStream Open(string path, FileOptions options)
        {
            return new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, options);
        }

        /// <summary>
        /// "2 h 5 min", "9 min", "40 s"
        /// </summary>
        public static string FormatDuration(TimeSpan time)
        {
            if (time.TotalHours >= 1)
            {
                return $"{(int)time.TotalHours} h {time.Minutes} min";
            }
            return time.TotalMinutes >= 1 ? $"{(int)Math.Ceiling(time.TotalMinutes)} min" : $"{(int)Math.Ceiling(time.TotalSeconds)} s";
        }
    }
}
