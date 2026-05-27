using System;
using System.Windows.Forms;
using LawFirm.UI.Forms;

namespace LawFirm.UI
{
    /// <summary>
    /// Application entry point.
    /// Launches the <see cref="SignInForm"/> as the startup form.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new SignInForm());
        }
    }
}
