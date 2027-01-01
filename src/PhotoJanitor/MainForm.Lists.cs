using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace PhotoJanitor
{
    /// <summary>
    /// Sorting, filter and counters of the result lists.
    /// </summary>
    public partial class MainForm
    {
        private enum ExifFilter
        {
            All,
            WithoutLocation,
            WithoutDate,
            WithLocation
        }

        // Every loaded picture; the list only has the ones of the filter
        private readonly List<ListViewItem> _exifItems = new List<ListViewItem>();

        // Picture the date offset is computed from
        private ExifPhoto _exifReference;

        private bool _fillingList;

        private bool _countUpdatePending;

        private void AddListSortingAndCounters()
        {
            lvScreenshots.ColumnClick += List_ColumnClick;
            lvExif.ColumnClick += List_ColumnClick;
            lvScreenshots.ItemChecked += (s, e) => QueueCountUpdate();
            lvExif.ItemChecked += (s, e) => QueueCountUpdate();
        }

        private void List_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            var list = (ListView) sender;
            var current = list.ListViewItemSorter as ListViewColumnSorter;
            list.ListViewItemSorter = new ListViewColumnSorter(e.Column, current?.Column == e.Column && !current.Descending);
            SetColumnHeaders();
        }

        private void SetColumnHeaders()
        {
            colScreenshotFile.Text = GetString("ColumnFile");
            colScreenshotReason.Text = GetString("ColumnReason");
            colScreenshotLocation.Text = GetString("ColumnLocation");
            colExifFile.Text = GetString("ColumnFile");
            colExifDate.Text = GetString("ColumnDateTaken");
            colExifNewDate.Text = GetString("ColumnNewDate");
            colExifLocation.Text = GetString("ColumnLocation");
            foreach (var list in new[] { lvScreenshots, lvExif })
            {
                if (list.ListViewItemSorter is ListViewColumnSorter sorter)
                {
                    list.Columns[sorter.Column].Text += sorter.Descending ? " ▼" : " ▲";
                }
            }
        }

        /// <summary>
        /// Fills the filters in the current language, keeping the selected one.
        /// </summary>
        private void UpdateExifFilters()
        {
            var selected = Math.Max(cmbExifFilter.SelectedIndex, 0);
            cmbExifFilter.Items.Clear();
            foreach (ExifFilter filter in Enum.GetValues(typeof(ExifFilter)))
            {
                cmbExifFilter.Items.Add(GetString("ExifFilter" + filter));
            }
            cmbExifFilter.SelectedIndex = selected;
        }

        private void cmbExifFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowExifItems();
        }

        private static bool Matches(ExifPhoto photo, ExifFilter filter)
        {
            switch (filter)
            {
                case ExifFilter.WithoutLocation:
                    return !photo.HasLocation;
                case ExifFilter.WithoutDate:
                    return !photo.DateTaken.HasValue;
                case ExifFilter.WithLocation:
                    return photo.HasLocation;
                default:
                    return true;
            }
        }

        private void ShowExifItems()
        {
            var filter = (ExifFilter) Math.Max(cmbExifFilter.SelectedIndex, 0);
            FillList(lvExif, _exifItems.Where(i => Matches((ExifPhoto) i.Tag, filter)).ToArray());
            UpdateExifReference();
        }

        /// <summary>
        /// Replaces the rows at once: one by one, a sorted list would be sorted again after each of them.
        /// </summary>
        private void FillList(ListView list, ListViewItem[] items)
        {
            _fillingList = true;
            try
            {
                list.BeginUpdate();
                list.Items.Clear();
                list.Items.AddRange(items);
                list.EndUpdate();
            }
            finally
            {
                _fillingList = false;
            }
            UpdateCounts();
        }

        private void QueueCountUpdate()
        {
            // Raised once per row when all of them are checked, so they are counted only once
            if (_fillingList || _countUpdatePending || !IsHandleCreated)
            {
                return;
            }
            _countUpdatePending = true;
            BeginInvoke(new Action(() =>
            {
                _countUpdatePending = false;
                UpdateCounts();
            }));
        }

        private void UpdateCounts()
        {
            var screenshots = lvScreenshots.Items.Count;
            lblScreenshotsCount.Text = screenshots == 0
                ? string.Empty
                : string.Format(GetString("ScreenshotsCount"), screenshots, CountChecked(lvScreenshots));

            var photos = _exifItems.Select(i => (ExifPhoto) i.Tag).ToList();
            var shown = lvExif.Items.Count;
            lblExifCount.Text = photos.Count == 0
                ? string.Empty
                : string.Format(GetString(shown == photos.Count ? "ExifCount" : "ExifCountFiltered"), photos.Count,
                    CountChecked(lvExif), photos.Count(p => !p.HasLocation), photos.Count(p => !p.DateTaken.HasValue), shown);
            toolTip.SetToolTip(lblExifCount, lblExifCount.Text);
        }

        private static int CountChecked(ListView list)
        {
            return list.Items.Cast<ListViewItem>().Count(i => i.Checked);
        }
    }
}
