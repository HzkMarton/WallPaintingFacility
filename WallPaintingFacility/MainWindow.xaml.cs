using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using WallPaintingFacility.Models;

namespace WallPaintingFacility
{
    public partial class MainWindow : Window
    {
        private Sponge sponge;
        private Level chosen;

        public MainWindow()
        {
            InitializeComponent();
            Assets.Initialize();

            ShowMainMenu();
        }

        private void ShowPlayerScores()
        {
            var scoresPage = new PlayerScores();

            scoresPage.BackRequested += (sender, e) => ShowMainMenu();

            MainContent.Content = scoresPage;
            MainContent.Visibility = Visibility.Visible;
            GameCanvas.Visibility = Visibility.Collapsed;
        }

        private void ShowAccountPanel()
        {
            var accountPanel = new AccountPanel();

            accountPanel.LoginRequested += (sender, e) => ShowMainMenu();
            accountPanel.SignUpRequested += (sender, e) => ShowMainMenu();
            accountPanel.BackRequested += (sender, e) => ShowMainMenu();

            MainContent.Content = accountPanel;
            MainContent.Visibility = Visibility.Visible;
            GameCanvas.Visibility = Visibility.Collapsed;
        }

        private void ShowMainMenu()
        {
            sponge = null;
            chosen = null;
            PlayerWin = false;

            GameCanvas.Children.Clear();

            var menu = new MainMenu();

            menu.PlayLevelRequested += (sender, levelFile) => StartGame(levelFile);
            menu.ExitRequested += (sender, e) => Close();
            menu.AccountRequested += (sender, e) => ShowAccountPanel();
            menu.SignOutRequested += (sender, e) => ShowMainMenu();
            menu.ScoresRequested += (sender, e) => ShowPlayerScores();

            MainContent.Content = menu;
            MainContent.Visibility = Visibility.Visible;
            GameCanvas.Visibility = Visibility.Collapsed;
        }

        private void StartGame(string levelPath)
        {
            PlayerWin = false;
            MainContent.Content = null;
            MainContent.Visibility = Visibility.Collapsed;
            GameCanvas.Visibility = Visibility.Visible;

            GameCanvas.Children.Clear();
            RenderOptions.SetBitmapScalingMode(GameCanvas, BitmapScalingMode.NearestNeighbor);
            Background = new ImageBrush(
                new BitmapImage(new Uri("Assets/Images/background.jpg", UriKind.Relative)));

            chosen = Level.Load($"Assets/Levels/{levelPath}");
            chosen.Initialize();

            foreach (var rect in chosen.Paint())
            {
                GameCanvas.Children.Add(rect);
            }

            sponge = new Sponge(chosen.SpongeX, chosen.SpongeY);
            sponge.PaintRect(chosen, GameCanvas);

            chosen.Blocks[sponge.Y][sponge.X] = -1;
            GameCanvas.Children.Add(sponge.Texture);

            GameCanvas.Width = chosen.TileX * 32;
            GameCanvas.Height = chosen.TileY * 32;
            GameCanvas.Focusable = true;
            GameCanvas.Focus();
            Keyboard.Focus(GameCanvas);
        }
        public static bool PlayerWin = false;
        private async void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (sponge == null || chosen == null || sponge.isMoving || PlayerWin || GameCanvas.Visibility != Visibility.Visible)return;

            switch (e.Key)
            {
                case Key.A:
                case Key.Left:
                    await sponge.MoveLeft(chosen, GameCanvas);
                    break;

                case Key.D:
                case Key.Right:
                    await sponge.MoveRight(chosen, GameCanvas);
                    break;

                case Key.W:
                case Key.Up:
                    await sponge.MoveUp(chosen, GameCanvas);
                    break;

                case Key.S:
                case Key.Down:
                    await sponge.MoveDown(chosen, GameCanvas);
                    break;
            }

            if (chosen.stats.Steps == 0)
                chosen.stats.Stopper.Start();

            chosen.Blocks[sponge.Y][sponge.X] = -1;
            chosen.stats.Steps++;

            bool won = true;

            foreach (int[] row in chosen.Blocks)
            {
                if (row.Contains(0))
                {
                    won = false;
                    break;
                }
            }

            if (won)
            {
                PlayerWin = true;
                chosen.stats.Stopper.Stop();
                WinPage win = new WinPage(chosen.stats, GameCanvas);
                win.back += (s, ev) => ShowMainMenu();
                GameCanvas.Children.Clear();
                GameCanvas.Children.Add(win);
                await SaveScore();

            }
        }

        private async Task SaveScore()
        {
            if (!PlayerSession.IsLoggedIn) return;
            var score = new
            {
                Player_Id = PlayerSession.UserId,
                Level = chosen.Id + 1,
                Steps = chosen.stats.Steps,
                Time = (int)chosen.stats.Stopper.Elapsed.TotalSeconds
            };

            try
            {
                using (HttpResponseMessage response =
                await new HttpClient().PostAsJsonAsync("https://localhost:7091/api/score", score))
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        string body = await response.Content.ReadAsStringAsync();

                        MessageBox.Show(
                            $"Státusz: {(int)response.StatusCode} {response.StatusCode}\n{body}",
                            "Hiba",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                    }
                }
            }
            catch (HttpRequestException)
            {
                MessageBox.Show(
                    "Nem sikerült csatlakozni a szerverhez.",
                    "Hiba",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var dpi = VisualTreeHelper.GetDpi(this);
            GameCanvas.LayoutTransform = new ScaleTransform(
                2.0 / dpi.DpiScaleX,
                2.0 / dpi.DpiScaleY);
        }
    }
}