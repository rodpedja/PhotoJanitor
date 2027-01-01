using System.Collections;
using System.Globalization;
using System.Windows.Forms;

namespace PhotoJanitor
{
    /// <summary>
    /// Sorts the rows of a list by the text of a column.
    /// </summary>
    internal class ListViewColumnSorter : IComparer
    {
        public ListViewColumnSorter(int column, bool descending)
        {
            Column = column;
            Descending = descending;
        }

        public int Column { get; }
        public bool Descending { get; }

        public int Compare(object x, object y)
        {
            var first = (ListViewItem) x;
            var second = (ListViewItem) y;
            var result = CompareTexts(first.SubItems[Column].Text, second.SubItems[Column].Text);
            if (result == 0)
            {
                // Rows with the same value are kept by name
                return CompareTexts(first.Text, second.Text);
            }
            return Descending ? -result : result;
        }

        private static int CompareTexts(string first, string second)
        {
            return string.Compare(first, second, CultureInfo.CurrentCulture, CompareOptions.IgnoreCase | CompareOptions.StringSort);
        }
    }
}
