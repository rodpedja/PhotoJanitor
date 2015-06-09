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
            FileInfo[] Files = d.GetFiles(string.Format("*.{0}", txtExtension.Text), SearchOption.AllDirectories);
            foreach (FileInfo file in Files)
            {
                int percentage = (i + 1) * 100 / Files.Length;
                myBGWorker.ReportProgress(percentage);
                i++;
                myBGWorker.ReportProgress(percentage);
                string spath = file.DirectoryName + "\\";
                string newName = string.Empty;
                string pathMonth = string.Empty;

                using (FileStream fs = new FileStream(spath + file.Name, FileMode.Open, FileAccess.Read))
                {
                    BitmapSource img = BitmapFrame.Create(fs);
                    BitmapMetadata md = (BitmapMetadata)img.Metadata;

                    newName = file.Name;
                    if (md.DateTaken != null)
                    {
                        var dt = DateTime.Parse(md.DateTaken);
                        string pathYear = Path.Combine(txtDestFolder.Text, dt.Year.ToString());
                        Directory.CreateDirectory(pathYear);
                        pathMonth = Path.Combine(pathYear, dt.Month.ToString());
                        Directory.CreateDirectory(pathMonth);
                        if (chkRename.Checked)
                        {
                            newName = string.Format("{0}-{1}-{2} {3}.{4}.{5}.{6}.{7}", dt.Year, dt.Month, dt.Day, dt.Hour, dt.Minute, dt.Second, i, txtExtension.Text);
                        }
                    }
                    else if (file.LastWriteTime != null)
                    {
                        string pathYear = Path.Combine(txtDestFolder.Text, file.LastWriteTime.Year.ToString());
                        Directory.CreateDirectory(pathYear);
                        pathMonth = Path.Combine(pathYear, file.LastWriteTime.Month.ToString());
                        Directory.CreateDirectory(pathMonth);
                        if (chkRename.Checked)
                        {
                            newName = string.Format("{0}-{1}-{2} {3}.{4}.{5}.{6}.{7}", file.LastWriteTime.Year, file.LastWriteTime.Month, file.LastWriteTime.Day, file.LastWriteTime.Hour, file.LastWriteTime.Minute, file.LastWriteTime.Second, i, txtExtension.Text);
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
                        newName = string.Format("{0}-{1}-{2} {3}.{4}.{5}.{6}.{7}", file.LastWriteTime.Year, file.LastWriteTime.Month, file.LastWriteTime.Day, file.LastWriteTime.Hour, file.LastWriteTime.Minute, file.LastWriteTime.Second, DateTime.Now.Ticks, txtExtension.Text);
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
        }

       
    }
}