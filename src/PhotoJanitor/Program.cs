using System;
using System.Configuration;
using System.Globalization;
using System.Windows.Forms;
using log4net;

namespace PhotoJanitor
{
    internal static class Program
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(Program));

        /// <summary>
        ///     The main entry point for the application.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            Log.Info($"PhotoJanitor {typeof(Program).Assembly.GetName().Version} started");
            // Errors nobody catches are written to the log before the application closes
            AppDomain.CurrentDomain.UnhandledException += (s, e) => Log.Fatal("Unhandled error", e.ExceptionObject as Exception);
            Application.ThreadException += (s, e) =>
            {
                Log.Error("Unhandled error", e.Exception);
                MessageBox.Show(e.Exception.Message, "PhotoJanitor", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            var settings = UserSettings.Load(UserSettings.DefaultPath);
            var mainFrm = new MainForm { Settings = settings };
            var language = settings.Get("Language");
            if (language != "es-ES" && language != "en-US")
            {
                language = ConfigurationManager.AppSettings["DefaultCultureInfo"];
            }
            mainFrm.GlobalUICulture = new CultureInfo(language);
            Application.Run(mainFrm);
        }
    }
}
