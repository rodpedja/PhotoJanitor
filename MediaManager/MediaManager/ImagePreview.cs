using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using PixelFormat = System.Drawing.Imaging.PixelFormat;

namespace MediaManager
{
    /// <summary>
    /// Loads a reduced copy of a picture to preview it.
    /// </summary>
    public static class ImagePreview
    {
        /// <summary>
        /// Decodes the picture already scaled down (much faster than decoding it at full size) and rotated
        /// as indicated by its EXIF orientation.
        /// </summary>
        /// <param name="maxSize">Maximum size of the longest side, in pixels</param>
        public static Bitmap Load(string path, int maxSize)
        {
            int width, height;
            Rotation rotation;
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                var frame = BitmapDecoder.Create(fs, BitmapCreateOptions.DelayCreation | BitmapCreateOptions.IgnoreColorProfile,
                    BitmapCacheOption.None).Frames[0];
                width = frame.PixelWidth;
                height = frame.PixelHeight;
                rotation = GetRotation(frame.Metadata as BitmapMetadata);
            }

            var image = new BitmapImage();
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.CreateOptions = BitmapCreateOptions.IgnoreColorProfile;
                image.StreamSource = fs;
                if (width >= height)
                {
                    image.DecodePixelWidth = Math.Min(width, maxSize);
                }
                else
                {
                    image.DecodePixelHeight = Math.Min(height, maxSize);
                }
                image.Rotation = rotation;
                image.EndInit();
            }
            image.Freeze();
            return ToBitmap(image);
        }

        private static Rotation GetRotation(BitmapMetadata metadata)
        {
            try
            {
                switch (Convert.ToInt32(metadata?.GetQuery("System.Photo.Orientation")))
                {
                    case 3:
                        return Rotation.Rotate180;
                    case 6:
                        return Rotation.Rotate90;
                    case 8:
                        return Rotation.Rotate270;
                    default:
                        return Rotation.Rotate0;
                }
            }
            catch (NotSupportedException)
            {
                // Formats without metadata (BMP...)
                return Rotation.Rotate0;
            }
        }

        private static Bitmap ToBitmap(BitmapSource source)
        {
            var converted = new FormatConvertedBitmap(source, PixelFormats.Bgra32, null, 0);
            var bitmap = new Bitmap(converted.PixelWidth, converted.PixelHeight, PixelFormat.Format32bppArgb);
            var data = bitmap.LockBits(new Rectangle(0, 0, bitmap.Width, bitmap.Height), ImageLockMode.WriteOnly, bitmap.PixelFormat);
            try
            {
                converted.CopyPixels(System.Windows.Int32Rect.Empty, data.Scan0, data.Stride * data.Height, data.Stride);
            }
            finally
            {
                bitmap.UnlockBits(data);
            }
            return bitmap;
        }
    }
}
