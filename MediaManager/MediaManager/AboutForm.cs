using MediaManager.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MediaManager
{
    public partial class AboutForm : LocalizedForm
    {
        public AboutForm()
        {
            InitializeComponent();
            txtAbout.Text = Resources.ResourceManager.GetString("AboutMessage", GlobalUICulture);
        }

        private void btnDonate_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("https://www.paypal.com/cgi-bin/webscr?cmd=_s-xclick&hosted_button_id=WAHYD2GXHY8AC");
        }

        public CultureInfo GlobalUICulture
        {
            get { return Thread.CurrentThread.CurrentUICulture; }
            set
            {
                if (GlobalUICulture.Equals(value) == false)
                {
                    foreach (var form in Application.OpenForms.OfType<LocalizedForm>())
                    {
                        form.Culture = value;
                    }
                    Culture = value;
                    Thread.CurrentThread.CurrentUICulture = value;
                }
            }
        }
    }
}
