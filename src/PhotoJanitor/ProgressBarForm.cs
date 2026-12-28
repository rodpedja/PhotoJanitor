using System;
using System.Windows.Forms;

namespace PhotoJanitor
{
    public partial class ProgressBarForm : Form
    {
        private bool _running;
        private string _completedFormat = "{0} % Completed";
        private string _cancellingText;

        /// <summary>
        /// Raised when the user clicks Cancel or closes the window while the work is running.
        /// </summary>
        public event EventHandler CancelRequested;

        public ProgressBarForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Prepares the window for a new operation. Call it before ShowDialog.
        /// </summary>
        /// <param name="completedFormat">Percentage text, {0} is the percentage</param>
        public void Start(string title, string completedFormat, string cancelText, string cancellingText)
        {
            _running = true;
            Text = title;
            _completedFormat = completedFormat;
            _cancellingText = cancellingText;
            btnCancel.Text = cancelText;
            btnCancel.Enabled = true;
            SetProgressBarValue(0, string.Empty, string.Empty);
        }

        /// <summary>
        /// Closes the window once the operation has finished.
        /// </summary>
        public void Finish()
        {
            _running = false;
            SetProgressBarValue(0, string.Empty, string.Empty);
            Close();
        }

        public void SetProgressBarValue(int value, string status = null, string file = null)
        {
            myProgressBar.Value = value;
            lblProgress.Text = string.Format(_completedFormat, value);
            if (status != null && btnCancel.Enabled)
            {
                lblStatus.Text = status;
            }
            if (file != null)
            {
                lblFile.Text = file;
            }
        }

        private void RequestCancel()
        {
            btnCancel.Enabled = false;
            lblStatus.Text = _cancellingText;
            CancelRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            RequestCancel();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Closing the window does not stop the work, so it is handled as a cancellation
            if (_running && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                if (btnCancel.Enabled)
                {
                    RequestCancel();
                }
            }
            base.OnFormClosing(e);
        }
    }
}
