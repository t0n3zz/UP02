using BuildStore.Models;

namespace BuildStore.Helpers
{
    public static class AppSession
    {
        public static User CurrentUser { get; set; }

        public static void SignInAsGuest()
        {
            CurrentUser = User.CreateGuest();
        }

        public static void SignOut()
        {
            CurrentUser = null;
        }
    }
}
