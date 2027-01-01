using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PhotoJanitor.Tests
{
    [TestClass]
    public class DuplicateMetadataTests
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

        private string PathOf(string name)
        {
            return Path.Combine(_folder, name);
        }

        // Big enough to go through the comparison of samples
        private string CreatePhoto(string name, int width = 600, int height = 400)
        {
            var path = PathOf(name);
            TestImages.SaveJpg(path, width, height, TestImages.CameraMetadata(new DateTime(2012, 1, 29, 19, 15, 25)));
            return path;
        }

        private string CopyPhoto(string source, string name)
        {
            File.Copy(source, PathOf(name));
            return PathOf(name);
        }

        private List<DupFile> Find(bool ignoreMetadata, List<FileError> errors = null, Action<DuplicateProgress> progress = null)
        {
            var files = DuplicateFinder.GetFiles(_folder, null, true, () => false);
            return DuplicateFinder.Find(files, progress ?? (p => { }), () => false, errors ?? new List<FileError>(), ignoreMetadata);
        }

        private static string Names(DupFile group)
        {
            return string.Join(",", group.FilesInfos.Select(f => f.Name).OrderBy(n => n));
        }

        [TestMethod]
        public void Photos_edited_by_the_application_are_found_only_when_metadata_is_ignored()
        {
            var original = CreatePhoto("a.jpg");
            ExifEditor.SetDateTaken(CopyPhoto(original, "b.jpg"), new DateTime(2014, 11, 28, 11, 8, 23));
            ExifEditor.SetLocation(CopyPhoto(original, "c.JPEG"), 40.4, -3.7);

            Assert.AreEqual(0, Find(false).Count);
            var group = Find(true).Single();
            Assert.AreEqual("a.jpg,b.jpg,c.JPEG", Names(group));
            Assert.IsTrue(group.DiffersOnlyInMetadata(group.FilesInfos));
        }

        [TestMethod]
        public void A_change_of_the_same_length_in_the_metadata_is_ignored()
        {
            var original = CreatePhoto("a.jpg");
            var copy = CopyPhoto(original, "b.jpg");
            var bytes = File.ReadAllBytes(copy);
            var camera = Encoding.ASCII.GetString(bytes).IndexOf("Canon", StringComparison.Ordinal);
            bytes[camera] = (byte) 'K';
            File.WriteAllBytes(copy, bytes);

            Assert.AreEqual(0, Find(false).Count);
            var group = Find(true).Single();
            Assert.IsTrue(group.DiffersOnlyInMetadata(group.FilesInfos));
        }

        [TestMethod]
        public void Identical_photos_are_not_reported_as_different_in_metadata()
        {
            var original = CreatePhoto("a.jpg");
            CopyPhoto(original, "b.jpg");
            ExifEditor.SetDateTaken(CopyPhoto(original, "c.jpg"), new DateTime(2000, 1, 1));

            var group = Find(true).Single();

            Assert.IsTrue(group.DiffersOnlyInMetadata(group.FilesInfos));
            Assert.IsFalse(group.DiffersOnlyInMetadata(group.FilesInfos.Where(f => f.Name != "c.jpg")));
        }

        [TestMethod]
        public void Different_pictures_are_not_duplicates()
        {
            var original = CreatePhoto("a.jpg");
            var copy = CopyPhoto(original, "b.jpg");
            var bytes = File.ReadAllBytes(copy);
            bytes[bytes.Length / 2] ^= 1;
            File.WriteAllBytes(copy, bytes);

            Assert.AreEqual(0, Find(true).Count);
        }

        [TestMethod]
        public void A_copy_rotated_only_with_the_orientation_is_not_a_duplicate()
        {
            var original = CreatePhoto("a.jpg");
            var rotated = CopyPhoto(original, "b.jpg");
            var file = ExifLibrary.ImageFile.FromFile(rotated);
            file.Properties.Set(ExifLibrary.ExifTag.Orientation, ExifLibrary.Orientation.RotatedRight);
            file.Save(rotated);

            Assert.AreEqual(0, Find(true).Count);

            CopyPhoto(rotated, "c.jpg");
            Assert.AreEqual("b.jpg,c.jpg", Names(Find(true).Single()));
        }

        [TestMethod]
        public void Files_that_are_not_photos_must_be_exactly_equal()
        {
            File.WriteAllText(PathOf("broken1.jpg"), "not a photo 1");
            File.WriteAllText(PathOf("broken2.jpg"), "not a photo 2");
            File.WriteAllText(PathOf("broken3.jpg"), "not a photo 1");
            File.WriteAllBytes(PathOf("cut1.jpg"), new byte[] { 0xFF, 0xD8, 0xFF, 0xE1, 0xFF });
            File.WriteAllBytes(PathOf("cut2.jpg"), new byte[] { 0xFF, 0xD8, 0xFF, 0xE1, 0xFF });
            TestImages.SavePng(PathOf("a.png"), 20, 20);
            File.Copy(PathOf("a.png"), PathOf("b.png"));

            var groups = Find(true).Select(Names).OrderBy(n => n).ToArray();

            CollectionAssert.AreEqual(new[] { "a.png,b.png", "broken1.jpg,broken3.jpg", "cut1.jpg,cut2.jpg" }, groups);
        }

        [TestMethod]
        public void A_photo_that_cannot_be_read_is_reported_once()
        {
            var original = CreatePhoto("a.jpg");
            CopyPhoto(original, "b.jpg");
            var locked = CopyPhoto(original, "c.jpg");
            var errors = new List<FileError>();

            using (new FileStream(locked, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            {
                Assert.AreEqual("a.jpg,b.jpg", Names(Find(true, errors).Single()));
            }

            Assert.AreEqual(locked, errors.Single().Path);
        }

        [TestMethod]
        public void Photos_with_different_pictures_are_told_apart_by_their_headers()
        {
            CreatePhoto("a.jpg", 600, 400);
            CreatePhoto("b.jpg", 400, 600);
            var steps = new List<int>();

            Assert.AreEqual(0, Find(true, progress: p => steps.Add(p.Step)).Count);

            CollectionAssert.AreEqual(new[] { 0, 0 }, steps);
        }
    }
}
