using System.Windows;
using BikeStore.Helpers;
using BikeStore.Views;

namespace BikeStore
{
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            DispatcherUnhandledException += OnUnhandledException;
            new LoginWindow().Show();
        }

        private void OnUnhandledException(object sender,
            System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            Dialogs.ShowError("Произошла непредвиденная ошибка.\n\n" + e.Exception.Message);
            e.Handled = true;
        }
    }
}
