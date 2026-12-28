using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PhotoJanitor.Tests
{
    [TestClass]
    public class ScreenshotDetectorTests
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

        private FileInfo File(string name)
        {
            return new FileInfo(Path.Combine(_folder, name));
        }

        [TestMethod]
        [DataRow("Screenshot_20200101-120000.jpg")]
        [DataRow("Screenshot_20200101-120000_WhatsApp.jpg")]
        [DataRow("Screenshot 2023-01-01 120000.png")]
        [DataRow("Screen Shot 2020-01-01 at 10.00.00.png")]
        [DataRow("Captura de pantalla 2023-05-01 101010.png")]
        [DataRow("Schermata 2021-03-04 alle 10.00.00.png")]
        [DataRow("Bildschirmfoto 2021-03-04 um 10.00.00.png")]
        public void Detects_screenshot_file_names(string name)
        {
            TestImages.SaveJpg(File(name).FullName, 200, 400);

            Assert.AreEqual(ScreenshotReason.FileName, ScreenshotDetector.Detect(File(name), false));
        }

        [TestMethod]
        public void Detects_ios_screenshot_metadata()
        {
            var file = File("IMG_0001.PNG");
            TestImages.SavePng(file.FullName, 1170, 2532);
            TestImages.AddPngText(file.FullName, "XML:com.adobe.xmp",
                "<exif:UserComment><rdf:Alt><rdf:li xml:lang=\"x-default\">Screenshot</rdf:li></rdf:Alt></exif:UserComment>");

            Assert.AreEqual(ScreenshotReason.Metadata, ScreenshotDetector.Detect(file, false));
        }

        [TestMethod]
        public void Png_without_camera_info_is_a_heuristic_match()
        {
            var file = File("image.png");
            TestImages.SavePng(file.FullName, 120, 80);

            Assert.AreEqual(ScreenshotReason.ScreenFormat, ScreenshotDetector.Detect(file, true));
            Assert.AreEqual(ScreenshotReason.None, ScreenshotDetector.Detect(file, false));
        }

        [TestMethod]
        public void Jpg_with_phone_screen_size_and_no_camera_info_is_a_heuristic_match()
        {
            var file = File("IMG_0003.jpg");
            TestImages.SaveJpg(file.FullName, 1080, 2340);

            Assert.AreEqual(ScreenshotReason.ScreenFormat, ScreenshotDetector.Detect(file, true));
        }

        [TestMethod]
        public void Heuristic_match_reports_the_size_that_looks_like_a_screen()
        {
            var file = File("IMG_0003.jpg");
            TestImages.SaveJpg(file.FullName, 1080, 2340);

            var match = ScreenshotDetector.Analyze(file, true, true);

            Assert.AreEqual(ScreenshotReason.ScreenFormat, match.Reason);
            Assert.AreEqual(1080, match.Width);
            Assert.AreEqual(2340, match.Height);
            Assert.IsFalse(match.HasLocation);
        }

        [TestMethod]
        public void Picture_with_gps_and_screen_size_is_not_a_screenshot()
        {
            // e.g. a photo whose camera info was removed but kept its location
            var file = File("20220607_170518000_iOS.jpg");
            TestImages.SaveJpg(file.FullName, 1080, 2340);
            ExifEditor.SetLocation(file.FullName, 40.416775, -3.703790);

            Assert.AreEqual(ScreenshotReason.None, ScreenshotDetector.Detect(file, true));
        }

        [TestMethod]
        public void Png_with_gps_is_not_a_screenshot()
        {
            var file = File("image.png");
            TestImages.SavePng(file.FullName, 120, 80);
            ExifEditor.SetLocation(file.FullName, 40.416775, -3.703790);

            Assert.AreEqual(ScreenshotReason.None, ScreenshotDetector.Detect(file, true));
        }

        [TestMethod]
        public void Screenshot_by_name_keeps_its_reason_and_shows_its_location()
        {
            var file = File("Screenshot_20220101-123456.jpg");
            TestImages.SaveJpg(file.FullName, 200, 400);
            ExifEditor.SetLocation(file.FullName, 40.416775, -3.703790);

            var match = ScreenshotDetector.Analyze(file, true, true);

            Assert.AreEqual(ScreenshotReason.FileName, match.Reason);
            Assert.AreEqual(40.416775, match.Latitude.Value, 0.000001);
        }

        [TestMethod]
        public void Photo_resized_by_whatsapp_is_not_a_screenshot()
        {
            var file = File("IMG-20200101-WA0001.jpg");
            TestImages.SaveJpg(file.FullName, 1600, 900);

            Assert.AreEqual(ScreenshotReason.None, ScreenshotDetector.Detect(file, true));
        }

        [TestMethod]
        public void Camera_photo_is_not_a_screenshot()
        {
            var file = File("IMG_0005.jpg");
            TestImages.SaveJpg(file.FullName, 1080, 2340, TestImages.CameraMetadata(new DateTime(2019, 7, 14)));

            Assert.AreEqual(ScreenshotReason.None, ScreenshotDetector.Detect(file, true));
        }

        [TestMethod]
        public void Corrupt_file_is_not_a_screenshot()
        {
            var file = File("corrupt.jpg");
            System.IO.File.WriteAllText(file.FullName, "not an image");

            Assert.AreEqual(ScreenshotReason.None, ScreenshotDetector.Detect(file, true));
        }
    }
}
