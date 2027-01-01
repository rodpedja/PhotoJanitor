using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using log4net;
using log4net.Appender;

namespace PhotoJanitor
{
    /// <summary>
    /// Shows the result of an operation together with the files that failed and why.
    /// </summary>
    public class ErrorsForm : Form
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(ErrorsForm));

        public ErrorsForm(string title, string summary, IReadOnlyCollection<FileError> errors, Func<string, string> getString)
        {
            Text = title;
            StartPosition = FormStartPosition.CenterParent;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ShowIcon = false;
            ClientSize = new Size(640, 320);
            MinimumSize = new Size(420, 240);

            var label = new Label { Text = summary, Location = new Point(12, 10), Size = new Size(616, 45), AutoEllipsis = true };
            label.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            var list = new ListView
            {
                View = View.Details,
                FullRowSelect = true,
                ShowItemToolTips = true,
                Location = new Point(12, 60),
                Size = new Size(616, 215),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            list.Columns.Add(getString("ColumnFile"), 300);
            list.Columns.Add(getString("ColumnReason"), 292);
            list.Items.AddRange(errors.Select(error =>
            {
                var item = new ListViewItem(Path.GetFileName(error.Path)) { ToolTipText = error.Path + Environment.NewLine + error.Reason };
                item.SubItems.Add(error.Reason);
                return item;
            }).ToArray());

            var copy = new Button { Text = getString("MenuCopy"), Location = new Point(12, 285), Size = new Size(100, 25), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            copy.Click += (s, e) => Clipboard.SetText(GetText(errors));
            var logPath = GetLogPath();
            var viewLog = new Button { Text = getString("ViewLog"), Location = new Point(118, 285), Size = new Size(100, 25), Anchor = AnchorStyles.Bottom | AnchorStyles.Left };
            viewLog.Enabled = File.Exists(logPath);
            viewLog.Click += (s, e) => OpenLog(logPath);
            var close = new Button { Text = getString("Close"), DialogResult = DialogResult.OK, Location = new Point(528, 285), Size = new Size(100, 25), Anchor = AnchorStyles.Bottom | AnchorStyles.Right };

            Controls.AddRange(new Control[] { label, list, copy, viewLog, close });
            AcceptButton = close;
            CancelButton = close;
        }

        /// <summary>
        /// One line per file, with the full path and the reason separated by a tab.
        /// </summary>
        internal static string GetText(IEnumerable<FileError> errors)
        {
            return string.Join(Environment.NewLine, errors.Select(e => e.Path + "\t" + e.Reason));
        }

        internal static string GetLogPath()
        {
            return LogManager.GetRepository(typeof(ErrorsForm).Assembly).GetAppenders().OfType<FileAppender>().FirstOrDefault()?.File;
        }

        private void OpenLog(string path)
        {
            try
            {
                try
                {
                    Process.Start(path);
                }
                catch (System.ComponentModel.Win32Exception)
                {
                    // No program is associated with .log files
                    Process.Start("notepad.exe", $"\"{path}\"");
                }
            }
            catch (Exception ex)
            {
                Log.Error($"Could not open {path}", ex);
                MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
