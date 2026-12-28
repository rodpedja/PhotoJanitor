using System;
using System.Windows.Forms;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PhotoJanitor.Tests
{
    [TestClass]
    public class ListCommandsTests
    {
        private static ListViewItem ScreenshotRow(string fullPath, string relativePath, string reason)
        {
            var item = new ListViewItem(relativePath) { Tag = fullPath };
            item.SubItems.Add(reason);
            return item;
        }

        private static ListViewItem ExifRow(string fullPath, string relativePath, string date, string newDate, string location)
        {
            var item = new ListViewItem(relativePath) { Tag = new ExifPhoto { Path = fullPath } };
            item.SubItems.Add(date);
            item.SubItems.Add(newDate);
            item.SubItems.Add(location);
            return item;
        }

        [TestMethod]
        public void Copy_uses_the_full_path_and_the_other_columns_separated_by_tabs()
        {
            var rows = new[]
            {
                ScreenshotRow(@"\\nas\fotos\2022\03\Screenshot_1.png", @"2022\03\Screenshot_1.png", "Nombre del fichero"),
                ScreenshotRow(@"\\nas\fotos\2022\03\IMG_0001.PNG", @"2022\03\IMG_0001.PNG", "Metadatos de captura")
            };

            Assert.AreEqual(
                @"\\nas\fotos\2022\03\Screenshot_1.png" + "\tNombre del fichero" + Environment.NewLine +
                @"\\nas\fotos\2022\03\IMG_0001.PNG" + "\tMetadatos de captura",
                MainForm.GetRowsText(rows, false));
        }

        [TestMethod]
        public void Copy_path_copies_only_the_full_paths()
        {
            var rows = new[]
            {
                ExifRow(@"C:\fotos\a.jpg", "a.jpg", "2019-07-14 10:00:00", "", "40.41680, -3.70380"),
                ExifRow(@"C:\fotos\b.jpg", "b.jpg", "2019-07-14 10:10:00", "", "-")
            };

            Assert.AreEqual(@"C:\fotos\a.jpg" + Environment.NewLine + @"C:\fotos\b.jpg", MainForm.GetRowsText(rows, true));
        }

        [TestMethod]
        public void Copy_of_an_exif_row_includes_dates_and_coordinates()
        {
            var row = ExifRow(@"C:\fotos\a.jpg", "a.jpg", "2019-07-14 10:00:00", "2019-07-15 12:00:00", "40.41680, -3.70380");

            Assert.AreEqual(@"C:\fotos\a.jpg" + "\t2019-07-14 10:00:00\t2019-07-15 12:00:00\t40.41680, -3.70380",
                MainForm.GetRowsText(new[] { row }, false));
        }
    }
}
