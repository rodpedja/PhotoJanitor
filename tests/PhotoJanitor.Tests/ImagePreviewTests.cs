using System;
using System.IO;
using System.Windows.Media.Imaging;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PhotoJanitor.Tests
{
    [TestClass]
    public class ImagePreviewTests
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

        [TestMethod]
        public void Big_picture_is_scaled_down_keeping_the_aspect_ratio()
        {
            var path = Path.Combine(_folder, "photo.jpg");
            TestImages.SaveJpg(path, 1200, 900);

            using (var preview = ImagePreview.Load(path, 400))
            {
                Assert.AreEqual(400, preview.Width);
                Assert.AreEqual(300, preview.Height);
            }
        }

        [TestMethod]
        public void Small_picture_is_not_enlarged()
        {
            var path = Path.Combine(_folder, "small.png");
            TestImages.SavePng(path, 120, 80);

            using (var preview = ImagePreview.Load(path, 400))
            {
                Assert.AreEqual(120, preview.Width);
                Assert.AreEqual(80, preview.Height);
            }
        }

        [TestMethod]
        public void Exif_orientation_rotates_the_picture()
        {
            // Phones store vertical photos as landscape pixels plus an orientation tag (6 = rotate 90 degrees)
            var path = Path.Combine(_folder, "vertical.jpg");
            var metadata = new BitmapMetadata("jpg");
            metadata.SetQuery("System.Photo.Orientation", (ushort) 6);
            TestImages.SaveJpg(path, 120, 90, metadata);

            using (var preview = ImagePreview.Load(path, 400))
            {
                Assert.IsTrue(preview.Height > preview.Width, $"{preview.Width}x{preview.Height}");
            }
        }

        [TestMethod]
        public void The_file_is_not_locked_after_loading_the_preview()
        {
            var path = Path.Combine(_folder, "photo.jpg");
            TestImages.SaveJpg(path, 64, 48);

            using (ImagePreview.Load(path, 400))
            {
                // The screenshot being previewed must be movable
                File.Move(path, path + ".moved");
            }
        }

        [TestMethod]
        public void Corrupt_file_cannot_be_previewed()
        {
            var path = Path.Combine(_folder, "corrupt.jpg");
            File.WriteAllText(path, "not an image");

            Assert.Throws<NotSupportedException>(() => ImagePreview.Load(path, 400));
        }
    }
}
