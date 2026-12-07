using BikeStore.Models;

namespace BikeStore.Helpers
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
