using System;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;

namespace MediaManager
{
    /// <summary>
    /// Date of a picture taken from its file name, for pictures without EXIF date (WhatsApp removes the metadata).
    /// </summary>
    public static class FileNameDate
    {
        private const RegexOptions Options = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled;

        // 20190714_123456 (Samsung and this application), IMG_20190714_123456 (Android), PXL_20220101_123456789 (Pixel),
        // Screenshot_20220101-123456, WhatsApp Image 2023-05-01 at 12.34.56, photo_2023-01-15_12-34-56 (Telegram),
        // signal-2023-01-15-123456
        private static readonly Regex DateTimePattern = new Regex(
            @"(?<!\d)(?<y>(?:19|20)\d{2})[-_.]?(?<m>\d{2})[-_.]?(?<d>\d{2})(?:[ _T-]|\s+at\s+)" +
            @"(?<h>\d{2})[-_.:]?(?<min>\d{2})[-_.:]?(?<s>\d{2})(?:\d{3})?(?!\d)", Options);

        // IMG-20190714-WA0001 (WhatsApp), 2019-07-14
        private static readonly Regex DatePattern = new Regex(
            @"(?<!\d)(?<y>(?:19|20)\d{2})(?<sep>[-_.]?)(?<m>\d{2})\k<sep>(?<d>\d{2})(?!\d)", Options);

        /// <param name="hasTime">false if the name only has the day</param>
        public static bool TryParse(string fileName, out DateTime date, out bool hasTime)
        {
            var name = Path.GetFileNameWithoutExtension(fileName);
            var match = DateTimePattern.Match(name);
            hasTime = match.Success;
            if (!match.Success)
            {
                match = DatePattern.Match(name);
            }

            date = DateTime.MinValue;
            if (!match.Success)
            {
                return false;
            }

            var text = $"{match.Groups["y"].Value}{match.Groups["m"].Value}{match.Groups["d"].Value}" +
                       (hasTime ? $"{match.Groups["h"].Value}{match.Groups["min"].Value}{match.Groups["s"].Value}" : "000000");
            return DateTime.TryParseExact(text, "yyyyMMddHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out date)
                   // Numbers that look like a date but cannot be the date of a picture
                   && date.Year >= 1990 && date <= DateTime.Now.AddDays(1);
        }

        /// <summary>
        /// Date of the picture from its name. When the name has no time, the time of the file is used if it is from
        /// the same day (usually when the picture was received), otherwise midday.
        /// </summary>
        public static bool TryGetDate(FileInfo file, out DateTime date)
        {
            if (!TryParse(file.Name, out date, out var hasTime))
            {
                return false;
            }
            if (!hasTime)
            {
                date = file.LastWriteTime.Date == date ? file.LastWriteTime : date.AddHours(12);
            }
            return true;
        }
    }
}
