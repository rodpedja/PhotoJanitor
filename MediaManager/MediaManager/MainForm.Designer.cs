namespace PhotoManagerNET
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnSelectFolderSrc = new System.Windows.Forms.Button();
            this.txtSrcFolder = new System.Windows.Forms.TextBox();
            this.btnClasify = new System.Windows.Forms.Button();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.txtDestFolder = new System.Windows.Forms.TextBox();
            this.btnSelectFolderDest = new System.Windows.Forms.Button();
            this.chkRename = new System.Windows.Forms.CheckBox();
            this.chkCopyFiles = new System.Windows.Forms.CheckBox();
            this.myBGWorker = new System.ComponentModel.BackgroundWorker();
            this.myProgressBar = new System.Windows.Forms.ProgressBar();
            this.cbExtension = new System.Windows.Forms.ComboBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.txtSrcmages = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.btnAdjustTime = new System.Windows.Forms.Button();
            this.nudHours = new System.Windows.Forms.NumericUpDown();
            this.nudMinutes = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.nudYear = new System.Windows.Forms.NumericUpDown();
            this.nudMonth = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.nudDay = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudHours)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinutes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMonth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDay)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSelectFolderSrc
            // 
            this.btnSelectFolderSrc.Location = new System.Drawing.Point(577, 14);
            this.btnSelectFolderSrc.Name = "btnSelectFolderSrc";
            this.btnSelectFolderSrc.Size = new System.Drawing.Size(272, 42);
            this.btnSelectFolderSrc.TabIndex = 0;
            this.btnSelectFolderSrc.Text = "Select Source Folder...";
            this.btnSelectFolderSrc.UseVisualStyleBackColor = true;
            this.btnSelectFolderSrc.Click += new System.EventHandler(this.btnSelectFolder_Click);
            // 
            // txtSrcFolder
            // 
            this.txtSrcFolder.Location = new System.Drawing.Point(31, 20);
            this.txtSrcFolder.Name = "txtSrcFolder";
            this.txtSrcFolder.Size = new System.Drawing.Size(540, 26);
            this.txtSrcFolder.TabIndex = 1;
            this.txtSrcFolder.Text = "\\\\DISKSTATION\\oneDrive\\Backup\\Imágenes\\Álbum de cámara";
            // 
            // btnClasify
            // 
            this.btnClasify.Location = new System.Drawing.Point(31, 193);
            this.btnClasify.Name = "btnClasify";
            this.btnClasify.Size = new System.Drawing.Size(170, 38);
            this.btnClasify.TabIndex = 2;
            this.btnClasify.Text = "GO";
            this.btnClasify.UseVisualStyleBackColor = true;
            this.btnClasify.Click += new System.EventHandler(this.btnClasify_Click);
            // 
            // txtDestFolder
            // 
            this.txtDestFolder.Location = new System.Drawing.Point(31, 88);
            this.txtDestFolder.Name = "txtDestFolder";
            this.txtDestFolder.Size = new System.Drawing.Size(540, 26);
            this.txtDestFolder.TabIndex = 4;
            this.txtDestFolder.Text = "\\\\DISKSTATION\\oneDrive\\temp";
            // 
            // btnSelectFolderDest
            // 
            this.btnSelectFolderDest.Location = new System.Drawing.Point(577, 80);
            this.btnSelectFolderDest.Name = "btnSelectFolderDest";
            this.btnSelectFolderDest.Size = new System.Drawing.Size(272, 42);
            this.btnSelectFolderDest.TabIndex = 3;
            this.btnSelectFolderDest.Text = "Select Destination Folder...";
            this.btnSelectFolderDest.UseVisualStyleBackColor = true;
            this.btnSelectFolderDest.Click += new System.EventHandler(this.button1_Click);
            // 
            // chkRename
            // 
            this.chkRename.AutoSize = true;
            this.chkRename.Location = new System.Drawing.Point(214, 149);
            this.chkRename.Name = "chkRename";
            this.chkRename.Size = new System.Drawing.Size(231, 24);
            this.chkRename.TabIndex = 6;
            this.chkRename.Text = "Rename Files with date info";
            this.chkRename.UseVisualStyleBackColor = true;
            // 
            // chkCopyFiles
            // 
            this.chkCopyFiles.AutoSize = true;
            this.chkCopyFiles.Location = new System.Drawing.Point(477, 149);
            this.chkCopyFiles.Name = "chkCopyFiles";
            this.chkCopyFiles.Size = new System.Drawing.Size(108, 24);
            this.chkCopyFiles.TabIndex = 7;
            this.chkCopyFiles.Text = "Copy Files";
            this.chkCopyFiles.UseVisualStyleBackColor = true;
            // 
            // myBGWorker
            // 
            this.myBGWorker.WorkerReportsProgress = true;
            this.myBGWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.myBGWorker_DoWork);
            this.myBGWorker.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.myBGWorker_ProgressChanged);
            this.myBGWorker.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.myBGWorker_RunWorkerCompleted);
            // 
            // myProgressBar
            // 
            this.myProgressBar.Location = new System.Drawing.Point(31, 264);
            this.myProgressBar.Name = "myProgressBar";
            this.myProgressBar.Size = new System.Drawing.Size(830, 65);
            this.myProgressBar.TabIndex = 8;
            // 
            // cbExtension
            // 
            this.cbExtension.FormattingEnabled = true;
            this.cbExtension.Items.AddRange(new object[] {
            "jpg",
            "mov"});
            this.cbExtension.Location = new System.Drawing.Point(31, 145);
            this.cbExtension.Name = "cbExtension";
            this.cbExtension.Size = new System.Drawing.Size(121, 28);
            this.cbExtension.TabIndex = 9;
            this.cbExtension.Text = "jpg";
            this.cbExtension.SelectedIndexChanged += new System.EventHandler(this.cbExtension_SelectedIndexChanged);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(952, 745);
            this.tabControl1.TabIndex = 10;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.txtSrcFolder);
            this.tabPage1.Controls.Add(this.myProgressBar);
            this.tabPage1.Controls.Add(this.cbExtension);
            this.tabPage1.Controls.Add(this.btnSelectFolderSrc);
            this.tabPage1.Controls.Add(this.btnClasify);
            this.tabPage1.Controls.Add(this.chkCopyFiles);
            this.tabPage1.Controls.Add(this.btnSelectFolderDest);
            this.tabPage1.Controls.Add(this.chkRename);
            this.tabPage1.Controls.Add(this.txtDestFolder);
            this.tabPage1.Location = new System.Drawing.Point(4, 29);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(944, 566);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "tabPage1";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.label3);
            this.tabPage2.Controls.Add(this.nudDay);
            this.tabPage2.Controls.Add(this.label2);
            this.tabPage2.Controls.Add(this.nudMonth);
            this.tabPage2.Controls.Add(this.nudYear);
            this.tabPage2.Controls.Add(this.label1);
            this.tabPage2.Controls.Add(this.nudMinutes);
            this.tabPage2.Controls.Add(this.nudHours);
            this.tabPage2.Controls.Add(this.btnAdjustTime);
            this.tabPage2.Controls.Add(this.txtSrcmages);
            this.tabPage2.Controls.Add(this.button1);
            this.tabPage2.Location = new System.Drawing.Point(4, 29);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(944, 712);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "tabPage2";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // txtSrcmages
            // 
            this.txtSrcmages.Location = new System.Drawing.Point(29, 24);
            this.txtSrcmages.Name = "txtSrcmages";
            this.txtSrcmages.Size = new System.Drawing.Size(540, 26);
            this.txtSrcmages.TabIndex = 3;
            this.txtSrcmages.Text = "C:\\Users\\Rodrigo\\Desktop\\Bautizo Bosco";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(575, 18);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(272, 42);
            this.button1.TabIndex = 2;
            this.button1.Text = "Select Source Folder...";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // btnAdjustTime
            // 
            this.btnAdjustTime.Location = new System.Drawing.Point(677, 92);
            this.btnAdjustTime.Name = "btnAdjustTime";
            this.btnAdjustTime.Size = new System.Drawing.Size(170, 38);
            this.btnAdjustTime.TabIndex = 4;
            this.btnAdjustTime.Text = "GO";
            this.btnAdjustTime.UseVisualStyleBackColor = true;
            this.btnAdjustTime.Click += new System.EventHandler(this.btnAdjustTime_Click);
            // 
            // nudHours
            // 
            this.nudHours.Location = new System.Drawing.Point(516, 193);
            this.nudHours.Maximum = new decimal(new int[] {
            23,
            0,
            0,
            0});
            this.nudHours.Name = "nudHours";
            this.nudHours.Size = new System.Drawing.Size(120, 26);
            this.nudHours.TabIndex = 6;
            // 
            // nudMinutes
            // 
            this.nudMinutes.Location = new System.Drawing.Point(666, 193);
            this.nudMinutes.Maximum = new decimal(new int[] {
            59,
            0,
            0,
            0});
            this.nudMinutes.Name = "nudMinutes";
            this.nudMinutes.Size = new System.Drawing.Size(120, 26);
            this.nudMinutes.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(46, 150);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(43, 20);
            this.label1.TabIndex = 8;
            this.label1.Text = "Year";
            // 
            // nudYear
            // 
            this.nudYear.Location = new System.Drawing.Point(50, 189);
            this.nudYear.Maximum = new decimal(new int[] {
            2100,
            0,
            0,
            0});
            this.nudYear.Minimum = new decimal(new int[] {
            2000,
            0,
            0,
            0});
            this.nudYear.Name = "nudYear";
            this.nudYear.Size = new System.Drawing.Size(120, 26);
            this.nudYear.TabIndex = 9;
            this.nudYear.Value = new decimal(new int[] {
            2015,
            0,
            0,
            0});
            // 
            // nudMonth
            // 
            this.nudMonth.Location = new System.Drawing.Point(195, 193);
            this.nudMonth.Maximum = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.nudMonth.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudMonth.Name = "nudMonth";
            this.nudMonth.Size = new System.Drawing.Size(120, 26);
            this.nudMonth.TabIndex = 10;
            this.nudMonth.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(191, 150);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 20);
            this.label2.TabIndex = 11;
            this.label2.Text = "Month";
            // 
            // nudDay
            // 
            this.nudDay.Location = new System.Drawing.Point(341, 193);
            this.nudDay.Maximum = new decimal(new int[] {
            31,
            0,
            0,
            0});
            this.nudDay.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudDay.Name = "nudDay";
            this.nudDay.Size = new System.Drawing.Size(120, 26);
            this.nudDay.TabIndex = 12;
            this.nudDay.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(337, 150);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(37, 20);
            this.label3.TabIndex = 13;
            this.label3.Text = "Day";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(976, 769);
            this.Controls.Add(this.tabControl1);
            this.Name = "MainForm";
            this.Text = "Media Manager";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudHours)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinutes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMonth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDay)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnSelectFolderSrc;
        private System.Windows.Forms.TextBox txtSrcFolder;
        private System.Windows.Forms.Button btnClasify;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.TextBox txtDestFolder;
        private System.Windows.Forms.Button btnSelectFolderDest;
        private System.Windows.Forms.CheckBox chkRename;
        private System.Windows.Forms.CheckBox chkCopyFiles;
        private System.ComponentModel.BackgroundWorker myBGWorker;
        private System.Windows.Forms.ProgressBar myProgressBar;
        private System.Windows.Forms.ComboBox cbExtension;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.NumericUpDown nudMinutes;
        private System.Windows.Forms.NumericUpDown nudHours;
        private System.Windows.Forms.Button btnAdjustTime;
        private System.Windows.Forms.TextBox txtSrcmages;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudDay;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudMonth;
        private System.Windows.Forms.NumericUpDown nudYear;
        private System.Windows.Forms.Label label1;
    }
}

