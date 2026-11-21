using ToyStore.Models;

namespace ToyStore.Helpers
{
    /// <summary>Who is logged in right now. Reset to guest on logout.</summary>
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
