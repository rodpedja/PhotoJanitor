using System;
using System.Linq;
using MetadataExtractor;
using MetadataExtractor.Formats.Avi;
using MetadataExtractor.Formats.QuickTime;

namespace PhotoJanitor
{
    /// <summary>
    /// Recording date stored inside a video (MOV, MP4, AVI). The date of the file is usually the one of a later copy.
    /// </summary>
    public static class VideoDate
    {
        /// <returns>null if the video does not have the date</returns>
        public static DateTime? Read(string path)
        {
            var directories = ImageMetadataReader.ReadMetadata(path);

            // Written by Apple devices: the local time where it was recorded. It is kept when the video is trimmed
            foreach (var directory in directories.OfType<QuickTimeMetadataHeaderDirectory>())
            {
                if (directory.GetObject(QuickTimeMetadataHeaderDirectory.TagCreationDate) is DateTimeOffset date &&
                    IsValid(date.DateTime))
                {
                    return date.DateTime;
                }
            }

            // Header of the MOV and MP4 files, in UTC
            foreach (var directory in directories.OfType<QuickTimeMovieHeaderDirectory>())
            {
                if (directory.TryGetDateTime(QuickTimeMovieHeaderDirectory.TagCreated, out var date) && IsValid(date))
                {
                    return DateTime.SpecifyKind(date, DateTimeKind.Utc).ToLocalTime();
                }
            }

            foreach (var directory in directories.OfType<AviDirectory>())
            {
                if (directory.TryGetDateTime(AviDirectory.TagDateTimeOriginal, out var date) && IsValid(date))
                {
                    return date;
                }
            }
            return null;
        }

        // Cameras that do not know the date leave zero, which is read as 1904
        private static bool IsValid(DateTime date)
        {
            return date.Year >= 1990 && date <= DateTime.Now.AddDays(1);
        }
    }
}
