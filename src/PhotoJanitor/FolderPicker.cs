using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace PhotoJanitor
{
    /// <summary>
    /// The folder dialog of Windows (with address bar, quick access and network), which Windows Forms of the
    /// .NET Framework does not offer: its FolderBrowserDialog is the old tree.
    /// </summary>
    internal static class FolderPicker
    {
        private const uint PickFolders = 0x20;
        private const uint ForceFileSystem = 0x40;
        private const uint FileSystemPath = 0x80058000;
        private const int Cancelled = unchecked((int) 0x800704C7);

        /// <returns>The folder chosen, or null if the dialog is cancelled</returns>
        public static string Show(IWin32Window owner, string initialFolder)
        {
            var dialog = Create(initialFolder);
            try
            {
                var result = dialog.Show(owner?.Handle ?? IntPtr.Zero);
                if (result == Cancelled)
                {
                    return null;
                }
                Marshal.ThrowExceptionForHR(result);
                dialog.GetResult(out var item);
                return GetPath(item);
            }
            finally
            {
                Marshal.ReleaseComObject(dialog);
            }
        }

        internal static IFileDialog Create(string initialFolder)
        {
            var dialog = (IFileDialog) new FileOpenDialog();
            dialog.GetOptions(out var options);
            dialog.SetOptions(options | PickFolders | ForceFileSystem);
            if (!string.IsNullOrWhiteSpace(initialFolder) && Directory.Exists(initialFolder))
            {
                SHCreateItemFromParsingName(Path.GetFullPath(initialFolder), IntPtr.Zero, typeof(IShellItem).GUID, out var folder);
                dialog.SetFolder(folder);
            }
            return dialog;
        }

        internal static string GetPath(IShellItem item)
        {
            item.GetDisplayName(FileSystemPath, out var path);
            return path;
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode, PreserveSig = false)]
        private static extern void SHCreateItemFromParsingName(string path, IntPtr bindContext,
            [MarshalAs(UnmanagedType.LPStruct)] Guid interfaceId, out IShellItem item);

        [ComImport, Guid("DC1C5A9C-E88A-4dde-A5A1-60F82A20AEF7")]
        private class FileOpenDialog
        {
        }

        // The methods are called by their position, so all of them are declared even if they are not used
        [ComImport, Guid("42f85136-db7e-439c-85f1-e4075d135fc8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        internal interface IFileDialog
        {
            [PreserveSig]
            int Show(IntPtr owner);
            void SetFileTypes();
            void SetFileTypeIndex();
            void GetFileTypeIndex();
            void Advise();
            void Unadvise();
            void SetOptions(uint options);
            void GetOptions(out uint options);
            void SetDefaultFolder();
            void SetFolder(IShellItem folder);
            void GetFolder(out IShellItem folder);
            void GetCurrentSelection();
            void SetFileName();
            void GetFileName();
            void SetTitle();
            void SetOkButtonLabel();
            void SetFileNameLabel();
            void GetResult(out IShellItem item);
        }

        [ComImport, Guid("43826d1e-e718-42ee-bc55-a1e261c37bfe"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        internal interface IShellItem
        {
            void BindToHandler();
            void GetParent();
            void GetDisplayName(uint form, [MarshalAs(UnmanagedType.LPWStr)] out string name);
        }
    }
}
