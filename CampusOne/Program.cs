using System;
using System.Windows.Forms;
using CampusOne.Data;
using CampusOne.UI;

namespace CampusOne
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.ThreadException += delegate(object sender, System.Threading.ThreadExceptionEventArgs e)
            {
                UiKit.Error(null, e.Exception);
            };

            AppDomain.CurrentDomain.UnhandledException += delegate(object sender, UnhandledExceptionEventArgs e)
            {
                Exception ex = e.ExceptionObject as Exception;
                if (ex != null) UiKit.Error(null, ex);
            };

            AppTheme.Apply();

            while (true)
            {
                using (LoginForm login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK) break;
                }

                MainForm main = new MainForm();
                Application.Run(main);

                if (!main.LoggedOut) break;

                AppSession.Clear();
                Lookups.Clear();
            }
        }
    }
}
