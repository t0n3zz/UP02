using System.Windows;

namespace ToyStore.Helpers
{
    /// <summary>
    /// Message boxes of the right type: each one carries a matching caption and icon,
    /// as the task requires.
    /// </summary>
    public static class Dialogs
    {
        private const string AppTitle = "МирИгрушек";

        public static void ShowError(string message)
        {
            MessageBox.Show(message, AppTitle + " — ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }

        public static void ShowWarning(string message)
        {
            MessageBox.Show(message, AppTitle + " — предупреждение",
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        public static void ShowInfo(string message)
        {
            MessageBox.Show(message, AppTitle + " — информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        /// <summary>Asks before an action that cannot be undone. Defaults to "No".</summary>
        public static bool Confirm(string message)
        {
            MessageBoxResult answer = MessageBox.Show(message, AppTitle + " — подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No);
            return answer == MessageBoxResult.Yes;
        }
    }
}
