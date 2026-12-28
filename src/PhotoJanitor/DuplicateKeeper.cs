using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace PhotoJanitor
{
    /// <summary>
    /// Which copy of a group of identical files is kept when the copies are marked to be deleted.
    /// The order matches the options of the "Keep in each group" list.
    /// </summary>
    public enum DuplicateKeepRule
    {
        /// <summary>The file created first: Windows keeps the modified date when copying, but not the creation date.</summary>
        Oldest,

        /// <summary>Copies are usually in subfolders such as "Copy" or "Backup".</summary>
        ShortestPath,

        /// <summary>The copy inside a folder chosen by the user.</summary>
        InFolder,

        /// <summary>The first one found when going through the folders.</summary>
        FirstFound
    }

    public static class DuplicateKeeper
    {
        /// <returns>The file to keep, or null if no file follows the rule (no copy in the folder)</returns>
        public static FileInfo ChooseFileToKeep(IList<FileInfo> files, DuplicateKeepRule rule, string folder = null)
        {
            switch (rule)
            {
                case DuplicateKeepRule.Oldest:
                    // Not the modified date: the copies keep the one of the original
                    return files.OrderBy(f => f.CreationTime)
                        .ThenBy(f => f.FullName.Length)
                        .First();
                case DuplicateKeepRule.ShortestPath:
                    return files.OrderBy(f => f.FullName.Length)
                        .ThenBy(f => f.FullName, StringComparer.OrdinalIgnoreCase)
                        .First();
                case DuplicateKeepRule.InFolder:
                    if (string.IsNullOrWhiteSpace(folder))
                    {
                        return null;
                    }
                    var prefix = Path.GetFullPath(folder).TrimEnd('\\') + "\\";
                    return files.FirstOrDefault(f => f.FullName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
                default:
                    return files[0];
            }
        }

        /// <summary>
        /// "4.2 MB", "850 KB"
        /// </summary>
        public static string FormatSize(long bytes, CultureInfo culture)
        {
            string[] units = { "B", "KB", "MB", "GB", "TB" };
            double size = bytes;
            var unit = 0;
            while (size >= 1024 && unit < units.Length - 1)
            {
                size /= 1024;
                unit++;
            }
            return string.Format(culture, unit == 0 ? "{0:0} {1}" : "{0:0.#} {1}", size, units[unit]);
        }
    }
}
