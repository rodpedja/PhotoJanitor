using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Media.Imaging;
using log4net;
using MetadataExtractor;
using MetadataExtractor.Formats.Exif;

namespace PhotoJanitor
{
    /// <summary>
    /// File size, resolution and EXIF properties of a picture, shown under its preview.
    /// </summary>
    public class PictureDetails
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(PictureDetails));

        // Values longer than this are binary data (maker notes, thumbnails...), not useful to read
        private const int MaxValueLength = 120;

        public long Size { get; private set; }

        /// <summary>Pixels as stored in the file; 0 if Windows cannot decode the picture (e.g. HEIC without codec).</summary>
        public int Width { get; private set; }
        public int Height { get; private set; }

        /// <summary>EXIF properties grouped as in the file: IFD0 (camera, dates), SubIFD (exposure) and GPS.</summary>
        public List<PictureProperty> Properties { get; } = new List<PictureProperty>();

        public static PictureDetails Read(string path)
        {
            var details = new PictureDetails { Size = new FileInfo(path).Length };

            try
            {
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    var frame = BitmapDecoder.Create(fs, BitmapCreateOptions.DelayCreation | BitmapCreateOptions.IgnoreColorProfile,
                        BitmapCacheOption.None).Frames[0];
                    details.Width = frame.PixelWidth;
                    details.Height = frame.PixelHeight;
                }
            }
            catch (Exception ex)
            {
                Log.Debug($"Could not read the size of {path}: {ex.Message}");
            }

            try
            {
                foreach (var directory in ImageMetadataReader.ReadMetadata(path)
                             .Where(d => d is ExifIfd0Directory || d is ExifSubIfdDirectory || d is GpsDirectory))
                {
                    foreach (var tag in directory.Tags)
                    {
                        var value = tag.Description?.Trim();
                        if (string.IsNullOrEmpty(value) || value.Length > MaxValueLength || tag.Name.StartsWith("Unknown tag"))
                        {
                            continue;
                        }
                        details.Properties.Add(new PictureProperty { Group = directory.Name, Name = tag.Name, Value = value });
                    }
                }
            }
            catch (Exception ex)
            {
                // Pictures without EXIF or in a format MetadataExtractor does not know
                Log.Debug($"Could not read the EXIF of {path}: {ex.Message}");
            }

            return details;
        }
    }

    public class PictureProperty
    {
        public string Group { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
    }
}
