using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using XmpCore;
using XmpCore.Options;

namespace PhotoJanitor
{
    /// <summary>
    /// EXIF of PNG pictures, stored in the eXIf chunk (PNG specification, 2017). ExifLibrary only edits the EXIF of
    /// JPG pictures, so the EXIF of the PNG is moved to a small JPG in memory to edit it and then copied back.
    /// The date and location are also written as XMP: Windows Explorer does not read the EXIF of PNG files.
    /// </summary>
    internal static class PngExif
    {
        private const string XmpKeyword = "XML:com.adobe.xmp";

        private static readonly byte[] Signature = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
        private static readonly byte[] ExifHeader = Encoding.ASCII.GetBytes("Exif\0\0");
        private static readonly Lazy<byte[]> EmptyJpeg = new Lazy<byte[]>(CreateEmptyJpeg);
        private static readonly uint[] CrcTable = CreateCrcTable();

        private struct PngChunk
        {
            public int Start;
            public string Type;
            public int DataOffset;
            public int DataLength;
            public int End => DataOffset + DataLength + 4;
        }

        public static bool IsPng(string path)
        {
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                var header = new byte[Signature.Length];
                return fs.Read(header, 0, header.Length) == header.Length && StartsWith(header, 0, Signature);
            }
        }

        /// <summary>
        /// A JPG in memory with the EXIF of the PNG (or none), to read or edit it with ExifLibrary.
        /// </summary>
        public static byte[] ToJpegContainer(byte[] png)
        {
            var exifChunk = Chunks(png).Where(c => c.Type == "eXIf").Cast<PngChunk?>().FirstOrDefault();
            var jpeg = EmptyJpeg.Value;
            if (exifChunk == null)
            {
                return jpeg;
            }

            // SOI + APP1 (Exif\0\0 + TIFF data) + the rest of the empty JPG
            var exif = Slice(png, exifChunk.Value.DataOffset, exifChunk.Value.DataLength);
            var app1Length = 2 + ExifHeader.Length + exif.Length;
            var result = new List<byte>(jpeg.Length + app1Length + 2) { 0xFF, 0xD8, 0xFF, 0xE1, (byte) (app1Length >> 8), (byte) app1Length };
            result.AddRange(ExifHeader);
            result.AddRange(exif);
            result.AddRange(Slice(jpeg, 2, jpeg.Length - 2));
            return result.ToArray();
        }

        /// <summary>
        /// The PNG with the EXIF of the JPG container in its eXIf chunk. The image data is not changed.
        /// </summary>
        public static byte[] FromJpegContainer(byte[] png, byte[] jpeg)
        {
            var exif = ExtractJpegExif(jpeg);
            return ReplaceChunk(png, c => c.Type == "eXIf", exif == null ? null : Chunk("eXIf", exif));
        }

        /// <summary>
        /// Writes the date and the location also in the XMP of the PNG, keeping the rest of its XMP
        /// (e.g. the "Screenshot" mark of iOS). The creator tool is only written if the XMP has none.
        /// </summary>
        public static byte[] SetXmp(byte[] png, DateTime? date, double? latitude, double? longitude, string creatorTool = null)
        {
            var existing = ReadXmp(png);
            var meta = existing != null ? XmpMetaFactory.ParseFromBuffer(existing) : XmpMetaFactory.Create();
            if (creatorTool != null && string.IsNullOrWhiteSpace(meta.GetPropertyString(XmpConstants.NsXmp, "CreatorTool")))
            {
                meta.SetProperty(XmpConstants.NsXmp, "CreatorTool", creatorTool);
            }
            if (date.HasValue)
            {
                var text = date.Value.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
                meta.SetProperty(XmpConstants.NsExif, "DateTimeOriginal", text);
                meta.SetProperty(XmpConstants.NsXmp, "CreateDate", text);
                meta.SetProperty(XmpConstants.NsPhotoshop, "DateCreated", text);
            }
            if (latitude.HasValue && longitude.HasValue)
            {
                meta.SetProperty(XmpConstants.NsExif, "GPSVersionID", "2.3.0.0");
                meta.SetProperty(XmpConstants.NsExif, "GPSLatitude", ToXmpCoordinate(latitude.Value, 'N', 'S'));
                meta.SetProperty(XmpConstants.NsExif, "GPSLongitude", ToXmpCoordinate(longitude.Value, 'E', 'W'));
            }
            var xmp = XmpMetaFactory.SerializeToBuffer(meta, new SerializeOptions { UseCompactFormat = true });
            // XmpCore starts the text with a UTF-8 byte order mark, and Windows ignores the XMP if it is there
            if (xmp.Length >= 3 && xmp[0] == 0xEF && xmp[1] == 0xBB && xmp[2] == 0xBF)
            {
                xmp = xmp.Skip(3).ToArray();
            }

            // iTXt: keyword \0, not compressed (0), compression method (0), language \0, translated keyword \0, text
            var header = Encoding.ASCII.GetBytes(XmpKeyword + "\0\0\0\0\0");
            return ReplaceChunk(png, IsXmpChunk(png), Chunk("iTXt", header.Concat(xmp).ToArray()));
        }

        /// <summary>
        /// XMP packet of the PNG, null if it has none.
        /// </summary>
        public static byte[] ReadXmp(byte[] png)
        {
            var chunk = Chunks(png).Where(IsXmpChunk(png)).Cast<PngChunk?>().FirstOrDefault();
            if (chunk == null)
            {
                return null;
            }

            // keyword \0 + compression flag + compression method + language \0 + translated keyword \0 + text
            var position = chunk.Value.DataOffset + XmpKeyword.Length + 1;
            var compressed = png[position] == 1;
            position += 2;
            position = Array.IndexOf(png, (byte) 0, position) + 1;
            position = Array.IndexOf(png, (byte) 0, position) + 1;
            var text = Slice(png, position, chunk.Value.End - 4 - position);
            if (!compressed)
            {
                return text;
            }

            // zlib: 2 bytes of header before the deflate data
            using (var input = new DeflateStream(new MemoryStream(text, 2, text.Length - 2), CompressionMode.Decompress))
            using (var output = new MemoryStream())
            {
                input.CopyTo(output);
                return output.ToArray();
            }
        }

        private static Func<PngChunk, bool> IsXmpChunk(byte[] png)
        {
            var keyword = Encoding.ASCII.GetBytes(XmpKeyword + "\0");
            return c => c.Type == "iTXt" && StartsWith(png, c.DataOffset, keyword);
        }

        /// <summary>
        /// "40,25.0065N": degrees and decimal minutes, the format of XMP.
        /// </summary>
        private static string ToXmpCoordinate(double coordinate, char positive, char negative)
        {
            var value = Math.Abs(coordinate);
            var degrees = Math.Floor(value);
            return string.Format(CultureInfo.InvariantCulture, "{0},{1:0.000000}{2}",
                degrees, (value - degrees) * 60, coordinate < 0 ? negative : positive);
        }

        /// <summary>
        /// Replaces the first chunk that matches (or removes it if newChunk is null); if there is none,
        /// the new chunk is inserted before the image data, as the specification requires for eXIf.
        /// </summary>
        private static byte[] ReplaceChunk(byte[] png, Func<PngChunk, bool> match, byte[] newChunk)
        {
            var chunks = Chunks(png).ToList();
            var existing = chunks.Where(match).Cast<PngChunk?>().FirstOrDefault();
            int cutStart, cutEnd;
            if (existing != null)
            {
                cutStart = existing.Value.Start;
                cutEnd = existing.Value.End;
            }
            else
            {
                cutStart = cutEnd = chunks.First(c => c.Type == "IDAT").Start;
            }

            var result = new List<byte>(png.Length + (newChunk?.Length ?? 0));
            result.AddRange(Slice(png, 0, cutStart));
            if (newChunk != null)
            {
                result.AddRange(newChunk);
            }
            result.AddRange(Slice(png, cutEnd, png.Length - cutEnd));
            return result.ToArray();
        }

        private static IEnumerable<PngChunk> Chunks(byte[] png)
        {
            if (png.Length < Signature.Length || !StartsWith(png, 0, Signature))
            {
                throw new InvalidDataException("The file is not a PNG picture");
            }

            for (var position = Signature.Length; position + 12 <= png.Length;)
            {
                var length = (png[position] << 24) | (png[position + 1] << 16) | (png[position + 2] << 8) | png[position + 3];
                if (length < 0 || position + 12 + length > png.Length)
                {
                    yield break;
                }
                yield return new PngChunk
                {
                    Start = position,
                    Type = Encoding.ASCII.GetString(png, position + 4, 4),
                    DataOffset = position + 8,
                    DataLength = length
                };
                position += 12 + length;
            }
        }

        /// <summary>
        /// TIFF data of the APP1 Exif segment of a JPG, null if it has none.
        /// </summary>
        private static byte[] ExtractJpegExif(byte[] jpeg)
        {
            for (var position = 2; position + 4 <= jpeg.Length && jpeg[position] == 0xFF;)
            {
                var marker = jpeg[position + 1];
                var length = (jpeg[position + 2] << 8) | jpeg[position + 3];
                if (marker == 0xE1 && StartsWith(jpeg, position + 4, ExifHeader))
                {
                    var start = position + 4 + ExifHeader.Length;
                    return Slice(jpeg, start, length - 2 - ExifHeader.Length);
                }
                if (marker == 0xDA)
                {
                    // Start of the image data: there are no more segments
                    break;
                }
                position += 2 + length;
            }
            return null;
        }

        private static byte[] Chunk(string type, byte[] data)
        {
            var chunk = new byte[12 + data.Length];
            chunk[0] = (byte) (data.Length >> 24);
            chunk[1] = (byte) (data.Length >> 16);
            chunk[2] = (byte) (data.Length >> 8);
            chunk[3] = (byte) data.Length;
            Encoding.ASCII.GetBytes(type, 0, 4, chunk, 4);
            Buffer.BlockCopy(data, 0, chunk, 8, data.Length);
            var crc = Crc32(chunk, 4, 4 + data.Length);
            chunk[8 + data.Length] = (byte) (crc >> 24);
            chunk[9 + data.Length] = (byte) (crc >> 16);
            chunk[10 + data.Length] = (byte) (crc >> 8);
            chunk[11 + data.Length] = (byte) crc;
            return chunk;
        }

        private static byte[] CreateEmptyJpeg()
        {
            var encoder = new JpegBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(BitmapSource.Create(1, 1, 96, 96, PixelFormats.Gray8, null, new byte[1], 1)));
            using (var ms = new MemoryStream())
            {
                encoder.Save(ms);
                return ms.ToArray();
            }
        }

        private static uint[] CreateCrcTable()
        {
            var table = new uint[256];
            for (uint n = 0; n < 256; n++)
            {
                var c = n;
                for (var k = 0; k < 8; k++)
                {
                    c = (c & 1) != 0 ? 0xEDB88320 ^ (c >> 1) : c >> 1;
                }
                table[n] = c;
            }
            return table;
        }

        internal static uint Crc32(byte[] buffer, int offset, int length)
        {
            var crc = 0xFFFFFFFF;
            for (var i = offset; i < offset + length; i++)
            {
                crc = CrcTable[(crc ^ buffer[i]) & 0xFF] ^ (crc >> 8);
            }
            return crc ^ 0xFFFFFFFF;
        }

        private static bool StartsWith(byte[] buffer, int offset, byte[] prefix)
        {
            if (offset + prefix.Length > buffer.Length)
            {
                return false;
            }
            for (var i = 0; i < prefix.Length; i++)
            {
                if (buffer[offset + i] != prefix[i])
                {
                    return false;
                }
            }
            return true;
        }

        private static byte[] Slice(byte[] buffer, int offset, int length)
        {
            var result = new byte[length];
            Buffer.BlockCopy(buffer, offset, result, 0, length);
            return result;
        }
    }
}
