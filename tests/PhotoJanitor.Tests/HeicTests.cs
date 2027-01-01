using System;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PhotoJanitor.Tests
{
    [TestClass]
    public class HeicTests
    {
        [TestMethod]
        public void Date_and_location_of_a_heic_picture_are_read()
        {
            var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".HEIC");
            File.WriteAllBytes(path, BuildHeic());
            try
            {
                var photo = ExifEditor.Read(path);

                Assert.IsTrue(photo.IsReadOnly);
                Assert.AreEqual(new DateTime(2024, 5, 3, 10, 20, 30), photo.DateTaken);
                Assert.AreEqual(40.5, photo.Latitude.Value, 0.0001);
                Assert.AreEqual(-3.25, photo.Longitude.Value, 0.0001);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [TestMethod]
        public void Only_heic_pictures_are_read_only()
        {
            Assert.IsTrue(ExifEditor.IsReadOnly(@"D:\a.heic"));
            Assert.IsTrue(ExifEditor.IsReadOnly(@"D:\a.HEIF"));
            Assert.IsFalse(ExifEditor.IsReadOnly(@"D:\a.jpg"));
            Assert.IsFalse(ExifEditor.IsReadOnly(@"D:\a.png"));
        }

        // The smallest HEIF container with an EXIF item: ftyp, meta (hdlr, pitm, iinf, iref, iprp, iloc) and the data
        private static byte[] BuildHeic()
        {
            var ftyp = Box("ftyp", Ascii("heic"), UInt32(0), Ascii("mif1heic"));
            var exif = Join(UInt32(6), Ascii("Exif\0\0"), BuildTiff());

            // The position of the data depends on the size of the boxes before it, which does not depend on its value
            var offset = ftyp.Length + BuildMeta(0, exif.Length).Length + 8;
            return Join(ftyp, BuildMeta(offset, exif.Length), Box("mdat", exif));
        }

        private static byte[] BuildMeta(int offset, int length)
        {
            var hdlr = Box("hdlr", UInt32(0), UInt32(0), Ascii("pict"), new byte[13]);
            var infe = Box("infe", new byte[] { 2, 0, 0, 0 }, UInt16(1), UInt16(0), Ascii("Exif"), new byte[1]);
            var iinf = Box("iinf", UInt32(0), UInt16(1), infe);
            // Version 1, as the iPhone writes it: item id, construction method, data reference and one extent
            var iloc = Box("iloc", new byte[] { 1, 0, 0, 0 }, new byte[] { 0x44, 0x00 }, UInt16(1),
                UInt16(1), UInt16(0), UInt16(0), UInt16(1), UInt32(offset), UInt32(length));
            // The picture is item 2; the reader only follows the items that "describe" (cdsc) another one
            var pitm = Box("pitm", UInt32(0), UInt16(2));
            var iref = Box("iref", UInt32(0), Box("cdsc", UInt16(1), UInt16(1), UInt16(2)));
            var iprp = Box("iprp", Box("ipco"), Box("ipma", UInt32(0), UInt32(0)));
            return Box("meta", UInt32(0), hdlr, pitm, iinf, iref, iprp, iloc);
        }

        // Big-endian TIFF with DateTimeOriginal 2024:05:03 10:20:30 and GPS 40.5 N, 3.25 W
        private static byte[] BuildTiff()
        {
            const int exifIfd = 8 + 2 + 2 * 12 + 4;
            const int date = exifIfd + 2 + 12 + 4;
            const int gpsIfd = date + 20;
            const int latitude = gpsIfd + 2 + 4 * 12 + 4;
            const int longitude = latitude + 24;

            return Join(Ascii("MM"), UInt16(42), UInt32(8),
                UInt16(2), Entry(0x8769, 4, 1, UInt32(exifIfd)), Entry(0x8825, 4, 1, UInt32(gpsIfd)), UInt32(0),
                UInt16(1), Entry(0x9003, 2, 20, UInt32(date)), UInt32(0),
                Ascii("2024:05:03 10:20:30\0"),
                UInt16(4),
                Entry(1, 2, 2, Ascii("N\0\0\0")), Entry(2, 5, 3, UInt32(latitude)),
                Entry(3, 2, 2, Ascii("W\0\0\0")), Entry(4, 5, 3, UInt32(longitude)),
                UInt32(0),
                Degrees(40, 30), Degrees(3, 15));
        }

        private static byte[] Degrees(int degrees, int minutes)
        {
            return Join(UInt32(degrees), UInt32(1), UInt32(minutes), UInt32(1), UInt32(0), UInt32(1));
        }

        private static byte[] Entry(int tag, int type, int count, byte[] value)
        {
            return Join(UInt16(tag), UInt16(type), UInt32(count), value);
        }

        private static byte[] Box(string type, params byte[][] content)
        {
            var body = Join(content);
            return Join(UInt32(body.Length + 8), Ascii(type), body);
        }

        private static byte[] Ascii(string text) => Encoding.ASCII.GetBytes(text);

        private static byte[] UInt16(int value) => new[] { (byte) (value >> 8), (byte) value };

        private static byte[] UInt32(int value) => Join(UInt16(value >> 16), UInt16(value));

        private static byte[] Join(params byte[][] parts) => parts.SelectMany(p => p).ToArray();
    }
}
