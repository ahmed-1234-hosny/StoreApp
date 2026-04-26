using Core.Enums;
using Core.Models;

namespace StoreApp.UI.Helpers
{
    // Singleton — بيتسجل في DI مرة واحدة وكل الشاشات بتسأله
    public class SessionService
    {
        public User? CurrentUser { get; private set; }

        public bool IsLoggedIn => CurrentUser != null;

        public bool IsAdmin => CurrentUser?.Role == UserRole.Admin;

        public void Login(User user)
        {
            CurrentUser = user;
        }

        public void Logout()
        {
            CurrentUser = null;
        }
    }
}
