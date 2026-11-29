using System;

namespace WallPaintingFacility
{
    public static class PlayerSession
    {
        public static string Username { get; private set; }
        public static string ProfilePictureUrl { get; private set; } = "Assets/Images/defaultProfilePicture.png";

        public static bool IsLoggedIn => !string.IsNullOrWhiteSpace(Username);

        public static event EventHandler SessionChanged;

        public static void SignIn(string username, string profilePictureUrl)
        {
            Username = username;
            ProfilePictureUrl = profilePictureUrl;

            SessionChanged?.Invoke(null, EventArgs.Empty);
        }

        public static void SignOut()
        {
            Username = null;
            ProfilePictureUrl = "Assets/Images/defaultProfilePicture.png";

            SessionChanged?.Invoke(null, EventArgs.Empty);
        }
    }
}