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
            this.btnRename = new System.Windows.Forms.Button();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.txtDestFolder = new System.Windows.Forms.TextBox();
            this.btnSelectFolderDest = new System.Windows.Forms.Button();
            this.txtExtension = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btnSelectFolderSrc
            // 
            this.btnSelectFolderSrc.Location = new System.Drawing.Point(380, 15);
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
            this.txtSrcFolder.Location = new System.Drawing.Point(16, 19);
            this.txtSrcFolder.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtSrcFolder.Name = "txtSrcFolder";
            this.txtSrcFolder.Size = new System.Drawing.Size(361, 20);
            this.txtSrcFolder.TabIndex = 1;
            this.txtSrcFolder.Text = "\\\\ASUSANGEL\\aaa";
            // 
            // btnRename
            // 
            this.btnRename.Location = new System.Drawing.Point(16, 131);
            this.btnRename.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnRename.Name = "btnRename";
            this.btnRename.Size = new System.Drawing.Size(113, 25);
            this.btnRename.TabIndex = 2;
            this.btnRename.Text = "GO";
            this.btnRename.UseVisualStyleBackColor = true;
            this.btnRename.Click += new System.EventHandler(this.btnRename_Click);
            // 
            // txtDestFolder
            // 
            this.txtDestFolder.Location = new System.Drawing.Point(16, 63);
            this.txtDestFolder.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtDestFolder.Name = "txtDestFolder";
            this.txtDestFolder.Size = new System.Drawing.Size(361, 20);
            this.txtDestFolder.TabIndex = 4;
            this.txtDestFolder.Text = "\\\\ASUSANGEL\\destino";
            // 
            // btnSelectFolderDest
            // 
            this.btnSelectFolderDest.Location = new System.Drawing.Point(380, 58);
            this.btnSelectFolderDest.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnSelectFolderDest.Name = "btnSelectFolderDest";
            this.btnSelectFolderDest.Size = new System.Drawing.Size(181, 27);
            this.btnSelectFolderDest.TabIndex = 3;
            this.btnSelectFolderDest.Text = "Select Destination Folder...";
            this.btnSelectFolderDest.UseVisualStyleBackColor = true;
            this.btnSelectFolderDest.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtExtension
            // 
            this.txtExtension.Location = new System.Drawing.Point(16, 103);
            this.txtExtension.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtExtension.Name = "txtExtension";
            this.txtExtension.Size = new System.Drawing.Size(91, 20);
            this.txtExtension.TabIndex = 5;
            this.txtExtension.Text = "jpg";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(651, 357);
            this.Controls.Add(this.txtExtension);
            this.Controls.Add(this.txtDestFolder);
            this.Controls.Add(this.btnSelectFolderDest);
            this.Controls.Add(this.btnRename);
            this.Controls.Add(this.txtSrcFolder);
            this.Controls.Add(this.btnSelectFolderSrc);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Form1";
            this.Text = "Media Manager";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSelectFolderSrc;
        private System.Windows.Forms.TextBox txtSrcFolder;
        private System.Windows.Forms.Button btnRename;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.TextBox txtDestFolder;
        private System.Windows.Forms.Button btnSelectFolderDest;
        private System.Windows.Forms.TextBox txtExtension;
    }
}

