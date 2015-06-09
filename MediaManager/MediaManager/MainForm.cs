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
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnRename_Click(object sender, EventArgs e)
        {
            DirectoryInfo d = new DirectoryInfo(txtSrcFolder.Text);
            var subFolders = d.GetDirectories();
            // foreach (var subfolder in subFolders)
            //  {


            FileInfo[] Files = d.GetFiles(string.Format("*.{0}",txtExtension.Text), SearchOption.AllDirectories);

            //int i = 0;
            foreach (FileInfo file in Files)
            {
                string spath = file.DirectoryName + "\\";
                string newName = string.Empty;
                string pathMonth = string.Empty;



                using (FileStream fs = new FileStream(spath + file.Name, FileMode.Open, FileAccess.Read))
                {
                    BitmapSource img = BitmapFrame.Create(fs);
                    BitmapMetadata md = (BitmapMetadata)img.Metadata;
                    if (md.DateTaken != null)
                    {
                        var dt = DateTime.Parse(md.DateTaken);
                        string pathYear = Path.Combine(txtDestFolder.Text, dt.Year.ToString());
                        Directory.CreateDirectory(pathYear);
                        pathMonth = Path.Combine(pathYear, dt.Month.ToString());
                        Directory.CreateDirectory(pathMonth);
                        newName = string.Format("{0}-{1}-{2} {3}.{4}.{5}.{6}.{7}", dt.Year, dt.Month, dt.Day, dt.Hour, dt.Minute, dt.Second, dt.Millisecond, txtExtension.Text);
                    }
                    else if (file.LastWriteTime != null)
                    {
                        string pathYear = Path.Combine(txtDestFolder.Text, file.LastWriteTime.Year.ToString());
                        Directory.CreateDirectory(pathYear);
                        pathMonth = Path.Combine(pathYear, file.LastWriteTime.Month.ToString());
                        Directory.CreateDirectory(pathMonth);
                        newName = string.Format("{0}-{1}-{2} {3}.{4}.{5}.{6}.{7}", file.LastWriteTime.Year, file.LastWriteTime.Month, file.LastWriteTime.Day, file.LastWriteTime.Hour, file.LastWriteTime.Minute, file.LastWriteTime.Second, file.LastWriteTime.Millisecond, txtExtension.Text);
                    }
                    else
                    {
                        newName = file.Name;
                        pathMonth = Path.Combine(txtDestFolder.Text, "unknown");
                        Directory.CreateDirectory(pathMonth);
                    }
                    Debug.Print(newName);

                }
                try
                {
                    File.Move(spath + file.Name, pathMonth + "\\" + newName);
                }
                catch (Exception ex)
                {
                    newName = string.Format("{0}-{1}-{2} {3}.{4}.{5}.{6}.{7}", file.LastWriteTime.Year, file.LastWriteTime.Month, file.LastWriteTime.Day, file.LastWriteTime.Hour, file.LastWriteTime.Minute, file.LastWriteTime.Second, DateTime.Now.Ticks, txtExtension.Text);
                                        
                    Debug.Print(ex.Message);
                    File.Move(spath + file.Name, pathMonth + "\\" + newName);

                }
            }
            //}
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
    }
}