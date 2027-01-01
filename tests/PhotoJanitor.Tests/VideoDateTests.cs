using System;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PhotoJanitor.Tests
{
    [TestClass]
    public class VideoDateTests
    {
        private string _folder;

        [TestInitialize]
        public void CreateFolder()
        {
            _folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(_folder);
        }

        [TestCleanup]
        public void DeleteFolder()
        {
            Directory.Delete(_folder, true);
        }

        [TestMethod]
        public void Date_of_a_video_is_the_one_of_its_header()
        {
            var utc = new DateTime(2012, 1, 31, 9, 58, 26, DateTimeKind.Utc);

            var file = Video("20120428_011858.mov", utc, null);

            Assert.AreEqual(utc.ToLocalTime(), MainForm.GetDateTimeFromVideo(file));
        }

        [TestMethod]
        public void Recording_date_of_apple_devices_has_priority()
        {
            var file = Video("video.mov", new DateTime(2012, 1, 31, 9, 58, 26, DateTimeKind.Utc), "2012-01-31T10:57:06+0100");

            Assert.AreEqual(new DateTime(2012, 1, 31, 10, 57, 6), MainForm.GetDateTimeFromVideo(file));
        }

        [TestMethod]
        public void Video_without_date_takes_it_from_its_name()
        {
            var file = Video("2012-02-01 19.02.17.mov", null, null);

            Assert.AreEqual(new DateTime(2012, 2, 1, 19, 2, 17), MainForm.GetDateTimeFromVideo(file));
        }

        [TestMethod]
        public void Unreadable_video_takes_the_date_of_the_file()
        {
            var path = Path.Combine(_folder, "broken.mov");
            File.WriteAllText(path, "not a video");
            var file = new FileInfo(path);

            Assert.AreEqual(file.LastWriteTime, MainForm.GetDateTimeFromVideo(file));
        }

        // The smallest QuickTime file with the dates: ftyp and moov (mvhd and, for Apple, meta with hdlr, keys and ilst)
        private FileInfo Video(string name, DateTime? header, string appleDate)
        {
            var seconds = header.HasValue
                ? (uint) (header.Value - new DateTime(1904, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds
                : 0;
            // Version and flags, creation and modification time, time scale, duration and the rest of the header
            var mvhd = Box("mvhd", UInt32(0), UInt32(seconds), UInt32(seconds), UInt32(600), UInt32(600), new byte[80]);

            var meta = new byte[0];
            if (appleDate != null)
            {
                var hdlr = Box("hdlr", UInt32(0), UInt32(0), Ascii("mdta"), new byte[13]);
                var keys = Box("keys", UInt32(0), UInt32(1), Box("mdta", Ascii("com.apple.quicktime.creationdate")));
                // The type of each item is the position of its key, starting at 1
                var item = Join(UInt32((uint) appleDate.Length + 24), UInt32(1),
                    Box("data", UInt32(1), UInt32(0), Ascii(appleDate)));
                meta = Box("meta", hdlr, keys, Box("ilst", item));
            }

            var path = Path.Combine(_folder, name);
            File.WriteAllBytes(path, Join(Box("ftyp", Ascii("qt  "), UInt32(0), Ascii("qt  ")), Box("moov", mvhd, meta)));
            return new FileInfo(path);
        }

        private static byte[] Box(string type, params byte[][] content)
        {
            var body = Join(content);
            return Join(UInt32((uint) body.Length + 8), Ascii(type), body);
        }

        private static byte[] Ascii(string text) => Encoding.ASCII.GetBytes(text);

        private static byte[] UInt32(uint value) =>
            new[] { (byte) (value >> 24), (byte) (value >> 16), (byte) (value >> 8), (byte) value };

        private static byte[] Join(params byte[][] parts) => parts.SelectMany(p => p).ToArray();
    }
}
