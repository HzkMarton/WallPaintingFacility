using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace WallPaintingFacility
{
    public partial class MainMenu : UserControl
    {
        public event EventHandler<string> PlayLevelRequested;
        public event EventHandler ExitRequested;
        public event EventHandler AccountRequested;
        public event EventHandler SignOutRequested;
        public event EventHandler ScoresRequested;

        public MainMenu()
        {
            InitializeComponent();

            PlayerSession.SessionChanged += PlayerSession_SessionChanged;
            RefreshAccountUI();

            Unloaded += (sender, e) =>
            {
                PlayerSession.SessionChanged -= PlayerSession_SessionChanged;
            };
        }

        private void PlayerSession_SessionChanged(object sender, EventArgs e)
        {
            RefreshAccountUI();
        }

        private void RefreshAccountUI()
        {
            if (PlayerSession.IsLoggedIn)
            {
                AccountButton.Content = PlayerSession.Username;
                SignOutButton.Visibility = Visibility.Visible;

                LoadProfilePicture(PlayerSession.ProfilePictureUrl);
            }
            else
            {
                AccountButton.Content = "Login";
                SignOutButton.Visibility = Visibility.Collapsed;

                ProfileImage.Source = new BitmapImage(
                    new Uri("Assets/Images/defaultProfilePicture.png", UriKind.Relative));
            }
        }

        private void LoadProfilePicture(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return;

            try
            {
                ProfileImage.Source = new BitmapImage(new Uri(url, UriKind.RelativeOrAbsolute));
            }
            catch
            {
                ProfileImage.Source = new BitmapImage(
                    new Uri("Assets/Images/defaultProfilePicture.png", UriKind.Relative));
            }
        }

        private void Play_Click(object sender, RoutedEventArgs e)
        {
            LevelPopup.IsOpen = true;
        }

        private void Level_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button &&
                button.Tag is string levelFile)
            {
                LevelPopup.IsOpen = false;
                PlayLevelRequested?.Invoke(this, levelFile);
            }
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            ExitRequested?.Invoke(this, EventArgs.Empty);
        }

        private void AccountButton_Click(object sender, RoutedEventArgs e)
        {
            if (PlayerSession.IsLoggedIn)
                return;

            AccountRequested?.Invoke(this, EventArgs.Empty);
        }

        private void SignOut_Click(object sender, RoutedEventArgs e)
        {
            PlayerSession.SignOut();
            SignOutRequested?.Invoke(this, EventArgs.Empty);
        }

        private void Scores_Click(object sender, RoutedEventArgs e)
        {
            ScoresRequested?.Invoke(this, EventArgs.Empty);
        }
        private void Credits_Click(object sender, RoutedEventArgs e)
        {
            CreditsPopup.IsOpen = true;
        }

        private void CloseCredits_Click(object sender, RoutedEventArgs e)
        {
            CreditsPopup.IsOpen = false;
        }
    }
}