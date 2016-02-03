namespace MediaManager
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
            this.btnStart = new System.Windows.Forms.Button();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.txtDestFolder = new System.Windows.Forms.TextBox();
            this.btnSelectFolderDest = new System.Windows.Forms.Button();
            this.chkRename = new System.Windows.Forms.CheckBox();
            this.chkCopyFiles = new System.Windows.Forms.CheckBox();
            this.backGroundWorkerFileProcessing = new System.ComponentModel.BackgroundWorker();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.chkFoldersYearMonth = new System.Windows.Forms.CheckBox();
            this.chkIncludeSubdirectories = new System.Windows.Forms.CheckBox();
            this.tabExifDateChange = new System.Windows.Forms.TabPage();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.gbDesiredDate = new System.Windows.Forms.GroupBox();
            this.nudYear = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.nudHours = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.nudMinutes = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.nudDay = new System.Windows.Forms.NumericUpDown();
            this.nudMonth = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.btnAdjustTime = new System.Windows.Forms.Button();
            this.tabDupFinder = new System.Windows.Forms.TabPage();
            this.btnDeleteDups = new System.Windows.Forms.Button();
            this.tvDups = new System.Windows.Forms.TreeView();
            this.btnFindDuplicates = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.rdbVideos = new System.Windows.Forms.RadioButton();
            this.rdbPictures = new System.Windows.Forms.RadioButton();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuStrip2 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.languageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.englishToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.espaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.backGroundWDupFiles = new System.ComponentModel.BackgroundWorker();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabExifDateChange.SuspendLayout();
            this.gbDesiredDate.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHours)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinutes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMonth)).BeginInit();
            this.tabDupFinder.SuspendLayout();
            this.panel1.SuspendLayout();
            this.menuStrip2.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnSelectFolderSrc
            // 
            this.btnSelectFolderSrc.Location = new System.Drawing.Point(368, 4);
            this.btnSelectFolderSrc.Margin = new System.Windows.Forms.Padding(2);
            this.btnSelectFolderSrc.Name = "btnSelectFolderSrc";
            this.btnSelectFolderSrc.Size = new System.Drawing.Size(181, 27);
            this.btnSelectFolderSrc.TabIndex = 0;
            this.btnSelectFolderSrc.Text = "Select Source Folder...";
            this.btnSelectFolderSrc.UseVisualStyleBackColor = true;
            this.btnSelectFolderSrc.Click += new System.EventHandler(this.btnSelectFolder_Click);
            // 
            // txtSrcFolder
            // 
            this.txtSrcFolder.Location = new System.Drawing.Point(4, 8);
            this.txtSrcFolder.Margin = new System.Windows.Forms.Padding(2);
            this.txtSrcFolder.Name = "txtSrcFolder";
            this.txtSrcFolder.Size = new System.Drawing.Size(361, 20);
            this.txtSrcFolder.TabIndex = 1;
            this.txtSrcFolder.Text = "C:\\Users\\rjs\\Desktop\\Focus";
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(13, 159);
            this.btnStart.Margin = new System.Windows.Forms.Padding(2);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(113, 25);
            this.btnStart.TabIndex = 2;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // txtDestFolder
            // 
            this.txtDestFolder.Location = new System.Drawing.Point(13, 16);
            this.txtDestFolder.Margin = new System.Windows.Forms.Padding(2);
            this.txtDestFolder.Name = "txtDestFolder";
            this.txtDestFolder.Size = new System.Drawing.Size(361, 20);
            this.txtDestFolder.TabIndex = 4;
            this.txtDestFolder.Text = "\\\\DISKSTATION\\oneDrive\\temp";
            // 
            // btnSelectFolderDest
            // 
            this.btnSelectFolderDest.Location = new System.Drawing.Point(377, 11);
            this.btnSelectFolderDest.Margin = new System.Windows.Forms.Padding(2);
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
            this.chkRename.Checked = true;
            this.chkRename.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkRename.Location = new System.Drawing.Point(13, 67);
            this.chkRename.Margin = new System.Windows.Forms.Padding(2);
            this.chkRename.Name = "chkRename";
            this.chkRename.Size = new System.Drawing.Size(156, 17);
            this.chkRename.TabIndex = 6;
            this.chkRename.Text = "Rename Files with date info";
            this.chkRename.UseVisualStyleBackColor = true;
            // 
            // chkCopyFiles
            // 
            this.chkCopyFiles.AutoSize = true;
            this.chkCopyFiles.Location = new System.Drawing.Point(13, 88);
            this.chkCopyFiles.Margin = new System.Windows.Forms.Padding(2);
            this.chkCopyFiles.Name = "chkCopyFiles";
            this.chkCopyFiles.Size = new System.Drawing.Size(267, 17);
            this.chkCopyFiles.TabIndex = 7;
            this.chkCopyFiles.Text = "Copy Files (a new copy of each file will be created))";
            this.chkCopyFiles.UseVisualStyleBackColor = true;
            // 
            // backGroundWorkerFileProcessing
            // 
            this.backGroundWorkerFileProcessing.WorkerReportsProgress = true;
            this.backGroundWorkerFileProcessing.DoWork += new System.ComponentModel.DoWorkEventHandler(this.myBGWorker_DoWork);
            this.backGroundWorkerFileProcessing.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.myBGWorker_ProgressChanged);
            this.backGroundWorkerFileProcessing.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.myBGWorker_RunWorkerCompleted);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabExifDateChange);
            this.tabControl1.Controls.Add(this.tabDupFinder);
            this.tabControl1.Location = new System.Drawing.Point(8, 68);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(635, 424);
            this.tabControl1.TabIndex = 10;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.rdbVideos);
            this.tabPage1.Controls.Add(this.chkFoldersYearMonth);
            this.tabPage1.Controls.Add(this.rdbPictures);
            this.tabPage1.Controls.Add(this.chkIncludeSubdirectories);
            this.tabPage1.Controls.Add(this.btnStart);
            this.tabPage1.Controls.Add(this.chkCopyFiles);
            this.tabPage1.Controls.Add(this.btnSelectFolderDest);
            this.tabPage1.Controls.Add(this.chkRename);
            this.tabPage1.Controls.Add(this.txtDestFolder);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(2);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(2);
            this.tabPage1.Size = new System.Drawing.Size(627, 398);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Media Manager";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // chkFoldersYearMonth
            // 
            this.chkFoldersYearMonth.AutoSize = true;
            this.chkFoldersYearMonth.Checked = true;
            this.chkFoldersYearMonth.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkFoldersYearMonth.Location = new System.Drawing.Point(13, 130);
            this.chkFoldersYearMonth.Margin = new System.Windows.Forms.Padding(2);
            this.chkFoldersYearMonth.Name = "chkFoldersYearMonth";
            this.chkFoldersYearMonth.Size = new System.Drawing.Size(219, 17);
            this.chkFoldersYearMonth.TabIndex = 11;
            this.chkFoldersYearMonth.Text = "Put the files in folders by Year and Month";
            this.chkFoldersYearMonth.UseVisualStyleBackColor = true;
            // 
            // chkIncludeSubdirectories
            // 
            this.chkIncludeSubdirectories.AutoSize = true;
            this.chkIncludeSubdirectories.Checked = true;
            this.chkIncludeSubdirectories.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkIncludeSubdirectories.Location = new System.Drawing.Point(13, 109);
            this.chkIncludeSubdirectories.Margin = new System.Windows.Forms.Padding(2);
            this.chkIncludeSubdirectories.Name = "chkIncludeSubdirectories";
            this.chkIncludeSubdirectories.Size = new System.Drawing.Size(302, 17);
            this.chkIncludeSubdirectories.TabIndex = 10;
            this.chkIncludeSubdirectories.Text = "Include Subdirectories when searching in the source folder";
            this.chkIncludeSubdirectories.UseVisualStyleBackColor = true;
            // 
            // tabExifDateChange
            // 
            this.tabExifDateChange.Controls.Add(this.textBox1);
            this.tabExifDateChange.Controls.Add(this.gbDesiredDate);
            this.tabExifDateChange.Controls.Add(this.btnAdjustTime);
            this.tabExifDateChange.Location = new System.Drawing.Point(4, 22);
            this.tabExifDateChange.Margin = new System.Windows.Forms.Padding(2);
            this.tabExifDateChange.Name = "tabExifDateChange";
            this.tabExifDateChange.Padding = new System.Windows.Forms.Padding(2);
            this.tabExifDateChange.Size = new System.Drawing.Size(627, 398);
            this.tabExifDateChange.TabIndex = 1;
            this.tabExifDateChange.Text = "Exif Date Edition";
            this.tabExifDateChange.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            this.textBox1.Enabled = false;
            this.textBox1.Location = new System.Drawing.Point(215, 17);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(395, 169);
            this.textBox1.TabIndex = 17;
            // 
            // gbDesiredDate
            // 
            this.gbDesiredDate.Controls.Add(this.nudYear);
            this.gbDesiredDate.Controls.Add(this.label5);
            this.gbDesiredDate.Controls.Add(this.nudHours);
            this.gbDesiredDate.Controls.Add(this.label4);
            this.gbDesiredDate.Controls.Add(this.nudMinutes);
            this.gbDesiredDate.Controls.Add(this.label3);
            this.gbDesiredDate.Controls.Add(this.label1);
            this.gbDesiredDate.Controls.Add(this.nudDay);
            this.gbDesiredDate.Controls.Add(this.nudMonth);
            this.gbDesiredDate.Controls.Add(this.label2);
            this.gbDesiredDate.Location = new System.Drawing.Point(13, 16);
            this.gbDesiredDate.Name = "gbDesiredDate";
            this.gbDesiredDate.Size = new System.Drawing.Size(175, 170);
            this.gbDesiredDate.TabIndex = 16;
            this.gbDesiredDate.TabStop = false;
            this.gbDesiredDate.Text = "Desired Date";
            // 
            // nudYear
            // 
            this.nudYear.Location = new System.Drawing.Point(57, 29);
            this.nudYear.Margin = new System.Windows.Forms.Padding(2);
            this.nudYear.Maximum = new decimal(new int[] {
            2500,
            0,
            0,
            0});
            this.nudYear.Minimum = new decimal(new int[] {
            1900,
            0,
            0,
            0});
            this.nudYear.Name = "nudYear";
            this.nudYear.Size = new System.Drawing.Size(80, 20);
            this.nudYear.TabIndex = 9;
            this.nudYear.Value = new decimal(new int[] {
            2016,
            0,
            0,
            0});
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(15, 127);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(39, 13);
            this.label5.TabIndex = 15;
            this.label5.Text = "Minute";
            // 
            // nudHours
            // 
            this.nudHours.Location = new System.Drawing.Point(57, 101);
            this.nudHours.Margin = new System.Windows.Forms.Padding(2);
            this.nudHours.Maximum = new decimal(new int[] {
            23,
            0,
            0,
            0});
            this.nudHours.Name = "nudHours";
            this.nudHours.Size = new System.Drawing.Size(80, 20);
            this.nudHours.TabIndex = 6;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(24, 103);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(30, 13);
            this.label4.TabIndex = 14;
            this.label4.Text = "Hour";
            // 
            // nudMinutes
            // 
            this.nudMinutes.Location = new System.Drawing.Point(57, 125);
            this.nudMinutes.Margin = new System.Windows.Forms.Padding(2);
            this.nudMinutes.Maximum = new decimal(new int[] {
            59,
            0,
            0,
            0});
            this.nudMinutes.Name = "nudMinutes";
            this.nudMinutes.Size = new System.Drawing.Size(80, 20);
            this.nudMinutes.TabIndex = 7;
            this.nudMinutes.ValueChanged += new System.EventHandler(this.nudMinutes_ValueChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(24, 79);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(26, 13);
            this.label3.TabIndex = 13;
            this.label3.Text = "Day";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(21, 31);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(29, 13);
            this.label1.TabIndex = 8;
            this.label1.Text = "Year";
            // 
            // nudDay
            // 
            this.nudDay.Location = new System.Drawing.Point(57, 77);
            this.nudDay.Margin = new System.Windows.Forms.Padding(2);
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
            // nudMonth
            // 
            this.nudMonth.Location = new System.Drawing.Point(57, 53);
            this.nudMonth.Margin = new System.Windows.Forms.Padding(2);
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
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(17, 55);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 13);
            this.label2.TabIndex = 11;
            this.label2.Text = "Month";
            // 
            // btnAdjustTime
            // 
            this.btnAdjustTime.Location = new System.Drawing.Point(13, 191);
            this.btnAdjustTime.Margin = new System.Windows.Forms.Padding(2);
            this.btnAdjustTime.Name = "btnAdjustTime";
            this.btnAdjustTime.Size = new System.Drawing.Size(113, 25);
            this.btnAdjustTime.TabIndex = 4;
            this.btnAdjustTime.Text = "Adjust DateTime";
            this.btnAdjustTime.UseVisualStyleBackColor = true;
            this.btnAdjustTime.Click += new System.EventHandler(this.btnAdjustTime_Click);
            // 
            // tabDupFinder
            // 
            this.tabDupFinder.Controls.Add(this.btnDeleteDups);
            this.tabDupFinder.Controls.Add(this.tvDups);
            this.tabDupFinder.Controls.Add(this.btnFindDuplicates);
            this.tabDupFinder.Location = new System.Drawing.Point(4, 22);
            this.tabDupFinder.Name = "tabDupFinder";
            this.tabDupFinder.Padding = new System.Windows.Forms.Padding(3);
            this.tabDupFinder.Size = new System.Drawing.Size(627, 398);
            this.tabDupFinder.TabIndex = 2;
            this.tabDupFinder.Text = "Duplicate Finder";
            this.tabDupFinder.UseVisualStyleBackColor = true;
            // 
            // btnDeleteDups
            // 
            this.btnDeleteDups.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnDeleteDups.Location = new System.Drawing.Point(13, 349);
            this.btnDeleteDups.Margin = new System.Windows.Forms.Padding(2);
            this.btnDeleteDups.Name = "btnDeleteDups";
            this.btnDeleteDups.Size = new System.Drawing.Size(162, 25);
            this.btnDeleteDups.TabIndex = 8;
            this.btnDeleteDups.Text = "Delete Selected Files";
            this.btnDeleteDups.UseVisualStyleBackColor = true;
            this.btnDeleteDups.Click += new System.EventHandler(this.btnDeleteDups_Click);
            // 
            // tvDups
            // 
            this.tvDups.CheckBoxes = true;
            this.tvDups.Location = new System.Drawing.Point(13, 54);
            this.tvDups.Name = "tvDups";
            this.tvDups.Size = new System.Drawing.Size(546, 290);
            this.tvDups.TabIndex = 7;
            this.tvDups.AfterCheck += new System.Windows.Forms.TreeViewEventHandler(this.tvDups_AfterCheck);
            // 
            // btnFindDuplicates
            // 
            this.btnFindDuplicates.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnFindDuplicates.Location = new System.Drawing.Point(13, 24);
            this.btnFindDuplicates.Margin = new System.Windows.Forms.Padding(2);
            this.btnFindDuplicates.Name = "btnFindDuplicates";
            this.btnFindDuplicates.Size = new System.Drawing.Size(113, 25);
            this.btnFindDuplicates.TabIndex = 5;
            this.btnFindDuplicates.Text = "Find Duplicates";
            this.btnFindDuplicates.UseVisualStyleBackColor = true;
            this.btnFindDuplicates.Click += new System.EventHandler(this.btnFindDuplicates_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.txtSrcFolder);
            this.panel1.Controls.Add(this.btnSelectFolderSrc);
            this.panel1.Location = new System.Drawing.Point(8, 24);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(635, 39);
            this.panel1.TabIndex = 11;
            // 
            // rdbVideos
            // 
            this.rdbVideos.AutoSize = true;
            this.rdbVideos.Location = new System.Drawing.Point(82, 41);
            this.rdbVideos.Name = "rdbVideos";
            this.rdbVideos.Size = new System.Drawing.Size(57, 17);
            this.rdbVideos.TabIndex = 3;
            this.rdbVideos.Text = "Videos";
            this.rdbVideos.UseVisualStyleBackColor = true;
            // 
            // rdbPictures
            // 
            this.rdbPictures.AutoSize = true;
            this.rdbPictures.Checked = true;
            this.rdbPictures.Location = new System.Drawing.Point(13, 41);
            this.rdbPictures.Name = "rdbPictures";
            this.rdbPictures.Size = new System.Drawing.Size(63, 17);
            this.rdbPictures.TabIndex = 2;
            this.rdbPictures.TabStop = true;
            this.rdbPictures.Text = "Pictures";
            this.rdbPictures.UseVisualStyleBackColor = true;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Location = new System.Drawing.Point(0, 24);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(651, 24);
            this.menuStrip1.TabIndex = 12;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuStrip2
            // 
            this.menuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem});
            this.menuStrip2.Location = new System.Drawing.Point(0, 0);
            this.menuStrip2.Name = "menuStrip2";
            this.menuStrip2.Size = new System.Drawing.Size(651, 24);
            this.menuStrip2.TabIndex = 13;
            this.menuStrip2.Text = "menuStrip2";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.languageToolStripMenuItem,
            this.aboutToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(50, 20);
            this.fileToolStripMenuItem.Text = "Menu";
            // 
            // languageToolStripMenuItem
            // 
            this.languageToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.englishToolStripMenuItem,
            this.espaToolStripMenuItem});
            this.languageToolStripMenuItem.Name = "languageToolStripMenuItem";
            this.languageToolStripMenuItem.Size = new System.Drawing.Size(126, 22);
            this.languageToolStripMenuItem.Text = "Language";
            // 
            // englishToolStripMenuItem
            // 
            this.englishToolStripMenuItem.Name = "englishToolStripMenuItem";
            this.englishToolStripMenuItem.Size = new System.Drawing.Size(115, 22);
            this.englishToolStripMenuItem.Text = "English";
            // 
            // espaToolStripMenuItem
            // 
            this.espaToolStripMenuItem.Name = "espaToolStripMenuItem";
            this.espaToolStripMenuItem.Size = new System.Drawing.Size(115, 22);
            this.espaToolStripMenuItem.Text = "Español";
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(126, 22);
            this.aboutToolStripMenuItem.Text = "About";
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(126, 22);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
            // 
            // backGroundWDupFiles
            // 
            this.backGroundWDupFiles.WorkerReportsProgress = true;
            this.backGroundWDupFiles.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backGroundWDupFiles_DoWork);
            this.backGroundWDupFiles.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.backGroundWDupFiles_ProgressChanged);
            this.backGroundWDupFiles.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backGroundWDupFiles_RunWorkerCompleted);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(651, 500);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.menuStrip2);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "MainForm";
            this.Text = "Media Manager";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabExifDateChange.ResumeLayout(false);
            this.tabExifDateChange.PerformLayout();
            this.gbDesiredDate.ResumeLayout(false);
            this.gbDesiredDate.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHours)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinutes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMonth)).EndInit();
            this.tabDupFinder.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.menuStrip2.ResumeLayout(false);
            this.menuStrip2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSelectFolderSrc;
        private System.Windows.Forms.TextBox txtSrcFolder;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.TextBox txtDestFolder;
        private System.Windows.Forms.Button btnSelectFolderDest;
        private System.Windows.Forms.CheckBox chkRename;
        private System.Windows.Forms.CheckBox chkCopyFiles;
        private System.ComponentModel.BackgroundWorker backGroundWorkerFileProcessing;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabExifDateChange;
        private System.Windows.Forms.NumericUpDown nudMinutes;
        private System.Windows.Forms.NumericUpDown nudHours;
        private System.Windows.Forms.Button btnAdjustTime;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudDay;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudMonth;
        private System.Windows.Forms.NumericUpDown nudYear;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox chkIncludeSubdirectories;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.CheckBox chkFoldersYearMonth;
        private System.Windows.Forms.RadioButton rdbVideos;
        private System.Windows.Forms.RadioButton rdbPictures;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox gbDesiredDate;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.MenuStrip menuStrip2;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem languageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem englishToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem espaToolStripMenuItem;
        private System.Windows.Forms.TabPage tabDupFinder;
        private System.Windows.Forms.Button btnFindDuplicates;
        private System.Windows.Forms.TreeView tvDups;
        private System.Windows.Forms.Button btnDeleteDups;
        private System.ComponentModel.BackgroundWorker backGroundWDupFiles;
    }
}

