using System;
using System.Windows.Forms;

namespace CurrencyConverter2
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            while (true)
            {
                using (var login = new LoginForm())
                    if (login.ShowDialog() != DialogResult.OK) break;

                var main = new MainForm();
                Application.Run(main);
                if (!main.LoggedOut) break;
            }
        }
    }
}