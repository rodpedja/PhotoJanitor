using System;
using System.Configuration;
using System.Globalization;
using System.Windows.Forms;
using log4net;

namespace MediaManager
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
            Log.Info($"Media Manager {typeof(Program).Assembly.GetName().Version} started");
            // Errors nobody catches are written to the log before the application closes
            AppDomain.CurrentDomain.UnhandledException += (s, e) => Log.Fatal("Unhandled error", e.ExceptionObject as Exception);
            Application.ThreadException += (s, e) =>
            {
                Log.Error("Unhandled error", e.Exception);
                MessageBox.Show(e.Exception.Message, "Media Manager", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            var mainFrm = new MainForm();
            mainFrm.GlobalUICulture = new CultureInfo(ConfigurationManager.AppSettings["DefaultCultureInfo"]);
            Application.Run(mainFrm);
        }
    }
}
