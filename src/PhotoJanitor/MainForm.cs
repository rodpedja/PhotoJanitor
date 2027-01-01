using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Windows.Media.Imaging;
using log4net;
using PhotoJanitor.Properties;

namespace PhotoJanitor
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
            public readonly List<FileError> Errors = new List<FileError>();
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
            cmbSrcFolder.Text = ConfigurationManager.AppSettings["DefaultSrcFolder"];
            cmbDestFolder.Text = ConfigurationManager.AppSettings["DefaultDestFolder"];
            CultureChanged += (s, e) => UpdateColumnHeaders();
            UpdateColumnHeaders();
            AddListCommands(lvScreenshots);
            AddDupCommands();
            LoadFavorites();
            AddExifLocationCommands(AddListCommands(lvExif));
            lvScreenshots.Resize += (s, e) => FillFirstColumn(lvScreenshots);
            lvScreenshots.SelectedIndexChanged += (s, e) => UpdateScreenshotPreview();
            lvExif.Resize += (s, e) => FillFirstColumn(lvExif);
            AddListSortingAndCounters();
            // The pictures that cannot be modified cannot be checked
            lvExif.ItemCheck += (s, e) =>
            {
                if ((lvExif.Items[e.Index].Tag as ExifPhoto)?.IsReadOnly == true)
                {
                    e.NewValue = CheckState.Unchecked;
                }
            };
            AddFolderDragAndDrop();
            _frmProgBar.CancelRequested += (s, e) =>
            {
                foreach (var worker in new[] { backGroundWorkerFileProcessing, backGroundWDupFiles, backGroundWDeleteDups, backGroundWScreenshots, backGroundWMoveScreenshots, backGroundWExifLoad, backGroundWExifApply })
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

        /// <summary>
        /// The summary of an operation, with the list of the files that failed if there are any.
        /// </summary>
        private void ShowResult(string summary, List<FileError> errors)
        {
            if (errors.Count == 0)
            {
                MessageBox.Show(summary, Text);
                return;
            }
            using (var form = new ErrorsForm(Text, summary, errors, GetString))
            {
                form.ShowDialog(this);
            }
        }

        #region Sort and Renaming

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (!Directory.Exists(cmbSrcFolder.Text))
            {
                MessageBox.Show(GetString("PathNotExist"));
                return;
            }
            if (string.IsNullOrWhiteSpace(cmbDestFolder.Text))
            {
                MessageBox.Show(GetString("DestFolderRequired"));
                return;
            }

            // The worker runs in another thread, so the options are read from the controls here
            var options = new SortOptions
            {
                SourceFolder = cmbSrcFolder.Text,
                DestFolder = cmbDestFolder.Text,
                IsPictures = rdbPictures.Checked,
                Extensions = GetConfiguredExtensions(rdbPictures.Checked ? "ImageExtensions" : "VideoExtensions"),
                IncludeSubdirectories = chkSubdirectories.Checked,
                Rename = chkRename.Checked,
                Copy = chkCopyFiles.Checked,
                FoldersYearMonth = chkFoldersYearMonth.Checked,
                SeparateScreenshots = rdbPictures.Checked && chkSeparateScreenshots.Checked
            };

            RememberFolder(cmbSrcFolder);
            RememberFolder(cmbDestFolder);
            btnStart.Enabled = false;
            backGroundWorkerFileProcessing.RunWorkerAsync(options);
            ShowProgressDialog();
        }

        private void btnSelectFolder_Click(object sender, EventArgs e)
        {
            SelectFolder(cmbSrcFolder);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SelectFolder(cmbDestFolder);
        }

        internal static DateTime GetDateTimeFromFile(FileInfo file)
        {
            try
            {
                // Windows does not read the EXIF of PNG files (only their XMP)
                if (PngExif.IsPng(file.FullName))
                {
                    var pngDate = ExifEditor.Read(file.FullName).DateTaken;
                    if (pngDate.HasValue)
                    {
                        return pngDate.Value;
                    }
                }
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
            // Pictures without EXIF date (e.g. received by WhatsApp) often have the date in their name
            return FileNameDate.TryGetDate(file, out var nameDate) ? nameDate : file.LastWriteTime;
        }

        internal static DateTime GetDateTimeFromVideo(FileInfo file)
        {
            try
            {
                var date = VideoDate.Read(file.FullName);
                if (date.HasValue)
                {
                    return date.Value;
                }
            }
            catch (Exception ex)
            {
                Log.Warn($"Could not read the recording date of {file.FullName}: {ex.Message}");
            }
            return FileNameDate.TryGetDate(file, out var nameDate) ? nameDate : file.LastWriteTime;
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
            var files = DuplicateFinder.GetFiles(options.SourceFolder, options.Extensions, options.IncludeSubdirectories,
                () => backGroundWorkerFileProcessing.CancellationPending);

            for (var i = 0; i < files.Count && !backGroundWorkerFileProcessing.CancellationPending; i++)
            {
                var file = files[i];
                backGroundWorkerFileProcessing.ReportProgress((i + 1) * 100 / files.Count, Tuple.Create(
                    string.Format(GetString("ProgressSorting"), i + 1, files.Count),
                    GetRelativePath(options.SourceFolder, file.FullName)));
                try
                {
                    var dt = options.IsPictures ? GetDateTimeFromFile(file) : GetDateTimeFromVideo(file);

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
                    result.Errors.Add(new FileError(file.FullName, ex.Message));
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
            ShowResult(string.Format(GetString("SortCompleted"), result.Processed, result.Screenshots, result.Errors.Count),
                result.Errors);
        }

        private void myBGWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            var result = new SortResult();
            ProcessFiles((SortOptions) e.Argument, result);
            e.Result = result;
        }

        #endregion

        #region Exif Date and Location

        private const string ExifDateFormat = "yyyy-MM-dd HH:mm:ss";

        private bool _exifReferenceUpdatePending;

        private bool _dupSummaryUpdatePending;

        // Picture the coordinates were copied from, null if they were typed
        private string _exifLocationSource;

        // Favorite the coordinates were taken from, null if they were typed or copied from a picture
        private string _exifLocationFavorite;

        // Set while the coordinates are filled by code, so the source is not cleared
        private bool _settingExifCoordinates;

        private FavoriteLocations _favorites;

        private readonly ToolTip toolTip = new ToolTip();

        /// <summary>
        /// Change applied by backGroundWExifApply: a date offset or a location.
        /// </summary>
        private class ExifUpdate
        {
            public List<string> Paths;
            public TimeSpan? Offset;
            public bool DateFromName;
            public double Latitude;
            public double Longitude;
        }

        private class ExifUpdateResult
        {
            public bool DatesChanged;
            public readonly List<ExifPhoto> Updated = new List<ExifPhoto>();
            public readonly List<FileError> Errors = new List<FileError>();
        }

        private class ExifLoadResult
        {
            public readonly List<ExifPhoto> Photos = new List<ExifPhoto>();
            public readonly List<FileError> Errors = new List<FileError>();
        }

        private void btnLoadExif_Click(object sender, EventArgs e)
        {
            if (!Directory.Exists(cmbSrcFolder.Text))
            {
                MessageBox.Show(GetString("PathNotExist"));
                return;
            }

            RememberFolder(cmbSrcFolder);
            _exifItems.Clear();
            ShowExifItems();
            backGroundWExifLoad.RunWorkerAsync(Tuple.Create(cmbSrcFolder.Text, chkSubdirectories.Checked));
            ShowProgressDialog();
        }

        private void backGroundWExifLoad_DoWork(object sender, DoWorkEventArgs e)
        {
            var args = (Tuple<string, bool>) e.Argument;
            ReportSearchingFiles(backGroundWExifLoad, args.Item1);
            // Only JPG and PNG pictures can be modified without recompressing them; HEIC ones are only shown
            var files = DuplicateFinder.GetFiles(args.Item1, new[] { "jpg", "jpeg", "png", "heic", "heif" }, args.Item2,
                () => backGroundWExifLoad.CancellationPending);

            var result = new ExifLoadResult();
            for (var i = 0; i < files.Count && !backGroundWExifLoad.CancellationPending; i++)
            {
                backGroundWExifLoad.ReportProgress((i + 1) * 100 / files.Count, Tuple.Create(
                    string.Format(GetString("ProgressReadingExif"), i + 1, files.Count),
                    GetRelativePath(args.Item1, files[i].FullName)));
                try
                {
                    result.Photos.Add(ExifEditor.Read(files[i].FullName));
                }
                catch (Exception ex)
                {
                    Log.Error($"Could not read the EXIF of {files[i].FullName}", ex);
                    result.Errors.Add(new FileError(files[i].FullName, ex.Message));
                }
            }
            e.Result = result;
        }

        private void backGroundWExifLoad_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            ShowWorkerProgress(e);
        }

        private void backGroundWExifLoad_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            _frmProgBar.Finish();

            if (e.Error != null)
            {
                ShowError(e.Error);
                return;
            }

            var result = (ExifLoadResult) e.Result;
            if (result.Photos.Count == 0 && result.Errors.Count == 0)
            {
                MessageBox.Show(string.Format(GetString("MesDialogNoFiles"), cmbSrcFolder.Text));
                return;
            }

            // Sorted by date, so the pictures of the same camera and day stay together
            foreach (var photo in result.Photos.OrderBy(p => p.DateTaken ?? DateTime.MaxValue).ThenBy(p => p.Path))
            {
                var item = new ListViewItem(GetRelativePath(cmbSrcFolder.Text, photo.Path))
                {
                    ToolTipText = photo.Path
                };
                item.SubItems.Add(string.Empty);
                item.SubItems.Add(string.Empty);
                item.SubItems.Add(string.Empty);
                SetExifItem(item, photo);
                item.Checked = !photo.IsReadOnly;
                if (photo.IsReadOnly)
                {
                    item.ForeColor = SystemColors.GrayText;
                }
                _exifItems.Add(item);
            }
            ShowExifItems();

            if (result.Errors.Count > 0)
            {
                ShowResult(string.Format(GetString("FilesNotRead"), result.Errors.Count), result.Errors);
            }
        }

        private void SetExifItem(ListViewItem item, ExifPhoto photo)
        {
            item.Tag = photo;
            item.SubItems[1].Text = photo.DateTaken?.ToString(ExifDateFormat) ?? "-";
            item.SubItems[3].Text = photo.HasLocation
                ? ExifEditor.FormatCoordinates(photo.Latitude.Value, photo.Longitude.Value)
                : "-";
            UpdateExifNewDate(item);
        }

        private ExifPhoto GetExifReference()
        {
            return lvExif.SelectedItems.Count == 1 ? (ExifPhoto) lvExif.SelectedItems[0].Tag : null;
        }

        private TimeSpan GetExifOffset()
        {
            var reference = GetExifReference();
            return reference?.DateTaken == null || !dtpExifCorrectDate.Enabled
                ? TimeSpan.Zero
                : dtpExifCorrectDate.Value - reference.DateTaken.Value;
        }

        private List<ExifPhoto> GetCheckedExifPhotos()
        {
            return lvExif.CheckedItems.Cast<ListViewItem>().Select(i => (ExifPhoto) i.Tag).ToList();
        }

        /// <summary>
        /// Shows the date each checked picture will have with the current offset.
        /// </summary>
        private void UpdateExifNewDate(ListViewItem item)
        {
            var photo = (ExifPhoto) item.Tag;
            if (photo?.IsReadOnly == true)
            {
                item.SubItems[2].Text = GetString("ExifReadOnly");
                return;
            }
            var offset = GetExifOffset();
            item.SubItems[2].Text = item.Checked && photo?.DateTaken != null && offset != TimeSpan.Zero
                ? (photo.DateTaken.Value + offset).ToString(ExifDateFormat)
                : string.Empty;
        }

        private void UpdateExifReference()
        {
            var reference = GetExifReference();
            var hasDate = reference?.DateTaken != null;

            if (reference == null)
            {
                lblExifReference.Text = GetString("ExifSelectReference");
            }
            else if (hasDate)
            {
                lblExifReference.Text = string.Format(GetString("ExifReference"),
                    Path.GetFileName(reference.Path), reference.DateTaken.Value.ToString(ExifDateFormat));
            }
            else
            {
                lblExifReference.Text = string.Format(GetString("ExifReferenceNoDate"), Path.GetFileName(reference.Path));
            }

            // The real date starts as the current one, so the offset is zero until the user changes it. It is kept
            // while the reference is the same picture, e.g. after filtering or sorting the list
            if (hasDate && !ReferenceEquals(reference, _exifReference))
            {
                dtpExifCorrectDate.Value = reference.DateTaken.Value;
            }
            _exifReference = reference;
            dtpExifCorrectDate.Enabled = hasDate;
            btnExifApplyDate.Enabled = hasDate;
            previewExif.ShowFile(reference?.Path);
            UpdateExifOffset();
        }

        private void UpdateExifOffset()
        {
            lblExifOffset.Text = string.Format(GetString("ExifOffset"), ExifEditor.FormatOffset(GetExifOffset()));
            lvExif.BeginUpdate();
            foreach (ListViewItem item in lvExif.Items)
            {
                UpdateExifNewDate(item);
            }
            lvExif.EndUpdate();
        }

        private void lvExif_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Raised once per row when many rows are selected at once (Ctrl+A), so the update is done only once
            if (_exifReferenceUpdatePending)
            {
                return;
            }
            _exifReferenceUpdatePending = true;
            BeginInvoke(new Action(() =>
            {
                _exifReferenceUpdatePending = false;
                UpdateExifReference();
            }));
        }

        private void btnExifCheckAll_Click(object sender, EventArgs e)
        {
            SetAllChecked(lvExif, true);
        }

        private void btnExifUncheckAll_Click(object sender, EventArgs e)
        {
            SetAllChecked(lvExif, false);
        }

        private void lvExif_ItemChecked(object sender, ItemCheckedEventArgs e)
        {
            // All the rows are updated at once after filling the list
            if (!_fillingList)
            {
                UpdateExifNewDate(e.Item);
            }
        }

        private void dtpExifCorrectDate_ValueChanged(object sender, EventArgs e)
        {
            UpdateExifOffset();
        }

        private void lvExif_DoubleClick(object sender, EventArgs e)
        {
            var photo = GetExifReference();
            if (photo != null && photo.HasLocation)
            {
                Process.Start(ExifEditor.GetMapUrl(photo.Latitude.Value, photo.Longitude.Value));
            }
        }

        private void btnExifLocationFromPhoto_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog
            {
                Title = GetString("ExifSelectLocationPhoto"),
                Filter = GetString("PictureFilesFilter")
            })
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    CopyLocationFromPhoto(dialog.FileName);
                }
            }
        }

        private void ExifLocation_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
        }

        private void ExifLocation_DragDrop(object sender, DragEventArgs e)
        {
            if (UseDroppedFolder(e))
            {
                return;
            }
            var files = e.Data.GetData(DataFormats.FileDrop) as string[];
            if (files != null && files.Length > 0)
            {
                CopyLocationFromPhoto(files[0]);
            }
        }

        /// <summary>
        /// Takes the coordinates of a picture that has them (e.g. the original taken with the phone) to apply them
        /// to pictures without location (e.g. received by WhatsApp, which removes the metadata).
        /// </summary>
        private void CopyLocationFromPhoto(string path)
        {
            try
            {
                if (!ExifEditor.TryReadLocation(path, out var latitude, out var longitude))
                {
                    MessageBox.Show(string.Format(GetString("ExifPhotoWithoutLocation"), Path.GetFileName(path)));
                    return;
                }
                SetExifCoordinates(latitude, longitude, path, null);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        /// <summary>
        /// Fills the coordinates and remembers where they come from: a picture or a favorite.
        /// </summary>
        private void SetExifCoordinates(double latitude, double longitude, string sourcePath, FavoriteLocation favorite)
        {
            _settingExifCoordinates = true;
            txtExifCoordinates.Text = ExifEditor.FormatCoordinates(latitude, longitude);
            _settingExifCoordinates = false;
            _exifLocationSource = sourcePath;
            _exifLocationFavorite = favorite?.Name;
            cmbExifFavorites.SelectedItem = favorite;
            UpdateExifLocationSource();
        }

        private void txtExifCoordinates_TextChanged(object sender, EventArgs e)
        {
            if (_settingExifCoordinates)
            {
                return;
            }
            // Coordinates typed by hand no longer come from the picture or the favorite
            _exifLocationSource = null;
            _exifLocationFavorite = null;
            cmbExifFavorites.SelectedIndex = -1;
            UpdateExifLocationSource();
        }

        private void UpdateExifLocationSource()
        {
            if (_exifLocationFavorite != null)
            {
                lblExifLocationSource.Text = string.Format(GetString("ExifLocationFavorite"), _exifLocationFavorite);
            }
            else
            {
                lblExifLocationSource.Text = _exifLocationSource == null
                    ? string.Empty
                    : string.Format(GetString("ExifLocationFrom"), Path.GetFileName(_exifLocationSource));
            }
            toolTip.SetToolTip(lblExifLocationSource, _exifLocationSource);
        }

        #region Favorite locations

        private void LoadFavorites()
        {
            try
            {
                _favorites = FavoriteLocations.LoadDefault();
            }
            catch (Exception ex)
            {
                Log.Error($"Could not read the favorite locations of {FavoriteLocations.DefaultPath}", ex);
                _favorites = FavoriteLocations.Load(null);
            }
            RefreshFavorites(null);
        }

        private void RefreshFavorites(FavoriteLocation selected)
        {
            cmbExifFavorites.Items.Clear();
            cmbExifFavorites.Items.AddRange(_favorites.Items.Cast<object>().ToArray());
            cmbExifFavorites.SelectedItem = selected;
        }

        private void cmbExifFavorites_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmbExifFavorites.SelectedItem is FavoriteLocation favorite)
            {
                SetExifCoordinates(favorite.Latitude, favorite.Longitude, null, favorite);
            }
        }

        /// <summary>
        /// Saves the coordinates of the box with a name, to use them again later.
        /// </summary>
        private void btnExifSaveFavorite_Click(object sender, EventArgs e)
        {
            if (!ExifEditor.TryParseCoordinates(txtExifCoordinates.Text, out var latitude, out var longitude))
            {
                MessageBox.Show(GetString("InvalidCoordinates"));
                return;
            }

            var name = TextPrompt.Show(this, GetString("FavoriteTitle"), GetString("FavoriteNamePrompt"),
                _exifLocationFavorite ?? string.Empty, GetString("Ok"), GetString("Cancel"));
            if (name == null)
            {
                return;
            }
            var existing = _favorites.Find(name);
            if (existing != null && MessageBox.Show(string.Format(GetString("FavoriteReplace"), existing.Name), Text,
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                var favorite = _favorites.Set(name, latitude, longitude);
                _favorites.Save();
                Log.Info($"Favorite location saved: {favorite.Name} = {ExifEditor.FormatCoordinates(latitude, longitude)}");
                RefreshFavorites(favorite);
                SetExifCoordinates(latitude, longitude, null, favorite);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void btnExifDeleteFavorite_Click(object sender, EventArgs e)
        {
            if (!(cmbExifFavorites.SelectedItem is FavoriteLocation favorite))
            {
                MessageBox.Show(GetString("FavoriteSelect"));
                return;
            }
            if (MessageBox.Show(string.Format(GetString("FavoriteDeleteConfirm"), favorite.Name), Text,
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _favorites.Remove(favorite.Name);
                _favorites.Save();
                Log.Info($"Favorite location deleted: {favorite.Name}");
                if (_exifLocationFavorite == favorite.Name)
                {
                    _exifLocationFavorite = null;
                    UpdateExifLocationSource();
                }
                RefreshFavorites(null);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        #endregion

        private void btnExifShowMap_Click(object sender, EventArgs e)
        {
            if (!ExifEditor.TryParseCoordinates(txtExifCoordinates.Text, out var latitude, out var longitude))
            {
                MessageBox.Show(GetString("InvalidCoordinates"));
                return;
            }
            Process.Start(ExifEditor.GetMapUrl(latitude, longitude));
        }

        private void btnExifApplyDate_Click(object sender, EventArgs e)
        {
            var offset = GetExifOffset();
            var paths = GetCheckedExifPhotos().Where(p => p.DateTaken.HasValue).Select(p => p.Path).ToList();
            if (offset == TimeSpan.Zero || paths.Count == 0)
            {
                MessageBox.Show(GetString("ExifNothingToChange"));
                return;
            }

            if (MessageBox.Show(
                    string.Format(GetString("MesDialogExifDateModification"), ExifEditor.FormatOffset(offset), paths.Count),
                    GetString("TitleExifDateConfirmation"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            backGroundWExifApply.RunWorkerAsync(new ExifUpdate { Paths = paths, Offset = offset });
            ShowProgressDialog();
        }

        /// <summary>
        /// Gives the checked pictures without EXIF date the date in their name (e.g. IMG-20190714-WA0001.jpg).
        /// </summary>
        private void btnExifDateFromName_Click(object sender, EventArgs e)
        {
            var withoutDate = GetCheckedExifPhotos().Where(p => !p.DateTaken.HasValue).ToList();
            var paths = withoutDate
                .Where(p => FileNameDate.TryParse(Path.GetFileName(p.Path), out _, out _))
                .Select(p => p.Path)
                .ToList();
            if (paths.Count == 0)
            {
                MessageBox.Show(GetString("ExifNoDateInNames"));
                return;
            }

            var message = string.Format(GetString("ExifConfirmDateFromName"), paths.Count);
            if (withoutDate.Count > paths.Count)
            {
                message = string.Format(GetString("ExifSomeWithoutDateInName"), withoutDate.Count - paths.Count) + " " + message;
            }
            if (MessageBox.Show(message, GetString("TitleExifDateConfirmation"), MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            backGroundWExifApply.RunWorkerAsync(new ExifUpdate { Paths = paths, DateFromName = true });
            ShowProgressDialog();
        }

        private void btnExifApplyLocation_Click(object sender, EventArgs e)
        {
            if (!ExifEditor.TryParseCoordinates(txtExifCoordinates.Text, out var latitude, out var longitude))
            {
                MessageBox.Show(GetString("InvalidCoordinates"));
                return;
            }

            var paths = GetCheckedExifPhotos()
                .Where(p => chkExifOverwriteLocation.Checked || !p.HasLocation)
                .Select(p => p.Path)
                .ToList();
            if (paths.Count == 0)
            {
                MessageBox.Show(GetString("ExifNothingToChange"));
                return;
            }

            if (MessageBox.Show(
                    string.Format(GetString("ExifConfirmLocation"), ExifEditor.FormatCoordinates(latitude, longitude), paths.Count),
                    Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            backGroundWExifApply.RunWorkerAsync(new ExifUpdate { Paths = paths, Latitude = latitude, Longitude = longitude });
            ShowProgressDialog();
        }

        private void backGroundWExifApply_DoWork(object sender, DoWorkEventArgs e)
        {
            var update = (ExifUpdate) e.Argument;
            var result = new ExifUpdateResult { DatesChanged = update.Offset.HasValue || update.DateFromName };

            for (var i = 0; i < update.Paths.Count && !backGroundWExifApply.CancellationPending; i++)
            {
                var path = update.Paths[i];
                backGroundWExifApply.ReportProgress((i + 1) * 100 / update.Paths.Count, Tuple.Create(
                    string.Format(GetString("ProgressSavingExif"), i + 1, update.Paths.Count),
                    Path.GetFileName(path)));
                try
                {
                    if (update.Offset.HasValue)
                    {
                        ExifEditor.ShiftDates(path, update.Offset.Value);
                        Log.Info($"Date shifted {ExifEditor.FormatOffset(update.Offset.Value)}: {path}");
                    }
                    else if (update.DateFromName)
                    {
                        // Taken here and not when the button is clicked, because the time may come from the file
                        if (!FileNameDate.TryGetDate(new FileInfo(path), out var date))
                        {
                            throw new InvalidOperationException($"{path} has no date in its name");
                        }
                        ExifEditor.SetDateTaken(path, date);
                        Log.Info($"Date {date:yyyy-MM-dd HH:mm:ss} taken from the file name: {path}");
                    }
                    else
                    {
                        ExifEditor.SetLocation(path, update.Latitude, update.Longitude);
                        Log.Info($"Location {ExifEditor.FormatCoordinates(update.Latitude, update.Longitude)} added: {path}");
                    }
                    result.Updated.Add(ExifEditor.Read(path));
                }
                catch (Exception ex)
                {
                    result.Errors.Add(new FileError(path, ex.Message));
                    Log.Error($"Could not update the EXIF of {path}", ex);
                }
            }
            e.Result = result;
        }

        private void backGroundWExifApply_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            ShowWorkerProgress(e);
        }

        private void backGroundWExifApply_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            _frmProgBar.Finish();

            if (e.Error != null)
            {
                ShowError(e.Error);
                return;
            }

            var result = (ExifUpdateResult) e.Result;
            var updated = result.Updated.ToDictionary(p => p.Path, StringComparer.OrdinalIgnoreCase);
            lvExif.BeginUpdate();
            foreach (var item in _exifItems)
            {
                if (updated.TryGetValue(((ExifPhoto) item.Tag).Path, out var photo))
                {
                    SetExifItem(item, photo);
                }
            }
            lvExif.EndUpdate();

            if (result.DatesChanged)
            {
                // The reference now has the corrected date, so the offset goes back to zero
                UpdateExifReference();
            }
            UpdateCounts();

            ShowResult(string.Format(GetString("ExifCompleted"), result.Updated.Count, result.Errors.Count), result.Errors);
        }

        #endregion

        #region Duplicate Finder (tree)

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct TreeViewItem
        {
            public int mask;
            public IntPtr hItem;
            public int state;
            public int stateMask;
            public IntPtr pszText;
            public int cchTextMax;
            public int iImage;
            public int iSelectedImage;
            public int cChildren;
            public IntPtr lParam;
        }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, ref TreeViewItem lParam);

        /// <summary>
        /// The groups have no check box: only the copies can be marked to be deleted.
        /// </summary>
        private static void HideCheckBox(TreeNode node)
        {
            const int TVIF_STATE = 0x8;
            const int TVIS_STATEIMAGEMASK = 0xF000;
            const int TVM_SETITEMW = 0x1100 + 63;
            var item = new TreeViewItem { hItem = node.Handle, mask = TVIF_STATE, stateMask = TVIS_STATEIMAGEMASK, state = 0 };
            SendMessage(node.TreeView.Handle, TVM_SETITEMW, IntPtr.Zero, ref item);
        }

        /// <summary>
        /// Full path of a copy in the tree, null for the groups.
        /// </summary>
        private static string GetNodePath(TreeNode node)
        {
            return (node?.Tag as FileInfo)?.FullName;
        }

        private void tvDups_BeforeCheck(object sender, TreeViewCancelEventArgs e)
        {
            // The check box of the groups is hidden, but the space bar could still check it
            e.Cancel = e.Node.Parent == null;
        }

        private void tvDups_AfterCheck(object sender, TreeViewEventArgs e)
        {
            // Raised once per copy when all of them are marked, so the summary is updated only once
            if (_dupSummaryUpdatePending)
            {
                return;
            }
            _dupSummaryUpdatePending = true;
            BeginInvoke(new Action(() =>
            {
                _dupSummaryUpdatePending = false;
                UpdateDupSummary();
            }));
        }

        private void UpdateDupSummary()
        {
            var marked = GetCheckedDuplicates().Select(n => (FileInfo) n.Tag).ToList();
            lblDupSummary.Text = tvDups.Nodes.Count == 0
                ? string.Empty
                : string.Format(GetString("DupSummary"), tvDups.Nodes.Count, marked.Count,
                    DuplicateKeeper.FormatSize(marked.Sum(f => f.Length), Culture));
            toolTip.SetToolTip(lblDupSummary, lblDupSummary.Text);
        }

        private void tvDups_AfterSelect(object sender, TreeViewEventArgs e)
        {
            UpdateDupPreview();
        }

        /// <summary>
        /// All the copies of a group look the same, so a group shows its first copy.
        /// </summary>
        private void UpdateDupPreview()
        {
            var node = tvDups.SelectedNode;
            previewDup.ShowFile(GetNodePath(node) ?? GetNodePath(node?.Nodes.Cast<TreeNode>().FirstOrDefault()));
        }

        private void tvDups_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            // The tree does not select the node on right click, and the context menu works on the selected one
            if (e.Button == MouseButtons.Right)
            {
                tvDups.SelectedNode = e.Node;
            }
        }

        private void tvDups_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            var path = GetNodePath(e.Node);
            if (path != null)
            {
                OpenFile(path);
            }
        }

        private void cmbDupKeep_SelectedIndexChanged(object sender, EventArgs e)
        {
            var inFolder = cmbDupKeep.SelectedIndex == (int) DuplicateKeepRule.InFolder;
            txtDupKeepFolder.Enabled = inFolder;
            btnDupKeepFolder.Enabled = inFolder;
        }

        private void btnDupKeepFolder_Click(object sender, EventArgs e)
        {
            SelectFolder(txtDupKeepFolder);
        }

        private void btnDupUncheckAll_Click(object sender, EventArgs e)
        {
            SetDupsChecked(n => false);
        }

        private void SetDupsChecked(Func<TreeNode, bool> isChecked)
        {
            tvDups.BeginUpdate();
            foreach (TreeNode group in tvDups.Nodes)
            {
                foreach (TreeNode node in group.Nodes)
                {
                    node.Checked = isChecked(node);
                }
            }
            tvDups.EndUpdate();
        }

        /// <summary>
        /// Keeps the selected copy and marks the other copies of its group.
        /// </summary>
        private void KeepSelectedDuplicate()
        {
            var keep = tvDups.SelectedNode;
            if (GetNodePath(keep) == null)
            {
                return;
            }
            tvDups.BeginUpdate();
            foreach (TreeNode node in keep.Parent.Nodes)
            {
                node.Checked = node != keep;
            }
            tvDups.EndUpdate();
        }

        /// <summary>
        /// Context menu (copy, open, keep this copy...) and Ctrl+C for the duplicates tree.
        /// </summary>
        private void AddDupCommands()
        {
            var copyPath = new ToolStripMenuItem { ShortcutKeyDisplayString = "Ctrl+C" };
            copyPath.Click += (s, e) => CopyToClipboard(GetNodePath(tvDups.SelectedNode));
            var open = new ToolStripMenuItem();
            open.Click += (s, e) => OpenFile(GetNodePath(tvDups.SelectedNode));
            var openFolder = new ToolStripMenuItem();
            openFolder.Click += (s, e) => OpenFolder(GetNodePath(tvDups.SelectedNode));
            var delete = new ToolStripMenuItem();
            delete.Click += (s, e) => DeleteSelectedDuplicate();
            var keepThis = new ToolStripMenuItem();
            keepThis.Click += (s, e) => KeepSelectedDuplicate();
            var markCopies = new ToolStripMenuItem();
            markCopies.Click += (s, e) => btnSelectAll_Click(s, e);
            var uncheckAll = new ToolStripMenuItem();
            uncheckAll.Click += (s, e) => btnDupUncheckAll_Click(s, e);

            var menu = new ContextMenuStrip();
            menu.Items.AddRange(new ToolStripItem[]
            {
                copyPath, open, openFolder, delete, new ToolStripSeparator(), keepThis, new ToolStripSeparator(), markCopies, uncheckAll
            });
            menu.Opening += (s, e) =>
            {
                copyPath.Text = GetString("MenuCopyPath");
                open.Text = GetString("MenuOpen");
                openFolder.Text = GetString("MenuOpenFolder");
                delete.Text = GetString("MenuDelete");
                delete.ShortcutKeyDisplayString = GetString("KeyDelete");
                keepThis.Text = GetString("MenuKeepThis");
                markCopies.Text = btnSelectAll.Text;
                uncheckAll.Text = btnDupUncheckAll.Text;
                var isCopy = GetNodePath(tvDups.SelectedNode) != null;
                copyPath.Enabled = open.Enabled = openFolder.Enabled = delete.Enabled = keepThis.Enabled = isCopy;
                markCopies.Enabled = uncheckAll.Enabled = tvDups.Nodes.Count > 0;
            };
            tvDups.ContextMenuStrip = menu;

            tvDups.KeyDown += (s, e) =>
            {
                if (e.Control && e.KeyCode == Keys.C)
                {
                    CopyToClipboard(GetNodePath(tvDups.SelectedNode));
                    e.Handled = true;
                }
                else if (e.KeyData == Keys.Delete)
                {
                    DeleteSelectedDuplicate();
                    e.Handled = true;
                }
            };
        }

        private void DeleteSelectedDuplicate()
        {
            var path = GetNodePath(tvDups.SelectedNode);
            if (path != null)
            {
                DeletePhotos(new List<string> { path });
            }
        }

        /// <summary>
        /// Fills the keep rules in the current language, keeping the selected one.
        /// </summary>
        private void UpdateDupKeepRules()
        {
            var selected = Math.Max(cmbDupKeep.SelectedIndex, 0);
            cmbDupKeep.Items.Clear();
            foreach (DuplicateKeepRule rule in Enum.GetValues(typeof(DuplicateKeepRule)))
            {
                cmbDupKeep.Items.Add(GetString("DupKeep" + rule));
            }
            cmbDupKeep.SelectedIndex = selected;
        }

        /// <summary>
        /// Fills the file types in the current language, keeping the selected one.
        /// </summary>
        private void UpdateDupFileTypes()
        {
            var selected = Math.Max(cmbDupFileType.SelectedIndex, 0);
            cmbDupFileType.Items.Clear();
            foreach (DuplicateFileType type in Enum.GetValues(typeof(DuplicateFileType)))
            {
                cmbDupFileType.Items.Add(GetString("DupFileType" + type));
            }
            cmbDupFileType.SelectedIndex = selected;
        }

        #endregion

        #region Duplicate Finder

        private class DupSearch
        {
            public string Folder;
            public string[] Extensions;
            public bool IncludeSubdirectories;
            public bool IgnoreMetadata;
        }

        private class DupSearchResult
        {
            public List<DupFile> Groups;
            public readonly List<FileError> Errors = new List<FileError>();
            public bool Cancelled;
        }

        // Null means every file
        private static string[] GetDupExtensions(DuplicateFileType type)
        {
            switch (type)
            {
                case DuplicateFileType.Photos:
                    return GetConfiguredExtensions("ImageExtensions");
                case DuplicateFileType.Videos:
                    return GetConfiguredExtensions("VideoExtensions");
                case DuplicateFileType.PhotosAndVideos:
                    return GetConfiguredExtensions("ImageExtensions").Concat(GetConfiguredExtensions("VideoExtensions")).ToArray();
                default:
                    return null;
            }
        }

        private void btnFindDuplicates_Click(object sender, EventArgs e)
        {
            tvDups.Nodes.Clear();
            UpdateDupSummary();
            UpdateDupPreview();
            if (!Directory.Exists(cmbSrcFolder.Text))
            {
                MessageBox.Show(GetString("PathNotExist"));
                return;
            }

            RememberFolder(cmbSrcFolder);
            backGroundWDupFiles.RunWorkerAsync(new DupSearch
            {
                Folder = cmbSrcFolder.Text,
                Extensions = GetDupExtensions((DuplicateFileType) Math.Max(cmbDupFileType.SelectedIndex, 0)),
                IncludeSubdirectories = chkSubdirectories.Checked,
                IgnoreMetadata = chkIgnoreMetadata.Checked
            });
            ShowProgressDialog();
        }

        private IEnumerable<TreeNode> GetCheckedDuplicates()
        {
            return tvDups.Nodes.Cast<TreeNode>().SelectMany(g => g.Nodes.Cast<TreeNode>()).Where(n => n.Checked);
        }

        private void btnDeleteDups_Click(object sender, EventArgs e)
        {
            var paths = GetCheckedDuplicates().Select(GetNodePath).ToList();
            if (paths.Count == 0)
            {
                return;
            }

            // Never delete every copy of a file
            if (tvDups.Nodes.Cast<TreeNode>().Any(g => g.Nodes.Cast<TreeNode>().All(n => n.Checked)))
            {
                MessageBox.Show(GetString("DupAllCopiesSelected"), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DeletePhotos(paths);
        }

        /// <summary>
        /// Deletes the files after asking for confirmation and removes them from the lists.
        /// </summary>
        private void DeletePhotos(List<string> paths)
        {
            if (paths.Count == 0)
            {
                return;
            }

            // Network and removable folders have no Recycle Bin: the user must know the files cannot be recovered
            var permanent = paths.Count(p => !RecycleBin.IsAvailable(p));
            string message;
            if (paths.Count == 1)
            {
                var key = permanent == 0 ? "MesDialogConfirmDeleteOne" : "MesDialogConfirmDeleteOnePermanent";
                message = string.Format(GetString(key), paths[0]);
            }
            else
            {
                message = permanent == 0
                    ? string.Format(GetString("MesDialogConfirmDelete"), paths.Count)
                    : string.Format(GetString("MesDialogConfirmDeletePermanent"), paths.Count, permanent);
            }
            // Pressing Del and Enter by mistake must not delete something that cannot be recovered
            if (MessageBox.Show(message, Text, MessageBoxButtons.YesNo,
                    permanent == 0 ? MessageBoxIcon.Question : MessageBoxIcon.Warning,
                    permanent == 0 ? MessageBoxDefaultButton.Button1 : MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            backGroundWDeleteDups.RunWorkerAsync(paths);
            ShowProgressDialog();
        }

        private void backGroundWDeleteDups_DoWork(object sender, DoWorkEventArgs e)
        {
            var paths = (List<string>) e.Argument;
            var deleted = new List<string>();
            var errors = new List<FileError>();

            // The shell (Recycle Bin) must be called from an STA thread, and BackgroundWorker threads are MTA
            var thread = new Thread(() =>
            {
                // One shell operation per batch: sending files one by one takes about a quarter of a second each
                const int batchSize = 25;
                for (var i = 0; i < paths.Count && !backGroundWDeleteDups.CancellationPending; i += batchSize)
                {
                    var batch = paths.Skip(i).Take(batchSize).ToList();
                    backGroundWDeleteDups.ReportProgress((i + batch.Count) * 100 / paths.Count, Tuple.Create(
                        string.Format(GetString("ProgressDeletingDuplicates"), i + batch.Count, paths.Count),
                        Path.GetFileName(batch[0])));
                    RecycleBin.Delete(batch);

                    foreach (var path in batch)
                    {
                        try
                        {
                            // If the batch failed for some file, it is retried alone to know which one fails
                            if (File.Exists(path))
                            {
                                RecycleBin.Delete(path);
                            }
                            Log.Info($"Deleted: {path}");
                            deleted.Add(path);
                        }
                        catch (Exception ex)
                        {
                            errors.Add(new FileError(path, ex.Message));
                            Log.Error($"Could not delete {path}", ex);
                        }
                    }
                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();

            e.Result = Tuple.Create(deleted, errors);
        }

        private void backGroundWDeleteDups_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            ShowWorkerProgress(e);
        }

        private void backGroundWDeleteDups_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            _frmProgBar.Finish();

            if (e.Error != null)
            {
                ShowError(e.Error);
                return;
            }

            var result = (Tuple<List<string>, List<FileError>>) e.Result;
            var deleted = new HashSet<string>(result.Item1, StringComparer.OrdinalIgnoreCase);
            RemoveDeletedPhotos(deleted);

            // Nothing to tell when a single picture is deleted: its row disappears
            if (deleted.Count != 1 || result.Item2.Count > 0)
            {
                ShowResult(string.Format(GetString("DupDeleted"), deleted.Count, result.Item2.Count), result.Item2);
            }
        }

        private void RemoveDeletedPhotos(HashSet<string> deleted)
        {
            tvDups.BeginUpdate();
            foreach (var group in tvDups.Nodes.Cast<TreeNode>().ToList())
            {
                foreach (var node in group.Nodes.Cast<TreeNode>().Where(n => deleted.Contains(GetNodePath(n))).ToList())
                {
                    node.Remove();
                }
                if (group.Nodes.Count < 2)
                {
                    group.Remove();
                }
                else
                {
                    group.Text = GetDupGroupTitle(group);
                }
            }
            tvDups.EndUpdate();
            UpdateDupSummary();
            UpdateDupPreview();

            _exifItems.RemoveAll(i => deleted.Contains(GetItemPath(i)));
            foreach (var list in new[] { lvScreenshots, lvExif })
            {
                // Rows are removed instead of filling the list again, which would lose the scroll position
                list.BeginUpdate();
                foreach (var item in list.Items.Cast<ListViewItem>().Where(i => deleted.Contains(GetItemPath(i))).ToList())
                {
                    list.Items.Remove(item);
                }
                list.EndUpdate();
            }
            UpdateScreenshotPreview();
            UpdateExifReference();
            UpdateCounts();
        }

        private void backGroundWDupFiles_DoWork(object sender, DoWorkEventArgs e)
        {
            var search = (DupSearch) e.Argument;
            var result = new DupSearchResult();
            Func<bool> cancel = () => backGroundWDupFiles.CancellationPending;
            ReportSearchingFiles(backGroundWDupFiles, search.Folder);
            var files = DuplicateFinder.GetFiles(search.Folder, search.Extensions, search.IncludeSubdirectories, cancel);

            var step = -1;
            var sinceStep = new Stopwatch();
            var sinceReport = new Stopwatch();
            result.Groups = DuplicateFinder.Find(files, progress =>
            {
                if (progress.Step != step)
                {
                    step = progress.Step;
                    sinceStep.Restart();
                }
                else if (sinceReport.ElapsedMilliseconds < 250)
                {
                    return;
                }
                sinceReport.Restart();
                var status = GetDupStatus(progress, sinceStep.Elapsed, out var percentage);
                backGroundWDupFiles.ReportProgress(percentage,
                    Tuple.Create(status, GetRelativePath(search.Folder, progress.File)));
            }, cancel, result.Errors, search.IgnoreMetadata);

            // e.Cancel is not set: the groups already confirmed are shown
            result.Cancelled = backGroundWDupFiles.CancellationPending;
            e.Result = result;
        }

        /// <summary>
        /// The first steps advance by files and the last one, which reads them, by bytes.
        /// </summary>
        private string GetDupStatus(DuplicateProgress progress, TimeSpan elapsed, out int percentage)
        {
            var current = Math.Min(progress.FilesDone + 1, progress.FilesTotal);
            if (progress.Step < 2)
            {
                percentage = progress.FilesTotal == 0 ? 0 : Math.Min(100, progress.FilesDone * 100 / progress.FilesTotal);
                var key = progress.Step == 0 ? "ProgressDupHeaders" : "ProgressDupSample";
                return string.Format(GetString(key), current, progress.FilesTotal);
            }

            percentage = progress.BytesTotal == 0 ? 0 : (int) Math.Min(100, progress.BytesDone * 100 / progress.BytesTotal);
            var status = string.Format(GetString("ProgressDupRead"), current, progress.FilesTotal);
            // The speed of the first seconds says little about the time left
            if (elapsed.TotalSeconds < 3 || progress.BytesDone == 0)
            {
                return status;
            }
            var bytesPerSecond = progress.BytesDone / elapsed.TotalSeconds;
            var left = TimeSpan.FromSeconds(Math.Max(0, progress.BytesTotal - progress.BytesDone) / bytesPerSecond);
            return string.Format(GetString("ProgressDupSpeed"), status,
                DuplicateKeeper.FormatSize((long) bytesPerSecond, Culture), DuplicateFinder.FormatDuration(left));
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

            var result = (DupSearchResult) e.Result;
            var dupFiles = result.Groups;
            if (dupFiles.Count == 0)
            {
                ShowResult(GetString(result.Cancelled ? "DupCancelledNoResults" : "DupNoneFound"), result.Errors);
                return;
            }

            tvDups.BeginUpdate();
            // Biggest groups first: they free more space
            foreach (var dupFile in dupFiles.OrderByDescending(d => d.FilesInfos[0].Length * (d.FilesInfos.Count - 1)))
            {
                var group = tvDups.Nodes.Add(string.Empty);
                group.Tag = dupFile;
                foreach (var file in dupFile.FilesInfos)
                {
                    // The creation date tells the original from the copies (the modified date is the same in all)
                    var node = group.Nodes.Add(GetRelativePath(cmbSrcFolder.Text, file.FullName) + "   " +
                        string.Format(GetString("DupCreated"), file.CreationTime.ToString("yyyy-MM-dd HH:mm")));
                    node.Tag = file;
                    node.ToolTipText = file.FullName;
                }
                group.Text = GetDupGroupTitle(group);
                HideCheckBox(group);
            }
            tvDups.ExpandAll();
            tvDups.EndUpdate();
            UpdateDupSummary();

            if (result.Cancelled)
            {
                ShowResult(GetString("DupCancelled"), result.Errors);
            }
            else if (result.Errors.Count > 0)
            {
                ShowResult(string.Format(GetString("FilesNotRead"), result.Errors.Count), result.Errors);
            }
        }

        /// <summary>
        /// "IMG_1234.jpg — 3 copies · 4.2 MB"
        /// </summary>
        private string GetDupGroupTitle(TreeNode group)
        {
            var first = (FileInfo) group.Nodes[0].Tag;
            var title = string.Format(GetString("DupGroupTitle"), first.Name, group.Nodes.Count,
                DuplicateKeeper.FormatSize(first.Length, Culture));
            // The copies to delete may have data that the others lack, such as the location
            return ((DupFile) group.Tag).DiffersOnlyInMetadata(group.Nodes.Cast<TreeNode>().Select(n => (FileInfo) n.Tag))
                ? string.Format(GetString("DupGroupOnlyMetadata"), title)
                : title;
        }

        /// <summary>
        /// Marks every copy except the one to keep in each group, according to the rule chosen.
        /// </summary>
        private void btnSelectAll_Click(object sender, EventArgs e)
        {
            var rule = (DuplicateKeepRule) Math.Max(cmbDupKeep.SelectedIndex, 0);
            if (rule == DuplicateKeepRule.InFolder && !Directory.Exists(txtDupKeepFolder.Text))
            {
                MessageBox.Show(GetString("PathNotExist"));
                return;
            }

            var keep = new HashSet<TreeNode>();
            var withoutCopyInFolder = 0;
            foreach (TreeNode group in tvDups.Nodes)
            {
                var nodes = group.Nodes.Cast<TreeNode>().ToList();
                var file = DuplicateKeeper.ChooseFileToKeep(nodes.Select(n => (FileInfo) n.Tag).ToList(), rule, txtDupKeepFolder.Text);
                if (file == null)
                {
                    // Nothing is marked in a group without copy in the folder, so no file can be lost
                    withoutCopyInFolder++;
                    nodes.ForEach(n => keep.Add(n));
                }
                else
                {
                    keep.Add(nodes.First(n => n.Tag == file));
                }
            }
            SetDupsChecked(n => !keep.Contains(n));

            if (withoutCopyInFolder > 0)
            {
                MessageBox.Show(string.Format(GetString("DupGroupsWithoutCopyInFolder"), withoutCopyInFolder));
            }
        }

        #endregion

        #region Screenshots

        private void UpdateColumnHeaders()
        {
            SetColumnHeaders();
            if (lvExif.Items.Count == 0)
            {
                lblExifReference.Text = GetString("ExifSelectReference");
            }
            lblExifOffset.Text = string.Format(GetString("ExifOffset"), ExifEditor.FormatOffset(GetExifOffset()));
            UpdateExifLocationSource();
            toolTip.SetToolTip(chkIgnoreMetadata, GetString("DupIgnoreMetadataTooltip"));
            toolTip.SetToolTip(btnExifSaveFavorite, GetString("FavoriteSaveTooltip"));
            toolTip.SetToolTip(btnExifDeleteFavorite, GetString("FavoriteDeleteTooltip"));
            toolTip.SetToolTip(cmbExifFavorites, string.Format(GetString("FavoritesFileTooltip"), FavoriteLocations.DefaultPath));
            UpdateDupKeepRules();
            UpdateDupFileTypes();
            UpdateExifFilters();
            UpdateCounts();
            UpdateDupSummary();
            foreach (TreeNode group in tvDups.Nodes)
            {
                group.Text = GetDupGroupTitle(group);
            }
            foreach (var preview in new[] { previewScreenshot, previewExif, previewDup })
            {
                preview.EmptyText = GetString("PreviewSelect");
                preview.LoadingText = GetString("PreviewLoading");
                preview.ErrorText = GetString("PreviewError");
                preview.PropertyText = GetString("PreviewProperty");
                preview.ValueText = GetString("PreviewValue");
                preview.FileText = GetString("PreviewFile");
                preview.SizeText = GetString("PreviewSize");
                preview.ResolutionText = GetString("PreviewResolution");
                preview.RefreshMessage();
            }
        }

        /// <summary>
        /// Shows the selected screenshot, so the doubtful ones can be reviewed before moving them.
        /// </summary>
        private void UpdateScreenshotPreview()
        {
            previewScreenshot.ShowFile(lvScreenshots.SelectedItems.Count == 1 ? GetItemPath(lvScreenshots.SelectedItems[0]) : null);
        }

        /// <summary>
        /// The heuristic shows the size that looked like a screen, so a wrong match can be understood.
        /// </summary>
        private string GetReasonText(ScreenshotMatch match)
        {
            return string.Format(GetString("ScreenshotReason" + match.Reason), $"{match.Width}x{match.Height}");
        }

        private void btnSelectScreenshotsFolder_Click(object sender, EventArgs e)
        {
            SelectFolder(txtScreenshotsFolder);
        }

        // Source folder of the screenshots listed, which can no longer be the one of the box when they are moved
        private string _screenshotsSource;

        private string GetScreenshotsFolder()
        {
            return string.IsNullOrWhiteSpace(txtScreenshotsFolder.Text)
                ? Path.Combine(_screenshotsSource, ScreenshotsFolderName)
                : txtScreenshotsFolder.Text;
        }

        private void btnFindScreenshots_Click(object sender, EventArgs e)
        {
            if (!Directory.Exists(cmbSrcFolder.Text))
            {
                MessageBox.Show(GetString("PathNotExist"));
                return;
            }

            RememberFolder(cmbSrcFolder);
            _screenshotsSource = cmbSrcFolder.Text;
            lvScreenshots.Items.Clear();
            UpdateCounts();
            UpdateScreenshotPreview();
            btnFindScreenshots.Enabled = false;
            backGroundWScreenshots.RunWorkerAsync(new ScreenshotSearch
            {
                SourceFolder = _screenshotsSource,
                ScreenshotsFolder = GetScreenshotsFolder(),
                Extensions = GetConfiguredExtensions("ImageExtensions"),
                IncludeSubdirectories = chkSubdirectories.Checked
            });
            ShowProgressDialog();
        }

        private void backGroundWScreenshots_DoWork(object sender, DoWorkEventArgs e)
        {
            var search = (ScreenshotSearch) e.Argument;
            // Files already moved to the screenshots folder are skipped
            var screenshotsFolder = Path.GetFullPath(search.ScreenshotsFolder).TrimEnd('\\') + "\\";
            ReportSearchingFiles(backGroundWScreenshots, search.SourceFolder);
            var files = DuplicateFinder.GetFiles(search.SourceFolder, search.Extensions, search.IncludeSubdirectories,
                    () => backGroundWScreenshots.CancellationPending)
                .Where(f => !f.FullName.StartsWith(screenshotsFolder, StringComparison.OrdinalIgnoreCase))
                .ToList();

            var found = new List<Tuple<FileInfo, ScreenshotMatch>>();
            for (var i = 0; i < files.Count && !backGroundWScreenshots.CancellationPending; i++)
            {
                backGroundWScreenshots.ReportProgress((i + 1) * 100 / files.Count, Tuple.Create(
                    string.Format(GetString("ProgressScreenshots"), i + 1, files.Count, found.Count),
                    GetRelativePath(search.SourceFolder, files[i].FullName)));
                var match = ScreenshotDetector.Analyze(files[i], true, true);
                if (match.Reason != ScreenshotReason.None)
                {
                    found.Add(Tuple.Create(files[i], match));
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

            var found = (List<Tuple<FileInfo, ScreenshotMatch>>) e.Result;
            if (found.Count == 0)
            {
                MessageBox.Show(string.Format(GetString("ScreenshotsNoneFound"), _screenshotsSource));
                return;
            }

            var items = new List<ListViewItem>();
            foreach (var screenshot in found)
            {
                // The path relative to the source folder keeps the file name visible; the full path is in Tag
                var file = screenshot.Item1;
                var match = screenshot.Item2;
                var item = new ListViewItem(GetRelativePath(_screenshotsSource, file.FullName))
                {
                    Tag = file.FullName,
                    ToolTipText = file.FullName,
                    // Only the heuristic matches need a manual review, so they start unchecked
                    Checked = match.Reason != ScreenshotReason.ScreenFormat
                };
                item.SubItems.Add(GetReasonText(match));
                item.SubItems.Add(match.HasLocation
                    ? ExifEditor.FormatCoordinates(match.Latitude.Value, match.Longitude.Value)
                    : "-");
                items.Add(item);
            }
            FillList(lvScreenshots, items.ToArray());
        }

        private void btnMoveScreenshots_Click(object sender, EventArgs e)
        {
            var selected = lvScreenshots.CheckedItems.Cast<ListViewItem>().Select(i => (string) i.Tag).ToList();
            if (selected.Count == 0)
            {
                return;
            }

            var destination = GetScreenshotsFolder();
            if (MessageBox.Show(string.Format(GetString("ScreenshotsConfirmMove"), selected.Count, destination), Text,
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            backGroundWMoveScreenshots.RunWorkerAsync(Tuple.Create(destination, selected));
            ShowProgressDialog();
        }

        private void backGroundWMoveScreenshots_DoWork(object sender, DoWorkEventArgs e)
        {
            var args = (Tuple<string, List<string>>) e.Argument;
            var destination = args.Item1;
            var files = args.Item2;
            Directory.CreateDirectory(destination);

            var moved = new List<string>();
            var errors = new List<FileError>();
            for (var i = 0; i < files.Count && !backGroundWMoveScreenshots.CancellationPending; i++)
            {
                var source = files[i];
                backGroundWMoveScreenshots.ReportProgress((i + 1) * 100 / files.Count, Tuple.Create(
                    string.Format(GetString("ProgressMovingScreenshots"), i + 1, files.Count),
                    Path.GetFileName(source)));
                try
                {
                    var target = GetUniqueFilePath(Path.Combine(destination, Path.GetFileName(source)));
                    File.Move(source, target);
                    Log.Info($"Screenshot moved: {source} -> {target}");
                    moved.Add(source);
                }
                catch (Exception ex)
                {
                    errors.Add(new FileError(source, ex.Message));
                    Log.Error($"Could not move {source}", ex);
                }
            }
            e.Result = Tuple.Create(destination, moved, errors);
        }

        private void backGroundWMoveScreenshots_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            ShowWorkerProgress(e);
        }

        private void backGroundWMoveScreenshots_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            _frmProgBar.Finish();

            if (e.Error != null)
            {
                ShowError(e.Error);
                return;
            }

            var result = (Tuple<string, List<string>, List<FileError>>) e.Result;
            var moved = new HashSet<string>(result.Item2, StringComparer.OrdinalIgnoreCase);
            // Removing the rows one by one repaints the list each time, which is very slow with many files
            lvScreenshots.BeginUpdate();
            foreach (var item in lvScreenshots.Items.Cast<ListViewItem>().Where(i => moved.Contains((string) i.Tag)).ToList())
            {
                lvScreenshots.Items.Remove(item);
            }
            lvScreenshots.EndUpdate();
            UpdateScreenshotPreview();
            UpdateCounts();

            ShowResult(string.Format(GetString("ScreenshotsMoved"), moved.Count, result.Item1, result.Item3.Count), result.Item3);
        }

        private void lvScreenshots_DoubleClick(object sender, EventArgs e)
        {
            if (lvScreenshots.SelectedItems.Count == 1)
            {
                OpenFile(GetItemPath(lvScreenshots.SelectedItems[0]));
            }
        }

        private void btnScreenshotsCheckAll_Click(object sender, EventArgs e)
        {
            SetAllChecked(lvScreenshots, true);
        }

        private void btnScreenshotsUncheckAll_Click(object sender, EventArgs e)
        {
            SetAllChecked(lvScreenshots, false);
        }

        #endregion

        #region Commands of the result lists

        /// <summary>
        /// Full path of the file of a row of the screenshots or EXIF list.
        /// </summary>
        internal static string GetItemPath(ListViewItem item)
        {
            return item.Tag as string ?? (item.Tag as ExifPhoto)?.Path;
        }

        /// <summary>
        /// One line per row with the full path and the other columns separated by tabs, so it can be pasted in Excel.
        /// </summary>
        internal static string GetRowsText(IEnumerable<ListViewItem> items, bool pathOnly)
        {
            return string.Join(Environment.NewLine, items.Select(item => pathOnly
                ? GetItemPath(item)
                : string.Join("\t", new[] { GetItemPath(item) }.Concat(
                    item.SubItems.Cast<ListViewItem.ListViewSubItem>().Skip(1).Select(s => s.Text)))));
        }

        private static void CopyToClipboard(string text)
        {
            if (!string.IsNullOrEmpty(text))
            {
                Clipboard.SetText(text);
            }
        }

        /// <summary>
        /// The file column takes the space left by the other columns, so it grows with the window.
        /// </summary>
        private static void FillFirstColumn(ListView list)
        {
            var others = list.Columns.Cast<ColumnHeader>().Skip(1).Sum(c => c.Width);
            list.Columns[0].Width = Math.Max(150, list.ClientSize.Width - others - 4);
        }

        private static void SetAllChecked(ListView list, bool value)
        {
            list.BeginUpdate();
            foreach (ListViewItem item in list.Items)
            {
                item.Checked = value;
            }
            list.EndUpdate();
        }

        private void OpenFile(string path)
        {
            try
            {
                Process.Start(path);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void OpenFolder(string path)
        {
            try
            {
                Process.Start("explorer.exe", $"/select,\"{path}\"");
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        /// <summary>
        /// Context menu (copy, open, check all...) and Ctrl+C / Ctrl+A for a result list.
        /// </summary>
        private ContextMenuStrip AddListCommands(ListView list)
        {
            Func<List<ListViewItem>> selected = () => list.SelectedItems.Cast<ListViewItem>().ToList();

            var copy = new ToolStripMenuItem { ShortcutKeyDisplayString = "Ctrl+C" };
            copy.Click += (s, e) => CopyToClipboard(GetRowsText(selected(), false));
            var copyPath = new ToolStripMenuItem();
            copyPath.Click += (s, e) => CopyToClipboard(GetRowsText(selected(), true));
            var open = new ToolStripMenuItem();
            open.Click += (s, e) => OpenFile(GetItemPath(selected().First()));
            var openFolder = new ToolStripMenuItem();
            openFolder.Click += (s, e) => OpenFolder(GetItemPath(selected().First()));
            Action deleteSelected = () => DeletePhotos(selected().Select(GetItemPath).ToList());
            var delete = new ToolStripMenuItem();
            delete.Click += (s, e) => deleteSelected();
            var checkAll = new ToolStripMenuItem();
            checkAll.Click += (s, e) => SetAllChecked(list, true);
            var uncheckAll = new ToolStripMenuItem();
            uncheckAll.Click += (s, e) => SetAllChecked(list, false);

            var menu = new ContextMenuStrip();
            menu.Items.AddRange(new ToolStripItem[]
            {
                copy, copyPath, new ToolStripSeparator(), open, openFolder, delete, new ToolStripSeparator(), checkAll, uncheckAll
            });
            menu.Opening += (s, e) =>
            {
                copy.Text = GetString("MenuCopy");
                copyPath.Text = GetString("MenuCopyPath");
                open.Text = GetString("MenuOpen");
                openFolder.Text = GetString("MenuOpenFolder");
                delete.Text = GetString("MenuDelete");
                delete.ShortcutKeyDisplayString = GetString("KeyDelete");
                checkAll.Text = GetString("CheckAll");
                uncheckAll.Text = GetString("UncheckAll");
                copy.Enabled = copyPath.Enabled = delete.Enabled = list.SelectedItems.Count > 0;
                open.Enabled = openFolder.Enabled = list.SelectedItems.Count == 1;
                checkAll.Enabled = uncheckAll.Enabled = list.Items.Count > 0;
            };
            list.ContextMenuStrip = menu;

            list.KeyDown += (s, e) =>
            {
                if (e.Control && e.KeyCode == Keys.C)
                {
                    CopyToClipboard(GetRowsText(selected(), false));
                    e.Handled = true;
                }
                else if (e.Control && e.KeyCode == Keys.A)
                {
                    list.BeginUpdate();
                    foreach (ListViewItem item in list.Items)
                    {
                        item.Selected = true;
                    }
                    list.EndUpdate();
                    e.Handled = true;
                }
                else if (e.KeyData == Keys.Delete)
                {
                    deleteSelected();
                    e.Handled = true;
                }
            };
            return menu;
        }

        /// <summary>
        /// Extra commands of the EXIF list to reuse the location of a picture.
        /// </summary>
        private void AddExifLocationCommands(ContextMenuStrip menu)
        {
            Func<List<ExifPhoto>> withLocation = () => lvExif.SelectedItems.Cast<ListViewItem>()
                .Select(i => (ExifPhoto) i.Tag)
                .Where(p => p.HasLocation)
                .ToList();

            var copyCoordinates = new ToolStripMenuItem();
            copyCoordinates.Click += (s, e) => CopyToClipboard(string.Join(Environment.NewLine,
                withLocation().Select(p => ExifEditor.FormatCoordinates(p.Latitude.Value, p.Longitude.Value))));
            var useLocation = new ToolStripMenuItem();
            useLocation.Click += (s, e) =>
            {
                var photo = withLocation().First();
                SetExifCoordinates(photo.Latitude.Value, photo.Longitude.Value, photo.Path, null);
            };
            var showMap = new ToolStripMenuItem();
            showMap.Click += (s, e) =>
            {
                var photo = withLocation().First();
                Process.Start(ExifEditor.GetMapUrl(photo.Latitude.Value, photo.Longitude.Value));
            };

            menu.Items.Insert(2, copyCoordinates);
            menu.Items.Insert(3, useLocation);
            menu.Items.Insert(4, showMap);
            menu.Opening += (s, e) =>
            {
                copyCoordinates.Text = GetString("MenuCopyCoordinates");
                useLocation.Text = GetString("MenuUseLocation");
                showMap.Text = GetString("MenuShowMap");
                var count = withLocation().Count;
                copyCoordinates.Enabled = count > 0;
                useLocation.Enabled = showMap.Enabled = count == 1 && lvExif.SelectedItems.Count == 1;
            };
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
    }
}
