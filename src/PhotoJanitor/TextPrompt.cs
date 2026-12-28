using System.Drawing;
using System.Windows.Forms;

namespace PhotoJanitor
{
    /// <summary>
    /// Small dialog that asks for a text (Windows Forms has no InputBox).
    /// </summary>
    public class TextPrompt : Form
    {
        private readonly TextBox _text = new TextBox { Location = new Point(12, 32), Size = new Size(296, 20) };

        private TextPrompt(string title, string prompt, string text, string ok, string cancel)
        {
            Text = title;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(320, 95);

            var label = new Label { Text = prompt, Location = new Point(12, 12), AutoSize = true };
            _text.Text = text;
            var okButton = new Button { Text = ok, DialogResult = DialogResult.OK, Location = new Point(152, 62), Size = new Size(75, 23) };
            var cancelButton = new Button { Text = cancel, DialogResult = DialogResult.Cancel, Location = new Point(233, 62), Size = new Size(75, 23) };
            Controls.AddRange(new Control[] { label, _text, okButton, cancelButton });
            AcceptButton = okButton;
            CancelButton = cancelButton;
        }

        /// <returns>The text written, or null if the dialog is cancelled or the text is empty</returns>
        public static string Show(IWin32Window owner, string title, string prompt, string text, string ok, string cancel)
        {
            using (var dialog = new TextPrompt(title, prompt, text, ok, cancel))
            {
                return dialog.ShowDialog(owner) == DialogResult.OK && !string.IsNullOrWhiteSpace(dialog._text.Text)
                    ? dialog._text.Text.Trim()
                    : null;
            }
        }
    }
}
