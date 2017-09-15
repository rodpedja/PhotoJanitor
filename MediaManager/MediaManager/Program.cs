using System;
using System.Configuration;
using System.Globalization;
using System.Windows.Forms;

namespace MediaManager
{
    internal static class Program
    {
        /// <summary>
        ///     The main entry point for the application.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            var mainFrm = new MainForm();
            mainFrm.GlobalUiCulture = new CultureInfo(ConfigurationManager.AppSettings["DefaultCultureInfo"]);
            Application.Run(mainFrm);

        }
    }
}