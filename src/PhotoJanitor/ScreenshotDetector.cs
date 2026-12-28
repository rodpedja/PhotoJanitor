using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Media.Imaging;
using log4net;

namespace PhotoJanitor
{
    public enum ScreenshotReason
    {
        None,

        /// <summary>The file name follows the pattern used by phones, Windows or macOS for screenshots.</summary>
        FileName,

        /// <summary>The metadata says it is a screenshot (iOS and macOS write "Screenshot" in the EXIF UserComment).</summary>
        Metadata,

        /// <summary>No camera information and PNG format or the exact size of a screen. Needs a review.</summary>
        ScreenFormat
    }

    /// <summary>
    /// Result of analysing a picture to find screenshots.
    /// </summary>
    public class ScreenshotMatch
    {
        public ScreenshotReason Reason { get; set; }

        /// <summary>Size in pixels, only read for the heuristic (0 otherwise).</summary>
        public int Width { get; set; }
        public int Height { get; set; }

        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        public bool HasLocation => Latitude.HasValue && Longitude.HasValue;
    }

    public static class ScreenshotDetector
    {
        private const int HeaderBytesToScan = 64 * 1024;

        private static readonly ILog Log = LogManager.GetLogger(typeof(ScreenshotDetector));

        // Screenshot_20200101-120000.png, Screenshot 2023-01-01 120000.png, Screen Shot 2020-01-01 at...,
        // Captura de pantalla 2023-01-01..., Schermata, Bildschirmfoto, Capture d'écran...
        private static readonly Regex FileNamePattern = new Regex(
            @"screen[\s_-]?shot|screen[\s_-]?capture|screencap|captura[\s_-]+de[\s_-]+pantalla|schermata|bildschirmfoto|capture[\s_-]+d.{1,2}[eé]cran",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);

        private static readonly byte[] ScreenshotMarker = Encoding.ASCII.GetBytes("Screenshot");

        private static readonly HashSet<string> LosslessExtensions =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".png", ".bmp" };

        // Common phone, tablet and monitor resolutions, stored as "short x long" so orientation does not matter.
        // Sizes WhatsApp uses when it resizes photos (1600x900, 1280x720...) are left out on purpose.
        private static readonly HashSet<string> ScreenResolutions = new HashSet<string>
        {
            // iPhone
            "640x1136", "750x1334", "1080x1920", "1242x2208", "1125x2436", "828x1792", "1242x2688",
            "1170x2532", "1080x2340", "1284x2778", "1179x2556", "1290x2796", "1206x2622", "1320x2868",
            // Android
            "720x1520", "720x1560", "720x1600", "1080x2160", "1080x2220", "1080x2280", "1080x2400",
            "1080x2412", "1440x2560", "1440x2880", "1440x2960", "1440x3040", "1440x3088", "1440x3120",
            "1440x3200", "1220x2712", "1260x2800",
            // Tablets
            "1536x2048", "1668x2224", "1668x2388", "1640x2360", "1620x2160", "1488x2266", "2048x2732",
            "1200x1920", "1600x2560",
            // Monitors and laptops
            "2160x3840", "768x1366", "900x1440", "864x1536", "1050x1680", "1800x2880", "1964x3024",
            "2234x3456", "1824x2736", "1504x2256", "1080x2560", "1440x3440"
        };

        public static ScreenshotReason Detect(FileInfo file, bool includeHeuristics)
        {
            return Analyze(file, includeHeuristics, false).Reason;
        }

        /// <summary>
        /// Why the picture is a screenshot, its size (for the heuristic) and, if readLocation is true, its location.
        /// A picture with GPS coordinates is never a heuristic match: screenshots have no location.
        /// </summary>
        public static ScreenshotMatch Analyze(FileInfo file, bool includeHeuristics, bool readLocation)
        {
            var match = new ScreenshotMatch();
            if (FileNamePattern.IsMatch(Path.GetFileNameWithoutExtension(file.Name)))
            {
                match.Reason = ScreenshotReason.FileName;
            }

            try
            {
                using (var fs = new FileStream(file.FullName, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    if (match.Reason == ScreenshotReason.None && HeaderContainsScreenshotMarker(fs))
                    {
                        match.Reason = ScreenshotReason.Metadata;
                    }

                    if (match.Reason == ScreenshotReason.None && includeHeuristics)
                    {
                        fs.Position = 0;
                        if (LooksLikeScreenCapture(fs, file.Extension, match))
                        {
                            fs.Position = 0;
                            ReadLocation(fs, match);
                            // A photo sent by WhatsApp has no camera info, but if it has a location it is not a screenshot
                            match.Reason = match.HasLocation ? ScreenshotReason.None : ScreenshotReason.ScreenFormat;
                        }
                    }
                    else if (match.Reason != ScreenshotReason.None && readLocation)
                    {
                        fs.Position = 0;
                        ReadLocation(fs, match);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Warn($"Could not analyse {file.FullName}: {ex.Message}");
            }

            return match;
        }

        private static void ReadLocation(Stream stream, ScreenshotMatch match)
        {
            try
            {
                if (ExifEditor.TryReadLocation(stream, out var latitude, out var longitude))
                {
                    match.Latitude = latitude;
                    match.Longitude = longitude;
                }
            }
            catch (Exception ex)
            {
                // Some formats cannot be read by MetadataExtractor: the picture has no known location
                Log.Debug($"Could not read the location: {ex.Message}");
            }
        }

        /// <summary>
        /// Metadata is stored before the pixel data, so the marker written by iOS/macOS
        /// (XMP or EXIF UserComment = "Screenshot") is always near the start of the file.
        /// </summary>
        private static bool HeaderContainsScreenshotMarker(Stream stream)
        {
            var buffer = new byte[HeaderBytesToScan];
            var read = 0;
            int n;
            while (read < buffer.Length && (n = stream.Read(buffer, read, buffer.Length - read)) > 0)
            {
                read += n;
            }

            for (var i = 0; i <= read - ScreenshotMarker.Length; i++)
            {
                var j = 0;
                while (j < ScreenshotMarker.Length && buffer[i + j] == ScreenshotMarker[j])
                {
                    j++;
                }
                if (j == ScreenshotMarker.Length)
                {
                    return true;
                }
            }
            return false;
        }

        private static bool LooksLikeScreenCapture(Stream stream, string extension, ScreenshotMatch match)
        {
            var decoder = BitmapDecoder.Create(stream,
                BitmapCreateOptions.DelayCreation | BitmapCreateOptions.IgnoreColorProfile,
                BitmapCacheOption.None);
            var frame = decoder.Frames[0];
            match.Width = frame.PixelWidth;
            match.Height = frame.PixelHeight;

            if (HasCameraInfo(frame.Metadata as BitmapMetadata))
            {
                return false;
            }

            if (LosslessExtensions.Contains(extension))
            {
                return true;
            }

            var shortSide = Math.Min(frame.PixelWidth, frame.PixelHeight);
            var longSide = Math.Max(frame.PixelWidth, frame.PixelHeight);
            return ScreenResolutions.Contains($"{shortSide}x{longSide}");
        }

        private static bool HasCameraInfo(BitmapMetadata md)
        {
            if (md == null)
            {
                return false;
            }
            try
            {
                return !string.IsNullOrWhiteSpace(md.CameraManufacturer) || !string.IsNullOrWhiteSpace(md.CameraModel);
            }
            catch (NotSupportedException)
            {
                // Some formats (BMP, some PNG) do not support metadata queries
                return false;
            }
        }
    }
}
