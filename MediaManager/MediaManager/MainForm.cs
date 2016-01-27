using log4net;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media.Imaging;

namespace PhotoManagerNET
{
    public partial class MainForm : Form
    {

        private static readonly ILog log = LogManager.GetLogger(typeof(MainForm));
        private static string ext = "jpg";
        const string filenameFormat = "{0}{1}{2}_{3}{4}{5}.{6}";
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnClasify_Click(object sender, EventArgs e)
        {

            btnClasify.Enabled = false;
            myBGWorker.RunWorkerAsync();


        }

        private void btnSelectFolder_Click(object sender, EventArgs e)
        {
            folderBrowserDialog1.ShowDialog();
            txtSrcFolder.Text = folderBrowserDialog1.SelectedPath;
        }

        private void btnMove_Click(object sender, EventArgs e)
        {
        
        }

        private void button1_Click(object sender, EventArgs e)
        {
            folderBrowserDialog1.ShowDialog();
            txtDestFolder.Text = folderBrowserDialog1.SelectedPath;
        }

        private void myBGWorker_DoWork(object sender, DoWorkEventArgs e)
        {

            int i = 0;
            DirectoryInfo d = new DirectoryInfo(txtSrcFolder.Text);
            var subFolders = d.GetDirectories();
            FileInfo[] Files = d.GetFiles(string.Format("*.{0}", ext), SearchOption.AllDirectories);
            foreach (FileInfo file in Files)
            {
                int percentage = (i + 1) * 100 / Files.Length;
                myBGWorker.ReportProgress(percentage);
                i++;
                myBGWorker.ReportProgress(percentage);
                string spath = file.DirectoryName + "\\";
                string newName = string.Empty;
                string lastName = string.Empty;
                string pathMonth = string.Empty;

                using (FileStream fs = new FileStream(spath + file.Name, FileMode.Open, FileAccess.Read))
                {
                    BitmapMetadata md = null;
                    try
                    {
                        BitmapSource img = BitmapFrame.Create(fs);
                         md = (BitmapMetadata)img.Metadata;
                    }
                    catch
                    {

                    }
                    newName = file.Name;
                    if (md != null && md.DateTaken != null)
                    {
                        var dt = DateTime.Parse(md.DateTaken);
                        string pathYear = Path.Combine(txtDestFolder.Text, dt.Year.ToString("D4"));
                        Directory.CreateDirectory(pathYear);
                        pathMonth = Path.Combine(pathYear, dt.Month.ToString("D2"));
                        Directory.CreateDirectory(pathMonth);
                        if (chkRename.Checked)
                        {
                            newName = string.Format(filenameFormat, dt.Year.ToString("D4"), dt.Month.ToString("D2"), dt.Day.ToString("D2"), dt.Hour.ToString("D2"), dt.Minute.ToString("D2"), dt.Second.ToString("D2"), ext);
                        }
                    }
                    else if (file.LastWriteTime != null)
                    {
                        string pathYear = Path.Combine(txtDestFolder.Text, file.LastWriteTime.Year.ToString("D4"));
                        Directory.CreateDirectory(pathYear);
                        pathMonth = Path.Combine(pathYear, file.LastWriteTime.Month.ToString("D2"));
                        Directory.CreateDirectory(pathMonth);
                        if (chkRename.Checked)
                        {
                            newName = string.Format(filenameFormat, file.LastWriteTime.Year.ToString("D4"), file.LastWriteTime.Month.ToString("D2"), file.LastWriteTime.Day.ToString("D2"), file.LastWriteTime.Hour.ToString("D2"), file.LastWriteTime.Minute.ToString("D2"), file.LastWriteTime.Second.ToString("D2"), ext);
                        }
                    }
                    else
                    {
                        pathMonth = Path.Combine(txtDestFolder.Text, "unknown");
                        Directory.CreateDirectory(pathMonth);
                    }
                    log.Info(newName);

                }
                try
                {
                    if (chkCopyFiles.Checked)
                    {
                        File.Copy(spath + file.Name, pathMonth + "\\" + newName);
                    }
                    else
                    {
                        File.Move(spath + file.Name, pathMonth + "\\" + newName);
                    }
                }
                catch (Exception ex)
                {
                    if (chkRename.Checked)
                    {
                        string ext = newName.Substring(newName.Length - 4, 4);
                        newName = newName.Substring(0, newName.Length - 4) + i.ToString("D2") + ext;
                    }
                    else
                    {
                        newName = file.Name;
                    }
                    log.Error(ex.Message);
                    Debug.Print(ex.Message);
                    try
                    {
                        if (chkCopyFiles.Checked)
                        {
                            File.Copy(spath + file.Name, pathMonth + "\\" + newName);
                        }
                        else
                        {
                            File.Move(spath + file.Name, pathMonth + "\\" + newName);
                        }
                    }
                    catch (Exception ex2)
                    {
                        log.Error(ex2.Message);
                    }


                }
            }
        }

        private void myBGWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            myProgressBar.Value = e.ProgressPercentage;
        }

        private void myBGWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            btnClasify.Enabled = true;            
            MessageBox.Show("Done");
            myProgressBar.Value = 0;
        }

        public static void getVideoInfo(string[] args)
        {
            //List<string> arrHeaders = new List<string>();

            //Shell32.Shell shell = new Shell32.Shell();
            //Shell32.Folder objFolder;

            //objFolder = shell.NameSpace(@"C:\temp\testprop");

            //for (int i = 0; i < short.MaxValue; i++)
            //{
            //    string header = objFolder.GetDetailsOf(null, i);
            //    if (String.IsNullOrEmpty(header))
            //        break;
            //    arrHeaders.Add(header);
            //}

            //foreach (Shell32.FolderItem2 item in objFolder.Items())
            //{
            //    for (int i = 0; i < arrHeaders.Count; i++)
            //    {
            //        Console.WriteLine("{0}\t{1}: {2}", i, arrHeaders[i], objFolder.GetDetailsOf(item, i));
            //    }
            //}
        }

        private void cbExtension_SelectedIndexChanged(object sender, EventArgs e)
        {
            ext = cbExtension.SelectedItem.ToString();
        }

        private void btnAdjustTime_Click(object sender, EventArgs e)
        {
            var dInfo = new DirectoryInfo(txtSrcmages.Text);           
            FileInfo[] files = dInfo.GetFiles(string.Format("*.jpg"), SearchOption.AllDirectories);
             var firstFileInfo = files.First();
            Image theImage = new Bitmap(firstFileInfo.DirectoryName + "\\" + firstFileInfo.Name);
            PropertyItem[] propItems = theImage.PropertyItems;
            Encoding _Encoding = Encoding.UTF8;
            var DataTakenProperty1 = propItems.Where(a => a.Id.ToString("x") == "9004").FirstOrDefault();
            var DataTakenProperty2 = propItems.Where(a => a.Id.ToString("x") == "9003").FirstOrDefault();
            string originalDateString = _Encoding.GetString(DataTakenProperty1.Value);
            originalDateString = originalDateString.Remove(originalDateString.Length - 1);
            DateTime originalDate = DateTime.ParseExact(originalDateString, "yyyy:MM:dd HH:mm:ss", null);
            DateTime destDate = new DateTime((int)nudYear.Value, (int)nudMonth.Value, (int)nudDay.Value, (int)nudHours.Value, (int)nudMinutes.Value, originalDate.Second);           
            TimeSpan duration = destDate - originalDate;
            foreach (FileInfo file in files)
            {
                ChangeDateTaken(file.DirectoryName + "\\" + file.Name,duration.TotalMinutes);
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
    }
}