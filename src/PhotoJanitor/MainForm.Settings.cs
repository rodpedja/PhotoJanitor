using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace PhotoJanitor
{
    /// <summary>
    /// What is remembered between sessions, and the ways of choosing a folder.
    /// </summary>
    public partial class MainForm
    {
        /// <summary>
        /// Null (e.g. in the tests) to not remember anything.
        /// </summary>
        public UserSettings Settings { get; set; }

        // chkExifOverwriteLocation is not here on purpose: replacing locations must be chosen every time
        private Dictionary<string, CheckBox> RememberedChecks => new Dictionary<string, CheckBox>
        {
            { "Rename", chkRename },
            { "CopyFiles", chkCopyFiles },
            { "SortSubdirectories", chkIncludeSubdirectories },
            { "FoldersYearMonth", chkFoldersYearMonth },
            { "SeparateScreenshots", chkSeparateScreenshots },
            { "ExifSubdirectories", chkExifSubdirs },
            { "DupSubdirectories", chkDupSubdirs },
            { "ScreenshotsSubdirectories", chkScreenshotsSubdirs }
        };

        private Dictionary<string, SplitContainer> RememberedSplitters => new Dictionary<string, SplitContainer>
        {
            { "ExifSplitter", splitExif },
            { "DupSplitter", splitDups },
            { "ScreenshotsSplitter", splitScreenshots }
        };

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (Settings != null)
            {
                LoadSettings();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (Settings == null || e.Cancel)
            {
                return;
            }
            try
            {
                SaveSettings();
            }
            catch (Exception ex)
            {
                Log.Error("Could not save the settings", ex);
            }
        }

        internal void LoadSettings()
        {
            LoadWindowBounds();
            LoadFolders(cmbSrcFolder, "SourceFolder", "RecentSource");
            LoadFolders(cmbDestFolder, "DestFolder", "RecentDest");
            foreach (var check in RememberedChecks)
            {
                check.Value.Checked = Settings.GetBool(check.Key, check.Value.Checked);
            }
            if (Settings.GetBool("SortVideos", rdbVideos.Checked))
            {
                rdbVideos.Checked = true;
            }
            else
            {
                rdbPictures.Checked = true;
            }
            LoadSelection(cmbDupKeep, "DupKeep");
            LoadSelection(cmbDupFileType, "DupFileType");
            txtDupKeepFolder.Text = Settings.Get("DupKeepFolder") ?? string.Empty;
            txtScreenshotsFolder.Text = Settings.Get("ScreenshotsFolder") ?? string.Empty;
            var tab = Settings.GetInt("Tab", 0);
            if (tab >= 0 && tab < tabControl1.TabCount)
            {
                tabControl1.SelectedIndex = tab;
            }
            foreach (var splitter in RememberedSplitters)
            {
                LoadSplitter(splitter.Value, splitter.Key);
            }
        }

        internal void SaveSettings()
        {
            Settings.Set("Language", Culture.Name);
            SaveWindowBounds();
            SaveFolders(cmbSrcFolder, "SourceFolder", "RecentSource");
            SaveFolders(cmbDestFolder, "DestFolder", "RecentDest");
            foreach (var check in RememberedChecks)
            {
                Settings.Set(check.Key, check.Value.Checked);
            }
            Settings.Set("SortVideos", rdbVideos.Checked);
            Settings.Set("DupKeep", cmbDupKeep.SelectedIndex);
            Settings.Set("DupFileType", cmbDupFileType.SelectedIndex);
            Settings.Set("DupKeepFolder", txtDupKeepFolder.Text);
            Settings.Set("ScreenshotsFolder", txtScreenshotsFolder.Text);
            Settings.Set("Tab", tabControl1.SelectedIndex);
            foreach (var splitter in RememberedSplitters)
            {
                // A proportion, because the tabs not shown yet do not have their final size
                Settings.Set(splitter.Key, (double) splitter.Value.SplitterDistance / splitter.Value.Width);
            }
            Settings.Save();
        }

        private void LoadWindowBounds()
        {
            var bounds = new Rectangle(Settings.GetInt("WindowLeft", 0), Settings.GetInt("WindowTop", 0),
                Settings.GetInt("WindowWidth", 0), Settings.GetInt("WindowHeight", 0));
            // The screen where it was can be gone: the title bar must be visible to be able to move the window
            var titleBar = new Rectangle(bounds.X, bounds.Y, bounds.Width, 30);
            if (bounds.Width > 0 && bounds.Height > 0 && Screen.AllScreens.Any(s => s.WorkingArea.IntersectsWith(titleBar)))
            {
                StartPosition = FormStartPosition.Manual;
                Bounds = bounds;
            }
            if (Settings.GetBool("WindowMaximized", false))
            {
                WindowState = FormWindowState.Maximized;
            }
        }

        private void SaveWindowBounds()
        {
            var bounds = WindowState == FormWindowState.Normal ? Bounds : RestoreBounds;
            Settings.Set("WindowLeft", bounds.X);
            Settings.Set("WindowTop", bounds.Y);
            Settings.Set("WindowWidth", bounds.Width);
            Settings.Set("WindowHeight", bounds.Height);
            Settings.Set("WindowMaximized", WindowState == FormWindowState.Maximized);
        }

        private void LoadFolders(ComboBox combo, string key, string recentKey)
        {
            var folder = Settings.Get(key);
            if (string.IsNullOrEmpty(folder))
            {
                folder = combo.Text;
            }
            combo.Items.Clear();
            combo.Items.AddRange(Settings.GetList(recentKey).Cast<object>().ToArray());
            combo.Text = folder;
        }

        private void SaveFolders(ComboBox combo, string key, string recentKey)
        {
            Settings.Set(key, combo.Text);
            Settings.SetList(recentKey, combo.Items.Cast<string>());
        }

        private void LoadSelection(ComboBox combo, string key)
        {
            var index = Settings.GetInt(key, combo.SelectedIndex);
            if (index >= 0 && index < combo.Items.Count)
            {
                combo.SelectedIndex = index;
            }
        }

        private void LoadSplitter(SplitContainer splitter, string key)
        {
            var distance = (int) Math.Round(Settings.GetDouble(key, 0) * splitter.Width);
            var max = splitter.Width - splitter.Panel2MinSize - splitter.SplitterWidth;
            if (distance > 0 && max >= splitter.Panel1MinSize)
            {
                splitter.SplitterDistance = Math.Max(splitter.Panel1MinSize, Math.Min(distance, max));
            }
        }

        /// <summary>
        /// Puts the folder of the box first in its list of recent folders.
        /// </summary>
        private static void RememberFolder(ComboBox combo)
        {
            var folder = combo.Text;
            var recent = UserSettings.AddRecent(combo.Items.Cast<string>(), folder);
            combo.Items.Clear();
            combo.Items.AddRange(recent.Cast<object>().ToArray());
            combo.Text = folder;
        }

        private void SelectFolder(Control target)
        {
            try
            {
                var folder = FolderPicker.Show(this, target.Text);
                if (folder != null)
                {
                    target.Text = folder;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        /// <summary>
        /// A folder dragged from the Explorer onto the window becomes the source folder.
        /// </summary>
        private void AddFolderDragAndDrop()
        {
            AllowDrop = true;
            DragEnter += (s, e) => e.Effect = GetDroppedFolder(e) == null ? DragDropEffects.None : DragDropEffects.Copy;
            DragDrop += (s, e) => UseDroppedFolder(e);
        }

        private static string GetDroppedFolder(DragEventArgs e)
        {
            return (e.Data.GetData(DataFormats.FileDrop) as string[])?.FirstOrDefault(Directory.Exists);
        }

        private bool UseDroppedFolder(DragEventArgs e)
        {
            var folder = GetDroppedFolder(e);
            if (folder == null)
            {
                return false;
            }
            cmbSrcFolder.Text = folder;
            return true;
        }
    }
}
