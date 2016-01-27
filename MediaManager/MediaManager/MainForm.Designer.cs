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
            this.label3 = new System.Windows.Forms.Label();
            this.nudDay = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.nudMonth = new System.Windows.Forms.NumericUpDown();
            this.nudYear = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.nudMinutes = new System.Windows.Forms.NumericUpDown();
            this.nudHours = new System.Windows.Forms.NumericUpDown();
            this.btnAdjustTime = new System.Windows.Forms.Button();
            this.txtSrcmages = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.chkIncludeSubdirectories = new System.Windows.Forms.CheckBox();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMonth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinutes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHours)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSelectFolderSrc
            // 
            this.btnSelectFolderSrc.Location = new System.Drawing.Point(385, 9);
            this.btnSelectFolderSrc.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnSelectFolderSrc.Name = "btnSelectFolderSrc";
            this.btnSelectFolderSrc.Size = new System.Drawing.Size(181, 27);
            this.btnSelectFolderSrc.TabIndex = 0;
            this.btnSelectFolderSrc.Text = "Select Source Folder...";
            this.btnSelectFolderSrc.UseVisualStyleBackColor = true;
            this.btnSelectFolderSrc.Click += new System.EventHandler(this.btnSelectFolder_Click);
            // 
            // txtSrcFolder
            // 
            this.txtSrcFolder.Location = new System.Drawing.Point(21, 13);
            this.txtSrcFolder.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtSrcFolder.Name = "txtSrcFolder";
            this.txtSrcFolder.Size = new System.Drawing.Size(361, 20);
            this.txtSrcFolder.TabIndex = 1;
            this.txtSrcFolder.Text = "\\\\DISKSTATION\\oneDrive\\Backup\\Imágenes\\Álbum de cámara";
            // 
            // btnClasify
            // 
            this.btnClasify.Location = new System.Drawing.Point(21, 125);
            this.btnClasify.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnClasify.Name = "btnClasify";
            this.btnClasify.Size = new System.Drawing.Size(113, 25);
            this.btnClasify.TabIndex = 2;
            this.btnClasify.Text = "GO";
            this.btnClasify.UseVisualStyleBackColor = true;
            this.btnClasify.Click += new System.EventHandler(this.btnClasify_Click);
            // 
            // txtDestFolder
            // 
            this.txtDestFolder.Location = new System.Drawing.Point(21, 57);
            this.txtDestFolder.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtDestFolder.Name = "txtDestFolder";
            this.txtDestFolder.Size = new System.Drawing.Size(361, 20);
            this.txtDestFolder.TabIndex = 4;
            this.txtDestFolder.Text = "\\\\DISKSTATION\\oneDrive\\temp";
            // 
            // btnSelectFolderDest
            // 
            this.btnSelectFolderDest.Location = new System.Drawing.Point(385, 52);
            this.btnSelectFolderDest.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnSelectFolderDest.Name = "btnSelectFolderDest";
            this.btnSelectFolderDest.Size = new System.Drawing.Size(181, 27);
            this.btnSelectFolderDest.TabIndex = 3;
            this.btnSelectFolderDest.Text = "Select Destination Folder...";
            this.btnSelectFolderDest.UseVisualStyleBackColor = true;
            this.btnSelectFolderDest.Click += new System.EventHandler(this.button1_Click);
            // 
            // chkRename
            // 
            this.chkRename.AutoSize = true;
            this.chkRename.Location = new System.Drawing.Point(143, 97);
            this.chkRename.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.chkRename.Name = "chkRename";
            this.chkRename.Size = new System.Drawing.Size(156, 17);
            this.chkRename.TabIndex = 6;
            this.chkRename.Text = "Rename Files with date info";
            this.chkRename.UseVisualStyleBackColor = true;
            // 
            // chkCopyFiles
            // 
            this.chkCopyFiles.AutoSize = true;
            this.chkCopyFiles.Location = new System.Drawing.Point(318, 97);
            this.chkCopyFiles.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.chkCopyFiles.Name = "chkCopyFiles";
            this.chkCopyFiles.Size = new System.Drawing.Size(74, 17);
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
            this.myProgressBar.Location = new System.Drawing.Point(21, 172);
            this.myProgressBar.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.myProgressBar.Name = "myProgressBar";
            this.myProgressBar.Size = new System.Drawing.Size(553, 42);
            this.myProgressBar.TabIndex = 8;
            // 
            // cbExtension
            // 
            this.cbExtension.FormattingEnabled = true;
            this.cbExtension.Items.AddRange(new object[] {
            "jpg",
            "mov"});
            this.cbExtension.Location = new System.Drawing.Point(21, 94);
            this.cbExtension.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cbExtension.Name = "cbExtension";
            this.cbExtension.Size = new System.Drawing.Size(82, 21);
            this.cbExtension.TabIndex = 9;
            this.cbExtension.Text = "jpg";
            this.cbExtension.SelectedIndexChanged += new System.EventHandler(this.cbExtension_SelectedIndexChanged);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(8, 8);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(635, 484);
            this.tabControl1.TabIndex = 10;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.chkIncludeSubdirectories);
            this.tabPage1.Controls.Add(this.txtSrcFolder);
            this.tabPage1.Controls.Add(this.myProgressBar);
            this.tabPage1.Controls.Add(this.cbExtension);
            this.tabPage1.Controls.Add(this.btnSelectFolderSrc);
            this.tabPage1.Controls.Add(this.btnClasify);
            this.tabPage1.Controls.Add(this.chkCopyFiles);
            this.tabPage1.Controls.Add(this.btnSelectFolderDest);
            this.tabPage1.Controls.Add(this.chkRename);
            this.tabPage1.Controls.Add(this.txtDestFolder);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabPage1.Size = new System.Drawing.Size(627, 458);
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
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tabPage2.Size = new System.Drawing.Size(627, 458);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "tabPage2";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(225, 97);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(26, 13);
            this.label3.TabIndex = 13;
            this.label3.Text = "Day";
            // 
            // nudDay
            // 
            this.nudDay.Location = new System.Drawing.Point(227, 125);
            this.nudDay.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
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
            this.nudDay.Size = new System.Drawing.Size(80, 20);
            this.nudDay.TabIndex = 12;
            this.nudDay.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(127, 97);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 13);
            this.label2.TabIndex = 11;
            this.label2.Text = "Month";
            // 
            // nudMonth
            // 
            this.nudMonth.Location = new System.Drawing.Point(130, 125);
            this.nudMonth.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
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
            this.nudMonth.Size = new System.Drawing.Size(80, 20);
            this.nudMonth.TabIndex = 10;
            this.nudMonth.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // nudYear
            // 
            this.nudYear.Location = new System.Drawing.Point(33, 123);
            this.nudYear.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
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
            this.nudYear.Size = new System.Drawing.Size(80, 20);
            this.nudYear.TabIndex = 9;
            this.nudYear.Value = new decimal(new int[] {
            2015,
            0,
            0,
            0});
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(31, 97);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(29, 13);
            this.label1.TabIndex = 8;
            this.label1.Text = "Year";
            // 
            // nudMinutes
            // 
            this.nudMinutes.Location = new System.Drawing.Point(444, 125);
            this.nudMinutes.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.nudMinutes.Maximum = new decimal(new int[] {
            59,
            0,
            0,
            0});
            this.nudMinutes.Name = "nudMinutes";
            this.nudMinutes.Size = new System.Drawing.Size(80, 20);
            this.nudMinutes.TabIndex = 7;
            // 
            // nudHours
            // 
            this.nudHours.Location = new System.Drawing.Point(344, 125);
            this.nudHours.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.nudHours.Maximum = new decimal(new int[] {
            23,
            0,
            0,
            0});
            this.nudHours.Name = "nudHours";
            this.nudHours.Size = new System.Drawing.Size(80, 20);
            this.nudHours.TabIndex = 6;
            // 
            // btnAdjustTime
            // 
            this.btnAdjustTime.Location = new System.Drawing.Point(451, 60);
            this.btnAdjustTime.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnAdjustTime.Name = "btnAdjustTime";
            this.btnAdjustTime.Size = new System.Drawing.Size(113, 25);
            this.btnAdjustTime.TabIndex = 4;
            this.btnAdjustTime.Text = "GO";
            this.btnAdjustTime.UseVisualStyleBackColor = true;
            this.btnAdjustTime.Click += new System.EventHandler(this.btnAdjustTime_Click);
            // 
            // txtSrcmages
            // 
            this.txtSrcmages.Location = new System.Drawing.Point(19, 16);
            this.txtSrcmages.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtSrcmages.Name = "txtSrcmages";
            this.txtSrcmages.Size = new System.Drawing.Size(361, 20);
            this.txtSrcmages.TabIndex = 3;
            this.txtSrcmages.Text = "C:\\Users\\Rodrigo\\Desktop\\Bautizo Bosco";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(383, 12);
            this.button1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(181, 27);
            this.button1.TabIndex = 2;
            this.button1.Text = "Select Source Folder...";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // chkIncludeSubdirectories
            // 
            this.chkIncludeSubdirectories.AutoSize = true;
            this.chkIncludeSubdirectories.Checked = true;
            this.chkIncludeSubdirectories.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkIncludeSubdirectories.Location = new System.Drawing.Point(396, 98);
            this.chkIncludeSubdirectories.Margin = new System.Windows.Forms.Padding(2);
            this.chkIncludeSubdirectories.Name = "chkIncludeSubdirectories";
            this.chkIncludeSubdirectories.Size = new System.Drawing.Size(131, 17);
            this.chkIncludeSubdirectories.TabIndex = 10;
            this.chkIncludeSubdirectories.Text = "Include Subdirectories";
            this.chkIncludeSubdirectories.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(651, 500);
            this.Controls.Add(this.tabControl1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "MainForm";
            this.Text = "Media Manager";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMonth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinutes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHours)).EndInit();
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
        private System.Windows.Forms.CheckBox chkIncludeSubdirectories;
    }
}

