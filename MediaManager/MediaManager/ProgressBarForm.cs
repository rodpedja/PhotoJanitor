using System.Windows.Forms;

namespace MediaManager
{
    public partial class ProgressBarForm : Form
    {
        public ProgressBarForm()
        {
            InitializeComponent();
        }

        public void SetProgressBarValue(int value)
        {
            myProgressBar.Value = value;
            lblProgress.Text = string.Format("{0} % Completed", value);
        }
    }
}