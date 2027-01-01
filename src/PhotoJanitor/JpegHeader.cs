using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace PhotoJanitor
{
    /// <summary>
    /// The part of a JPG file before the compressed picture, which is where the metadata is.
    /// </summary>
    internal class JpegHeader
    {
        /// <summary>Position of the compressed picture (Start Of Scan): it goes from here to the end of the file.</summary>
        public long DataOffset { get; private set; }

        /// <summary>Orientation and what is needed to decode the picture: equal in two copies that look the same.</summary>
        public string PictureId { get; private set; }

        /// <summary>Everything before the picture, metadata included.</summary>
        public string HeaderId { get; private set; }

        /// <returns>Null if the content is not a JPG</returns>
        public static JpegHeader Read(Stream stream)
        {
            if (stream.ReadByte() != 0xFF || stream.ReadByte() != 0xD8)
            {
                return null;
            }

            var orientation = 1;
            using (var all = new MemoryStream())
            using (var picture = new MemoryStream())
            {
                while (stream.ReadByte() == 0xFF)
                {
                    int marker;
                    do
                    {
                        marker = stream.ReadByte();
                    } while (marker == 0xFF);

                    if (marker == 0xDA)
                    {
                        return new JpegHeader
                        {
                            DataOffset = stream.Position - 2,
                            PictureId = orientation + "-" + Hash(picture),
                            HeaderId = Hash(all)
                        };
                    }

                    // These markers have no length, and they cannot be here in a valid file
                    if (marker < 0xC0 || marker >= 0xD0 && marker <= 0xD9)
                    {
                        return null;
                    }

                    var high = stream.ReadByte();
                    var low = stream.ReadByte();
                    var length = (high << 8 | low) - 2;
                    if (low < 0 || length < 0)
                    {
                        return null;
                    }
                    var data = new byte[length];
                    if (DuplicateFinder.Fill(stream, data, 0, length) < length)
                    {
                        return null;
                    }

                    all.WriteByte((byte) marker);
                    all.WriteByte((byte) high);
                    all.WriteByte((byte) low);
                    all.Write(data, 0, length);

                    // The color profile (ICC) and the Adobe segment change how the picture looks
                    var isMetadata = marker == 0xFE || marker >= 0xE0 && marker <= 0xEF
                        && !(marker == 0xE2 && StartsWith(data, "ICC_PROFILE\0"))
                        && !(marker == 0xEE && StartsWith(data, "Adobe"));
                    if (!isMetadata)
                    {
                        picture.WriteByte((byte) marker);
                        picture.WriteByte((byte) high);
                        picture.WriteByte((byte) low);
                        picture.Write(data, 0, length);
                    }
                    else if (marker == 0xE1 && StartsWith(data, "Exif\0\0"))
                    {
                        orientation = ReadOrientation(data);
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// Rotating a picture can change only this EXIF value: 1 (not rotated) if there is none.
        /// </summary>
        private static int ReadOrientation(byte[] exif)
        {
            const int tiff = 6; // After "Exif\0\0"
            if (exif.Length < tiff + 8)
            {
                return 1;
            }
            var littleEndian = exif[tiff] == 'I';
            Func<long, int> word = i => littleEndian ? exif[i] | exif[i + 1] << 8 : exif[i] << 8 | exif[i + 1];
            Func<long, long> dword = i => littleEndian
                ? (uint) (word(i) | word(i + 2) << 16)
                : (uint) (word(i) << 16 | word(i + 2));

            var directory = tiff + dword(tiff + 4);
            if (directory + 2 > exif.Length)
            {
                return 1;
            }
            var entries = word(directory);
            for (var entry = directory + 2; entries > 0 && entry + 12 <= exif.Length; entry += 12, entries--)
            {
                if (word(entry) == 0x0112)
                {
                    var value = word(entry + 8);
                    return value >= 1 && value <= 8 ? value : 1;
                }
            }
            return 1;
        }

        private static bool StartsWith(byte[] data, string text)
        {
            return data.Length >= text.Length && Encoding.ASCII.GetString(data, 0, text.Length) == text;
        }

        private static string Hash(MemoryStream content)
        {
            using (var sha1 = SHA1.Create())
            {
                return BitConverter.ToString(sha1.ComputeHash(content.ToArray()));
            }
        }
    }
}
