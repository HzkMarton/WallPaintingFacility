using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Numerics;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace WallPaintingFacility
{
    public partial class AccountPanel : UserControl
    {
        public event EventHandler LoginRequested;
        public event EventHandler SignUpRequested;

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
                        MessageBox.Show("Sikeres bejelentkezés!");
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
                Password = password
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
        public class PlayerRequest
        {
            public string Name { get; set; }
            public string Password { get; set; }
        }
    }
}