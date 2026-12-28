using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

namespace PhotoJanitor
{
    /// <summary>
    /// Sends files to the Windows Recycle Bin without showing any shell dialog, so it can run in the background.
    /// </summary>
    public static class RecycleBin
    {
        private const uint FO_DELETE = 3;
        private const ushort FOF_SILENT = 0x0004;
        private const ushort FOF_NOCONFIRMATION = 0x0010;
        private const ushort FOF_ALLOWUNDO = 0x0040;
        private const ushort FOF_NOERRORUI = 0x0400;

        // shellapi.h packs this structure to 1 byte in 32-bit processes and to 8 bytes in 64-bit ones
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 1)]
        private struct ShFileOpStruct32
        {
            public IntPtr hwnd;
            public uint wFunc;
            public string pFrom;
            public string pTo;
            public ushort fFlags;
            [MarshalAs(UnmanagedType.Bool)] public bool fAnyOperationsAborted;
            public IntPtr hNameMappings;
            public string lpszProgressTitle;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct ShFileOpStruct64
        {
            public IntPtr hwnd;
            public uint wFunc;
            public string pFrom;
            public string pTo;
            public ushort fFlags;
            [MarshalAs(UnmanagedType.Bool)] public bool fAnyOperationsAborted;
            public IntPtr hNameMappings;
            public string lpszProgressTitle;
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "SHFileOperationW")]
        private static extern int SHFileOperation32(ref ShFileOpStruct32 operation);

        [DllImport("shell32.dll", CharSet = CharSet.Unicode, EntryPoint = "SHFileOperationW")]
        private static extern int SHFileOperation64(ref ShFileOpStruct64 operation);

        /// <summary>
        /// Only local fixed disks have a Recycle Bin; files in network or removable folders are deleted permanently.
        /// </summary>
        public static bool IsAvailable(string path)
        {
            var root = Path.GetPathRoot(Path.GetFullPath(path));
            if (string.IsNullOrEmpty(root) || root.StartsWith(@"\\"))
            {
                return false;
            }
            try
            {
                return new DriveInfo(root).DriveType == DriveType.Fixed;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }

        /// <summary>
        /// Sends the file to the Recycle Bin (or deletes it if there is no Recycle Bin for its folder).
        /// The shell must be called from an STA thread.
        /// </summary>
        public static void Delete(string path)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException("The file does not exist", path);
            }

            var result = Run(Path.GetFullPath(path) + "\0\0", out var aborted);
            if (result != 0 || aborted || File.Exists(path))
            {
                throw new IOException($"Could not delete {path} (error 0x{result:X})");
            }
        }

        /// <summary>
        /// Sends several files to the Recycle Bin in a single shell operation, which is much faster than one by one.
        /// Does not report errors: the caller checks which files still exist.
        /// </summary>
        public static void Delete(IEnumerable<string> paths)
        {
            var existing = paths.Where(File.Exists).Select(Path.GetFullPath).ToList();
            if (existing.Count > 0)
            {
                Run(string.Join("\0", existing) + "\0\0", out _);
            }
        }

        /// <param name="from">List of paths separated by \0 and ended with a double \0</param>
        private static int Run(string from, out bool aborted)
        {
            const ushort flags = FOF_ALLOWUNDO | FOF_NOCONFIRMATION | FOF_SILENT | FOF_NOERRORUI;
            int result;
            if (IntPtr.Size == 4)
            {
                var operation = new ShFileOpStruct32 { wFunc = FO_DELETE, pFrom = from, fFlags = flags };
                result = SHFileOperation32(ref operation);
                aborted = operation.fAnyOperationsAborted;
            }
            else
            {
                var operation = new ShFileOpStruct64 { wFunc = FO_DELETE, pFrom = from, fFlags = flags };
                result = SHFileOperation64(ref operation);
                aborted = operation.fAnyOperationsAborted;
            }
            return result;
        }
    }
}
