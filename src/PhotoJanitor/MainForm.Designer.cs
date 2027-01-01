namespace PhotoJanitor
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.btnSelectFolderSrc = new System.Windows.Forms.Button();
            this.cmbSrcFolder = new System.Windows.Forms.ComboBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.cmbDestFolder = new System.Windows.Forms.ComboBox();
            this.btnSelectFolderDest = new System.Windows.Forms.Button();
            this.chkRename = new System.Windows.Forms.CheckBox();
            this.chkCopyFiles = new System.Windows.Forms.CheckBox();
            this.backGroundWorkerFileProcessing = new System.ComponentModel.BackgroundWorker();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabSortRenaming = new System.Windows.Forms.TabPage();
            this.rdbVideos = new System.Windows.Forms.RadioButton();
            this.chkFoldersYearMonth = new System.Windows.Forms.CheckBox();
            this.rdbPictures = new System.Windows.Forms.RadioButton();
            this.chkIncludeSubdirectories = new System.Windows.Forms.CheckBox();
            this.tabExifDateChange = new System.Windows.Forms.TabPage();
            this.btnLoadExif = new System.Windows.Forms.Button();
            this.chkExifSubdirs = new System.Windows.Forms.CheckBox();
            this.lvExif = new System.Windows.Forms.ListView();
            this.splitExif = new System.Windows.Forms.SplitContainer();
            this.previewExif = new PhotoJanitor.PreviewPanel();
            this.colExifFile = new System.Windows.Forms.ColumnHeader();
            this.colExifDate = new System.Windows.Forms.ColumnHeader();
            this.colExifNewDate = new System.Windows.Forms.ColumnHeader();
            this.colExifLocation = new System.Windows.Forms.ColumnHeader();
            this.gbExifDate = new System.Windows.Forms.GroupBox();
            this.lblExifReference = new System.Windows.Forms.Label();
            this.lblExifCorrectDate = new System.Windows.Forms.Label();
            this.dtpExifCorrectDate = new System.Windows.Forms.DateTimePicker();
            this.lblExifOffset = new System.Windows.Forms.Label();
            this.btnExifApplyDate = new System.Windows.Forms.Button();
            this.btnExifDateFromName = new System.Windows.Forms.Button();
            this.gbExifLocation = new System.Windows.Forms.GroupBox();
            this.lblExifCoordinates = new System.Windows.Forms.Label();
            this.txtExifCoordinates = new System.Windows.Forms.TextBox();
            this.btnExifShowMap = new System.Windows.Forms.Button();
            this.chkExifOverwriteLocation = new System.Windows.Forms.CheckBox();
            this.btnExifApplyLocation = new System.Windows.Forms.Button();
            this.lblExifLocationSource = new System.Windows.Forms.Label();
            this.btnExifLocationFromPhoto = new System.Windows.Forms.Button();
            this.lblExifFavorites = new System.Windows.Forms.Label();
            this.cmbExifFavorites = new System.Windows.Forms.ComboBox();
            this.btnExifSaveFavorite = new System.Windows.Forms.Button();
            this.btnExifDeleteFavorite = new System.Windows.Forms.Button();
            this.backGroundWExifLoad = new System.ComponentModel.BackgroundWorker();
            this.backGroundWExifApply = new System.ComponentModel.BackgroundWorker();
            this.tabDupFinder = new System.Windows.Forms.TabPage();
            this.btnSelectAll = new System.Windows.Forms.Button();
            this.lblDupFileType = new System.Windows.Forms.Label();
            this.cmbDupFileType = new System.Windows.Forms.ComboBox();
            this.btnDeleteDups = new System.Windows.Forms.Button();
            this.tvDups = new System.Windows.Forms.TreeView();
            this.btnFindDuplicates = new System.Windows.Forms.Button();
            this.chkDupSubdirs = new System.Windows.Forms.CheckBox();
            this.lblDupKeep = new System.Windows.Forms.Label();
            this.cmbDupKeep = new System.Windows.Forms.ComboBox();
            this.txtDupKeepFolder = new System.Windows.Forms.TextBox();
            this.btnDupKeepFolder = new System.Windows.Forms.Button();
            this.splitDups = new System.Windows.Forms.SplitContainer();
            this.btnDupUncheckAll = new System.Windows.Forms.Button();
            this.lblDupSummary = new System.Windows.Forms.Label();
            this.previewDup = new PhotoJanitor.PreviewPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.menuStrip2 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.languageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.englishToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.espaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.backGroundWDupFiles = new System.ComponentModel.BackgroundWorker();
            this.backGroundWDeleteDups = new System.ComponentModel.BackgroundWorker();
            this.opFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.chkSeparateScreenshots = new System.Windows.Forms.CheckBox();
            this.tabScreenshots = new System.Windows.Forms.TabPage();
            this.lblScreenshotsFolder = new System.Windows.Forms.Label();
            this.txtScreenshotsFolder = new System.Windows.Forms.TextBox();
            this.btnSelectScreenshotsFolder = new System.Windows.Forms.Button();
            this.chkScreenshotsSubdirs = new System.Windows.Forms.CheckBox();
            this.btnFindScreenshots = new System.Windows.Forms.Button();
            this.lvScreenshots = new System.Windows.Forms.ListView();
            this.splitScreenshots = new System.Windows.Forms.SplitContainer();
            this.previewScreenshot = new PhotoJanitor.PreviewPanel();
            this.colScreenshotFile = new System.Windows.Forms.ColumnHeader();
            this.colScreenshotReason = new System.Windows.Forms.ColumnHeader();
            this.colScreenshotLocation = new System.Windows.Forms.ColumnHeader();
            this.btnMoveScreenshots = new System.Windows.Forms.Button();
            this.backGroundWScreenshots = new System.ComponentModel.BackgroundWorker();
            this.backGroundWMoveScreenshots = new System.ComponentModel.BackgroundWorker();
            this.btnScreenshotsCheckAll = new System.Windows.Forms.Button();
            this.btnScreenshotsUncheckAll = new System.Windows.Forms.Button();
            this.btnExifCheckAll = new System.Windows.Forms.Button();
            this.btnExifUncheckAll = new System.Windows.Forms.Button();
            this.cmbExifFilter = new System.Windows.Forms.ComboBox();
            this.lblExifCount = new System.Windows.Forms.Label();
            this.lblScreenshotsCount = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabSortRenaming.SuspendLayout();
            this.tabExifDateChange.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitExif)).BeginInit();
            this.splitExif.Panel1.SuspendLayout();
            this.splitExif.Panel2.SuspendLayout();
            this.splitExif.SuspendLayout();
            this.gbExifDate.SuspendLayout();
            this.gbExifLocation.SuspendLayout();
            this.tabDupFinder.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitDups)).BeginInit();
            this.splitDups.Panel1.SuspendLayout();
            this.splitDups.Panel2.SuspendLayout();
            this.splitDups.SuspendLayout();
            this.panel1.SuspendLayout();
            this.menuStrip2.SuspendLayout();
            this.tabScreenshots.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitScreenshots)).BeginInit();
            this.splitScreenshots.Panel1.SuspendLayout();
            this.splitScreenshots.Panel2.SuspendLayout();
            this.splitScreenshots.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnSelectFolderSrc
            // 
            this.btnSelectFolderSrc.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnSelectFolderSrc.Location = new System.Drawing.Point(368, 4);
            this.btnSelectFolderSrc.Margin = new System.Windows.Forms.Padding(2);
            this.btnSelectFolderSrc.Name = "btnSelectFolderSrc";
            this.btnSelectFolderSrc.Size = new System.Drawing.Size(181, 27);
            this.btnSelectFolderSrc.TabIndex = 0;
            this.btnSelectFolderSrc.Text = "Select Source Folder...";
            this.btnSelectFolderSrc.UseVisualStyleBackColor = true;
            this.btnSelectFolderSrc.Click += new System.EventHandler(this.btnSelectFolder_Click);
            // 
            // cmbSrcFolder
            // 
            this.cmbSrcFolder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right));
            this.cmbSrcFolder.Location = new System.Drawing.Point(4, 8);
            this.cmbSrcFolder.Margin = new System.Windows.Forms.Padding(2);
            this.cmbSrcFolder.Name = "cmbSrcFolder";
            this.cmbSrcFolder.Size = new System.Drawing.Size(361, 21);
            this.cmbSrcFolder.TabIndex = 1;
            this.cmbSrcFolder.Text = "c:\\temp";
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(13, 180);
            this.btnStart.Margin = new System.Windows.Forms.Padding(2);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(113, 25);
            this.btnStart.TabIndex = 2;
            this.btnStart.Text = "Start";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // cmbDestFolder
            // 
            this.cmbDestFolder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right));
            this.cmbDestFolder.Location = new System.Drawing.Point(13, 16);
            this.cmbDestFolder.Margin = new System.Windows.Forms.Padding(2);
            this.cmbDestFolder.Name = "cmbDestFolder";
            this.cmbDestFolder.Size = new System.Drawing.Size(361, 21);
            this.cmbDestFolder.TabIndex = 4;
            this.cmbDestFolder.Text = "C:\\Users\\rjs\\Desktop\\Focus";
            // 
            // btnSelectFolderDest
            // 
            this.btnSelectFolderDest.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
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
            this.backGroundWorkerFileProcessing.WorkerSupportsCancellation = true;
            this.backGroundWorkerFileProcessing.DoWork += new System.ComponentModel.DoWorkEventHandler(this.myBGWorker_DoWork);
            this.backGroundWorkerFileProcessing.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.myBGWorker_ProgressChanged);
            this.backGroundWorkerFileProcessing.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.myBGWorker_RunWorkerCompleted);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabSortRenaming);
            this.tabControl1.Controls.Add(this.tabExifDateChange);
            this.tabControl1.Controls.Add(this.tabDupFinder);
            this.tabControl1.Controls.Add(this.tabScreenshots);
            this.tabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right));
            this.tabControl1.Location = new System.Drawing.Point(8, 68);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(635, 450);
            this.tabControl1.TabIndex = 10;
            // 
            // tabSortRenaming
            // 
            this.tabSortRenaming.Controls.Add(this.chkSeparateScreenshots);
            this.tabSortRenaming.Controls.Add(this.rdbVideos);
            this.tabSortRenaming.Controls.Add(this.chkFoldersYearMonth);
            this.tabSortRenaming.Controls.Add(this.rdbPictures);
            this.tabSortRenaming.Controls.Add(this.chkIncludeSubdirectories);
            this.tabSortRenaming.Controls.Add(this.btnStart);
            this.tabSortRenaming.Controls.Add(this.chkCopyFiles);
            this.tabSortRenaming.Controls.Add(this.btnSelectFolderDest);
            this.tabSortRenaming.Controls.Add(this.chkRename);
            this.tabSortRenaming.Controls.Add(this.cmbDestFolder);
            this.tabSortRenaming.Location = new System.Drawing.Point(4, 22);
            this.tabSortRenaming.Margin = new System.Windows.Forms.Padding(2);
            this.tabSortRenaming.Name = "tabSortRenaming";
            this.tabSortRenaming.Padding = new System.Windows.Forms.Padding(2);
            this.tabSortRenaming.Size = new System.Drawing.Size(627, 424);
            this.tabSortRenaming.TabIndex = 0;
            this.tabSortRenaming.Text = "Sort and Renaming";
            this.tabSortRenaming.UseVisualStyleBackColor = true;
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
            this.tabExifDateChange.Controls.Add(this.gbExifLocation);
            this.tabExifDateChange.Controls.Add(this.gbExifDate);
            this.tabExifDateChange.Controls.Add(this.splitExif);
            this.tabExifDateChange.Controls.Add(this.chkExifSubdirs);
            this.tabExifDateChange.Controls.Add(this.btnExifUncheckAll);
            this.tabExifDateChange.Controls.Add(this.btnExifCheckAll);
            this.tabExifDateChange.Controls.Add(this.btnLoadExif);
            this.tabExifDateChange.Controls.Add(this.cmbExifFilter);
            this.tabExifDateChange.Controls.Add(this.lblExifCount);
            this.tabExifDateChange.Location = new System.Drawing.Point(4, 22);
            this.tabExifDateChange.Margin = new System.Windows.Forms.Padding(2);
            this.tabExifDateChange.Name = "tabExifDateChange";
            this.tabExifDateChange.Padding = new System.Windows.Forms.Padding(2);
            this.tabExifDateChange.Size = new System.Drawing.Size(627, 424);
            this.tabExifDateChange.TabIndex = 1;
            this.tabExifDateChange.Text = "Exif Date and Location";
            this.tabExifDateChange.UseVisualStyleBackColor = true;
            //
            // btnLoadExif
            //
            this.btnLoadExif.Location = new System.Drawing.Point(13, 8);
            this.btnLoadExif.Name = "btnLoadExif";
            this.btnLoadExif.Size = new System.Drawing.Size(162, 25);
            this.btnLoadExif.TabIndex = 0;
            this.btnLoadExif.Text = "Load Pictures";
            this.btnLoadExif.UseVisualStyleBackColor = true;
            this.btnLoadExif.Click += new System.EventHandler(this.btnLoadExif_Click);
            //
            // chkExifSubdirs
            //
            this.chkExifSubdirs.AutoSize = true;
            this.chkExifSubdirs.Checked = true;
            this.chkExifSubdirs.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkExifSubdirs.Location = new System.Drawing.Point(185, 12);
            this.chkExifSubdirs.Name = "chkExifSubdirs";
            this.chkExifSubdirs.Size = new System.Drawing.Size(135, 17);
            this.chkExifSubdirs.TabIndex = 1;
            this.chkExifSubdirs.Text = "Include Subdirectories";
            this.chkExifSubdirs.UseVisualStyleBackColor = true;
            //
            // splitExif
            //
            this.splitExif.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitExif.Location = new System.Drawing.Point(13, 64);
            this.splitExif.Name = "splitExif";
            //
            // splitExif.Panel1
            //
            this.splitExif.Panel1.Controls.Add(this.lvExif);
            this.splitExif.Panel1MinSize = 200;
            //
            // splitExif.Panel2
            //
            this.splitExif.Panel2.Controls.Add(this.previewExif);
            this.splitExif.Panel2MinSize = 100;
            this.splitExif.Size = new System.Drawing.Size(600, 135);
            this.splitExif.SplitterDistance = 370;
            this.splitExif.TabIndex = 2;
            //
            // previewExif
            //
            this.previewExif.Dock = System.Windows.Forms.DockStyle.Fill;
            this.previewExif.Name = "previewExif";
            this.previewExif.TabIndex = 0;
            //
            // lvExif
            //
            this.lvExif.CheckBoxes = true;
            this.lvExif.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colExifFile,
            this.colExifDate,
            this.colExifNewDate,
            this.colExifLocation});
            this.lvExif.FullRowSelect = true;
            this.lvExif.HideSelection = false;
            this.lvExif.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvExif.Name = "lvExif";
            this.lvExif.ShowItemToolTips = true;
            this.lvExif.TabIndex = 0;
            this.lvExif.UseCompatibleStateImageBehavior = false;
            this.lvExif.View = System.Windows.Forms.View.Details;
            this.lvExif.ItemChecked += new System.Windows.Forms.ItemCheckedEventHandler(this.lvExif_ItemChecked);
            this.lvExif.SelectedIndexChanged += new System.EventHandler(this.lvExif_SelectedIndexChanged);
            this.lvExif.DoubleClick += new System.EventHandler(this.lvExif_DoubleClick);
            //
            // colExifFile
            //
            this.colExifFile.Text = "File";
            this.colExifFile.Width = 230;
            //
            // colExifDate
            //
            this.colExifDate.Text = "Date taken";
            this.colExifDate.Width = 115;
            //
            // colExifNewDate
            //
            this.colExifNewDate.Text = "New date";
            this.colExifNewDate.Width = 115;
            //
            // colExifLocation
            //
            this.colExifLocation.Text = "Location";
            this.colExifLocation.Width = 110;
            //
            // gbExifDate
            //
            this.gbExifDate.Controls.Add(this.btnExifDateFromName);
            this.gbExifDate.Controls.Add(this.btnExifApplyDate);
            this.gbExifDate.Controls.Add(this.lblExifOffset);
            this.gbExifDate.Controls.Add(this.dtpExifCorrectDate);
            this.gbExifDate.Controls.Add(this.lblExifCorrectDate);
            this.gbExifDate.Controls.Add(this.lblExifReference);
            this.gbExifDate.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.gbExifDate.Location = new System.Drawing.Point(13, 203);
            this.gbExifDate.Name = "gbExifDate";
            this.gbExifDate.Size = new System.Drawing.Size(300, 195);
            this.gbExifDate.TabIndex = 3;
            this.gbExifDate.TabStop = false;
            this.gbExifDate.Text = "Correct the date";
            //
            // lblExifReference
            //
            this.lblExifReference.Location = new System.Drawing.Point(8, 18);
            this.lblExifReference.Name = "lblExifReference";
            this.lblExifReference.Size = new System.Drawing.Size(284, 30);
            this.lblExifReference.TabIndex = 0;
            //
            // lblExifCorrectDate
            //
            this.lblExifCorrectDate.AutoSize = true;
            this.lblExifCorrectDate.Location = new System.Drawing.Point(8, 50);
            this.lblExifCorrectDate.Name = "lblExifCorrectDate";
            this.lblExifCorrectDate.Size = new System.Drawing.Size(135, 13);
            this.lblExifCorrectDate.TabIndex = 1;
            this.lblExifCorrectDate.Text = "Real date of that picture:";
            //
            // dtpExifCorrectDate
            //
            this.dtpExifCorrectDate.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtpExifCorrectDate.Enabled = false;
            this.dtpExifCorrectDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpExifCorrectDate.Location = new System.Drawing.Point(8, 66);
            this.dtpExifCorrectDate.Name = "dtpExifCorrectDate";
            this.dtpExifCorrectDate.Size = new System.Drawing.Size(180, 20);
            this.dtpExifCorrectDate.TabIndex = 2;
            this.dtpExifCorrectDate.ValueChanged += new System.EventHandler(this.dtpExifCorrectDate_ValueChanged);
            //
            // lblExifOffset
            //
            this.lblExifOffset.Location = new System.Drawing.Point(8, 90);
            this.lblExifOffset.Name = "lblExifOffset";
            this.lblExifOffset.Size = new System.Drawing.Size(284, 15);
            this.lblExifOffset.TabIndex = 3;
            //
            // btnExifDateFromName
            //
            this.btnExifDateFromName.Location = new System.Drawing.Point(8, 163);
            this.btnExifDateFromName.Name = "btnExifDateFromName";
            this.btnExifDateFromName.Size = new System.Drawing.Size(284, 25);
            this.btnExifDateFromName.TabIndex = 5;
            this.btnExifDateFromName.Text = "Use the date in the file name (pictures without date)";
            this.btnExifDateFromName.UseVisualStyleBackColor = true;
            this.btnExifDateFromName.Click += new System.EventHandler(this.btnExifDateFromName_Click);
            //
            // btnExifApplyDate
            //
            this.btnExifApplyDate.Enabled = false;
            this.btnExifApplyDate.Location = new System.Drawing.Point(8, 133);
            this.btnExifApplyDate.Name = "btnExifApplyDate";
            this.btnExifApplyDate.Size = new System.Drawing.Size(284, 25);
            this.btnExifApplyDate.TabIndex = 4;
            this.btnExifApplyDate.Text = "Apply to checked pictures";
            this.btnExifApplyDate.UseVisualStyleBackColor = true;
            this.btnExifApplyDate.Click += new System.EventHandler(this.btnExifApplyDate_Click);
            //
            // gbExifLocation
            //
            this.gbExifLocation.Controls.Add(this.btnExifApplyLocation);
            this.gbExifLocation.Controls.Add(this.chkExifOverwriteLocation);
            this.gbExifLocation.Controls.Add(this.btnExifShowMap);
            this.gbExifLocation.Controls.Add(this.txtExifCoordinates);
            this.gbExifLocation.Controls.Add(this.lblExifFavorites);
            this.gbExifLocation.Controls.Add(this.cmbExifFavorites);
            this.gbExifLocation.Controls.Add(this.btnExifSaveFavorite);
            this.gbExifLocation.Controls.Add(this.btnExifDeleteFavorite);
            this.gbExifLocation.Controls.Add(this.lblExifCoordinates);
            this.gbExifLocation.Controls.Add(this.lblExifLocationSource);
            this.gbExifLocation.Controls.Add(this.btnExifLocationFromPhoto);
            this.gbExifLocation.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right));
            this.gbExifLocation.Location = new System.Drawing.Point(318, 203);
            this.gbExifLocation.Name = "gbExifLocation";
            this.gbExifLocation.Size = new System.Drawing.Size(295, 195);
            this.gbExifLocation.TabIndex = 4;
            this.gbExifLocation.AllowDrop = true;
            this.gbExifLocation.TabStop = false;
            this.gbExifLocation.DragDrop += new System.Windows.Forms.DragEventHandler(this.ExifLocation_DragDrop);
            this.gbExifLocation.DragEnter += new System.Windows.Forms.DragEventHandler(this.ExifLocation_DragEnter);
            this.gbExifLocation.Text = "Add location";
            //
            // lblExifFavorites
            //
            this.lblExifFavorites.AutoSize = true;
            this.lblExifFavorites.Location = new System.Drawing.Point(8, 21);
            this.lblExifFavorites.Name = "lblExifFavorites";
            this.lblExifFavorites.Size = new System.Drawing.Size(53, 13);
            this.lblExifFavorites.TabIndex = 7;
            this.lblExifFavorites.Text = "Favorites:";
            //
            // cmbExifFavorites
            //
            this.cmbExifFavorites.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));;
            this.cmbExifFavorites.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbExifFavorites.Location = new System.Drawing.Point(75, 18);
            this.cmbExifFavorites.Name = "cmbExifFavorites";
            this.cmbExifFavorites.Size = new System.Drawing.Size(145, 21);
            this.cmbExifFavorites.TabIndex = 8;
            this.cmbExifFavorites.SelectionChangeCommitted += new System.EventHandler(this.cmbExifFavorites_SelectionChangeCommitted);
            //
            // btnExifSaveFavorite
            //
            this.btnExifSaveFavorite.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));;
            this.btnExifSaveFavorite.Location = new System.Drawing.Point(225, 17);
            this.btnExifSaveFavorite.Name = "btnExifSaveFavorite";
            this.btnExifSaveFavorite.Size = new System.Drawing.Size(30, 23);
            this.btnExifSaveFavorite.TabIndex = 9;
            this.btnExifSaveFavorite.Text = "+";
            this.btnExifSaveFavorite.UseVisualStyleBackColor = true;
            this.btnExifSaveFavorite.Click += new System.EventHandler(this.btnExifSaveFavorite_Click);
            //
            // btnExifDeleteFavorite
            //
            this.btnExifDeleteFavorite.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));;
            this.btnExifDeleteFavorite.Location = new System.Drawing.Point(258, 17);
            this.btnExifDeleteFavorite.Name = "btnExifDeleteFavorite";
            this.btnExifDeleteFavorite.Size = new System.Drawing.Size(30, 23);
            this.btnExifDeleteFavorite.TabIndex = 10;
            this.btnExifDeleteFavorite.Text = "-";
            this.btnExifDeleteFavorite.UseVisualStyleBackColor = true;
            this.btnExifDeleteFavorite.Click += new System.EventHandler(this.btnExifDeleteFavorite_Click);
            //
            // lblExifLocationSource
            //
            this.lblExifLocationSource.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblExifLocationSource.AutoEllipsis = true;
            this.lblExifLocationSource.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblExifLocationSource.Location = new System.Drawing.Point(8, 86);
            this.lblExifLocationSource.Name = "lblExifLocationSource";
            this.lblExifLocationSource.Size = new System.Drawing.Size(279, 15);
            this.lblExifLocationSource.TabIndex = 5;
            //
            // btnExifLocationFromPhoto
            //
            this.btnExifLocationFromPhoto.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExifLocationFromPhoto.Location = new System.Drawing.Point(8, 104);
            this.btnExifLocationFromPhoto.Name = "btnExifLocationFromPhoto";
            this.btnExifLocationFromPhoto.Size = new System.Drawing.Size(279, 25);
            this.btnExifLocationFromPhoto.TabIndex = 6;
            this.btnExifLocationFromPhoto.Text = "Copy the location of another picture...";
            this.btnExifLocationFromPhoto.UseVisualStyleBackColor = true;
            this.btnExifLocationFromPhoto.Click += new System.EventHandler(this.btnExifLocationFromPhoto_Click);
            //
            // lblExifCoordinates
            //
            this.lblExifCoordinates.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right));
            this.lblExifCoordinates.Location = new System.Drawing.Point(8, 46);
            this.lblExifCoordinates.Name = "lblExifCoordinates";
            this.lblExifCoordinates.Size = new System.Drawing.Size(279, 15);
            this.lblExifCoordinates.TabIndex = 0;
            this.lblExifCoordinates.Text = "Coordinates (copy them from Google Maps):";
            //
            // txtExifCoordinates
            //
            this.txtExifCoordinates.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right));
            this.txtExifCoordinates.Location = new System.Drawing.Point(8, 62);
            this.txtExifCoordinates.Name = "txtExifCoordinates";
            this.txtExifCoordinates.Size = new System.Drawing.Size(190, 20);
            this.txtExifCoordinates.AllowDrop = true;
            this.txtExifCoordinates.TabIndex = 1;
            this.txtExifCoordinates.TextChanged += new System.EventHandler(this.txtExifCoordinates_TextChanged);
            this.txtExifCoordinates.DragDrop += new System.Windows.Forms.DragEventHandler(this.ExifLocation_DragDrop);
            this.txtExifCoordinates.DragEnter += new System.Windows.Forms.DragEventHandler(this.ExifLocation_DragEnter);
            //
            // btnExifShowMap
            //
            this.btnExifShowMap.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnExifShowMap.Location = new System.Drawing.Point(203, 60);
            this.btnExifShowMap.Name = "btnExifShowMap";
            this.btnExifShowMap.Size = new System.Drawing.Size(84, 24);
            this.btnExifShowMap.TabIndex = 2;
            this.btnExifShowMap.Text = "Show Map";
            this.btnExifShowMap.UseVisualStyleBackColor = true;
            this.btnExifShowMap.Click += new System.EventHandler(this.btnExifShowMap_Click);
            //
            // chkExifOverwriteLocation
            //
            this.chkExifOverwriteLocation.AutoSize = true;
            this.chkExifOverwriteLocation.Location = new System.Drawing.Point(8, 136);
            this.chkExifOverwriteLocation.Name = "chkExifOverwriteLocation";
            this.chkExifOverwriteLocation.Size = new System.Drawing.Size(180, 17);
            this.chkExifOverwriteLocation.TabIndex = 3;
            this.chkExifOverwriteLocation.Text = "Also replace existing locations";
            this.chkExifOverwriteLocation.UseVisualStyleBackColor = true;
            //
            // btnExifApplyLocation
            //
            this.btnExifApplyLocation.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right));
            this.btnExifApplyLocation.Location = new System.Drawing.Point(8, 160);
            this.btnExifApplyLocation.Name = "btnExifApplyLocation";
            this.btnExifApplyLocation.Size = new System.Drawing.Size(279, 25);
            this.btnExifApplyLocation.TabIndex = 4;
            this.btnExifApplyLocation.Text = "Apply to checked pictures";
            this.btnExifApplyLocation.UseVisualStyleBackColor = true;
            this.btnExifApplyLocation.Click += new System.EventHandler(this.btnExifApplyLocation_Click);
            //
            // cmbExifFilter
            //
            this.cmbExifFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbExifFilter.Location = new System.Drawing.Point(13, 38);
            this.cmbExifFilter.Name = "cmbExifFilter";
            this.cmbExifFilter.Size = new System.Drawing.Size(162, 21);
            this.cmbExifFilter.TabIndex = 7;
            this.cmbExifFilter.SelectedIndexChanged += new System.EventHandler(this.cmbExifFilter_SelectedIndexChanged);
            //
            // lblExifCount
            //
            this.lblExifCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right));
            this.lblExifCount.AutoEllipsis = true;
            this.lblExifCount.Location = new System.Drawing.Point(182, 38);
            this.lblExifCount.Name = "lblExifCount";
            this.lblExifCount.Size = new System.Drawing.Size(431, 21);
            this.lblExifCount.TabIndex = 8;
            this.lblExifCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblScreenshotsCount
            //
            this.lblScreenshotsCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right));
            this.lblScreenshotsCount.AutoEllipsis = true;
            this.lblScreenshotsCount.Location = new System.Drawing.Point(182, 80);
            this.lblScreenshotsCount.Name = "lblScreenshotsCount";
            this.lblScreenshotsCount.Size = new System.Drawing.Size(431, 25);
            this.lblScreenshotsCount.TabIndex = 9;
            this.lblScreenshotsCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // backGroundWExifLoad
            //
            this.backGroundWExifLoad.WorkerReportsProgress = true;
            this.backGroundWExifLoad.WorkerSupportsCancellation = true;
            this.backGroundWExifLoad.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backGroundWExifLoad_DoWork);
            this.backGroundWExifLoad.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.backGroundWExifLoad_ProgressChanged);
            this.backGroundWExifLoad.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backGroundWExifLoad_RunWorkerCompleted);
            //
            // backGroundWExifApply
            //
            this.backGroundWExifApply.WorkerReportsProgress = true;
            this.backGroundWExifApply.WorkerSupportsCancellation = true;
            this.backGroundWExifApply.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backGroundWExifApply_DoWork);
            this.backGroundWExifApply.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.backGroundWExifApply_ProgressChanged);
            this.backGroundWExifApply.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backGroundWExifApply_RunWorkerCompleted);
            // 
            // tabDupFinder
            // 
            this.tabDupFinder.Controls.Add(this.lblDupSummary);
            this.tabDupFinder.Controls.Add(this.btnDupUncheckAll);
            this.tabDupFinder.Controls.Add(this.btnSelectAll);
            this.tabDupFinder.Controls.Add(this.btnDeleteDups);
            this.tabDupFinder.Controls.Add(this.splitDups);
            this.tabDupFinder.Controls.Add(this.btnDupKeepFolder);
            this.tabDupFinder.Controls.Add(this.txtDupKeepFolder);
            this.tabDupFinder.Controls.Add(this.cmbDupKeep);
            this.tabDupFinder.Controls.Add(this.lblDupKeep);
            this.tabDupFinder.Controls.Add(this.chkDupSubdirs);
            this.tabDupFinder.Controls.Add(this.cmbDupFileType);
            this.tabDupFinder.Controls.Add(this.lblDupFileType);
            this.tabDupFinder.Controls.Add(this.btnFindDuplicates);
            this.tabDupFinder.Location = new System.Drawing.Point(4, 22);
            this.tabDupFinder.Name = "tabDupFinder";
            this.tabDupFinder.Padding = new System.Windows.Forms.Padding(3);
            this.tabDupFinder.Size = new System.Drawing.Size(627, 424);
            this.tabDupFinder.TabIndex = 2;
            this.tabDupFinder.Text = "Duplicate Finder";
            this.tabDupFinder.UseVisualStyleBackColor = true;
            //
            // btnFindDuplicates
            //
            this.btnFindDuplicates.Location = new System.Drawing.Point(13, 8);
            this.btnFindDuplicates.Name = "btnFindDuplicates";
            this.btnFindDuplicates.Size = new System.Drawing.Size(130, 25);
            this.btnFindDuplicates.TabIndex = 0;
            this.btnFindDuplicates.Text = "Find Duplicates";
            this.btnFindDuplicates.UseVisualStyleBackColor = true;
            this.btnFindDuplicates.Click += new System.EventHandler(this.btnFindDuplicates_Click);
            //
            // lblDupFileType
            //
            this.lblDupFileType.AutoSize = true;
            this.lblDupFileType.Location = new System.Drawing.Point(155, 14);
            this.lblDupFileType.Name = "lblDupFileType";
            this.lblDupFileType.Size = new System.Drawing.Size(78, 13);
            this.lblDupFileType.TabIndex = 1;
            this.lblDupFileType.Text = "File type:";
            //
            // cmbDupFileType
            //
            this.cmbDupFileType.Location = new System.Drawing.Point(262, 10);
            this.cmbDupFileType.Name = "cmbDupFileType";
            this.cmbDupFileType.Size = new System.Drawing.Size(110, 21);
            this.cmbDupFileType.TabIndex = 2;
            this.cmbDupFileType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            //
            // chkDupSubdirs
            //
            this.chkDupSubdirs.AutoSize = true;
            this.chkDupSubdirs.Checked = true;
            this.chkDupSubdirs.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkDupSubdirs.Location = new System.Drawing.Point(385, 12);
            this.chkDupSubdirs.Name = "chkDupSubdirs";
            this.chkDupSubdirs.Size = new System.Drawing.Size(135, 17);
            this.chkDupSubdirs.TabIndex = 3;
            this.chkDupSubdirs.Text = "Include Subdirectories";
            this.chkDupSubdirs.UseVisualStyleBackColor = true;
            //
            // lblDupKeep
            //
            this.lblDupKeep.AutoSize = true;
            this.lblDupKeep.Location = new System.Drawing.Point(13, 45);
            this.lblDupKeep.Name = "lblDupKeep";
            this.lblDupKeep.Size = new System.Drawing.Size(104, 13);
            this.lblDupKeep.TabIndex = 4;
            this.lblDupKeep.Text = "Keep in each group:";
            //
            // cmbDupKeep
            //
            this.cmbDupKeep.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDupKeep.Location = new System.Drawing.Point(150, 41);
            this.cmbDupKeep.Name = "cmbDupKeep";
            this.cmbDupKeep.Size = new System.Drawing.Size(190, 21);
            this.cmbDupKeep.TabIndex = 5;
            this.cmbDupKeep.SelectedIndexChanged += new System.EventHandler(this.cmbDupKeep_SelectedIndexChanged);
            //
            // txtDupKeepFolder
            //
            this.txtDupKeepFolder.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));;
            this.txtDupKeepFolder.Enabled = false;
            this.txtDupKeepFolder.Location = new System.Drawing.Point(345, 41);
            this.txtDupKeepFolder.Name = "txtDupKeepFolder";
            this.txtDupKeepFolder.Size = new System.Drawing.Size(210, 20);
            this.txtDupKeepFolder.TabIndex = 6;
            //
            // btnDupKeepFolder
            //
            this.btnDupKeepFolder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));;
            this.btnDupKeepFolder.Enabled = false;
            this.btnDupKeepFolder.Location = new System.Drawing.Point(560, 39);
            this.btnDupKeepFolder.Name = "btnDupKeepFolder";
            this.btnDupKeepFolder.Size = new System.Drawing.Size(53, 24);
            this.btnDupKeepFolder.TabIndex = 7;
            this.btnDupKeepFolder.Text = "...";
            this.btnDupKeepFolder.UseVisualStyleBackColor = true;
            this.btnDupKeepFolder.Click += new System.EventHandler(this.btnDupKeepFolder_Click);
            //
            // splitDups
            //
            this.splitDups.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));;
            this.splitDups.Location = new System.Drawing.Point(13, 70);
            this.splitDups.Name = "splitDups";
            //
            // splitDups.Panel1
            //
            this.splitDups.Panel1.Controls.Add(this.tvDups);
            this.splitDups.Panel1MinSize = 200;
            //
            // splitDups.Panel2
            //
            this.splitDups.Panel2.Controls.Add(this.previewDup);
            this.splitDups.Panel2MinSize = 100;
            this.splitDups.Size = new System.Drawing.Size(600, 298);
            this.splitDups.SplitterDistance = 370;
            this.splitDups.TabIndex = 8;
            //
            // tvDups
            //
            this.tvDups.CheckBoxes = true;
            this.tvDups.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tvDups.HideSelection = false;
            this.tvDups.Name = "tvDups";
            this.tvDups.ShowNodeToolTips = true;
            this.tvDups.TabIndex = 0;
            this.tvDups.BeforeCheck += new System.Windows.Forms.TreeViewCancelEventHandler(this.tvDups_BeforeCheck);
            this.tvDups.AfterCheck += new System.Windows.Forms.TreeViewEventHandler(this.tvDups_AfterCheck);
            this.tvDups.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.tvDups_AfterSelect);
            this.tvDups.NodeMouseClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.tvDups_NodeMouseClick);
            this.tvDups.NodeMouseDoubleClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.tvDups_NodeMouseDoubleClick);
            //
            // previewDup
            //
            this.previewDup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.previewDup.Name = "previewDup";
            this.previewDup.TabIndex = 0;
            //
            // btnDeleteDups
            //
            this.btnDeleteDups.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));;
            this.btnDeleteDups.Location = new System.Drawing.Point(13, 375);
            this.btnDeleteDups.Name = "btnDeleteDups";
            this.btnDeleteDups.Size = new System.Drawing.Size(150, 25);
            this.btnDeleteDups.TabIndex = 9;
            this.btnDeleteDups.Text = "Delete Selected Files";
            this.btnDeleteDups.UseVisualStyleBackColor = true;
            this.btnDeleteDups.Click += new System.EventHandler(this.btnDeleteDups_Click);
            //
            // btnSelectAll
            //
            this.btnSelectAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));;
            this.btnSelectAll.Location = new System.Drawing.Point(168, 375);
            this.btnSelectAll.Name = "btnSelectAll";
            this.btnSelectAll.Size = new System.Drawing.Size(130, 25);
            this.btnSelectAll.TabIndex = 10;
            this.btnSelectAll.Text = "Mark Copies";
            this.btnSelectAll.UseVisualStyleBackColor = true;
            this.btnSelectAll.Click += new System.EventHandler(this.btnSelectAll_Click);
            //
            // btnDupUncheckAll
            //
            this.btnDupUncheckAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));;
            this.btnDupUncheckAll.Location = new System.Drawing.Point(303, 375);
            this.btnDupUncheckAll.Name = "btnDupUncheckAll";
            this.btnDupUncheckAll.Size = new System.Drawing.Size(130, 25);
            this.btnDupUncheckAll.TabIndex = 11;
            this.btnDupUncheckAll.Text = "Uncheck All";
            this.btnDupUncheckAll.UseVisualStyleBackColor = true;
            this.btnDupUncheckAll.Click += new System.EventHandler(this.btnDupUncheckAll_Click);
            //
            // lblDupSummary
            //
            this.lblDupSummary.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));;
            this.lblDupSummary.AutoEllipsis = true;
            this.lblDupSummary.Location = new System.Drawing.Point(440, 375);
            this.lblDupSummary.Name = "lblDupSummary";
            this.lblDupSummary.Size = new System.Drawing.Size(173, 25);
            this.lblDupSummary.TabIndex = 12;
            this.lblDupSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.cmbSrcFolder);
            this.panel1.Controls.Add(this.btnSelectFolderSrc);
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right));
            this.panel1.Location = new System.Drawing.Point(8, 24);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(635, 39);
            this.panel1.TabIndex = 11;
            // 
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
            this.englishToolStripMenuItem.Click += new System.EventHandler(this.englishToolStripMenuItem_Click);
            // 
            // espaToolStripMenuItem
            // 
            this.espaToolStripMenuItem.Name = "espaToolStripMenuItem";
            this.espaToolStripMenuItem.Size = new System.Drawing.Size(115, 22);
            this.espaToolStripMenuItem.Text = "Español";
            this.espaToolStripMenuItem.Click += new System.EventHandler(this.espaToolStripMenuItem_Click);
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(126, 22);
            this.aboutToolStripMenuItem.Text = "About";
            this.aboutToolStripMenuItem.Click += new System.EventHandler(this.aboutToolStripMenuItem_Click);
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
            this.backGroundWDupFiles.WorkerSupportsCancellation = true;
            this.backGroundWDupFiles.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backGroundWDupFiles_DoWork);
            this.backGroundWDupFiles.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.backGroundWDupFiles_ProgressChanged);
            this.backGroundWDupFiles.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backGroundWDupFiles_RunWorkerCompleted);
            //
            // backGroundWDeleteDups
            //
            this.backGroundWDeleteDups.WorkerReportsProgress = true;
            this.backGroundWDeleteDups.WorkerSupportsCancellation = true;
            this.backGroundWDeleteDups.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backGroundWDeleteDups_DoWork);
            this.backGroundWDeleteDups.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.backGroundWDeleteDups_ProgressChanged);
            this.backGroundWDeleteDups.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backGroundWDeleteDups_RunWorkerCompleted);
            //
            // opFileDialog
            // 
            this.opFileDialog.FileName = "openFileDialog";
            this.opFileDialog.Filter = "Jpg files (*.jpg)|*.jpg";
            // 
            // chkSeparateScreenshots
            // 
            this.chkSeparateScreenshots.AutoSize = true;
            this.chkSeparateScreenshots.Location = new System.Drawing.Point(13, 151);
            this.chkSeparateScreenshots.Margin = new System.Windows.Forms.Padding(2);
            this.chkSeparateScreenshots.Name = "chkSeparateScreenshots";
            this.chkSeparateScreenshots.Size = new System.Drawing.Size(296, 17);
            this.chkSeparateScreenshots.TabIndex = 12;
            this.chkSeparateScreenshots.Text = "Put the screenshots in a separate \"Screenshots\" folder";
            this.chkSeparateScreenshots.UseVisualStyleBackColor = true;
            // 
            // tabScreenshots
            // 
            this.tabScreenshots.Controls.Add(this.btnScreenshotsUncheckAll);
            this.tabScreenshots.Controls.Add(this.btnScreenshotsCheckAll);
            this.tabScreenshots.Controls.Add(this.btnMoveScreenshots);
            this.tabScreenshots.Controls.Add(this.splitScreenshots);
            this.tabScreenshots.Controls.Add(this.btnFindScreenshots);
            this.tabScreenshots.Controls.Add(this.chkScreenshotsSubdirs);
            this.tabScreenshots.Controls.Add(this.btnSelectScreenshotsFolder);
            this.tabScreenshots.Controls.Add(this.txtScreenshotsFolder);
            this.tabScreenshots.Controls.Add(this.lblScreenshotsFolder);
            this.tabScreenshots.Controls.Add(this.lblScreenshotsCount);
            this.tabScreenshots.Location = new System.Drawing.Point(4, 22);
            this.tabScreenshots.Name = "tabScreenshots";
            this.tabScreenshots.Padding = new System.Windows.Forms.Padding(3);
            this.tabScreenshots.Size = new System.Drawing.Size(627, 424);
            this.tabScreenshots.TabIndex = 4;
            this.tabScreenshots.Text = "Screenshots";
            this.tabScreenshots.UseVisualStyleBackColor = true;
            // 
            // lblScreenshotsFolder
            // 
            this.lblScreenshotsFolder.AutoSize = true;
            this.lblScreenshotsFolder.Location = new System.Drawing.Point(10, 10);
            this.lblScreenshotsFolder.Name = "lblScreenshotsFolder";
            this.lblScreenshotsFolder.Size = new System.Drawing.Size(300, 13);
            this.lblScreenshotsFolder.TabIndex = 0;
            this.lblScreenshotsFolder.Text = "Move the screenshots to (empty = source folder\\Screenshots)";
            // 
            // txtScreenshotsFolder
            // 
            this.txtScreenshotsFolder.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtScreenshotsFolder.Location = new System.Drawing.Point(13, 28);
            this.txtScreenshotsFolder.Margin = new System.Windows.Forms.Padding(2);
            this.txtScreenshotsFolder.Name = "txtScreenshotsFolder";
            this.txtScreenshotsFolder.Size = new System.Drawing.Size(361, 20);
            this.txtScreenshotsFolder.TabIndex = 1;
            // 
            // btnSelectScreenshotsFolder
            // 
            this.btnSelectScreenshotsFolder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSelectScreenshotsFolder.Location = new System.Drawing.Point(378, 24);
            this.btnSelectScreenshotsFolder.Margin = new System.Windows.Forms.Padding(2);
            this.btnSelectScreenshotsFolder.Name = "btnSelectScreenshotsFolder";
            this.btnSelectScreenshotsFolder.Size = new System.Drawing.Size(181, 27);
            this.btnSelectScreenshotsFolder.TabIndex = 2;
            this.btnSelectScreenshotsFolder.Text = "Select Folder...";
            this.btnSelectScreenshotsFolder.UseVisualStyleBackColor = true;
            this.btnSelectScreenshotsFolder.Click += new System.EventHandler(this.btnSelectScreenshotsFolder_Click);
            // 
            // chkScreenshotsSubdirs
            // 
            this.chkScreenshotsSubdirs.AutoSize = true;
            this.chkScreenshotsSubdirs.Checked = true;
            this.chkScreenshotsSubdirs.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkScreenshotsSubdirs.Location = new System.Drawing.Point(13, 56);
            this.chkScreenshotsSubdirs.Margin = new System.Windows.Forms.Padding(2);
            this.chkScreenshotsSubdirs.Name = "chkScreenshotsSubdirs";
            this.chkScreenshotsSubdirs.Size = new System.Drawing.Size(302, 17);
            this.chkScreenshotsSubdirs.TabIndex = 3;
            this.chkScreenshotsSubdirs.Text = "Include Subdirectories when searching in the source folder";
            this.chkScreenshotsSubdirs.UseVisualStyleBackColor = true;
            // 
            // btnFindScreenshots
            // 
            this.btnFindScreenshots.Location = new System.Drawing.Point(13, 80);
            this.btnFindScreenshots.Margin = new System.Windows.Forms.Padding(2);
            this.btnFindScreenshots.Name = "btnFindScreenshots";
            this.btnFindScreenshots.Size = new System.Drawing.Size(162, 25);
            this.btnFindScreenshots.TabIndex = 4;
            this.btnFindScreenshots.Text = "Find Screenshots";
            this.btnFindScreenshots.UseVisualStyleBackColor = true;
            this.btnFindScreenshots.Click += new System.EventHandler(this.btnFindScreenshots_Click);
            //
            // splitScreenshots
            //
            this.splitScreenshots.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitScreenshots.Location = new System.Drawing.Point(13, 110);
            this.splitScreenshots.Name = "splitScreenshots";
            //
            // splitScreenshots.Panel1
            //
            this.splitScreenshots.Panel1.Controls.Add(this.lvScreenshots);
            this.splitScreenshots.Panel1MinSize = 200;
            //
            // splitScreenshots.Panel2
            //
            this.splitScreenshots.Panel2.Controls.Add(this.previewScreenshot);
            this.splitScreenshots.Panel2MinSize = 100;
            this.splitScreenshots.Size = new System.Drawing.Size(600, 260);
            this.splitScreenshots.SplitterDistance = 370;
            this.splitScreenshots.TabIndex = 5;
            //
            // previewScreenshot
            //
            this.previewScreenshot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.previewScreenshot.Name = "previewScreenshot";
            this.previewScreenshot.TabIndex = 0;
            // 
            // lvScreenshots
            // 
            this.lvScreenshots.CheckBoxes = true;
            this.lvScreenshots.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colScreenshotFile,
            this.colScreenshotReason,
            this.colScreenshotLocation});
            this.lvScreenshots.FullRowSelect = true;
            this.lvScreenshots.HideSelection = false;
            this.lvScreenshots.ShowItemToolTips = true;
            this.lvScreenshots.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvScreenshots.Name = "lvScreenshots";
            this.lvScreenshots.TabIndex = 0;
            this.lvScreenshots.UseCompatibleStateImageBehavior = false;
            this.lvScreenshots.View = System.Windows.Forms.View.Details;
            this.lvScreenshots.DoubleClick += new System.EventHandler(this.lvScreenshots_DoubleClick);
            // 
            // colScreenshotFile
            // 
            this.colScreenshotFile.Text = "File";
            this.colScreenshotFile.Width = 390;
            // 
            // colScreenshotReason
            // 
            this.colScreenshotReason.Text = "Reason";
            this.colScreenshotReason.Width = 240;
            //
            // colScreenshotLocation
            //
            this.colScreenshotLocation.Text = "Location";
            this.colScreenshotLocation.Width = 110;
            // 
            // btnMoveScreenshots
            // 
            this.btnMoveScreenshots.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.btnMoveScreenshots.Location = new System.Drawing.Point(13, 375);
            this.btnMoveScreenshots.Margin = new System.Windows.Forms.Padding(2);
            this.btnMoveScreenshots.Name = "btnMoveScreenshots";
            this.btnMoveScreenshots.Size = new System.Drawing.Size(162, 25);
            this.btnMoveScreenshots.TabIndex = 6;
            this.btnMoveScreenshots.Text = "Move Selected Files";
            this.btnMoveScreenshots.UseVisualStyleBackColor = true;
            this.btnMoveScreenshots.Click += new System.EventHandler(this.btnMoveScreenshots_Click);
            //
            // btnScreenshotsCheckAll
            //
            this.btnScreenshotsCheckAll.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.btnScreenshotsCheckAll.Location = new System.Drawing.Point(180, 375);
            this.btnScreenshotsCheckAll.Name = "btnScreenshotsCheckAll";
            this.btnScreenshotsCheckAll.Size = new System.Drawing.Size(120, 25);
            this.btnScreenshotsCheckAll.TabIndex = 7;
            this.btnScreenshotsCheckAll.Text = "Check All";
            this.btnScreenshotsCheckAll.UseVisualStyleBackColor = true;
            this.btnScreenshotsCheckAll.Click += new System.EventHandler(this.btnScreenshotsCheckAll_Click);
            //
            // btnScreenshotsUncheckAll
            //
            this.btnScreenshotsUncheckAll.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.btnScreenshotsUncheckAll.Location = new System.Drawing.Point(305, 375);
            this.btnScreenshotsUncheckAll.Name = "btnScreenshotsUncheckAll";
            this.btnScreenshotsUncheckAll.Size = new System.Drawing.Size(120, 25);
            this.btnScreenshotsUncheckAll.TabIndex = 8;
            this.btnScreenshotsUncheckAll.Text = "Uncheck All";
            this.btnScreenshotsUncheckAll.UseVisualStyleBackColor = true;
            this.btnScreenshotsUncheckAll.Click += new System.EventHandler(this.btnScreenshotsUncheckAll_Click);
            //
            // btnExifCheckAll
            //
            this.btnExifCheckAll.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnExifCheckAll.Location = new System.Drawing.Point(368, 8);
            this.btnExifCheckAll.Name = "btnExifCheckAll";
            this.btnExifCheckAll.Size = new System.Drawing.Size(120, 25);
            this.btnExifCheckAll.TabIndex = 5;
            this.btnExifCheckAll.Text = "Check All";
            this.btnExifCheckAll.UseVisualStyleBackColor = true;
            this.btnExifCheckAll.Click += new System.EventHandler(this.btnExifCheckAll_Click);
            //
            // btnExifUncheckAll
            //
            this.btnExifUncheckAll.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnExifUncheckAll.Location = new System.Drawing.Point(493, 8);
            this.btnExifUncheckAll.Name = "btnExifUncheckAll";
            this.btnExifUncheckAll.Size = new System.Drawing.Size(120, 25);
            this.btnExifUncheckAll.TabIndex = 6;
            this.btnExifUncheckAll.Text = "Uncheck All";
            this.btnExifUncheckAll.UseVisualStyleBackColor = true;
            this.btnExifUncheckAll.Click += new System.EventHandler(this.btnExifUncheckAll_Click);
            //
            // backGroundWMoveScreenshots
            //
            this.backGroundWMoveScreenshots.WorkerReportsProgress = true;
            this.backGroundWMoveScreenshots.WorkerSupportsCancellation = true;
            this.backGroundWMoveScreenshots.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backGroundWMoveScreenshots_DoWork);
            this.backGroundWMoveScreenshots.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.backGroundWMoveScreenshots_ProgressChanged);
            this.backGroundWMoveScreenshots.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backGroundWMoveScreenshots_RunWorkerCompleted);
            // 
            // backGroundWScreenshots
            // 
            this.backGroundWScreenshots.WorkerReportsProgress = true;
            this.backGroundWScreenshots.WorkerSupportsCancellation = true;
            this.backGroundWScreenshots.DoWork += new System.ComponentModel.DoWorkEventHandler(this.backGroundWScreenshots_DoWork);
            this.backGroundWScreenshots.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.backGroundWScreenshots_ProgressChanged);
            this.backGroundWScreenshots.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.backGroundWScreenshots_RunWorkerCompleted);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(651, 526);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.menuStrip2);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MinimumSize = new System.Drawing.Size(667, 565);
            this.Name = "MainForm";
            this.Text = "PhotoJanitor";
            this.tabControl1.ResumeLayout(false);
            this.tabSortRenaming.ResumeLayout(false);
            this.tabSortRenaming.PerformLayout();
            this.splitExif.Panel1.ResumeLayout(false);
            this.splitExif.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitExif)).EndInit();
            this.splitExif.ResumeLayout(false);
            this.tabExifDateChange.ResumeLayout(false);
            this.tabExifDateChange.PerformLayout();
            this.gbExifDate.ResumeLayout(false);
            this.gbExifDate.PerformLayout();
            this.gbExifLocation.ResumeLayout(false);
            this.gbExifLocation.PerformLayout();
            this.splitDups.Panel1.ResumeLayout(false);
            this.splitDups.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitDups)).EndInit();
            this.splitDups.ResumeLayout(false);
            this.tabDupFinder.ResumeLayout(false);
            this.tabDupFinder.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.menuStrip2.ResumeLayout(false);
            this.menuStrip2.PerformLayout();
            this.splitScreenshots.Panel1.ResumeLayout(false);
            this.splitScreenshots.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitScreenshots)).EndInit();
            this.splitScreenshots.ResumeLayout(false);
            this.tabScreenshots.ResumeLayout(false);
            this.tabScreenshots.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSelectFolderSrc;
        private System.Windows.Forms.ComboBox cmbSrcFolder;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.ComboBox cmbDestFolder;
        private System.Windows.Forms.Button btnSelectFolderDest;
        private System.Windows.Forms.CheckBox chkRename;
        private System.Windows.Forms.CheckBox chkCopyFiles;
        private System.ComponentModel.BackgroundWorker backGroundWorkerFileProcessing;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabSortRenaming;
        private System.Windows.Forms.TabPage tabExifDateChange;
        private System.Windows.Forms.Button btnLoadExif;
        private System.Windows.Forms.CheckBox chkExifSubdirs;
        private System.Windows.Forms.ListView lvExif;
        private System.Windows.Forms.SplitContainer splitExif;
        private PhotoJanitor.PreviewPanel previewExif;
        private System.Windows.Forms.ColumnHeader colExifFile;
        private System.Windows.Forms.ColumnHeader colExifDate;
        private System.Windows.Forms.ColumnHeader colExifNewDate;
        private System.Windows.Forms.ColumnHeader colExifLocation;
        private System.Windows.Forms.GroupBox gbExifDate;
        private System.Windows.Forms.Label lblExifReference;
        private System.Windows.Forms.Label lblExifCorrectDate;
        private System.Windows.Forms.DateTimePicker dtpExifCorrectDate;
        private System.Windows.Forms.Label lblExifOffset;
        private System.Windows.Forms.Button btnExifApplyDate;
        private System.Windows.Forms.Button btnExifDateFromName;
        private System.Windows.Forms.GroupBox gbExifLocation;
        private System.Windows.Forms.Label lblExifCoordinates;
        private System.Windows.Forms.TextBox txtExifCoordinates;
        private System.Windows.Forms.Button btnExifShowMap;
        private System.Windows.Forms.CheckBox chkExifOverwriteLocation;
        private System.Windows.Forms.Button btnExifApplyLocation;
        private System.Windows.Forms.Label lblExifLocationSource;
        private System.Windows.Forms.Button btnExifLocationFromPhoto;
        private System.Windows.Forms.Label lblExifFavorites;
        private System.Windows.Forms.ComboBox cmbExifFavorites;
        private System.Windows.Forms.Button btnExifSaveFavorite;
        private System.Windows.Forms.Button btnExifDeleteFavorite;
        private System.ComponentModel.BackgroundWorker backGroundWExifLoad;
        private System.ComponentModel.BackgroundWorker backGroundWExifApply;
        private System.Windows.Forms.CheckBox chkIncludeSubdirectories;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.CheckBox chkFoldersYearMonth;
        private System.Windows.Forms.RadioButton rdbVideos;
        private System.Windows.Forms.RadioButton rdbPictures;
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
        private System.ComponentModel.BackgroundWorker backGroundWDeleteDups;
        private System.Windows.Forms.OpenFileDialog opFileDialog;
        private System.Windows.Forms.Label lblDupFileType;
        private System.Windows.Forms.ComboBox cmbDupFileType;
        private System.Windows.Forms.Button btnSelectAll;
        private System.Windows.Forms.CheckBox chkDupSubdirs;
        private System.Windows.Forms.Label lblDupKeep;
        private System.Windows.Forms.ComboBox cmbDupKeep;
        private System.Windows.Forms.TextBox txtDupKeepFolder;
        private System.Windows.Forms.Button btnDupKeepFolder;
        private System.Windows.Forms.SplitContainer splitDups;
        private System.Windows.Forms.Button btnDupUncheckAll;
        private System.Windows.Forms.Label lblDupSummary;
        private PhotoJanitor.PreviewPanel previewDup;
        private System.Windows.Forms.CheckBox chkSeparateScreenshots;
        private System.Windows.Forms.TabPage tabScreenshots;
        private System.Windows.Forms.Label lblScreenshotsFolder;
        private System.Windows.Forms.TextBox txtScreenshotsFolder;
        private System.Windows.Forms.Button btnSelectScreenshotsFolder;
        private System.Windows.Forms.CheckBox chkScreenshotsSubdirs;
        private System.Windows.Forms.Button btnFindScreenshots;
        private System.Windows.Forms.ListView lvScreenshots;
        private System.Windows.Forms.SplitContainer splitScreenshots;
        private PhotoJanitor.PreviewPanel previewScreenshot;
        private System.Windows.Forms.ColumnHeader colScreenshotFile;
        private System.Windows.Forms.ColumnHeader colScreenshotReason;
        private System.Windows.Forms.ColumnHeader colScreenshotLocation;
        private System.Windows.Forms.Button btnMoveScreenshots;
        private System.ComponentModel.BackgroundWorker backGroundWScreenshots;
        private System.ComponentModel.BackgroundWorker backGroundWMoveScreenshots;
        private System.Windows.Forms.Button btnScreenshotsCheckAll;
        private System.Windows.Forms.Button btnScreenshotsUncheckAll;
        private System.Windows.Forms.Button btnExifCheckAll;
        private System.Windows.Forms.Button btnExifUncheckAll;
        private System.Windows.Forms.ComboBox cmbExifFilter;
        private System.Windows.Forms.Label lblExifCount;
        private System.Windows.Forms.Label lblScreenshotsCount;
    }
}

