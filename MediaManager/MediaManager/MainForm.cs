using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Windows.Media.Imaging;
using log4net;
using MediaManager.Properties;
using FileSystem = Microsoft.VisualBasic.FileIO.FileSystem;
using RecycleOption = Microsoft.VisualBasic.FileIO.RecycleOption;
using UIOption = Microsoft.VisualBasic.FileIO.UIOption;

namespace MediaManager
{
    public partial class MainForm : LocalizedForm
    {
        private const string FilenameFormat = "{0}{1}{2}_{3}{4}{5}.{6}";
        private const string ScreenshotsFolderName = "Screenshots";

        private static readonly ILog Log = LogManager.GetLogger(typeof (MainForm));

        private readonly ProgressBarForm _frmProgBar = new ProgressBarForm();

        private class SortOptions
        {
            public string SourceFolder;
            public string DestFolder;
            public string[] Extensions;
            public bool IsPictures;
            public bool IncludeSubdirectories;
            public bool Rename;
            public bool Copy;
            public bool FoldersYearMonth;
            public bool SeparateScreenshots;
        }

        private class SortResult
        {
            public int Processed;
            public int Screenshots;
            public int Errors;
        }

        private class ScreenshotSearch
        {
            public string SourceFolder;
            public string ScreenshotsFolder;
            public string[] Extensions;
            public bool IncludeSubdirectories;
        }

        public MainForm()
        {
            InitializeComponent();
            txtSrcFolder.Text = ConfigurationManager.AppSettings["DefaultSrcFolder"];
            txtDestFolder.Text = ConfigurationManager.AppSettings["DefaultDestFolder"];
            CultureChanged += (s, e) => UpdateScreenshotColumnHeaders();
            UpdateScreenshotColumnHeaders();
            _frmProgBar.CancelRequested += (s, e) =>
            {
                foreach (var worker in new[] { backGroundWorkerFileProcessing, backGroundWDupFiles, backGroundWScreenshots })
                {
                    if (worker.IsBusy)
                    {
                        worker.CancelAsync();
                    }
                }
            };
        }

        private string GetString(string name)
        {
            return Resources.ResourceManager.GetString(name, Culture);
        }

        private static string[] GetConfiguredExtensions(string key)
        {
            return ConfigurationManager.AppSettings[key]
                .Split(',')
                .Select(ext => ext.Trim().TrimStart('.'))
                .Where(ext => ext.Length > 0)
                .ToArray();
        }

        private static List<FileInfo> GetFiles(string folder, IEnumerable<string> extensions, bool includeSubdirectories)
        {
            var d = new DirectoryInfo(folder);
            var searchOption = includeSubdirectories ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
            // "*.jpg" also matches ".jpeg" files on Windows, so the extension is checked again
            return extensions
                .SelectMany(ext => d.GetFiles($"*.{ext}", searchOption)
                    .Where(f => f.Extension.Equals("." + ext, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }

        /// <summary>
        /// Adds a numeric suffix (_01, _02...) when a file with the same name already exists.
        /// </summary>
        internal static string GetUniqueFilePath(string path)
        {
            var folder = Path.GetDirectoryName(path);
            var name = Path.GetFileNameWithoutExtension(path);
            var extension = Path.GetExtension(path);
            for (var i = 1; File.Exists(path); i++)
            {
                path = Path.Combine(folder, $"{name}_{i:D2}{extension}");
            }
            return path;
        }

        private void ShowProgressDialog()
        {
            _frmProgBar.Start(Text, GetString("ProgressCompleted"), GetString("Cancel"), GetString("ProgressCancelling"));
            _frmProgBar.ShowDialog(this);
        }

        /// <summary>
        /// The worker sends a Tuple with the status text and the file being processed.
        /// </summary>
        private void ShowWorkerProgress(ProgressChangedEventArgs e)
        {
            var state = e.UserState as Tuple<string, string>;
            _frmProgBar.SetProgressBarValue(e.ProgressPercentage, state?.Item1, state?.Item2);
        }

        private void ReportSearchingFiles(BackgroundWorker worker, string folder)
        {
            worker.ReportProgress(0, Tuple.Create(string.Format(GetString("ProgressSearchingFiles"), folder), string.Empty));
        }

        private static string GetRelativePath(string folder, string fullPath)
        {
            return fullPath.StartsWith(folder, StringComparison.OrdinalIgnoreCase)
                ? fullPath.Substring(folder.Length).TrimStart('\\')
                : fullPath;
        }

        private void ShowError(Exception ex)
        {
            Log.Error(ex.Message, ex);
            MessageBox.Show(string.Format(GetString("OperationFailed"), ex.Message), Text,
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        #region Sort and Renaming

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (!Directory.Exists(txtSrcFolder.Text))
            {
                MessageBox.Show(GetString("PathNotExist"));
                return;
            }
            if (string.IsNullOrWhiteSpace(txtDestFolder.Text))
            {
                MessageBox.Show(GetString("DestFolderRequired"));
                return;
            }

            // The worker runs in another thread, so the options are read from the controls here
            var options = new SortOptions
            {
                SourceFolder = txtSrcFolder.Text,
                DestFolder = txtDestFolder.Text,
                IsPictures = rdbPictures.Checked,
                Extensions = GetConfiguredExtensions(rdbPictures.Checked ? "ImageExtensions" : "VideoExtensions"),
                IncludeSubdirectories = chkIncludeSubdirectories.Checked,
                Rename = chkRename.Checked,
                Copy = chkCopyFiles.Checked,
                FoldersYearMonth = chkFoldersYearMonth.Checked,
                SeparateScreenshots = rdbPictures.Checked && chkSeparateScreenshots.Checked
            };

            btnStart.Enabled = false;
            backGroundWorkerFileProcessing.RunWorkerAsync(options);
            ShowProgressDialog();
        }

        private void btnSelectFolder_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                txtSrcFolder.Text = folderBrowserDialog1.SelectedPath;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                txtDestFolder.Text = folderBrowserDialog1.SelectedPath;
            }
        }

        internal static DateTime GetDateTimeFromFile(FileInfo file)
        {
            try
            {
                using (var fs = new FileStream(file.FullName, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    var frame = BitmapFrame.Create(fs,
                        BitmapCreateOptions.DelayCreation | BitmapCreateOptions.IgnoreColorProfile,
                        BitmapCacheOption.None);
                    var md = frame.Metadata as BitmapMetadata;
                    DateTime dt;
                    if (md?.DateTaken != null && DateTime.TryParse(md.DateTaken, out dt))
                    {
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Warn($"Could not read the date taken of {file.FullName}: {ex.Message}");
            }
            return file.LastWriteTime;
        }

        private static string GetNameBasedOnDate(DateTime dt, string extension)
        {
            return string.Format(FilenameFormat, dt.Year.ToString("D4"), dt.Month.ToString("D2"),
                dt.Day.ToString("D2"), dt.Hour.ToString("D2"), dt.Minute.ToString("D2"),
                dt.Second.ToString("D2"), extension);
        }

        /// <returns>false when the file is already in its destination</returns>
        internal static bool CopyOrMoveFile(FileInfo file, string destPath, string newName, bool copy)
        {
            var targetPath = Path.Combine(destPath, newName);
            if (string.Equals(Path.GetFullPath(targetPath), file.FullName, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            targetPath = GetUniqueFilePath(targetPath);
            if (copy)
            {
                File.Copy(file.FullName, targetPath);
            }
            else
            {
                File.Move(file.FullName, targetPath);
            }
            return true;
        }

        private void ProcessFiles(SortOptions options, SortResult result)
        {
            ReportSearchingFiles(backGroundWorkerFileProcessing, options.SourceFolder);
            var files = GetFiles(options.SourceFolder, options.Extensions, options.IncludeSubdirectories);

            for (var i = 0; i < files.Count && !backGroundWorkerFileProcessing.CancellationPending; i++)
            {
                var file = files[i];
                backGroundWorkerFileProcessing.ReportProgress((i + 1) * 100 / files.Count, Tuple.Create(
                    string.Format(GetString("ProgressSorting"), i + 1, files.Count),
                    GetRelativePath(options.SourceFolder, file.FullName)));
                try
                {
                    var dt = options.IsPictures ? GetDateTimeFromFile(file) : file.LastWriteTime;

                    var isScreenshot = options.SeparateScreenshots &&
                                       ScreenshotDetector.Detect(file, false) != ScreenshotReason.None;
                    var destinationPath = isScreenshot
                        ? Path.Combine(options.DestFolder, ScreenshotsFolderName)
                        : options.DestFolder;
                    if (options.FoldersYearMonth)
                    {
                        destinationPath = Path.Combine(destinationPath, dt.Year.ToString("D4"), dt.Month.ToString("D2"));
                    }
                    Directory.CreateDirectory(destinationPath);

                    var newName = options.Rename
                        ? GetNameBasedOnDate(dt, file.Extension.TrimStart('.').ToLowerInvariant())
                        : file.Name;

                    if (CopyOrMoveFile(file, destinationPath, newName, options.Copy))
                    {
                        Log.Info($"{file.FullName} -> {Path.Combine(destinationPath, newName)}");
                        result.Processed++;
                        if (isScreenshot)
                        {
                            result.Screenshots++;
                        }
                    }
                }
                catch (Exception ex)
                {
                    result.Errors++;
                    Log.Error($"Error processing {file.FullName}", ex);
                }
            }
        }

        private void myBGWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            ShowWorkerProgress(e);
        }

        private void myBGWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            btnStart.Enabled = true;
            _frmProgBar.Finish();

            if (e.Error != null)
            {
                ShowError(e.Error);
                return;
            }

            var result = (SortResult) e.Result;
            MessageBox.Show(string.Format(GetString("SortCompleted"), result.Processed, result.Screenshots, result.Errors));
        }

        private void myBGWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            var result = new SortResult();
            ProcessFiles((SortOptions) e.Argument, result);
            e.Result = result;
        }

        #endregion

        #region Exif Date Edition

        private void btnAdjustTime_Click(object sender, EventArgs e)
        {
            if (!Directory.Exists(txtSrcFolder.Text))
            {
                MessageBox.Show(GetString("PathNotExist"));
                return;
            }

            var year = (int) nudYear.Value;
            var month = (int) nudMonth.Value;
            if (nudDay.Value > DateTime.DaysInMonth(year, month))
            {
                MessageBox.Show(GetString("InvalidDate"));
                return;
            }
            var targetDate = new DateTime(year, month, (int) nudDay.Value, (int) nudHours.Value, (int) nudMinutes.Value, 0);

            var dInfo = new DirectoryInfo(txtSrcFolder.Text);
            var files = dInfo.GetFiles("*.jpg", SearchOption.TopDirectoryOnly);
            if (files.Length == 0)
            {
                MessageBox.Show(string.Format(GetString("MesDialogNoFiles"), txtSrcFolder.Text));
                return;
            }

            var modified = 0;
            Cursor = Cursors.WaitCursor;
            try
            {
                for (var count = 0; count < files.Length; count++)
                {
                    if (ChangeDateTaken(files[count].FullName, targetDate, count))
                    {
                        modified++;
                    }
                }
            }
            finally
            {
                Cursor = Cursors.Default;
            }
            MessageBox.Show(string.Format(GetString("ExifCompleted"), modified, files.Length - modified));
        }

        /// <summary>
        /// Saves a copy of the picture with the EXIF DateTimeOriginal (0x9003) and DateTimeDigitized (0x9004) set to targetDate.
        /// </summary>
        public bool ChangeDateTaken(string path, DateTime targetDate, int counter)
        {
            try
            {
                using (var theImage = new Bitmap(path))
                {
                    var dateProperties = theImage.PropertyItems.Where(p => p.Id == 0x9003 || p.Id == 0x9004).ToList();
                    if (dateProperties.Count == 0)
                    {
                        Log.Warn($"{path} has no EXIF date, it was not modified");
                        return false;
                    }

                    // EXIF dates are ASCII "yyyy:MM:dd HH:mm:ss" ended with \0. ':' must not depend on the culture.
                    var value = Encoding.ASCII.GetBytes(
                        targetDate.ToString("yyyy:MM:dd HH:mm:ss", CultureInfo.InvariantCulture) + '\0');
                    foreach (var property in dateProperties)
                    {
                        property.Value = value;
                        property.Len = value.Length;
                        theImage.SetPropertyItem(property);
                    }

                    var newPath = Path.Combine(Path.GetDirectoryName(path),
                        targetDate.ToString("yyyyMMddHHmm") + counter + "_datechanged" + Path.GetExtension(path));
                    theImage.Save(newPath);
                }
                return true;
            }
            catch (Exception ex)
            {
                Log.Error($"Error changing the date of {path}", ex);
                return false;
            }
        }

        private void nudMinutes_ValueChanged(object sender, EventArgs e)
        {
        }

        #endregion

        #region Duplicate Finder

        private void btnFindDuplicates_Click(object sender, EventArgs e)
        {
            tvDups.Nodes.Clear();
            if (Directory.Exists(txtSrcFolder.Text))
            {
                backGroundWDupFiles.RunWorkerAsync(Tuple.Create(txtSrcFolder.Text, txtSearchPattern.Text));
                ShowProgressDialog();
            }
            else
            {
                MessageBox.Show(GetString("PathNotExist"));
            }
        }

        public static string GetFileHash(string fullPath)
        {
            using (var fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (var sha1 = SHA1.Create())
            {
                // Hex string: decoding the raw bytes as UTF-8 made different hashes look equal
                return BitConverter.ToString(sha1.ComputeHash(fs));
            }
        }

        private IEnumerable<TreeNode> GetCheckedDuplicates()
        {
            return tvDups.Nodes.Cast<TreeNode>().SelectMany(g => g.Nodes.Cast<TreeNode>()).Where(n => n.Checked);
        }

        private void btnDeleteDups_Click(object sender, EventArgs e)
        {
            var checkedCount = GetCheckedDuplicates().Count();
            if (checkedCount == 0)
            {
                return;
            }

            // Never delete every copy of a file
            if (tvDups.Nodes.Cast<TreeNode>().Any(g => g.Nodes.Cast<TreeNode>().All(n => n.Checked)))
            {
                MessageBox.Show(GetString("DupAllCopiesSelected"), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show(string.Format(GetString("MesDialogConfirmDelete"), checkedCount), Text,
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            foreach (var group in tvDups.Nodes.Cast<TreeNode>().ToList())
            {
                foreach (var node in group.Nodes.Cast<TreeNode>().Where(n => n.Checked).ToList())
                {
                    try
                    {
                        FileSystem.DeleteFile(node.Text, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin);
                        Log.Info($"Duplicate sent to the recycle bin: {node.Text}");
                        node.Remove();
                    }
                    catch (Exception ex)
                    {
                        ShowError(ex);
                    }
                }
                if (group.Nodes.Count < 2)
                {
                    group.Remove();
                }
            }
        }

        private void backGroundWDupFiles_DoWork(object sender, DoWorkEventArgs e)
        {
            var args = (Tuple<string, string>) e.Argument;
            ReportSearchingFiles(backGroundWDupFiles, args.Item1);
            var files = new DirectoryInfo(args.Item1).GetFiles(args.Item2, SearchOption.AllDirectories);

            // Only files with the same size can be identical, the rest do not need to be hashed
            var candidates = files.GroupBy(f => f.Length)
                .Where(g => g.Count() > 1)
                .SelectMany(g => g)
                .ToList();

            var lFileHashes = new List<FileHash>();
            for (var j = 0; j < candidates.Count && !backGroundWDupFiles.CancellationPending; j++)
            {
                backGroundWDupFiles.ReportProgress((j + 1) * 100 / candidates.Count, Tuple.Create(
                    string.Format(GetString("ProgressDuplicates"), j + 1, candidates.Count),
                    GetRelativePath(args.Item1, candidates[j].FullName)));
                try
                {
                    lFileHashes.Add(new FileHash
                    {
                        FileInfo = candidates[j],
                        HashSha1 = candidates[j].Length + "-" + GetFileHash(candidates[j].FullName)
                    });
                }
                catch (Exception ex)
                {
                    Log.Error($"Could not read {candidates[j].FullName}", ex);
                }
            }

            e.Result = lFileHashes.GroupBy(f => f.HashSha1)
                .Select(g => new DupFile { HashSha1 = g.Key, FilesInfos = g.Select(z => z.FileInfo).ToList() })
                .Where(z => z.FilesInfos.Count > 1)
                .ToList();
        }

        private void backGroundWDupFiles_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            ShowWorkerProgress(e);
        }

        private void backGroundWDupFiles_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            _frmProgBar.Finish();

            if (e.Error != null)
            {
                ShowError(e.Error);
                return;
            }

            var dupFiles = (List<DupFile>) e.Result;
            if (dupFiles.Count == 0)
            {
                MessageBox.Show(GetString("DupNoneFound"));
                return;
            }

            tvDups.BeginUpdate();
            for (var i = 0; i < dupFiles.Count; i++)
            {
                var group = tvDups.Nodes.Add(i.ToString(), i.ToString());
                foreach (var item in dupFiles[i].FilesInfos)
                {
                    group.Nodes.Add(item.FullName);
                }
            }
            tvDups.ExpandAll();
            tvDups.EndUpdate();
        }

        /// <summary>
        /// Selects every copy except the first one of each group.
        /// </summary>
        private void btnSelectAll_Click(object sender, EventArgs e)
        {
            foreach (TreeNode group in tvDups.Nodes)
            {
                foreach (TreeNode node in group.Nodes)
                {
                    node.Checked = node.Index > 0;
                }
            }
        }

        #endregion

        #region Screenshots

        private void UpdateScreenshotColumnHeaders()
        {
            colScreenshotFile.Text = GetString("ColumnFile");
            colScreenshotReason.Text = GetString("ColumnReason");
        }

        private string GetReasonText(ScreenshotReason reason)
        {
            return GetString("ScreenshotReason" + reason);
        }

        private void btnSelectScreenshotsFolder_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                txtScreenshotsFolder.Text = folderBrowserDialog1.SelectedPath;
            }
        }

        private void btnFindScreenshots_Click(object sender, EventArgs e)
        {
            if (!Directory.Exists(txtSrcFolder.Text))
            {
                MessageBox.Show(GetString("PathNotExist"));
                return;
            }
            if (string.IsNullOrWhiteSpace(txtScreenshotsFolder.Text))
            {
                txtScreenshotsFolder.Text = Path.Combine(txtSrcFolder.Text, ScreenshotsFolderName);
            }

            lvScreenshots.Items.Clear();
            btnFindScreenshots.Enabled = false;
            backGroundWScreenshots.RunWorkerAsync(new ScreenshotSearch
            {
                SourceFolder = txtSrcFolder.Text,
                ScreenshotsFolder = txtScreenshotsFolder.Text,
                Extensions = GetConfiguredExtensions("ImageExtensions"),
                IncludeSubdirectories = chkScreenshotsSubdirs.Checked
            });
            ShowProgressDialog();
        }

        private void backGroundWScreenshots_DoWork(object sender, DoWorkEventArgs e)
        {
            var search = (ScreenshotSearch) e.Argument;
            // Files already moved to the screenshots folder are skipped
            var screenshotsFolder = Path.GetFullPath(search.ScreenshotsFolder).TrimEnd('\\') + "\\";
            ReportSearchingFiles(backGroundWScreenshots, search.SourceFolder);
            var files = GetFiles(search.SourceFolder, search.Extensions, search.IncludeSubdirectories)
                .Where(f => !f.FullName.StartsWith(screenshotsFolder, StringComparison.OrdinalIgnoreCase))
                .ToList();

            var found = new List<KeyValuePair<FileInfo, ScreenshotReason>>();
            for (var i = 0; i < files.Count && !backGroundWScreenshots.CancellationPending; i++)
            {
                backGroundWScreenshots.ReportProgress((i + 1) * 100 / files.Count, Tuple.Create(
                    string.Format(GetString("ProgressScreenshots"), i + 1, files.Count, found.Count),
                    GetRelativePath(search.SourceFolder, files[i].FullName)));
                var reason = ScreenshotDetector.Detect(files[i], true);
                if (reason != ScreenshotReason.None)
                {
                    found.Add(new KeyValuePair<FileInfo, ScreenshotReason>(files[i], reason));
                }
            }
            e.Result = found;
        }

        private void backGroundWScreenshots_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            ShowWorkerProgress(e);
        }

        private void backGroundWScreenshots_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            btnFindScreenshots.Enabled = true;
            _frmProgBar.Finish();

            if (e.Error != null)
            {
                ShowError(e.Error);
                return;
            }

            var found = (List<KeyValuePair<FileInfo, ScreenshotReason>>) e.Result;
            if (found.Count == 0)
            {
                MessageBox.Show(string.Format(GetString("ScreenshotsNoneFound"), txtSrcFolder.Text));
                return;
            }

            lvScreenshots.BeginUpdate();
            foreach (var screenshot in found)
            {
                // The path relative to the source folder keeps the file name visible; the full path is in Tag
                var item = new ListViewItem(GetRelativePath(txtSrcFolder.Text, screenshot.Key.FullName))
                {
                    Tag = screenshot.Key.FullName,
                    ToolTipText = screenshot.Key.FullName,
                    // Only the heuristic matches need a manual review, so they start unchecked
                    Checked = screenshot.Value != ScreenshotReason.ScreenFormat
                };
                item.SubItems.Add(GetReasonText(screenshot.Value));
                lvScreenshots.Items.Add(item);
            }
            lvScreenshots.EndUpdate();
        }

        private void btnMoveScreenshots_Click(object sender, EventArgs e)
        {
            var selected = lvScreenshots.CheckedItems.Cast<ListViewItem>().ToList();
            if (selected.Count == 0 || string.IsNullOrWhiteSpace(txtScreenshotsFolder.Text))
            {
                return;
            }

            var destination = txtScreenshotsFolder.Text;
            if (MessageBox.Show(string.Format(GetString("ScreenshotsConfirmMove"), selected.Count, destination), Text,
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            var moved = 0;
            var errors = 0;
            Cursor = Cursors.WaitCursor;
            try
            {
                Directory.CreateDirectory(destination);
                foreach (var item in selected)
                {
                    var source = (string) item.Tag;
                    try
                    {
                        var target = GetUniqueFilePath(Path.Combine(destination, Path.GetFileName(source)));
                        File.Move(source, target);
                        Log.Info($"Screenshot moved: {source} -> {target}");
                        lvScreenshots.Items.Remove(item);
                        moved++;
                    }
                    catch (Exception ex)
                    {
                        errors++;
                        Log.Error($"Could not move {source}", ex);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
            MessageBox.Show(string.Format(GetString("ScreenshotsMoved"), moved, destination, errors));
        }

        #endregion

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new AboutForm().ShowDialog();
        }

        public CultureInfo GlobalUICulture
        {
            get { return Thread.CurrentThread.CurrentUICulture; }
            set
            {
                // No check against the current culture: at startup the thread culture can already be the
                // configured one while the controls still show the designer texts.
                foreach (var form in Application.OpenForms.OfType<LocalizedForm>())
                {
                    form.Culture = value;
                }
                Culture = value;
                Thread.CurrentThread.CurrentUICulture = value;
            }
        }

        private void espaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GlobalUICulture = new CultureInfo("es-ES");
        }

        private void englishToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GlobalUICulture = new CultureInfo("en-US");
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnFindInCloud_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                txtSourceFolder.Text = folderBrowserDialog1.SelectedPath;
            }
        }
    }
}
