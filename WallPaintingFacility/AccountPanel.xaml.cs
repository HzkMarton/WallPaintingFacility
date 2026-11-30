using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace WallPaintingFacility
{
    public partial class AccountPanel : UserControl
    {
        public event EventHandler BackRequested;
        public event EventHandler LoginRequested;
        public event EventHandler SignUpRequested;
        private string DefaultProfilePicture = "Assets/Images/defaultProfilePicture.png";

        public AccountPanel()
        {
            InitializeComponent();
        }

        private void ShowLogin_Click(object sender, RoutedEventArgs e)
        {
            LoginPanel.Visibility = Visibility.Visible;
            SignUpPanel.Visibility = Visibility.Collapsed;
        }

        private void ShowSignUp_Click(object sender, RoutedEventArgs e)
        {
            LoginPanel.Visibility = Visibility.Collapsed;
            SignUpPanel.Visibility = Visibility.Visible;
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }

        private async void Login_Click(object sender, RoutedEventArgs e)
        {

            string name = LoginNameBox.Text;
            string password = LoginPasswordBox.Password;

            try
            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri("https://localhost:7091/");

                    HttpResponseMessage response = await client.PostAsJsonAsync(
                        "api/player/login",
                        new PlayerRequest
                        {
                            Name = name,
                            Password = password
                        }
                    );

                    if (response.IsSuccessStatusCode)
                    {
                        var player = await response.Content.ReadFromJsonAsync<LoginResponse>();

                        PlayerSession.SignIn(player.Id, player.Name, player.ProfilePicture_URL);

                        LoginPanel.Visibility = Visibility.Collapsed;
                        SignUpPanel.Visibility = Visibility.Collapsed;

                        MessageBox.Show("Sikeres bejelentkezés!");

                        LoginRequested?.Invoke(this, EventArgs.Empty);
                    }
                    else
                    {
                        string error = await response.Content.ReadAsStringAsync();

                        MessageBox.Show(
                            $"Sikertelen bejelentkezés!\nStátusz: {response.StatusCode}\nError: {error}"
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba történt: " + ex.ToString());
            }
        }

        private async void SignUp_Click(object sender, RoutedEventArgs e)
        {
            string name = SignUpNameBox.Text.Trim();
            string password = SignUpPasswordBox.Password;

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Töltse ki mindegyik mezőt.");
                return;
            }

            var newPlayer = new PlayerRequest
            {
                Name = name,
                Password = password,
                ProfilePicture_URL = GetProfilePictureUrl()
            };

            try
            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri("https://localhost:7091/");

                    HttpResponseMessage response = await client.PostAsJsonAsync(
                        "api/player",
                        newPlayer
                    );

                    if (response.IsSuccessStatusCode)
                    {
                        var player = await response.Content.ReadFromJsonAsync<LoginResponse>();

                        PlayerSession.SignIn(player.Id, player.Name, player.ProfilePicture_URL);

                        MessageBox.Show("Fiókja sikeresen létre lett hozva.");

                        SignUpRequested?.Invoke(this, EventArgs.Empty);
                    }
                    else if ((int)response.StatusCode == 409)
                    {
                        MessageBox.Show("Ez a név már foglalt.");
                    }
                    else
                    {
                        MessageBox.Show($"Nem tudtuk létrehozni fiókját. Státusz: {response.StatusCode}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("A szerver nem elérhető: " + ex.Message);
            }
        }
        private void PasswordInput_PasswordChanged(object sender, RoutedEventArgs e)
        {
            var input = (PasswordBox)sender;

            input.Tag = input.Password.Length == 0
                ? "Password"
                : null;
        }
        private void ProfilePictureLinkBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string url = GetProfilePictureUrl();

            try
            {
                SignUpProfilePreview.Source = new BitmapImage(
                    new Uri(url, UriKind.RelativeOrAbsolute));
            }
            catch
            {
                SignUpProfilePreview.Source = new BitmapImage(
                    new Uri(DefaultProfilePicture, UriKind.Relative));
            }
        }

        private string GetProfilePictureUrl()
        {
            string enteredUrl = ProfilePictureLinkBox.Text?.Trim();

            if (!string.IsNullOrWhiteSpace(enteredUrl) &&
                Uri.TryCreate(enteredUrl, UriKind.Absolute, out Uri uri) &&
                (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            {
                return enteredUrl;
            }

            return DefaultProfilePicture;
        }
        public class PlayerRequest
        {
            public string Name { get; set; }
            public string Password { get; set; }
            public string ProfilePicture_URL { get; set; }
        }
        public class LoginResponse
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string ProfilePicture_URL { get; set; }
        }
    }
}