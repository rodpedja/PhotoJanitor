using System;
using System.Globalization;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MediaManager.Tests
{
    [TestClass]
    public class LocalizationTests
    {
        private static string ControlText(MainForm form, string field)
        {
            var value = typeof(MainForm).GetField(field, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(form);
            return value is ColumnHeader column ? column.Text : ((Control) value).Text;
        }

        /// <summary>
        /// Windows Forms controls must be created in an STA thread.
        /// </summary>
        private static void RunInSta(Action action)
        {
            Exception error = null;
            var thread = new Thread(() =>
            {
                try
                {
                    action();
                }
                catch (Exception ex)
                {
                    error = ex;
                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();
            if (error != null)
            {
                throw new AssertFailedException(error.Message, error);
            }
        }

        [TestMethod]
        public void Spanish_texts_are_applied_even_if_the_thread_culture_is_already_spanish()
        {
            RunInSta(() =>
            {
                Thread.CurrentThread.CurrentUICulture = new CultureInfo("es-ES");
                using (var form = new MainForm())
                {
                    form.GlobalUICulture = new CultureInfo("es-ES");

                    Assert.AreEqual("Capturas de pantalla", ControlText(form, "tabScreenshots"));
                    Assert.AreEqual("Buscar capturas", ControlText(form, "btnFindScreenshots"));
                    Assert.AreEqual("Iniciar", ControlText(form, "btnStart"));
                    Assert.AreEqual("Motivo", ControlText(form, "colScreenshotReason"));
                }
            });
        }

        [TestMethod]
        public void Switching_to_english_updates_the_texts()
        {
            RunInSta(() =>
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
                "PathNotExist", "DestFolderRequired", "OperationFailed", "SortCompleted", "InvalidDate",
                "ExifCompleted", "MesDialogNoFiles", "MesDialogConfirmDelete", "DupAllCopiesSelected",
                "DupNoneFound", "ScreenshotsNoneFound", "ScreenshotsConfirmMove", "ScreenshotsMoved",
                "ColumnFile", "ColumnReason"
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
