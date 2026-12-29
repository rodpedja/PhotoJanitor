using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using log4net;

namespace PhotoJanitor
{
    /// <summary>
    /// Shows a preview of a picture and, under it, its file size, resolution and EXIF properties. Everything is loaded
    /// in the background so the window does not freeze with slow folders (NAS).
    /// </summary>
    public class PreviewPanel : UserControl
    {
        // Big enough for an enlarged window, small enough to decode fast
        private const int MaxPreviewSize = 800;

        private static readonly ILog Log = LogManager.GetLogger(typeof(PreviewPanel));

        private readonly SplitContainer _split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Horizontal,
            SplitterWidth = 4,
            Panel1MinSize = 60,
            Panel2MinSize = 40
        };
        private readonly PictureBox _picture = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, Visible = false };
        private readonly Label _message = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, ForeColor = SystemColors.GrayText };
        private readonly ListView _details = new ListView
        {
            Dock = DockStyle.Fill,
            View = View.Details,
            FullRowSelect = true,
            HeaderStyle = ColumnHeaderStyle.Nonclickable,
            BorderStyle = BorderStyle.None,
            ShowItemToolTips = true
        };
        private readonly ColumnHeader _nameColumn = new ColumnHeader();
        private readonly ColumnHeader _valueColumn = new ColumnHeader();
        private string _path;
        private int _request;
        private PictureDetails _shownDetails;
        private bool _splitPlaced;

        public PreviewPanel()
        {
            BorderStyle = BorderStyle.FixedSingle;
            BackColor = SystemColors.Window;
            _split.Panel1.Controls.Add(_picture);
            _split.Panel1.Controls.Add(_message);
            _details.Columns.AddRange(new[] { _nameColumn, _valueColumn });
            _details.Resize += (s, e) => SizeColumns();
            _details.KeyDown += Details_KeyDown;
            _split.Panel2.Controls.Add(_details);
            Controls.Add(_split);
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string EmptyText { get; set; } = "Select a picture to see it";

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string LoadingText { get; set; } = "Loading...";

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ErrorText { get; set; } = "The preview cannot be shown";

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string PropertyText { get; set; } = "Property";

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ValueText { get; set; } = "Value";

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string FileText { get; set; } = "File";

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SizeText { get; set; } = "Size";

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ResolutionText { get; set; } = "Resolution";

        /// <summary>
        /// Path of the picture shown, null if there is none.
        /// </summary>
        [Browsable(false)]
        public string Path => _path;

        /// <summary>
        /// Shows the picture and its details, or the empty message if path is null.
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
            ShowDetails(null);
            if (path == null)
            {
                ShowMessage(EmptyText);
                return;
            }

            ShowMessage(LoadingText);
            // The details are read even if the picture cannot be shown (e.g. HEIC without the Windows codec)
            var imageTask = Task.Run(() => ImagePreview.Load(path, MaxPreviewSize));
            var detailsTask = Task.Run(() => PictureDetails.Read(path));
            Bitmap image = null;
            PictureDetails details = null;
            try
            {
                image = await imageTask;
            }
            catch (Exception ex)
            {
                Log.Warn($"Could not preview {path}: {ex.Message}");
            }
            try
            {
                details = await detailsTask;
            }
            catch (Exception ex)
            {
                Log.Warn($"Could not read the details of {path}: {ex.Message}");
            }

            // Another picture was selected while this one was loading
            if (request != _request || IsDisposed)
            {
                image?.Dispose();
                return;
            }

            ShowDetails(details);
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
        /// Updates the texts shown after they change (language switch).
        /// </summary>
        public void RefreshMessage()
        {
            if (_path == null)
            {
                ShowMessage(EmptyText);
            }
            ShowDetails(_shownDetails);
        }

        /// <summary>
        /// "2,456 KB (2.4 MB)"
        /// </summary>
        public static string FormatFileSize(long bytes, CultureInfo culture)
        {
            var kb = Math.Ceiling(bytes / 1024.0).ToString("N0", culture) + " KB";
            return bytes >= 1024 * 1024 ? $"{kb} ({DuplicateKeeper.FormatSize(bytes, culture)})" : kb;
        }

        private void ShowDetails(PictureDetails details)
        {
            _shownDetails = details;
            _nameColumn.Text = PropertyText;
            _valueColumn.Text = ValueText;
            _details.BeginUpdate();
            _details.Items.Clear();
            _details.Groups.Clear();
            if (details != null)
            {
                var file = new ListViewGroup(FileText);
                _details.Groups.Add(file);
                AddDetail(file, SizeText, FormatFileSize(details.Size, CultureInfo.CurrentCulture));
                if (details.Width > 0)
                {
                    AddDetail(file, ResolutionText, $"{details.Width} x {details.Height}");
                }
                foreach (var properties in details.Properties.GroupBy(p => p.Group))
                {
                    var group = new ListViewGroup(properties.Key);
                    _details.Groups.Add(group);
                    foreach (var property in properties)
                    {
                        AddDetail(group, property.Name, property.Value);
                    }
                }
            }
            _details.EndUpdate();
            SizeColumns();
        }

        private void AddDetail(ListViewGroup group, string name, string value)
        {
            var item = new ListViewItem(name, group) { ToolTipText = $"{name}: {value}" };
            item.SubItems.Add(value);
            _details.Items.Add(item);
        }

        private void SizeColumns()
        {
            // The vertical scroll bar is always discounted, so the columns never need a horizontal one
            var width = _details.ClientSize.Width - SystemInformation.VerticalScrollBarWidth;
            _nameColumn.Width = Math.Max(60, width * 45 / 100);
            _valueColumn.Width = Math.Max(60, width - _nameColumn.Width);
        }

        private void Details_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.C && _details.SelectedItems.Count > 0)
            {
                Clipboard.SetText(string.Join(Environment.NewLine, _details.SelectedItems.Cast<ListViewItem>()
                    .Select(i => $"{i.Text}: {i.SubItems[1].Text}")));
                e.Handled = true;
            }
            else if (e.Control && e.KeyCode == Keys.A)
            {
                foreach (ListViewItem item in _details.Items)
                {
                    item.Selected = true;
                }
                e.Handled = true;
            }
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            // The picture takes a bit more than half of the height the first time the panel has a real size
            if (!_splitPlaced && Height > _split.Panel1MinSize + _split.Panel2MinSize + 40)
            {
                _split.SplitterDistance = Height * 55 / 100;
                _splitPlaced = true;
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
