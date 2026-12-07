using System.Diagnostics;
using System.Windows;
using BikeStore.Helpers;
using BikeStore.Views;

namespace BikeStore
{
    /// <summary>
    /// Приложение WPF: запуск и глобальная обработка непредвиденных ошибок.
    /// </summary>
    public partial class App : Application
    {
        /// <summary>
        /// Подключает глобальный обработчик ошибок и открывает окно входа.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            DispatcherUnhandledException += OnUnhandledException;
            new LoginWindow().Show();
        }

        /// <summary>
        /// Показывает сообщение о непредвиденной ошибке вместо аварийного завершения приложения.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void OnUnhandledException(object sender,
            System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            Trace.TraceError(e.Exception.ToString());
            Dialogs.ShowError("Произошла непредвиденная ошибка.\n\n" + e.Exception.Message);
            e.Handled = true;
        }
    }
}
