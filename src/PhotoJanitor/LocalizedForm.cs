using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Forms;

namespace PhotoJanitor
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
            get { return this.culture; }
            set
            {
                if (this.culture != value)
                {
                    this.ApplyResources(this, value);

                    this.culture = value;
                    this.OnCultureChanged();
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

            // The items of a menu are not controls
            if (parent is ToolStrip strip)
                ApplyResources(strip.Items, culture);
        }

        private void ApplyResources(ToolStripItemCollection items, CultureInfo culture)
        {
            foreach (ToolStripItem item in items)
            {
                resManager.ApplyResources(item, item.Name, culture);
                if (item is ToolStripDropDownItem dropDown)
                    ApplyResources(dropDown.DropDownItems, culture);
            }
        }

        protected void OnCultureChanged()
        {
            var temp = CultureChanged;
            temp?.Invoke(this, EventArgs.Empty);
        }
    }
}