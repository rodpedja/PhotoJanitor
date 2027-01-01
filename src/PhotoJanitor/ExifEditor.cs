using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using ExifLibrary;
// MetadataExtractor reads more formats than ExifLibrary (HEIC), but it is only used to read
using GpsDirectory = MetadataExtractor.Formats.Exif.GpsDirectory;
using ImageMetadataReader = MetadataExtractor.ImageMetadataReader;
using MetadataDirectories = MetadataExtractor.Formats.Exif;

namespace PhotoJanitor
{
    /// <summary>
    /// Date taken and location of a picture.
    /// </summary>
    public class ExifPhoto
    {
        public string Path { get; set; }
        public DateTime? DateTaken { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        public bool HasLocation => Latitude.HasValue && Longitude.HasValue;

        public bool IsReadOnly => ExifEditor.IsReadOnly(Path);
    }

    /// <summary>
    /// Reads and changes the EXIF date and location of JPG and PNG pictures; HEIC pictures can only be read.
    /// Only the metadata is rewritten: the compressed image is copied as it is, so the pictures do not lose quality.
    /// </summary>
    public static class ExifEditor
    {
        // GPS seconds are stored with 4 decimals (about 3 mm)
        private const uint SecondsDenominator = 10000;

        private static readonly ExifTag[] DateTags = { ExifTag.DateTimeOriginal, ExifTag.DateTimeDigitized, ExifTag.DateTime };

        // "40.4168, -3.7038" as copied from Google Maps; also accepts ";" or spaces between the numbers
        private static readonly Regex CoordinatesPattern = new Regex(
            @"^\s*(-?\d{1,3}(?:\.\d+)?)\s*[,;\s]\s*(-?\d{1,3}(?:\.\d+)?)\s*$", RegexOptions.CultureInvariant);

        /// <summary>
        /// ExifLibrary cannot write HEIC pictures.
        /// </summary>
        public static bool IsReadOnly(string path)
        {
            var extension = Path.GetExtension(path);
            return string.Equals(extension, ".heic", StringComparison.OrdinalIgnoreCase)
                   || string.Equals(extension, ".heif", StringComparison.OrdinalIgnoreCase);
        }

        public static ExifPhoto Read(string path)
        {
            return IsReadOnly(path) ? ReadOnlyFormat(path) : ToPhoto(Open(path, out _), path);
        }

        private static ExifPhoto ReadOnlyFormat(string path)
        {
            var photo = new ExifPhoto { Path = path };
            var directories = ImageMetadataReader.ReadMetadata(path);

            var taken = directories.OfType<MetadataDirectories.ExifSubIfdDirectory>()
                .Select(d => GetDate(d, MetadataDirectories.ExifDirectoryBase.TagDateTimeOriginal))
                .FirstOrDefault(d => d.HasValue);
            photo.DateTaken = taken ?? directories.OfType<MetadataDirectories.ExifIfd0Directory>()
                .Select(d => GetDate(d, MetadataDirectories.ExifDirectoryBase.TagDateTime))
                .FirstOrDefault(d => d.HasValue);

            var gps = directories.OfType<GpsDirectory>().FirstOrDefault();
            if (gps != null && gps.TryGetGeoLocation(out var location) && !location.IsZero)
            {
                photo.Latitude = location.Latitude;
                photo.Longitude = location.Longitude;
            }
            return photo;
        }

        private static DateTime? GetDate(MetadataExtractor.Directory directory, int tag)
        {
            return MetadataExtractor.DirectoryExtensions.TryGetDateTime(directory, tag, out var date)
                ? date
                : (DateTime?) null;
        }

        private static ExifPhoto ToPhoto(ImageFile file, string path)
        {
            var photo = new ExifPhoto { Path = path };

            var date = (file.Properties.Get(ExifTag.DateTimeOriginal) ?? file.Properties.Get(ExifTag.DateTime)) as ExifDateTime;
            photo.DateTaken = date?.Value;

            var latitude = file.Properties.Get(ExifTag.GPSLatitude) as GPSLatitudeLongitude;
            var longitude = file.Properties.Get(ExifTag.GPSLongitude) as GPSLatitudeLongitude;
            if (latitude != null && longitude != null)
            {
                var south = (file.Properties.Get(ExifTag.GPSLatitudeRef) as ExifEnumProperty<GPSLatitudeRef>)?.Value == GPSLatitudeRef.South;
                var west = (file.Properties.Get(ExifTag.GPSLongitudeRef) as ExifEnumProperty<GPSLongitudeRef>)?.Value == GPSLongitudeRef.West;
                photo.Latitude = ToDegrees(latitude) * (south ? -1 : 1);
                photo.Longitude = ToDegrees(longitude) * (west ? -1 : 1);
            }
            return photo;
        }

        /// <summary>
        /// Moves every EXIF date of the picture (taken, digitized and modified) by the same offset.
        /// </summary>
        /// <returns>false if the picture has no EXIF date</returns>
        public static bool ShiftDates(string path, TimeSpan offset)
        {
            var file = Open(path, out var png);
            var changed = false;
            foreach (var tag in DateTags)
            {
                if (file.Properties.Get(tag) is ExifDateTime date)
                {
                    file.Properties.Set(tag, date.Value + offset);
                    changed = true;
                }
            }
            if (changed)
            {
                Save(file, path, png);
            }
            return changed;
        }

        /// <summary>
        /// Sets every EXIF date of the picture (taken, digitized and modified), creating them if the picture has none.
        /// </summary>
        public static void SetDateTaken(string path, DateTime date)
        {
            var file = Open(path, out var png);
            foreach (var tag in DateTags)
            {
                file.Properties.Set(tag, date);
            }
            Save(file, path, png);
        }

        public static void SetLocation(string path, double latitude, double longitude)
        {
            var file = Open(path, out var png);
            if (!file.Properties.Contains(ExifTag.GPSVersionID))
            {
                // Required by the standard; without it Windows ignores the coordinates
                file.Properties.Set(new ExifByteArray(ExifTag.GPSVersionID, new byte[] { 2, 3, 0, 0 }));
            }
            file.Properties.Set(ToGps(ExifTag.GPSLatitude, latitude));
            file.Properties.Set(ExifTag.GPSLatitudeRef, latitude < 0 ? GPSLatitudeRef.South : GPSLatitudeRef.North);
            file.Properties.Set(ToGps(ExifTag.GPSLongitude, longitude));
            file.Properties.Set(ExifTag.GPSLongitudeRef, longitude < 0 ? GPSLongitudeRef.West : GPSLongitudeRef.East);
            Save(file, path, png);
        }

        /// <summary>
        /// Reads the GPS location of any picture (JPG, HEIC from iPhone, PNG, TIFF, RAW...) to copy it to other pictures.
        /// </summary>
        /// <returns>false if the picture has no location</returns>
        public static bool TryReadLocation(string path, out double latitude, out double longitude)
        {
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                return TryReadLocation(fs, out latitude, out longitude);
            }
        }

        public static bool TryReadLocation(Stream stream, out double latitude, out double longitude)
        {
            latitude = longitude = 0;
            var gps = ImageMetadataReader.ReadMetadata(stream).OfType<GpsDirectory>().FirstOrDefault();
            if (gps == null || !gps.TryGetGeoLocation(out var location) || location.IsZero)
            {
                return false;
            }
            latitude = location.Latitude;
            longitude = location.Longitude;
            return true;
        }

        public static bool TryParseCoordinates(string text, out double latitude, out double longitude)
        {
            latitude = longitude = 0;
            var match = CoordinatesPattern.Match(text ?? string.Empty);
            return match.Success
                   && double.TryParse(match.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out latitude)
                   && double.TryParse(match.Groups[2].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out longitude)
                   && Math.Abs(latitude) <= 90 && Math.Abs(longitude) <= 180;
        }

        public static string FormatCoordinates(double latitude, double longitude)
        {
            return string.Format(CultureInfo.InvariantCulture, "{0:0.00000}, {1:0.00000}", latitude, longitude);
        }

        public static string GetMapUrl(double latitude, double longitude)
        {
            return string.Format(CultureInfo.InvariantCulture,
                "https://www.google.com/maps/search/?api=1&query={0},{1}", latitude, longitude);
        }

        /// <summary>
        /// "+1d 02:30:00", "-00:05:00"
        /// </summary>
        public static string FormatOffset(TimeSpan offset)
        {
            var sign = offset < TimeSpan.Zero ? "-" : "+";
            var duration = offset.Duration();
            return duration.Days > 0
                ? $"{sign}{duration.Days}d {duration:hh\\:mm\\:ss}"
                : $"{sign}{duration:hh\\:mm\\:ss}";
        }

        private static double ToDegrees(GPSLatitudeLongitude value)
        {
            return (double) value.Degrees + (double) value.Minutes / 60 + (double) value.Seconds / 3600;
        }

        private static GPSLatitudeLongitude ToGps(ExifTag tag, double coordinate)
        {
            // Integer arithmetic so that rounding never produces 60 seconds or 60 minutes
            var total = (ulong) Math.Round(Math.Abs(coordinate) * 3600 * SecondsDenominator);
            var degrees = (uint) (total / (3600UL * SecondsDenominator));
            var minutes = (uint) (total / (60UL * SecondsDenominator) % 60);
            var seconds = (uint) (total % (60UL * SecondsDenominator));
            return new GPSLatitudeLongitude(tag, new[]
            {
                new MathEx.UFraction32(degrees, 1),
                new MathEx.UFraction32(minutes, 1),
                new MathEx.UFraction32(seconds, SecondsDenominator)
            });
        }

        /// <summary>
        /// The EXIF of the picture, ready to be read or edited with ExifLibrary.
        /// </summary>
        /// <param name="png">The PNG file, whose EXIF is edited in a JPG in memory; null for JPG pictures</param>
        private static ImageFile Open(string path, out byte[] png)
        {
            if (PngExif.IsPng(path))
            {
                // ExifLibrary opens PNG files but does not keep the EXIF changes in them
                png = File.ReadAllBytes(path);
                return ImageFile.FromBuffer(PngExif.ToJpegContainer(png));
            }
            png = null;
            return ImageFile.FromFile(path);
        }

        /// <summary>
        /// Writes to a temporary file first, so the original is not left half written if something fails.
        /// </summary>
        private static void Save(ImageFile file, string path, byte[] png)
        {
            MarkAsEdited(file);
            var temp = path + ".mmtmp";
            try
            {
                if (png == null)
                {
                    file.Save(temp);
                }
                else
                {
                    using (var container = new MemoryStream())
                    {
                        file.Save(container);
                        var updated = PngExif.FromJpegContainer(png, container.ToArray());
                        // Windows Explorer only reads the XMP of PNG files, so the same values are written there too
                        var photo = ToPhoto(file, path);
                        updated = PngExif.SetXmp(updated, photo.DateTaken, photo.Latitude, photo.Longitude, SoftwareName);
                        File.WriteAllBytes(temp, updated);
                    }
                }
                File.Copy(temp, path, true);
            }
            finally
            {
                File.Delete(temp);
            }
        }

        /// <summary>
        /// "PhotoJanitor 2.0.0", written in the pictures it edits that do not say which software created them.
        /// </summary>
        public static readonly string SoftwareName = "PhotoJanitor " + typeof(ExifEditor).Assembly.GetName().Version.ToString(3);

        /// <summary>
        /// Records in the Software field (shown by Windows as "Program name") that the picture was edited with this
        /// application. Pictures of phones and cameras already have it (e.g. the iOS version) and are not changed.
        /// </summary>
        private static void MarkAsEdited(ImageFile file)
        {
            if (string.IsNullOrWhiteSpace(file.Properties.Get(ExifTag.Software)?.Value as string))
            {
                file.Properties.Set(ExifTag.Software, SoftwareName);
            }
        }
    }
}
