using System;
using System.Windows;
using ToyStore.Data;
using ToyStore.Helpers;
using ToyStore.Views;

namespace ToyStore
{
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            DispatcherUnhandledException += OnUnhandledException;

            try
            {
                Database.EnsureAvailable();
            }
            catch (Exception exception)
            {
                Dialogs.ShowError(
                    "Не удалось подключиться к базе данных ToyStore.\n\n" +
                    "Что проверить:\n" +
                    "1. Запущена ли служба SQL Server.\n" +
                    "2. Выполнен ли скрипт db\\ToyStore.sql.\n" +
                    "3. Верно ли указан сервер в файле App.config.\n\n" +
                    "Текст ошибки: " + exception.Message);
                Shutdown();
                return;
            }

            new LoginWindow().Show();
        }

        /// <summary>Last line of defence: the app reports the error instead of dying silently.</summary>
        private void OnUnhandledException(object sender,
            System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            Dialogs.ShowError("Произошла непредвиденная ошибка.\n\n" + e.Exception.Message);
            e.Handled = true;
        }
    }
}
