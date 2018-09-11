using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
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

namespace MediaManager
{
    public partial class MainForm : LocalizedForm
    {
        private const string FilenameFormat = "{0}{1}{2}_{3}{4}{5}.{6}";

        private static readonly ILog Log = LogManager.GetLogger(typeof (MainForm));

        private readonly List<string> _checkedNodes = new List<string>();
        private List<DupFile> _dupFiles = new List<DupFile>();
        private readonly ProgressBarForm _frmProgBar = new ProgressBarForm();
        public TimeSpan Duration { get; set; }
       public MainForm()
        {
            InitializeComponent();
            txtSrcFolder.Text = ConfigurationManager.AppSettings["DefaultSrcFolder"];
            txtDestFolder.Text = ConfigurationManager.AppSettings["DefaultDestFolder"];
           
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            btnStart.Enabled = false;
            backGroundWorkerFileProcessing.RunWorkerAsync();
            _frmProgBar.ShowDialog();
        }

        private void btnSelectFolder_Click(object sender, EventArgs e)
        {
            folderBrowserDialog1.ShowDialog();
            txtSrcFolder.Text = folderBrowserDialog1.SelectedPath;
        }


        private void button1_Click(object sender, EventArgs e)
        {
            folderBrowserDialog1.ShowDialog();
            txtDestFolder.Text = folderBrowserDialog1.SelectedPath;
        }


        private static DateTime GetDateTimeFromFile(FileStream fs, FileInfo file)
        {
            BitmapMetadata md = null;
            try
            {
                BitmapSource img = BitmapFrame.Create(fs);
                md = (BitmapMetadata) img.Metadata;
            }
            catch (Exception ex)
            {
                Log.Info(fs.Name);
                Log.ErrorFormat(ex.Message);
            }
            var dt = md?.DateTaken != null ? DateTime.Parse(md.DateTaken) : file.LastWriteTime;
            return dt;
        }

        private static string GetNameBasedOnDate(DateTime dt, string extension)
        {
            return string.Format(FilenameFormat, dt.Year.ToString("D4"), dt.Month.ToString("D2"),
                dt.Day.ToString("D2"), dt.Hour.ToString("D2"), dt.Minute.ToString("D2"),
                dt.Second.ToString("D2"), extension);
        }

        private void CopyOrMoveFile(string sourcePath, FileInfo file, string destPath, string newName, int i)
        {
            try
            {
                if (chkCopyFiles.Checked)
                {
                    File.Copy(sourcePath + file.Name, destPath + "\\" + newName);
                }
                else
                {
                    File.Move(sourcePath + file.Name, destPath + "\\" + newName);
                }
            }
            catch (Exception ex)
            {
                if (chkRename.Checked)
                {
                    var extension = newName.Substring(newName.Length - 4, 4);
                    newName = newName.Substring(0, newName.Length - 4) + i.ToString("D2") + extension;
                }
                else
                {
                    newName = file.Name;
                }
                Log.Error(ex.Message);
                Debug.Print(ex.Message);
                try
                {
                    if (chkCopyFiles.Checked)
                    {
                        File.Copy(sourcePath + file.Name, destPath + "\\" + newName);
                    }
                    else
                    {
                        File.Move(sourcePath + file.Name, destPath + "\\" + newName);
                    }
                }
                catch (Exception ex2)
                {
                    Log.Error(ex2.Message);
                }
            }
        }

        private FileInfo[] GetFileInfos(string extension)
        {
            var d = new DirectoryInfo(txtSrcFolder.Text);
            var searchOption = chkIncludeSubdirectories.Checked
                ? SearchOption.AllDirectories
                : SearchOption.TopDirectoryOnly;
            var files = d.GetFiles($"*.{extension}", searchOption);
            return files;
        }


        private void ProcessFiles(string extension)
        {
            var i = 0;
            var files = GetFileInfos(extension);

            foreach (var file in files)
            {
                var percentage = (i + 1)*100/files.Length;
                i++;
                backGroundWorkerFileProcessing.ReportProgress(percentage);
                var spath = file.DirectoryName + "\\";
                string newName;
                string destinationPath;

                using (var fs = new FileStream(spath + file.Name, FileMode.Open, FileAccess.Read))
                {
                    newName = file.Name;
                    var dt = GetDateTimeFromFile(fs, file);
                    if (chkFoldersYearMonth.Checked)
                    {
                        var pathYear = Path.Combine(txtDestFolder.Text, dt.Year.ToString("D4"));
                        Directory.CreateDirectory(pathYear);
                        destinationPath = Path.Combine(pathYear, dt.Month.ToString("D2"));
                    }
                    else
                    {
                        destinationPath = txtDestFolder.Text;
                    }

                    Directory.CreateDirectory(destinationPath);
                    if (chkRename.Checked)
                    {
                        newName = GetNameBasedOnDate(dt, extension);
                    }

                    Log.Info(newName);
                }
                CopyOrMoveFile(spath, file, destinationPath, newName, i);
            }
        }

        private void btnAdjustTime_Click(object sender, EventArgs e)
        {
            var dInfo = new DirectoryInfo(txtSrcFolder.Text);
            var files = dInfo.GetFiles("*.jpg", SearchOption.AllDirectories);
            if (files.Length > 0)
            {
               
                var dResult =
                    MessageBox.Show(
                        // ReSharper disable once AssignNullToNotNullAttribute
                        string.Format(Resources.ResourceManager.GetString("MesDialogExifDateModification", GlobalUICulture), Duration), Resources.ResourceManager.GetString("TitleExifDateConfirmation", GlobalUICulture), MessageBoxButtons.YesNo);
                if (dResult == DialogResult.Yes)
                {
                    foreach (var file in files)
                    {
                        ChangeDateTaken(file.DirectoryName + "\\" + file.Name, Duration.TotalMinutes);
                    }
                }
            }
            else
            {
                MessageBox.Show(
                    // ReSharper disable once AssignNullToNotNullAttribute
                    string.Format(Resources.ResourceManager.GetString("MesDialogNoFiles", GlobalUICulture),
                        txtSrcFolder.Text));
            }
        }

        public void ChangeDateTaken(string path, double totalMinutes)
        {
            Image theImage = new Bitmap(path);
            var propItems = theImage.PropertyItems;
            var encoding = Encoding.UTF8;
            var dataTakenProperty1 = propItems.FirstOrDefault(a => a.Id.ToString("x") == "9004");
            var dataTakenProperty2 = propItems.FirstOrDefault(a => a.Id.ToString("x") == "9003");
            if (dataTakenProperty1 != null)
            {
                var originalDateString = encoding.GetString(dataTakenProperty1.Value);
                originalDateString = originalDateString.Remove(originalDateString.Length - 1);
                var originalDate = DateTime.ParseExact(originalDateString, "yyyy:MM:dd HH:mm:ss", null);

                originalDate = originalDate.AddMinutes(totalMinutes);


                dataTakenProperty1.Value = encoding.GetBytes(originalDate.ToString("yyyy:MM:dd HH:mm:ss") + '\0');
                if (dataTakenProperty2 != null)
                    dataTakenProperty2.Value = encoding.GetBytes(originalDate.ToString("yyyy:MM:dd HH:mm:ss") + '\0');
            }
            if (dataTakenProperty1 != null) theImage.SetPropertyItem(dataTakenProperty1);
            if (dataTakenProperty2 != null) theImage.SetPropertyItem(dataTakenProperty2);
            var newPath = Path.GetDirectoryName(path) + "\\_" +DateTime.Now.Ticks+ Path.GetFileName(path);
            theImage.Save(newPath);
            theImage.Dispose();
        }

        private void nudMinutes_ValueChanged(object sender, EventArgs e)
        {
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnFindDuplicates_Click(object sender, EventArgs e)
        {
            tvDups.Nodes.Clear();
            backGroundWDupFiles.RunWorkerAsync();
            _frmProgBar.ShowDialog();
        }

        public string GetFileHash(string fullPath)
        {
            string sHash;
            using (var fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Delete))
            {
                using (var sha1 = new SHA1Managed())
                {
                    sHash = Encoding.UTF8.GetString(sha1.ComputeHash(fs));
                }
                fs.Close();
            }
            return sHash;
        }

        private void btnDeleteDups_Click(object sender, EventArgs e)
        {
            if (_checkedNodes.Count > 0)
            {
                foreach (var chkItem in _checkedNodes)
                {
                    File.Delete(chkItem);
                    var tn = tvDups.FlattenTree().Where(r => r.Text == chkItem).ToArray();
                    TreeNode first = null;
                    foreach (var node in tn)
                    {
                        first = node;
                        break;
                    }
                    if (first != null) tvDups.Nodes.Remove(first);
                }
                _checkedNodes.Clear();
               
            }
        }

        private void tvDups_AfterCheck(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Parent != null)
            {
                if (e.Node.Checked)
                {
                    _checkedNodes.Add(e.Node.Text);
                }
                else
                {
                    _checkedNodes.Remove(e.Node.Text);
                }
            }
        }

        private void myBGWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            _frmProgBar.SetProgressBarValue(e.ProgressPercentage);
        }

        private void myBGWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            btnStart.Enabled = true;
            _frmProgBar.SetProgressBarValue(0);
            _frmProgBar.Close();
        }

        private void myBGWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            var strExtensions = rdbPictures.Checked
                ? ConfigurationManager.AppSettings["ImageExtensions"]
                : ConfigurationManager.AppSettings["VideoExtensions"];
            var extensions = strExtensions.Split(',');
            foreach (var ext in extensions)
            {
                ProcessFiles(ext);
            }
        }

        private void backGroundWDupFiles_DoWork(object sender, DoWorkEventArgs e)
        {
            var dInfo = new DirectoryInfo(txtSrcFolder.Text);
            var files = dInfo.GetFiles(txtSearchPattern.Text, SearchOption.AllDirectories);
            var lFileHashes = new List<FileHash>();
            var j = 0;
            foreach (var f in files)
            {
                var percentage = (j + 1)*100/files.Length;
                j++;
                backGroundWDupFiles.ReportProgress(percentage);
                lFileHashes.Add(new FileHash
                {
                    FileInfo = f,
                    HashSha1 = GetFileHash(f.Directory + "\\" + f.Name)
                });
            }

            _dupFiles = lFileHashes.GroupBy(f => f.HashSha1)
                .Select(g => new DupFile {HashSha1 = g.Key, FilesInfos = g.Select(z => z.FileInfo).ToList()})
                .Where(z => z.FilesInfos.Count > 1)
                .ToList();
        }

        private void backGroundWDupFiles_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            _frmProgBar.SetProgressBarValue(e.ProgressPercentage);
        }

        private void backGroundWDupFiles_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            _frmProgBar.SetProgressBarValue(0);
            _frmProgBar.Close();
            for (var i = 0; i < _dupFiles.Count; i++)
            {
                tvDups.Nodes.Add(i.ToString(), i.ToString());
                foreach (var item in _dupFiles[i].FilesInfos)
                {
                    tvDups.Nodes[i.ToString()].Nodes.Add(item.DirectoryName + "\\" + item.Name);
                 
                }
            }
        }

        private void btnSelectFile_Click(object sender, EventArgs e)
        {
            var dr=opFileDialog.ShowDialog();
            if (dr == DialogResult.OK)
            {
                Image theImage = new Bitmap(opFileDialog.FileName);
                var propItems = theImage.PropertyItems;
                var encoding = Encoding.UTF8;
                var dataTakenProperty1 = propItems.FirstOrDefault(a => a.Id.ToString("x") == "9004");
                if (dataTakenProperty1 != null)
                {
                    var originalDateString = encoding.GetString(dataTakenProperty1.Value);
                    originalDateString = originalDateString.Remove(originalDateString.Length - 1);
                    var originalDate = DateTime.ParseExact(originalDateString, "yyyy:MM:dd HH:mm:ss", null);
                    var destDate = new DateTime((int) nudYear.Value, (int) nudMonth.Value, (int) nudDay.Value,
                        (int) nudHours.Value, (int) nudMinutes.Value, originalDate.Second);
                    Duration = destDate - originalDate;
                }
                lblTimeSpan.Text =
                    $@"Days: {Duration.Days} Hours:{Duration.Hours} Minutes:{Duration.Minutes} Seconds:{Duration.Seconds}";
            }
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
                if (GlobalUICulture.Equals(value) == false)
                {
                    foreach (var form in Application.OpenForms.OfType<LocalizedForm>())
                    {
                        form.Culture = value;
                    }
                    Culture = value;
                    Thread.CurrentThread.CurrentUICulture = value;
                }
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

        private void btnSelectAll_Click(object sender, EventArgs e)
        {
            foreach (TreeNode tnc in tvDups.Nodes)
            {
                foreach (TreeNode tnh in tnc.Nodes)
                {
                    MarkAsCheckedNode(tnh.NextNode);
                }
            }
        }

        private void MarkAsCheckedNode(TreeNode tn)
        {
            if (tn != null)
            {
                if (tn.NextNode != null)
                {
                    MarkAsCheckedNode(tn.NextNode);
                }
                tn.Checked = true;
            }
          
        }
    }
}