using System;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PhotoJanitor.Tests
{
    [TestClass]
    public class PictureDetailsTests
    {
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

        private static string Value(PictureDetails details, string name)
        {
            return details.Properties.FirstOrDefault(p => p.Name == name)?.Value;
        }

        [TestMethod]
        public void Camera_photo_shows_size_resolution_and_exif()
        {
            var path = Path.Combine(_folder, "IMG_0001.jpg");
            TestImages.SaveJpg(path, 640, 480, TestImages.CameraMetadata(new DateTime(2019, 7, 14, 18, 25, 3)));

            var details = PictureDetails.Read(path);

            Assert.AreEqual(new FileInfo(path).Length, details.Size);
            Assert.AreEqual(640, details.Width);
            Assert.AreEqual(480, details.Height);
            Assert.AreEqual("Canon", Value(details, "Make"));
            Assert.AreEqual("EOS", Value(details, "Model"));
            Assert.AreEqual("2019:07:14 18:25:03", Value(details, "Date/Time Original"));
            Assert.AreEqual("Exif IFD0", details.Properties.First(p => p.Name == "Make").Group);
        }

        [TestMethod]
        public void Location_is_shown_in_the_gps_group()
        {
            var path = Path.Combine(_folder, "IMG_0002.jpg");
            TestImages.SaveJpg(path, 64, 48);
            ExifEditor.SetLocation(path, 40.416775, -3.703790);

            var details = PictureDetails.Read(path);

            var latitude = details.Properties.First(p => p.Name == "GPS Latitude");
            Assert.AreEqual("GPS", latitude.Group);
            StringAssert.StartsWith(latitude.Value, "40°");
            Assert.AreEqual(ExifEditor.SoftwareName, Value(details, "Software"));
        }

        [TestMethod]
        public void Exif_of_a_png_is_shown()
        {
            var path = Path.Combine(_folder, "Screenshot.png");
            TestImages.SavePng(path, 120, 80);
            ExifEditor.SetDateTaken(path, new DateTime(2019, 7, 14, 18, 25, 3));

            var details = PictureDetails.Read(path);

            Assert.AreEqual(120, details.Width);
            Assert.AreEqual("2019:07:14 18:25:03", Value(details, "Date/Time Original"));
        }

        [TestMethod]
        public void Picture_without_exif_shows_only_size_and_resolution()
        {
            var path = Path.Combine(_folder, "IMG-20190714-WA0001.jpg");
            TestImages.SaveJpg(path, 64, 48);

            var details = PictureDetails.Read(path);

            Assert.AreEqual(64, details.Width);
            Assert.AreEqual(0, details.Properties.Count);
        }

        [TestMethod]
        public void Corrupt_file_shows_its_size()
        {
            var path = Path.Combine(_folder, "corrupt.jpg");
            File.WriteAllText(path, "not an image");

            var details = PictureDetails.Read(path);

            Assert.AreEqual(12, details.Size);
            Assert.AreEqual(0, details.Width);
        }

        [TestMethod]
        [DataRow(500L, "1 KB")]
        [DataRow(102400L, "100 KB")]
        [DataRow(2621440L, "2,560 KB (2.5 MB)")]
        public void File_size_is_shown_in_kb(long bytes, string expected)
        {
            Assert.AreEqual(expected, PreviewPanel.FormatFileSize(bytes, CultureInfo.InvariantCulture));
        }
    }
}
