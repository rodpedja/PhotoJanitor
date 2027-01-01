using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PhotoJanitor.Tests
{
    [TestClass]
    public class DuplicateFinderTests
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

        private string Create(string name, int length, int changedByte = -1)
        {
            var content = Enumerable.Range(0, length).Select(i => (byte) (i % 251)).ToArray();
            if (changedByte >= 0)
            {
                content[changedByte]++;
            }
            var path = Path.Combine(_folder, name);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllBytes(path, content);
            return path;
        }

        private List<string> Find(List<FileError> errors = null, Action<DuplicateProgress> progress = null, Func<bool> cancel = null)
        {
            var files = DuplicateFinder.GetFiles(_folder, null, true, () => false);
            return DuplicateFinder.Find(files, progress ?? (p => { }), cancel ?? (() => false), errors ?? new List<FileError>())
                .Select(g => string.Join(",", g.FilesInfos.Select(f => f.Name).OrderBy(n => n)))
                .OrderBy(g => g)
                .ToList();
        }

        [TestMethod]
        public void Finds_equal_files_of_any_size()
        {
            Create("small1.bin", 10);
            Create("small2.bin", 10);
            Create(@"sub\big1.bin", 3 * 1024 * 1024);
            Create("big2.bin", 3 * 1024 * 1024);
            Create("alone.bin", 20);

            CollectionAssert.AreEqual(new[] { "big1.bin,big2.bin", "small1.bin,small2.bin" }, Find());
        }

        [TestMethod]
        public void Big_files_differing_only_in_the_middle_are_not_duplicates()
        {
            Create("a.bin", 1024 * 1024);
            Create("b.bin", 1024 * 1024, 512 * 1024);

            Assert.AreEqual(0, Find().Count);
        }

        [TestMethod]
        public void Files_with_different_ends_are_not_read_completely()
        {
            const int length = 1024 * 1024;
            Create("a.bin", length);
            Create("b.bin", length, length - 1);
            Create("c.bin", length, 0);
            var steps = new List<int>();

            Assert.AreEqual(0, Find(progress: p => steps.Add(p.Step)).Count);
            Assert.IsFalse(steps.Contains(2));
        }

        [TestMethod]
        public void A_file_that_cannot_be_read_is_reported_and_the_rest_compared()
        {
            Create("a.bin", 10);
            Create("b.bin", 10);
            var locked = Create("c.bin", 10);
            var errors = new List<FileError>();

            using (new FileStream(locked, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            {
                CollectionAssert.AreEqual(new[] { "a.bin,b.bin" }, Find(errors));
            }

            Assert.AreEqual(locked, errors.Single().Path);
        }

        [TestMethod]
        public void Cancelling_keeps_the_groups_already_confirmed()
        {
            Create("small1.bin", 10);
            Create("small2.bin", 10);
            Create("other1.bin", 1000);
            Create("other2.bin", 1000);
            var cancelled = false;

            var groups = Find(progress: p => cancelled |= p.FilesDone == 2, cancel: () => cancelled);

            CollectionAssert.AreEqual(new[] { "small1.bin,small2.bin" }, groups);
        }

        [TestMethod]
        public void Only_the_wanted_extensions_are_listed()
        {
            Create("a.JPG", 1);
            Create("b.mov", 1);
            Create("c.txt", 1);
            Create(@"sub\d.jpg", 1);

            var files = DuplicateFinder.GetFiles(_folder, new[] { "jpg" }, false, () => false);

            Assert.AreEqual("a.JPG", files.Single().Name);
            Assert.AreEqual(4, DuplicateFinder.GetFiles(_folder, null, true, () => false).Count);
        }

        [TestMethod]
        public void Durations_are_short()
        {
            Assert.AreEqual("40 s", DuplicateFinder.FormatDuration(TimeSpan.FromSeconds(40)));
            Assert.AreEqual("9 min", DuplicateFinder.FormatDuration(TimeSpan.FromSeconds(500)));
            Assert.AreEqual("2 h 5 min", DuplicateFinder.FormatDuration(TimeSpan.FromMinutes(125)));
        }
    }
}
