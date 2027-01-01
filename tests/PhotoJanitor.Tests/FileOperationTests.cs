using System;
using System.IO;
using System.Text.RegularExpressions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PhotoJanitor.Tests
{
    [TestClass]
    public class FileOperationTests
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

        [TestMethod]
        public void Hash_is_different_for_different_content()
        {
            File.WriteAllBytes(PathOf("a.bin"), new byte[] { 1, 2, 3 });
            File.WriteAllBytes(PathOf("b.bin"), new byte[] { 1, 2, 4 });

            Assert.AreNotEqual(DuplicateFinder.ComputeHash(PathOf("a.bin")), DuplicateFinder.ComputeHash(PathOf("b.bin")));
        }

        [TestMethod]
        public void Hash_is_equal_for_equal_content()
        {
            File.WriteAllBytes(PathOf("a.bin"), new byte[] { 1, 2, 3 });
            File.WriteAllBytes(PathOf("c.bin"), new byte[] { 1, 2, 3 });

            Assert.AreEqual(DuplicateFinder.ComputeHash(PathOf("a.bin")), DuplicateFinder.ComputeHash(PathOf("c.bin")));
        }

        [TestMethod]
        public void Hash_keeps_every_byte_of_the_sha1()
        {
            // The old implementation decoded the hash bytes as UTF-8, turning every invalid byte into U+FFFD,
            // so files with different hashes could be reported as duplicates
            File.WriteAllBytes(PathOf("a.bin"), new byte[] { 1, 2, 3 });

            StringAssert.Matches(DuplicateFinder.ComputeHash(PathOf("a.bin")), new Regex("^([0-9A-F]{2}-){19}[0-9A-F]{2}$"));
        }

        [TestMethod]
        public void Unique_path_keeps_a_free_name()
        {
            Assert.AreEqual(PathOf("new.heic"), MainForm.GetUniqueFilePath(PathOf("new.heic")));
        }

        [TestMethod]
        public void Unique_path_adds_a_suffix_keeping_long_extensions()
        {
            File.WriteAllText(PathOf("x.heic"), "");
            File.WriteAllText(PathOf("x_01.heic"), "");

            Assert.AreEqual(PathOf("x_02.heic"), MainForm.GetUniqueFilePath(PathOf("x.heic")));
        }

        [TestMethod]
        public void Date_taken_is_read_from_exif()
        {
            var dateTaken = new DateTime(2019, 7, 14, 18, 30, 5);
            TestImages.SaveJpg(PathOf("photo.jpg"), 64, 48, TestImages.CameraMetadata(dateTaken));

            Assert.AreEqual(dateTaken, MainForm.GetDateTimeFromFile(new FileInfo(PathOf("photo.jpg"))));
        }

        [TestMethod]
        public void Date_of_a_picture_without_exif_is_taken_from_its_name()
        {
            var path = PathOf("IMG_20190714_123456.jpg");
            TestImages.SaveJpg(path, 64, 48);

            Assert.AreEqual(new DateTime(2019, 7, 14, 12, 34, 56), MainForm.GetDateTimeFromFile(new FileInfo(path)));
        }

        [TestMethod]
        public void Exif_date_has_priority_over_the_name()
        {
            var path = PathOf("IMG_20190714_123456.jpg");
            TestImages.SaveJpg(path, 64, 48, TestImages.CameraMetadata(new DateTime(2020, 1, 2, 3, 4, 5)));

            Assert.AreEqual(new DateTime(2020, 1, 2, 3, 4, 5), MainForm.GetDateTimeFromFile(new FileInfo(path)));
        }

        [TestMethod]
        public void Date_falls_back_to_last_write_time_for_unreadable_files()
        {
            File.WriteAllText(PathOf("corrupt.jpg"), "not an image");
            var file = new FileInfo(PathOf("corrupt.jpg"));

            Assert.AreEqual(file.LastWriteTime, MainForm.GetDateTimeFromFile(file));
        }

        [TestMethod]
        public void Moving_a_file_onto_itself_is_skipped()
        {
            File.WriteAllText(PathOf("20200101_120000.jpg"), "content");

            var moved = MainForm.CopyOrMoveFile(new FileInfo(PathOf("20200101_120000.jpg")), _folder, "20200101_120000.jpg", false);

            Assert.IsFalse(moved);
            Assert.IsTrue(File.Exists(PathOf("20200101_120000.jpg")));
        }

        [TestMethod]
        public void Name_collision_does_not_overwrite_the_existing_file()
        {
            var destination = Directory.CreateDirectory(PathOf("dest")).FullName;
            File.WriteAllText(Path.Combine(destination, "20200101_120000.heic"), "existing");
            File.WriteAllText(PathOf("IMG_0001.heic"), "new");

            Assert.IsTrue(MainForm.CopyOrMoveFile(new FileInfo(PathOf("IMG_0001.heic")), destination, "20200101_120000.heic", false));

            Assert.AreEqual("existing", File.ReadAllText(Path.Combine(destination, "20200101_120000.heic")));
            Assert.AreEqual("new", File.ReadAllText(Path.Combine(destination, "20200101_120000_01.heic")));
            Assert.IsFalse(File.Exists(PathOf("IMG_0001.heic")));
        }
    }
}
