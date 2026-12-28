using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using log4net;

namespace MediaManager
{
    /// <summary>
    /// Shows a preview of a picture, loaded in the background so the window does not freeze with slow folders (NAS).
    /// </summary>
    public class PreviewPanel : UserControl
    {
        // Big enough for an enlarged window, small enough to decode fast
        private const int MaxPreviewSize = 800;

        private static readonly ILog Log = LogManager.GetLogger(typeof(PreviewPanel));

        private readonly PictureBox _picture = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, Visible = false };
        private readonly Label _message = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, ForeColor = SystemColors.GrayText };
        private string _path;
        private int _request;

        public PreviewPanel()
        {
            BorderStyle = BorderStyle.FixedSingle;
            BackColor = SystemColors.Window;
            Controls.Add(_picture);
            Controls.Add(_message);
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string EmptyText { get; set; } = "Select a picture to see it";

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string LoadingText { get; set; } = "Loading...";

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ErrorText { get; set; } = "The preview cannot be shown";

        /// <summary>
        /// Path of the picture shown, null if there is none.
        /// </summary>
        [Browsable(false)]
        public string Path => _path;

        /// <summary>
        /// Shows the picture, or the empty message if path is null.
        /// </summary>
        public async void ShowFile(string path)
        {
            if (string.Equals(path, _path, StringComparison.OrdinalIgnoreCase) && (path == null || _picture.Image != null))
            {
                return;
            }

            _path = path;
            var request = ++_request;
            SetImage(null);
            if (path == null)
            {
                ShowMessage(EmptyText);
                return;
            }

            ShowMessage(LoadingText);
            Bitmap image = null;
            try
            {
                image = await Task.Run(() => ImagePreview.Load(path, MaxPreviewSize));
            }
            catch (Exception ex)
            {
                Log.Warn($"Could not preview {path}: {ex.Message}");
            }

            // Another picture was selected while this one was loading
            if (request != _request || IsDisposed)
            {
                image?.Dispose();
                return;
            }

            if (image == null)
            {
                ShowMessage(ErrorText);
            }
            else
            {
                SetImage(image);
            }
        }

        /// <summary>
        /// Updates the message shown after the texts change (language switch).
        /// </summary>
        public void RefreshMessage()
        {
            if (_path == null)
            {
                ShowMessage(EmptyText);
            }
        }

        private void ShowMessage(string text)
        {
            _message.Text = text;
            _message.Visible = true;
            _picture.Visible = false;
        }

        private void SetImage(Image image)
        {
            var old = _picture.Image;
            _picture.Image = image;
            old?.Dispose();
            if (image != null)
            {
                _picture.Visible = true;
                _message.Visible = false;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                SetImage(null);
            }
            base.Dispose(disposing);
        }
    }
}
