using System.Diagnostics;
using System.Threading;
using System.Windows;

namespace AppCopies
{
    public partial class App : Application
    {
        private static Mutex mutex = new Mutex(true, "AppCopiesGlobalMutex");

        protected override void OnStartup(StartupEventArgs e)
        {
            Process[] processes = Process.GetProcessesByName("AppCopies");

            if (processes.Length > 3)
            {
                MessageBox.Show("3 copies of the program have already been launched.");
                Application.Current.Shutdown();
                return;
            }

            base.OnStartup(e); 
        }
    }
}
