using System.Windows;

namespace BikeStore.Helpers
{
    public static class Dialogs
    {
        private const string AppTitle = "ВелосипедДрайв";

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
