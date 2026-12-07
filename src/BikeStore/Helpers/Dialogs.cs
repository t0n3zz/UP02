using System.Windows;

namespace BikeStore.Helpers
{
    /// <summary>
    /// Стандартные окна сообщений с заголовком и пиктограммой, соответствующими типу сообщения.
    /// </summary>
    public static class Dialogs
    {
        private const string AppTitle = "ВелосипедДрайв";

        /// <summary>
        /// Показывает сообщение об ошибке.
        /// </summary>
        /// <param name="message">Текст сообщения.</param>
        public static void ShowError(string message)
        {
            MessageBox.Show(message, AppTitle + " — ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }

        /// <summary>
        /// Показывает предупреждение.
        /// </summary>
        /// <param name="message">Текст сообщения.</param>
        public static void ShowWarning(string message)
        {
            MessageBox.Show(message, AppTitle + " — предупреждение",
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        /// <summary>
        /// Показывает информационное сообщение.
        /// </summary>
        /// <param name="message">Текст сообщения.</param>
        public static void ShowInfo(string message)
        {
            MessageBox.Show(message, AppTitle + " — информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        /// <summary>
        /// Запрашивает подтверждение необратимого действия; по умолчанию выбран ответ «Нет».
        /// </summary>
        /// <param name="message">Текст сообщения.</param>
        /// <returns>true, если пользователь нажал «Да».</returns>
        public static bool Confirm(string message)
        {
            MessageBoxResult answer = MessageBox.Show(message, AppTitle + " — подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No);
            return answer == MessageBoxResult.Yes;
        }
    }
}
