using BikeStore.Models;

namespace BikeStore.Helpers
{
    /// <summary>
    /// Данные текущего сеанса работы с приложением.
    /// </summary>
    public static class AppSession
    {
        /// <summary>
        /// Пользователь, выполнивший вход, или гость.
        /// </summary>
        public static User CurrentUser { get; set; }

        /// <summary>
        /// Начинает сеанс в роли гостя.
        /// </summary>
        public static void SignInAsGuest()
        {
            CurrentUser = User.CreateGuest();
        }

        /// <summary>
        /// Завершает текущий сеанс.
        /// </summary>
        public static void SignOut()
        {
            CurrentUser = null;
        }
    }
}
