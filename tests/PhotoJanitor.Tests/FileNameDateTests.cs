using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PhotoJanitor.Tests
{
    [TestClass]
    public class FileNameDateTests
    {
        [TestMethod]
        [DataRow("IMG-20190714-WA0001.jpg", "2019-07-14 00:00:00", false)]
        [DataRow("VID-20190714-WA0003.mp4", "2019-07-14 00:00:00", false)]
        [DataRow("WhatsApp Image 2023-05-01 at 12.34.56.jpeg", "2023-05-01 12:34:56", true)]
        [DataRow("WhatsApp Image 2023-05-01 at 12.34.56 (1).jpeg", "2023-05-01 12:34:56", true)]
        [DataRow("IMG_20190714_123456.jpg", "2019-07-14 12:34:56", true)]
        [DataRow("20190714_123456.jpg", "2019-07-14 12:34:56", true)]
        [DataRow("20190714_123456_01.jpg", "2019-07-14 12:34:56", true)]
        [DataRow("PXL_20220101_123456789.jpg", "2022-01-01 12:34:56", true)]
        [DataRow("Screenshot_20220101-123456.png", "2022-01-01 12:34:56", true)]
        [DataRow("photo_2023-01-15_12-34-56.jpg", "2023-01-15 12:34:56", true)]
        [DataRow("signal-2023-01-15-123456.jpg", "2023-01-15 12:34:56", true)]
        [DataRow("2019-07-14.jpg", "2019-07-14 00:00:00", false)]
        public void Reads_the_date_of_common_file_names(string name, string expected, bool hasTime)
        {
            Assert.IsTrue(FileNameDate.TryParse(name, out var date, out var withTime));
            Assert.AreEqual(DateTime.Parse(expected), date);
            Assert.AreEqual(hasTime, withTime);
        }

        [TestMethod]
        [DataRow("IMG_0001.jpg")]
        [DataRow("DSC01234.JPG")]
        [DataRow("12345678.jpg")]          // not a valid date
        [DataRow("20191332_123456.jpg")]   // month 13
        [DataRow("18991231_120000.jpg")]   // too old to be a picture date
        [DataRow("IMG_2019071.jpg")]       // 7 digits
        [DataRow("Vacaciones playa.jpg")]
        public void Names_without_a_date_are_ignored(string name)
        {
            Assert.IsFalse(FileNameDate.TryParse(name, out _, out _));
        }

        [TestMethod]
        public void Future_dates_are_ignored()
        {
            Assert.IsFalse(FileNameDate.TryParse($"IMG-{DateTime.Now.AddYears(1):yyyyMMdd}-WA0001.jpg", out _, out _));
        }

        [TestMethod]
        public void Without_time_uses_the_time_of_the_file_if_it_is_from_the_same_day()
        {
            var folder = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), "PhotoJanitorTests", Guid.NewGuid().ToString("N"))).FullName;
            var path = Path.Combine(folder, "IMG-20190714-WA0001.jpg");
            File.WriteAllText(path, "");
            try
            {
                var file = new FileInfo(path);

                file.LastWriteTime = new DateTime(2019, 7, 14, 18, 25, 3);
                Assert.IsTrue(FileNameDate.TryGetDate(file, out var sameDay));
                Assert.AreEqual(new DateTime(2019, 7, 14, 18, 25, 3), sameDay);

                // Copied to the computer years later: only the day of the name is reliable
                file.LastWriteTime = new DateTime(2024, 1, 2, 9, 0, 0);
                Assert.IsTrue(FileNameDate.TryGetDate(file, out var otherDay));
                Assert.AreEqual(new DateTime(2019, 7, 14, 12, 0, 0), otherDay);
            }
            finally
            {
                Directory.Delete(folder, true);
            }
        }
    }
}
