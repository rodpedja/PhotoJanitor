using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Media.Imaging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using XmpCore;

namespace PhotoJanitor.Tests
{
    [TestClass]
    public class PngExifTests
    {
        private static readonly DateTime Date = new DateTime(2019, 7, 14, 18, 25, 3);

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

        private string Png(string name = "Screenshot.png")
        {
            var path = Path.Combine(_folder, name);
            TestImages.SavePng(path, 120, 80);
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

        private static IXmpMeta Xmp(string path)
        {
            return XmpMetaFactory.ParseFromBuffer(PngExif.ReadXmp(File.ReadAllBytes(path)));
        }

        [TestMethod]
        public void Date_and_location_are_written_and_read_back()
        {
            var path = Png();

            ExifEditor.SetDateTaken(path, Date);
            ExifEditor.SetLocation(path, 40.416775, -3.703790);

            var photo = ExifEditor.Read(path);
            Assert.AreEqual(Date, photo.DateTaken);
            Assert.AreEqual(40.416775, photo.Latitude.Value, 0.000001);
            Assert.AreEqual(-3.703790, photo.Longitude.Value, 0.000001);
            // Also read by other programs (MetadataExtractor reads the eXIf chunk)
            Assert.IsTrue(ExifEditor.TryReadLocation(path, out var latitude, out _));
            Assert.AreEqual(40.416775, latitude, 0.000001);
        }

        [TestMethod]
        public void The_image_is_not_changed_and_the_png_stays_valid()
        {
            var path = Png();
            var before = DecodePixels(path);

            ExifEditor.SetDateTaken(path, Date);
            ExifEditor.SetLocation(path, 40.416775, -3.703790);

            CollectionAssert.AreEqual(before, DecodePixels(path));
            var chunks = TestImages.PngChunks(path).ToList();
            Assert.IsTrue(chunks.IndexOf("eXIf") < chunks.IndexOf("IDAT"), string.Join(" ", chunks));
        }

        [TestMethod]
        public void Editing_twice_does_not_duplicate_the_metadata()
        {
            var path = Png();

            ExifEditor.SetDateTaken(path, Date);
            ExifEditor.SetDateTaken(path, Date.AddDays(1));
            ExifEditor.SetLocation(path, 1, 1);

            var chunks = TestImages.PngChunks(path);
            Assert.AreEqual(1, chunks.Count(c => c == "eXIf"));
            Assert.AreEqual(1, chunks.Count(c => c == "iTXt"));
            Assert.AreEqual(Date.AddDays(1), ExifEditor.Read(path).DateTaken);
        }

        [TestMethod]
        public void Date_is_also_written_as_xmp_for_windows()
        {
            var path = Png();

            ExifEditor.SetDateTaken(path, Date);

            Assert.AreEqual("2019-07-14T18:25:03", Xmp(path).GetPropertyString(XmpConstants.NsExif, "DateTimeOriginal"));
            Assert.AreEqual("2019-07-14T18:25:03", Xmp(path).GetPropertyString(XmpConstants.NsXmp, "CreateDate"));
        }

        [TestMethod]
        public void Png_is_marked_as_edited_by_photojanitor()
        {
            var path = Png();

            ExifEditor.SetDateTaken(path, Date);

            Assert.AreEqual(ExifEditor.SoftwareName, Xmp(path).GetPropertyString(XmpConstants.NsXmp, "CreatorTool"));
            using (var fs = File.OpenRead(path))
            {
                var metadata = (BitmapMetadata) BitmapFrame.Create(fs, BitmapCreateOptions.None, BitmapCacheOption.OnLoad).Metadata;
                Assert.AreEqual(ExifEditor.SoftwareName, metadata.ApplicationName);
            }
        }

        [TestMethod]
        public void Windows_reads_the_date_of_the_png()
        {
            var path = Png();

            ExifEditor.SetDateTaken(path, Date);

            // Windows ignores the XMP if it starts with a byte order mark
            var xmp = PngExif.ReadXmp(File.ReadAllBytes(path));
            Assert.AreEqual((byte) '<', xmp[0]);
            using (var fs = File.OpenRead(path))
            {
                var metadata = (BitmapMetadata) BitmapFrame.Create(fs, BitmapCreateOptions.None, BitmapCacheOption.OnLoad).Metadata;
                Assert.AreEqual(Date, DateTime.Parse(metadata.DateTaken));
            }
        }

        [TestMethod]
        public void Shifting_the_date_also_updates_the_xmp()
        {
            var path = Png();
            ExifEditor.SetDateTaken(path, Date);

            Assert.IsTrue(ExifEditor.ShiftDates(path, TimeSpan.FromHours(2)));

            Assert.AreEqual(Date.AddHours(2), ExifEditor.Read(path).DateTaken);
            Assert.AreEqual("2019-07-14T20:25:03", Xmp(path).GetPropertyString(XmpConstants.NsExif, "DateTimeOriginal"));
        }

        [TestMethod]
        public void Location_is_also_written_as_xmp()
        {
            var path = Png();

            ExifEditor.SetLocation(path, 40.416775, -3.703790);

            Assert.AreEqual("40,25.006500N", Xmp(path).GetPropertyString(XmpConstants.NsExif, "GPSLatitude"));
            Assert.AreEqual("3,42.227400W", Xmp(path).GetPropertyString(XmpConstants.NsExif, "GPSLongitude"));
        }

        [TestMethod]
        public void The_screenshot_mark_of_ios_is_kept()
        {
            var path = Png("IMG_0001.PNG");
            TestImages.AddPngXmp(path,
                "<x:xmpmeta xmlns:x=\"adobe:ns:meta/\"><rdf:RDF xmlns:rdf=\"http://www.w3.org/1999/02/22-rdf-syntax-ns#\">" +
                "<rdf:Description rdf:about=\"\" xmlns:exif=\"http://ns.adobe.com/exif/1.0/\">" +
                "<exif:UserComment><rdf:Alt><rdf:li xml:lang=\"x-default\">Screenshot</rdf:li></rdf:Alt></exif:UserComment>" +
                "</rdf:Description></rdf:RDF></x:xmpmeta>");

            ExifEditor.SetLocation(path, 40.416775, -3.703790);

            Assert.AreEqual("Screenshot", Xmp(path).GetLocalizedText(XmpConstants.NsExif, "UserComment", null, "x-default").Value);
            Assert.AreEqual(ScreenshotReason.Metadata, ScreenshotDetector.Detect(new FileInfo(path), false));
            Assert.AreEqual(1, TestImages.PngChunks(path).Count(c => c == "iTXt"));
        }

        [TestMethod]
        public void Sort_and_renaming_reads_the_date_of_a_png()
        {
            var path = Png("captura.png");
            ExifEditor.SetDateTaken(path, Date);

            Assert.AreEqual(Date, MainForm.GetDateTimeFromFile(new FileInfo(path)));
        }

        [TestMethod]
        public void Png_without_metadata_has_no_date_or_location()
        {
            var photo = ExifEditor.Read(Png());

            Assert.IsNull(photo.DateTaken);
            Assert.IsFalse(photo.HasLocation);
        }
    }
}
