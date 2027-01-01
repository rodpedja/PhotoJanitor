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
        /// 0: the headers of the photos are read (only when the metadata is ignored).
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
    /// are also equal. When the metadata is ignored, only the compressed picture of the JPG files is compared.
    /// </summary>
    internal static class DuplicateFinder
    {
        public const int SampleSize = 64 * 1024;

        // Small reads are very slow on network folders: every one is a round trip to the server
        private const int BlockSize = 1024 * 1024;

        private static readonly ILog Log = LogManager.GetLogger(typeof(DuplicateFinder));

        // What is compared of a file: from Offset to the end, with the files of the same Group
        private class Candidate
        {
            public FileInfo File;
            public long Offset;
            public string Group;
            public string HeaderId;
            public long Length => File.Length - Offset;

            public static Candidate WholeFile(FileInfo file)
            {
                return new Candidate { File = file, Group = file.Length.ToString() };
            }
        }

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
        public static List<DupFile> Find(IEnumerable<FileInfo> files, Action<DuplicateProgress> progress, Func<bool> cancel,
            List<FileError> errors, bool ignoreMetadata = false)
        {
            var result = new List<DupFile>();
            var all = ignoreMetadata
                ? ReadHeaders(files.ToList(), progress, cancel, errors)
                : files.Select(Candidate.WholeFile).ToList();
            var candidates = CompareSamples(all.GroupBy(c => c.Group).Where(g => g.Count() > 1).ToList(), progress, cancel, errors);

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
                var hashes = new List<KeyValuePair<string, Candidate>>();
                foreach (var file in candidate)
                {
                    if (cancel())
                    {
                        break;
                    }

                    state.File = file.File.FullName;
                    state.BytesDone = bytesBefore;
                    progress(state);
                    try
                    {
                        var hash = ComputeHash(file.File.FullName, file.Offset, read =>
                        {
                            state.BytesDone += read;
                            progress(state);
                        }, cancel);
                        if (hash != null)
                        {
                            hashes.Add(new KeyValuePair<string, Candidate>(file.Group + "-" + hash, file));
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Error($"Could not read {file.File.FullName}", ex);
                        errors.Add(new FileError(file.File.FullName, ex.Message));
                    }
                    bytesBefore += file.Length;
                    state.FilesDone++;
                }

                result.AddRange(hashes.GroupBy(h => h.Key)
                    .Where(g => g.Count() > 1)
                    .Select(g => new DupFile
                    {
                        HashSha1 = g.Key,
                        FilesInfos = g.Select(h => h.Value.File).ToList(),
                        Headers = ignoreMetadata
                            ? g.ToDictionary(h => h.Value.File, h => h.Value.File.Length + "-" + h.Value.HeaderId)
                            : null
                    }));
                if (cancel())
                {
                    break;
                }
            }
            return result;
        }

        // Only the beginning of the photos is read: it tells where the picture starts and how long it is
        private static List<Candidate> ReadHeaders(List<FileInfo> files, Action<DuplicateProgress> progress, Func<bool> cancel,
            List<FileError> errors)
        {
            var result = new List<Candidate>();
            var state = new DuplicateProgress { Step = 0, FilesTotal = files.Count(IsJpeg) };

            foreach (var file in files)
            {
                if (cancel())
                {
                    return new List<Candidate>();
                }
                if (!IsJpeg(file))
                {
                    result.Add(Candidate.WholeFile(file));
                    continue;
                }

                state.File = file.FullName;
                progress(state);
                try
                {
                    using (var stream = Open(file.FullName, FileOptions.SequentialScan, SampleSize))
                    {
                        var header = JpegHeader.Read(stream);
                        // A damaged file, or with a wrong extension, must be exactly equal
                        result.Add(header == null
                            ? Candidate.WholeFile(file)
                            : new Candidate
                            {
                                File = file,
                                Offset = header.DataOffset,
                                Group = $"jpg-{header.PictureId}-{file.Length - header.DataOffset}",
                                HeaderId = header.HeaderId
                            });
                    }
                }
                catch (Exception ex)
                {
                    Log.Error($"Could not read {file.FullName}", ex);
                    errors.Add(new FileError(file.FullName, ex.Message));
                }
                state.FilesDone++;
            }
            return result;
        }

        private static bool IsJpeg(FileInfo file)
        {
            return file.Extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase)
                || file.Extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase);
        }

        private static List<List<Candidate>> CompareSamples(List<IGrouping<string, Candidate>> groups,
            Action<DuplicateProgress> progress, Func<bool> cancel, List<FileError> errors)
        {
            // Files this small are read completely in the next step, there is nothing to save
            const long smallFile = 2 * SampleSize;
            var candidates = groups.Where(g => g.First().Length <= smallFile).Select(g => g.ToList()).ToList();
            var bigGroups = groups.Where(g => g.First().Length > smallFile).ToList();
            var state = new DuplicateProgress { Step = 1, FilesTotal = bigGroups.Sum(g => g.Count()) };

            foreach (var group in bigGroups)
            {
                var samples = new List<KeyValuePair<string, Candidate>>();
                foreach (var file in group)
                {
                    if (cancel())
                    {
                        return new List<List<Candidate>>();
                    }

                    state.File = file.File.FullName;
                    progress(state);
                    try
                    {
                        samples.Add(new KeyValuePair<string, Candidate>(ComputeSampleHash(file.File.FullName, file.Offset), file));
                    }
                    catch (Exception ex)
                    {
                        Log.Error($"Could not read {file.File.FullName}", ex);
                        errors.Add(new FileError(file.File.FullName, ex.Message));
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
            return ComputeHash(path, 0, read => { }, () => false);
        }

        // Null if cancelled
        private static string ComputeHash(string path, long offset, Action<int> onRead, Func<bool> cancel)
        {
            using (var stream = Open(path, FileOptions.SequentialScan))
            using (var sha1 = SHA1.Create())
            {
                stream.Position = offset;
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

        private static string ComputeSampleHash(string path, long offset)
        {
            using (var stream = Open(path, FileOptions.RandomAccess))
            using (var sha1 = SHA1.Create())
            {
                var buffer = new byte[2 * SampleSize];
                stream.Position = offset;
                var read = Fill(stream, buffer, 0, SampleSize);
                stream.Seek(-SampleSize, SeekOrigin.End);
                read += Fill(stream, buffer, read, SampleSize);
                return BitConverter.ToString(sha1.ComputeHash(buffer, 0, read));
            }
        }

        internal static int Fill(Stream stream, byte[] buffer, int offset, int count)
        {
            var total = 0;
            int read;
            while (total < count && (read = stream.Read(buffer, offset + total, count - total)) > 0)
            {
                total += read;
            }
            return total;
        }

        private static FileStream Open(string path, FileOptions options, int bufferSize = 4096)
        {
            return new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize, options);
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
