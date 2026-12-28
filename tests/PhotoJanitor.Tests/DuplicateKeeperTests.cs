using System;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PhotoJanitor.Tests
{
    [TestClass]
    public class DuplicateKeeperTests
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

        private FileInfo Copy(string relativePath, DateTime? created = null)
        {
            var path = Path.Combine(_folder, relativePath);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, "same content");
            var file = new FileInfo(path);
            file.LastWriteTime = new DateTime(2019, 7, 14, 10, 0, 0);
            file.CreationTime = created ?? new DateTime(2023, 1, 1);
            file.Refresh();
            return file;
        }

        [TestMethod]
        public void Oldest_keeps_the_original_and_not_the_copies()
        {
            // A copy keeps the modified date of the original, but gets a new creation date
            var copy = Copy(@"Backup\IMG_1234.jpg", new DateTime(2023, 5, 1));
            var original = Copy(@"2019\IMG_1234.jpg", new DateTime(2019, 7, 14, 10, 0, 0));

            Assert.AreEqual(original.FullName, DuplicateKeeper.ChooseFileToKeep(new[] { copy, original }, DuplicateKeepRule.Oldest).FullName);
        }

        [TestMethod]
        public void Oldest_keeps_the_imported_picture_even_with_a_longer_path()
        {
            // Imported from the phone a week after taking it (created after modified), copied years later to "B"
            var original = Copy(@"Fotos importadas 2019\IMG_1234.jpg", new DateTime(2019, 7, 21));
            var copy = Copy(@"B\IMG_1234.jpg", new DateTime(2023, 5, 1));

            Assert.AreEqual(original.FullName, DuplicateKeeper.ChooseFileToKeep(new[] { copy, original }, DuplicateKeepRule.Oldest).FullName);
        }

        [TestMethod]
        public void Shortest_path_keeps_the_file_outside_the_copy_folders()
        {
            var copy = Copy(@"Fotos\Copia de seguridad\IMG_1234.jpg");
            var original = Copy(@"Fotos\IMG_1234.jpg");

            Assert.AreEqual(original.FullName, DuplicateKeeper.ChooseFileToKeep(new[] { copy, original }, DuplicateKeepRule.ShortestPath).FullName);
        }

        [TestMethod]
        public void In_folder_keeps_the_copy_inside_that_folder()
        {
            var other = Copy(@"Descargas\IMG_1234.jpg");
            var inFolder = Copy(@"Fotos\2019\IMG_1234.jpg");

            var keep = DuplicateKeeper.ChooseFileToKeep(new[] { other, inFolder }, DuplicateKeepRule.InFolder, Path.Combine(_folder, "Fotos"));

            Assert.AreEqual(inFolder.FullName, keep.FullName);
        }

        [TestMethod]
        public void In_folder_does_not_match_a_folder_with_a_longer_name()
        {
            var similarName = Copy(@"Fotos2\IMG_1234.jpg");
            var other = Copy(@"Descargas\IMG_1234.jpg");

            Assert.IsNull(DuplicateKeeper.ChooseFileToKeep(new[] { similarName, other }, DuplicateKeepRule.InFolder, Path.Combine(_folder, "Fotos")));
        }

        [TestMethod]
        public void In_folder_without_folder_keeps_nothing()
        {
            var files = new[] { Copy("a.jpg"), Copy("b.jpg") };

            Assert.IsNull(DuplicateKeeper.ChooseFileToKeep(files, DuplicateKeepRule.InFolder, ""));
        }

        [TestMethod]
        public void First_found_keeps_the_first_one()
        {
            var files = new[] { Copy(@"z\IMG_1234.jpg"), Copy(@"a\IMG_1234.jpg") };

            Assert.AreEqual(files[0].FullName, DuplicateKeeper.ChooseFileToKeep(files, DuplicateKeepRule.FirstFound).FullName);
        }

        [TestMethod]
        public void Rules_match_the_options_of_the_list()
        {
            // The index of the selected option is cast to the rule
            CollectionAssert.AreEqual(
                new[] { DuplicateKeepRule.Oldest, DuplicateKeepRule.ShortestPath, DuplicateKeepRule.InFolder, DuplicateKeepRule.FirstFound },
                Enumerable.Range(0, 4).Select(i => (DuplicateKeepRule) i).ToArray());
        }

        [TestMethod]
        [DataRow(500L, "500 B")]
        [DataRow(1536L, "1.5 KB")]
        [DataRow(4404019L, "4.2 MB")]
        [DataRow(3221225472L, "3 GB")]
        public void Formats_sizes(long bytes, string expected)
        {
            Assert.AreEqual(expected, DuplicateKeeper.FormatSize(bytes, CultureInfo.InvariantCulture));
        }
    }
}
