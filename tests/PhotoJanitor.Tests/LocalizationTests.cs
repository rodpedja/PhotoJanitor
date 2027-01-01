using System;
using System.Globalization;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PhotoJanitor.Tests
{
    [TestClass]
    public class LocalizationTests
    {
        private static string ControlText(MainForm form, string field)
        {
            var value = typeof(MainForm).GetField(field, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(form);
            return value is ColumnHeader column ? column.Text : ((Control) value).Text;
        }

        [TestMethod]
        public void Spanish_texts_are_applied_even_if_the_thread_culture_is_already_spanish()
        {
            Sta.Run(() =>
            {
                Thread.CurrentThread.CurrentUICulture = new CultureInfo("es-ES");
                using (var form = new MainForm())
                {
                    form.GlobalUICulture = new CultureInfo("es-ES");

                    Assert.AreEqual("Capturas de pantalla", ControlText(form, "tabScreenshots"));
                    Assert.AreEqual("Buscar capturas", ControlText(form, "btnFindScreenshots"));
                    Assert.AreEqual("Iniciar", ControlText(form, "btnStart"));
                    Assert.AreEqual("Motivo", ControlText(form, "colScreenshotReason"));
                    Assert.AreEqual("Fecha y ubicación EXIF", ControlText(form, "tabExifDateChange"));
                    Assert.AreEqual("Nueva fecha", ControlText(form, "colExifNewDate"));
                }
            });
        }

        [TestMethod]
        public void Switching_to_english_updates_the_texts()
        {
            Sta.Run(() =>
            {
                using (var form = new MainForm())
                {
                    form.GlobalUICulture = new CultureInfo("es-ES");
                    form.GlobalUICulture = new CultureInfo("en-US");

                    Assert.AreEqual("Screenshots", ControlText(form, "tabScreenshots"));
                    Assert.AreEqual("Find Screenshots", ControlText(form, "btnFindScreenshots"));
                    Assert.AreEqual("Reason", ControlText(form, "colScreenshotReason"));
                }
            });
        }

        [TestMethod]
        [DataRow("en-US")]
        [DataRow("es-ES")]
        public void Every_message_is_translated(string culture)
        {
            var names = new[]
            {
                "PathNotExist", "DestFolderRequired", "OperationFailed", "SortCompleted",
                "ExifCompleted", "MesDialogNoFiles", "MesDialogConfirmDelete", "DupAllCopiesSelected",
                "DupNoneFound", "ScreenshotsNoneFound", "ScreenshotsConfirmMove", "ScreenshotsMoved",
                "ColumnFile", "ColumnReason", "Cancel", "ProgressCancelling", "ProgressSearchingFiles",
                "ProgressSorting", "ProgressScreenshots", "ProgressCompleted",
                "MesDialogExifDateModification", "TitleExifDateConfirmation", "ProgressReadingExif",
                "ProgressSavingExif", "ExifSelectReference", "ExifReference", "ExifReferenceNoDate", "ExifOffset",
                "ExifNothingToChange", "InvalidCoordinates", "ExifConfirmLocation", "ColumnDateTaken",
                "ColumnNewDate", "ColumnLocation", "ProgressMovingScreenshots", "MenuCopy", "MenuCopyPath", "MenuOpen",
                "MenuOpenFolder", "MenuCopyCoordinates", "MenuUseLocation", "MenuShowMap", "CheckAll", "UncheckAll",
                "MesDialogConfirmDeletePermanent", "ProgressDeletingDuplicates", "DupDeleted",
                "PreviewSelect", "PreviewLoading", "PreviewError", "ExifLocationFrom", "ExifPhotoWithoutLocation",
                "ExifSelectLocationPhoto", "PictureFilesFilter", "ExifConfirmDateFromName", "ExifSomeWithoutDateInName",
                "ExifNoDateInNames", "DupGroupTitle", "DupSummary", "DupKeepOldest", "DupKeepShortestPath",
                "DupKeepInFolder", "DupKeepFirstFound", "DupGroupsWithoutCopyInFolder", "MenuKeepThis", "DupCreated", "FavoriteTitle", "FavoriteNamePrompt",
                "FavoriteReplace", "FavoriteDeleteConfirm", "FavoriteSelect", "FavoriteSaveTooltip", "FavoriteDeleteTooltip",
                "FavoritesFileTooltip", "ExifLocationFavorite", "Ok", "PreviewProperty", "PreviewValue", "PreviewFile",
                "PreviewSize", "PreviewResolution",
                "DupFileTypePhotos", "DupFileTypeVideos", "DupFileTypePhotosAndVideos", "DupFileTypeAll",
                "ProgressDupSample", "ProgressDupRead", "ProgressDupSpeed", "DupCancelled", "DupCancelledNoResults",
                "FilesNotRead", "ViewLog", "Close", "ExifFilterAll", "ExifFilterWithoutLocation", "ExifFilterWithoutDate",
                "ExifFilterWithLocation", "ExifCount", "ExifCountFiltered", "ScreenshotsCount", "ExifReadOnly",
                "MenuDelete", "KeyDelete", "MesDialogConfirmDeleteOne", "MesDialogConfirmDeleteOnePermanent",
                "DupGroupOnlyMetadata", "DupIgnoreMetadataTooltip", "ProgressDupHeaders"
            };
            var reasons = new[] { ScreenshotReason.FileName, ScreenshotReason.Metadata, ScreenshotReason.ScreenFormat };

            var resources = Properties.Resources.ResourceManager;
            foreach (var name in names)
            {
                Assert.IsFalse(string.IsNullOrEmpty(resources.GetString(name, new CultureInfo(culture))), name);
            }
            foreach (var reason in reasons)
            {
                Assert.IsFalse(string.IsNullOrEmpty(resources.GetString("ScreenshotReason" + reason, new CultureInfo(culture))), reason.ToString());
            }
        }
    }
}
