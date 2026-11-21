using System;
using System.Diagnostics;
using System.Windows;
using ToyStore.Data;
using ToyStore.Helpers;
using ToyStore.Views;

namespace ToyStore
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
                    "2. Выполнен ли скрипт db\\schema.sql.\n" +
                    "3. Верно ли указан сервер в файле App.config.\n\n" +
                    "Текст ошибки: " + exception.Message);
                Shutdown();
                return;
            }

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
