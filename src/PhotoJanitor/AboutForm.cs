using PhotoJanitor.Properties;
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

namespace PhotoJanitor
{
    public partial class AboutForm : LocalizedForm
    {
        public AboutForm()
        {
            InitializeComponent();
            Text = "PhotoJanitor " + typeof(AboutForm).Assembly.GetName().Version.ToString(3);
            // The text box only breaks lines with \r\n, and the resources store just \n
            txtAbout.Text = Resources.ResourceManager.GetString("AboutMessage", GlobalUICulture)
                .Replace("\r\n", "\n").Replace("\n", "\r\n");
            // Otherwise the whole text appears selected when the window opens
            Shown += (s, e) => txtAbout.Select(0, 0);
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
