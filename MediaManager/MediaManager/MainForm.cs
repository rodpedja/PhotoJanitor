using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using System.Windows.Media.Imaging;
using log4net;

namespace MediaManager
{
    public partial class MainForm : Form
    {

        private static readonly ILog Log = LogManager.GetLogger(typeof(MainForm));

        const string FilenameFormat = "{0}{1}{2}_{3}{4}{5}.{6}";

        List<String> CheckedNodes = new List<String>();
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            btnStart.Enabled = false;
            myBGWorker.RunWorkerAsync();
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

        private void myBGWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            var strExtensions = rdbPictures.Checked ? ConfigurationManager.AppSettings["ImageExtensions"] : ConfigurationManager.AppSettings["VideoExtensions"];
            var extensions = strExtensions.Split(',');
            foreach (var ext in extensions)
            {
                ProcessFiles(ext);
            }
            
        }

        private void ProcessFiles(string extension)
        {
            int i = 0;
            var files = GetFileInfos(extension);
            foreach (FileInfo file in files)
            {
                int percentage = (i + 1)*100/files.Length;
                myBGWorker.ReportProgress(percentage);
                i++;
                myBGWorker.ReportProgress(percentage);
                string spath = file.DirectoryName + "\\";
                string newName;
                string destinationPath;

                using (var fs = new FileStream(spath + file.Name, FileMode.Open, FileAccess.Read))
                {
                    newName = file.Name;
                    var dt = GetDateTimeFromFile(fs, file);
                    if (chkFoldersYearMonth.Checked)
                    {
                        string pathYear = Path.Combine(txtDestFolder.Text, dt.Year.ToString("D4"));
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
            DateTime dt;
            if (md != null && md.DateTaken != null)
            {
                dt = DateTime.Parse(md.DateTaken);
            }
            else
            {
                dt = file.LastWriteTime;
            }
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
                    string extension = newName.Substring(newName.Length - 4, 4);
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
            DirectoryInfo d = new DirectoryInfo(txtSrcFolder.Text);
            var searchOption = chkIncludeSubdirectories.Checked
                ? SearchOption.AllDirectories
                : SearchOption.TopDirectoryOnly;
            var files = d.GetFiles(string.Format("*.{0}", extension), searchOption);
            return files;
        }

        private void myBGWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            myProgressBar.Value = e.ProgressPercentage;
        }

        private void myBGWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            btnStart.Enabled = true;            
            MessageBox.Show("Done");
            myProgressBar.Value = 0;
        }

        
        private void btnAdjustTime_Click(object sender, EventArgs e)
        {
            var dInfo = new DirectoryInfo(txtSrcFolder.Text);           
            FileInfo[] files = dInfo.GetFiles(string.Format("*.jpg"), SearchOption.AllDirectories);
            if (files.Length > 0)
            {
                var firstFileInfo = files.First();
                Image theImage = new Bitmap(firstFileInfo.DirectoryName + "\\" + firstFileInfo.Name);
                PropertyItem[] propItems = theImage.PropertyItems;
                Encoding _Encoding = Encoding.UTF8;
                var DataTakenProperty1 = propItems.Where(a => a.Id.ToString("x") == "9004").FirstOrDefault();
                var DataTakenProperty2 = propItems.Where(a => a.Id.ToString("x") == "9003").FirstOrDefault();
                string originalDateString = _Encoding.GetString(DataTakenProperty1.Value);
                originalDateString = originalDateString.Remove(originalDateString.Length - 1);
                DateTime originalDate = DateTime.ParseExact(originalDateString, "yyyy:MM:dd HH:mm:ss", null);
                DateTime destDate = new DateTime((int) nudYear.Value, (int) nudMonth.Value, (int) nudDay.Value,
                    (int) nudHours.Value, (int) nudMinutes.Value, originalDate.Second);
                TimeSpan duration = destDate - originalDate;

                var dResult =
                    MessageBox.Show(
                        string.Format(
                            "A time span of {0} will be applied to all the pcitures in the source folder. Do you want to continue ?",
                            duration), "Exif Date Change Confirmation", MessageBoxButtons.YesNo);
                if (dResult == DialogResult.Yes)
                {
                    foreach (FileInfo file in files)
                    {
                        ChangeDateTaken(file.DirectoryName + "\\" + file.Name, duration.TotalMinutes);
                    }
                }
            }
            else
            {
                MessageBox.Show(
                    string.Format(
                        "No files with the extension jpg found on the folder ",
                        txtSrcFolder.Text));

            }
        }

        public void ChangeDateTaken(string path, double totalMinutes)
        {
            Image theImage = new Bitmap(path);
            PropertyItem[] propItems = theImage.PropertyItems;
            Encoding _Encoding = Encoding.UTF8;
            var DataTakenProperty1 = propItems.Where(a => a.Id.ToString("x") == "9004").FirstOrDefault();
            var DataTakenProperty2 = propItems.Where(a => a.Id.ToString("x") == "9003").FirstOrDefault();
            string originalDateString = _Encoding.GetString(DataTakenProperty1.Value);
            originalDateString = originalDateString.Remove(originalDateString.Length - 1);
            DateTime originalDate = DateTime.ParseExact(originalDateString, "yyyy:MM:dd HH:mm:ss", null);
          
            originalDate = originalDate.AddMinutes(totalMinutes);


            DataTakenProperty1.Value = _Encoding.GetBytes(originalDate.ToString("yyyy:MM:dd HH:mm:ss") + '\0');
            DataTakenProperty2.Value = _Encoding.GetBytes(originalDate.ToString("yyyy:MM:dd HH:mm:ss") + '\0');
            theImage.SetPropertyItem(DataTakenProperty1);
            theImage.SetPropertyItem(DataTakenProperty2);
            string new_path = Path.GetDirectoryName(path) + "\\_" + Path.GetFileName(path);
            theImage.Save(new_path);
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
            var dInfo = new DirectoryInfo(txtSrcFolder.Text);
            FileInfo[] files = dInfo.GetFiles("*.*", SearchOption.AllDirectories);
           
            var dupFiles = files.Select(
                f => new
                {
                    FileName = f,
                    FileHash = GetFileHash(f.Directory + "\\" + f.Name)
                   
                })
                .GroupBy(f => f.FileHash)
                .Select(g => new DupFile { HashSha1 = g.Key, FilesInfos = g.Select(z => z.FileName).ToList() })
                .Where(z=> z.FilesInfos.Count >1)
                .ToList();
            for(int i=0;i<dupFiles.Count;i++)
            {
                tvDups.Nodes.Add(i.ToString(), dupFiles[i].FilesInfos.FirstOrDefault().Name);
                foreach (var item in dupFiles[i].FilesInfos)
                {
                    tvDups.Nodes[i.ToString()].Nodes.Add(item.DirectoryName+"\\"+item.Name);
                }
            }
        }

        public string GetFileHash(string fullPath)
        {
            string sHash;
            using (var fs = new FileStream(fullPath,FileMode.Open, FileAccess.Read, FileShare.Delete))
            {
                using (var sha1 = new SHA1Managed())
                {
                    sHash = Encoding.UTF8.GetString(sha1.ComputeHash(fs));
                }
                fs.Close();
            }
            return sHash;
        }
        public class DupFile
        {

            public string HashSha1 { get; set; }
            public List<FileInfo> FilesInfos { get; set; }
        }

        private void btnDeleteDups_Click(object sender, EventArgs e)
        {
            if (CheckedNodes.Count > 0)
            {
                foreach (var chkItem in CheckedNodes)
                {
                    File.Delete(chkItem);
                }
                CheckedNodes.Clear();
                tvDups.Nodes.Clear();
                btnFindDuplicates_Click(null, null);
            }
        }

        private void tvDups_AfterCheck(object sender, TreeViewEventArgs e)
        {
            if (e.Node.Checked)
            {
                CheckedNodes.Add(e.Node.Text);
            }
            else
            {
                CheckedNodes.Remove(e.Node.Text);
            }
        }
        
    }
}