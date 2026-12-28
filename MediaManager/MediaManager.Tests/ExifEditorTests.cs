using System;
using System.IO;
using System.Linq;
using System.Windows.Media.Imaging;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MediaManager.Tests
{
    [TestClass]
    public class ExifEditorTests
    {
        private static readonly DateTime DateTaken = new DateTime(2019, 7, 14, 18, 30, 5);

        private string _folder;

        [TestInitialize]
        public void Setup()
        {
            _folder = Path.Combine(Path.GetTempPath(), "MediaManagerTests", Guid.NewGuid().ToString("N"));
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
        public void Changing_the_date_does_not_recompress_the_image()
        {
            var path = CameraPhoto();
            var before = DecodePixels(path);

            ExifEditor.ShiftDates(path, TimeSpan.FromHours(3));

            CollectionAssert.AreEqual(before, DecodePixels(path));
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
