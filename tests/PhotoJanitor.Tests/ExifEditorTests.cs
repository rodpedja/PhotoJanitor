using System;
using System.IO;
using System.Linq;
using System.Windows.Media.Imaging;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PhotoJanitor.Tests
{
    [TestClass]
    public class ExifEditorTests
    {
        private static readonly DateTime DateTaken = new DateTime(2019, 7, 14, 18, 30, 5);

        private string _folder;

        [TestInitialize]
        public void Setup()
        {
            _folder = Path.Combine(Path.GetTempPath(), "PhotoJanitorTests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_folder);
        }

        [TestCleanup]
        public void Cleanup()
        {
            Directory.Delete(_folder, true);
        }

        private string CameraPhoto(string name = "photo.jpg")
        {
            var path = Path.Combine(_folder, name);
            TestImages.SaveJpg(path, 64, 48, TestImages.CameraMetadata(DateTaken));
            return path;
        }

        private static byte[] DecodePixels(string path)
        {
            using (var fs = File.OpenRead(path))
            {
                var frame = BitmapFrame.Create(fs, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
                var stride = frame.PixelWidth * ((frame.Format.BitsPerPixel + 7) / 8);
                var pixels = new byte[stride * frame.PixelHeight];
                frame.CopyPixels(pixels, stride, 0);
                return pixels;
            }
        }

        private static BitmapMetadata WindowsMetadata(string path)
        {
            using (var fs = File.OpenRead(path))
            {
                return (BitmapMetadata) BitmapFrame.Create(fs, BitmapCreateOptions.None, BitmapCacheOption.OnLoad).Metadata;
            }
        }

        [TestMethod]
        public void Reads_the_date_taken()
        {
            var photo = ExifEditor.Read(CameraPhoto());

            Assert.AreEqual(DateTaken, photo.DateTaken);
            Assert.IsFalse(photo.HasLocation);
        }

        [TestMethod]
        public void Shifts_the_date_by_the_offset()
        {
            var path = CameraPhoto();
            var offset = new TimeSpan(-1, -2, 30, 0);

            Assert.IsTrue(ExifEditor.ShiftDates(path, offset));

            Assert.AreEqual(DateTaken + offset, ExifEditor.Read(path).DateTaken);
            // Windows (Explorer, Photos) must see the new date too
            Assert.AreEqual(DateTaken + offset, DateTime.Parse(WindowsMetadata(path).DateTaken));
        }

        [TestMethod]
        public void Date_is_added_to_a_picture_without_exif()
        {
            var path = Path.Combine(_folder, "IMG-20190714-WA0001.jpg");
            TestImages.SaveJpg(path, 64, 48);
            var before = DecodePixels(path);
            var date = new DateTime(2019, 7, 14, 18, 25, 3);

            ExifEditor.SetDateTaken(path, date);

            Assert.AreEqual(date, ExifEditor.Read(path).DateTaken);
            Assert.AreEqual(date, DateTime.Parse(WindowsMetadata(path).DateTaken));
            CollectionAssert.AreEqual(before, DecodePixels(path));
        }

        [TestMethod]
        public void Changing_the_date_does_not_recompress_the_image()
        {
            var path = CameraPhoto();
            var before = DecodePixels(path);

            ExifEditor.ShiftDates(path, TimeSpan.FromHours(3));

            CollectionAssert.AreEqual(before, DecodePixels(path));
        }

        [TestMethod]
        public void Edited_picture_without_software_is_marked_as_edited_by_photojanitor()
        {
            var path = Path.Combine(_folder, "IMG-20190714-WA0001.jpg");
            TestImages.SaveJpg(path, 64, 48);

            ExifEditor.SetLocation(path, 40.416775, -3.703790);

            StringAssert.StartsWith(ExifEditor.SoftwareName, "PhotoJanitor ");
            // Shown by Windows as "Program name"
            Assert.AreEqual(ExifEditor.SoftwareName, WindowsMetadata(path).ApplicationName);
        }

        [TestMethod]
        public void Software_of_the_phone_is_kept()
        {
            var path = Path.Combine(_folder, "IMG_1234.jpg");
            var metadata = TestImages.CameraMetadata(DateTaken);
            metadata.ApplicationName = "16.5";
            TestImages.SaveJpg(path, 64, 48, metadata);

            ExifEditor.ShiftDates(path, TimeSpan.FromHours(1));

            Assert.AreEqual("16.5", WindowsMetadata(path).ApplicationName);
        }

        [TestMethod]
        public void Picture_without_date_is_not_modified()
        {
            var path = Path.Combine(_folder, "nodate.jpg");
            TestImages.SaveJpg(path, 64, 48);
            var before = File.ReadAllBytes(path);

            Assert.IsFalse(ExifEditor.ShiftDates(path, TimeSpan.FromHours(3)));

            CollectionAssert.AreEqual(before, File.ReadAllBytes(path));
        }

        [TestMethod]
        [DataRow(40.416775, -3.703790)]   // Madrid
        [DataRow(-33.856784, 151.215297)] // Sydney
        [DataRow(64.146582, -21.942635)]  // Reykjavik
        public void Location_is_written_and_read_back(double latitude, double longitude)
        {
            var path = CameraPhoto();

            ExifEditor.SetLocation(path, latitude, longitude);

            var photo = ExifEditor.Read(path);
            Assert.AreEqual(latitude, photo.Latitude.Value, 0.000001);
            Assert.AreEqual(longitude, photo.Longitude.Value, 0.000001);
        }

        [TestMethod]
        public void Windows_reads_the_location()
        {
            var path = CameraPhoto();

            ExifEditor.SetLocation(path, 40.416775, -3.703790);

            var md = WindowsMetadata(path);
            Assert.AreEqual("N", md.GetQuery("System.GPS.LatitudeRef"));
            Assert.AreEqual("W", md.GetQuery("System.GPS.LongitudeRef"));
            CollectionAssert.AreEqual(new byte[] { 2, 3, 0, 0 }, (byte[]) md.GetQuery("/app1/ifd/gps/{ushort=0}"));
            // Explorer computes the coordinate from these degrees/minutes/seconds fractions
            var numerator = (uint[]) md.GetQuery("System.GPS.LatitudeNumerator");
            var denominator = (uint[]) md.GetQuery("System.GPS.LatitudeDenominator");
            var latitude = Enumerable.Range(0, 3).Select(i => (double) numerator[i] / denominator[i]).ToArray();
            Assert.AreEqual(40.416775, latitude[0] + latitude[1] / 60 + latitude[2] / 3600, 0.000001);
        }

        [TestMethod]
        public void Location_can_be_added_to_a_picture_without_exif()
        {
            var path = Path.Combine(_folder, "noexif.jpg");
            TestImages.SaveJpg(path, 64, 48);
            var before = DecodePixels(path);

            ExifEditor.SetLocation(path, 40.416775, -3.703790);

            Assert.IsTrue(ExifEditor.Read(path).HasLocation);
            CollectionAssert.AreEqual(before, DecodePixels(path));
        }

        [TestMethod]
        public void Location_keeps_the_date_and_the_camera()
        {
            var path = CameraPhoto();

            ExifEditor.SetLocation(path, 40.416775, -3.703790);

            Assert.AreEqual(DateTaken, ExifEditor.Read(path).DateTaken);
            Assert.AreEqual("Canon", WindowsMetadata(path).CameraManufacturer);
        }

        [TestMethod]
        public void No_temporary_file_is_left()
        {
            var path = CameraPhoto();

            ExifEditor.ShiftDates(path, TimeSpan.FromHours(1));
            ExifEditor.SetLocation(path, 1, 1);

            CollectionAssert.AreEqual(new[] { "photo.jpg" }, Directory.GetFiles(_folder).Select(Path.GetFileName).ToArray());
        }

        [TestMethod]
        [DataRow("40.4168, -3.7038", 40.4168, -3.7038)]
        [DataRow("40.41678312,-3.70379012", 40.41678312, -3.70379012)]
        [DataRow(" -33.8568; 151.2153 ", -33.8568, 151.2153)]
        [DataRow("40 -3", 40.0, -3.0)]
        public void Parses_coordinates_copied_from_google_maps(string text, double latitude, double longitude)
        {
            Assert.IsTrue(ExifEditor.TryParseCoordinates(text, out var lat, out var lon));
            Assert.AreEqual(latitude, lat, 0.0000001);
            Assert.AreEqual(longitude, lon, 0.0000001);
        }

        [TestMethod]
        public void Reads_the_location_written_by_another_program()
        {
            // GPS written by Windows (WIC), not by ExifEditor: 40° 25' 0.39" N, 3° 42' 13.644" W
            var path = Path.Combine(_folder, "phone.jpg");
            var metadata = new BitmapMetadata("jpg");
            metadata.SetQuery("/app1/ifd/gps/{ushort=0}", new byte[] { 2, 3, 0, 0 });
            metadata.SetQuery("/app1/ifd/gps/{ushort=1}", "N");
            metadata.SetQuery("/app1/ifd/gps/{ushort=2}", new[] { Rational(40, 1), Rational(25, 1), Rational(39, 100) });
            metadata.SetQuery("/app1/ifd/gps/{ushort=3}", "W");
            metadata.SetQuery("/app1/ifd/gps/{ushort=4}", new[] { Rational(3, 1), Rational(42, 1), Rational(13644, 1000) });
            TestImages.SaveJpg(path, 64, 48, metadata);

            Assert.IsTrue(ExifEditor.TryReadLocation(path, out var latitude, out var longitude));
            Assert.AreEqual(40.416775, latitude, 0.000001);
            Assert.AreEqual(-3.703790, longitude, 0.000001);
        }

        // WIC stores EXIF rationals as a 64-bit value: denominator in the high half, numerator in the low half
        private static ulong Rational(uint numerator, uint denominator)
        {
            return ((ulong) denominator << 32) | numerator;
        }

        [TestMethod]
        public void Picture_without_location_has_nothing_to_copy()
        {
            Assert.IsFalse(ExifEditor.TryReadLocation(CameraPhoto(), out _, out _));
        }

        [TestMethod]
        public void Location_of_a_phone_picture_is_copied_to_a_whatsapp_picture()
        {
            var phone = CameraPhoto("IMG_1234.jpg");
            ExifEditor.SetLocation(phone, -33.856784, 151.215297);
            // WhatsApp removes all the metadata
            var whatsapp = Path.Combine(_folder, "IMG-20190714-WA0001.jpg");
            TestImages.SaveJpg(whatsapp, 64, 48);
            Assert.IsFalse(ExifEditor.Read(whatsapp).HasLocation);

            Assert.IsTrue(ExifEditor.TryReadLocation(phone, out var latitude, out var longitude));
            ExifEditor.SetLocation(whatsapp, latitude, longitude);

            var copy = ExifEditor.Read(whatsapp);
            Assert.AreEqual(-33.856784, copy.Latitude.Value, 0.000001);
            Assert.AreEqual(151.215297, copy.Longitude.Value, 0.000001);
        }

        [TestMethod]
        [DataRow("")]
        [DataRow("Madrid")]
        [DataRow("40,4168 -3,7038")]
        [DataRow("91, 10")]
        [DataRow("40, 181")]
        public void Rejects_invalid_coordinates(string text)
        {
            Assert.IsFalse(ExifEditor.TryParseCoordinates(text, out _, out _));
        }

        [TestMethod]
        public void Formats_the_offset()
        {
            Assert.AreEqual("+00:00:00", ExifEditor.FormatOffset(TimeSpan.Zero));
            Assert.AreEqual("+1d 02:30:00", ExifEditor.FormatOffset(new TimeSpan(1, 2, 30, 0)));
            Assert.AreEqual("-00:05:00", ExifEditor.FormatOffset(TimeSpan.FromMinutes(-5)));
        }
    }
}
