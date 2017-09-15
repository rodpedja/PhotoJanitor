using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Forms;

namespace MediaManager
{
    public partial class LocalizedForm : Form
    {
        protected CultureInfo culture;
        protected ComponentResourceManager resManager;

        public LocalizedForm()
        {
            resManager = new ComponentResourceManager(GetType());
            culture = CultureInfo.CurrentUICulture;
        }

        /// <summary>
        ///     Current culture of this form
        /// </summary>
        [Browsable(false)]
        [Description("Current culture of this form")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public CultureInfo Culture
        {
            get => culture;
            set
            {
                if (culture != value)
                {
                    ApplyResources(this, value);

                    culture = value;
                    OnCultureChanged();
                }
            }
        }

        /// <summary>
        ///     Occurs when current UI culture is changed
        /// </summary>
        [Browsable(true)]
        [Description("Occurs when current UI culture is changed")]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [Category("Property Changed")]
        public event EventHandler CultureChanged;

        private void ApplyResources(Control parent, CultureInfo culture)
        {
            resManager.ApplyResources(parent, parent.Name, culture);

            foreach (Control ctl in parent.Controls)
                ApplyResources(ctl, culture);
        }

        protected void OnCultureChanged()
        {
            var temp = CultureChanged;
            temp?.Invoke(this, EventArgs.Empty);
        }
    }
}