using System;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MediaManager.Tests
{
    [TestClass]
    public class RecycleBinTests
    {
        [TestMethod]
        public void Sends_a_local_file_to_the_recycle_bin()
        {
            var path = Path.Combine(Path.GetTempPath(), "MediaManagerTests_recycle.txt");
            File.WriteAllText(path, "test file of MediaManager.Tests, it can be deleted");

            Sta.Run(() => RecycleBin.Delete(path));

            Assert.IsFalse(File.Exists(path));
        }

        [TestMethod]
        public void Sends_several_files_in_one_operation()
        {
            var paths = new[] { "a", "b", "c" }
                .Select(n => Path.Combine(Path.GetTempPath(), $"MediaManagerTests_recycle_{n}.txt"))
                .ToList();
            paths.ForEach(p => File.WriteAllText(p, "test file of MediaManager.Tests, it can be deleted"));
            var missing = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".txt");

            Sta.Run(() => RecycleBin.Delete(paths.Concat(new[] { missing })));

            Assert.IsFalse(paths.Any(File.Exists));
        }

        [TestMethod]
        public void Missing_file_is_reported()
        {
            var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".txt");

            var error = Assert.Throws<AssertFailedException>(() => Sta.Run(() => RecycleBin.Delete(path)));
            Assert.IsInstanceOfType(error.InnerException, typeof(FileNotFoundException));
        }

        [TestMethod]
        public void Local_disk_has_recycle_bin()
        {
            Assert.IsTrue(RecycleBin.IsAvailable(Path.GetTempPath()));
        }

        [TestMethod]
        [DataRow(@"\\192.168.2.5\oneDrive\Backup\IMG_0001.jpg")]
        [DataRow(@"\\nas\fotos\IMG_0001.jpg")]
        public void Network_folders_have_no_recycle_bin(string path)
        {
            Assert.IsFalse(RecycleBin.IsAvailable(path));
        }
    }
}
