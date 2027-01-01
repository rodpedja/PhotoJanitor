using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PhotoJanitor.Tests
{
    [TestClass]
    public class UsabilityTests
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

        private static T Field<T>(MainForm form, string name)
        {
            return (T) typeof(MainForm).GetField(name, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(form);
        }

        private static void Invoke(MainForm form, string method)
        {
            typeof(MainForm).GetMethod(method, BindingFlags.NonPublic | BindingFlags.Instance).Invoke(form, null);
        }

        [TestMethod]
        public void Settings_are_saved_and_loaded()
        {
            var path = Path.Combine(_folder, "sub", "Settings.txt");
            var settings = UserSettings.Load(path);
            settings.Set("Folder", @"\\server\a=b");
            settings.Set("Flag", true);
            settings.Set("Ratio", 0.25);
            settings.SetList("Recent", new[] { "one", "two" });
            settings.Save();

            var loaded = UserSettings.Load(path);

            Assert.AreEqual(@"\\server\a=b", loaded.Get("Folder"));
            Assert.IsTrue(loaded.GetBool("Flag", false));
            Assert.AreEqual(0.25, loaded.GetDouble("Ratio", 0));
            CollectionAssert.AreEqual(new[] { "one", "two" }, loaded.GetList("Recent"));
            Assert.AreEqual(7, loaded.GetInt("Missing", 7));
        }

        [TestMethod]
        public void Recent_folders_have_the_last_one_first_without_repetitions()
        {
            var recent = UserSettings.AddRecent(new[] { "a", "b", "c" }, "B");

            CollectionAssert.AreEqual(new[] { "B", "a", "c" }, recent);
            Assert.AreEqual(10, UserSettings.AddRecent(Enumerable.Range(0, 20).Select(i => i.ToString()), "x").Count);
        }

        [TestMethod]
        public void The_window_restores_what_it_saved()
        {
            var path = Path.Combine(_folder, "Settings.txt");
            Sta.Run(() =>
            {
                using (var form = new MainForm { Settings = UserSettings.Load(path) })
                {
                    form.GlobalUICulture = new CultureInfo("es-ES");
                    Field<ComboBox>(form, "cmbSrcFolder").Text = @"D:\photos";
                    Field<ComboBox>(form, "cmbDupFileType").SelectedIndex = (int) DuplicateFileType.Videos;
                    Field<CheckBox>(form, "chkSubdirectories").Checked = false;
                    Field<TabControl>(form, "tabControl1").SelectedIndex = 2;
                    form.SaveSettings();
                }

                using (var form = new MainForm { Settings = UserSettings.Load(path) })
                {
                    form.GlobalUICulture = new CultureInfo("en-US");
                    form.LoadSettings();

                    Assert.AreEqual(@"D:\photos", Field<ComboBox>(form, "cmbSrcFolder").Text);
                    Assert.AreEqual((int) DuplicateFileType.Videos, Field<ComboBox>(form, "cmbDupFileType").SelectedIndex);
                    Assert.IsFalse(Field<CheckBox>(form, "chkSubdirectories").Checked);
                    Assert.AreEqual(2, Field<TabControl>(form, "tabControl1").SelectedIndex);
                    Assert.AreEqual("es-ES", form.Settings.Get("Language"));
                }
            });
        }

        private static ListViewItem ExifItem(string name, DateTime? date, double? latitude)
        {
            var item = new ListViewItem(name)
            {
                Tag = new ExifPhoto
                {
                    Path = name,
                    DateTaken = date,
                    Latitude = latitude,
                    Longitude = latitude
                }
            };
            item.SubItems.Add(date?.ToString("yyyy-MM-dd") ?? string.Empty);
            item.SubItems.Add(string.Empty);
            item.SubItems.Add(string.Empty);
            item.Checked = true;
            return item;
        }

        [TestMethod]
        public void The_exif_list_can_be_filtered_and_counts_its_pictures()
        {
            Sta.Run(() =>
            {
                using (var form = new MainForm())
                {
                    form.GlobalUICulture = new CultureInfo("es-ES");
                    var items = Field<List<ListViewItem>>(form, "_exifItems");
                    items.Add(ExifItem("a.jpg", new DateTime(2020, 1, 1), 40));
                    items.Add(ExifItem("b.jpg", null, null));
                    items.Add(ExifItem("c.jpg", new DateTime(2021, 1, 1), null));
                    var list = Field<ListView>(form, "lvExif");
                    var filter = Field<ComboBox>(form, "cmbExifFilter");
                    var count = Field<Label>(form, "lblExifCount");

                    Invoke(form, "ShowExifItems");
                    Assert.AreEqual("3 fotos · 3 marcadas · 2 sin ubicación · 1 sin fecha", count.Text);

                    filter.SelectedIndex = 1;
                    Invoke(form, "ShowExifItems");
                    CollectionAssert.AreEqual(new[] { "b.jpg", "c.jpg" }, list.Items.Cast<ListViewItem>().Select(i => i.Text).ToArray());
                    Assert.AreEqual("2 de 3 fotos · 2 marcadas · 2 sin ubicación · 1 sin fecha", count.Text);

                    filter.SelectedIndex = 0;
                    Invoke(form, "ShowExifItems");
                    Assert.AreEqual(3, list.Items.Count);
                    Assert.IsTrue(list.Items.Cast<ListViewItem>().All(i => i.Checked));
                }
            });
        }

        [TestMethod]
        public void Rows_are_sorted_by_the_clicked_column()
        {
            Sta.Run(() =>
            {
                using (var list = new ListView { View = View.Details })
                {
                    list.Columns.Add("name");
                    list.Columns.Add("date");
                    list.Items.Add(new ListViewItem(new[] { "c", "2019" }));
                    list.Items.Add(new ListViewItem(new[] { "a", "2021" }));
                    list.Items.Add(new ListViewItem(new[] { "b", "2019" }));
                    list.CreateControl();

                    list.ListViewItemSorter = new ListViewColumnSorter(1, false);
                    Assert.AreEqual("b,c,a", string.Join(",", list.Items.Cast<ListViewItem>().Select(i => i.Text)));

                    list.ListViewItemSorter = new ListViewColumnSorter(1, true);
                    Assert.AreEqual("a,b,c", string.Join(",", list.Items.Cast<ListViewItem>().Select(i => i.Text)));
                }
            });
        }

        [TestMethod]
        public void The_folder_dialog_opens_in_the_folder_of_the_box()
        {
            Sta.Run(() =>
            {
                var dialog = FolderPicker.Create(_folder);

                dialog.GetFolder(out var folder);

                Assert.AreEqual(_folder, FolderPicker.GetPath(folder), true);
            });
        }
    }
}
