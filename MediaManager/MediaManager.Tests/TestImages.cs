using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MediaManager.Tests
{
    /// <summary>
    /// Creates real image files for the tests.
    /// </summary>
    internal static class TestImages
    {
        public static void SaveJpg(string path, int width, int height, BitmapMetadata metadata = null)
        {
            Save(path, width, height, new JpegBitmapEncoder(), metadata);
        }

        public static void SavePng(string path, int width, int height)
        {
            Save(path, width, height, new PngBitmapEncoder(), null);
        }

        public static BitmapMetadata CameraMetadata(DateTime dateTaken)
        {
            return new BitmapMetadata("jpg")
            {
                CameraManufacturer = "Canon",
                CameraModel = "EOS",
                DateTaken = dateTaken.ToString()
            };
        }

        /// <summary>
        /// Inserts a tEXt chunk right after IHDR, where iOS and macOS store the XMP of a screenshot.
        /// </summary>
        public static void AddPngText(string path, string keyword, string text)
        {
            var bytes = File.ReadAllBytes(path);
            var data = Encoding.ASCII.GetBytes(keyword + "\0" + text);
            var chunk = new byte[12 + data.Length];
            WriteBigEndian(chunk, 0, (uint) data.Length);
            Buffer.BlockCopy(Encoding.ASCII.GetBytes("tEXt"), 0, chunk, 4, 4);
            Buffer.BlockCopy(data, 0, chunk, 8, data.Length);
            WriteBigEndian(chunk, 8 + data.Length, Crc32(chunk, 4, 4 + data.Length));

            const int afterIhdr = 8 + 25; // PNG signature + IHDR chunk
            File.WriteAllBytes(path, bytes.Take(afterIhdr).Concat(chunk).Concat(bytes.Skip(afterIhdr)).ToArray());
        }

        private static void Save(string path, int width, int height, BitmapEncoder encoder, BitmapMetadata metadata)
        {
            var pixels = new byte[width * height * 3];
            new Random(width * height).NextBytes(pixels);
            var source = BitmapSource.Create(width, height, 96, 96, PixelFormats.Rgb24, null, pixels, width * 3);
            encoder.Frames.Add(BitmapFrame.Create(source, null, metadata, null));
            using (var fs = File.Create(path))
            {
                encoder.Save(fs);
            }
        }

        private static void WriteBigEndian(byte[] buffer, int offset, uint value)
        {
            buffer[offset] = (byte) (value >> 24);
            buffer[offset + 1] = (byte) (value >> 16);
            buffer[offset + 2] = (byte) (value >> 8);
            buffer[offset + 3] = (byte) value;
        }

        private static uint Crc32(byte[] buffer, int offset, int length)
        {
            var crc = 0xFFFFFFFF;
            for (var i = offset; i < offset + length; i++)
            {
                crc ^= buffer[i];
                for (var k = 0; k < 8; k++)
                {
                    crc = (crc & 1) != 0 ? 0xEDB88320 ^ (crc >> 1) : crc >> 1;
                }
            }
            return crc ^ 0xFFFFFFFF;
        }
    }
}
