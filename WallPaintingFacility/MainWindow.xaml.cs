using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using WallPaintingFacility.Models;

namespace WallPaintingFacility
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Sponge sponge;
        private Level chosen;
        public MainWindow()
        {
            InitializeComponent();
            Assets.Initialize();
            var menu = new MainMenu();
            menu.PlayRequested += (sender, e) => StartGame("level2.json");
            menu.ExitRequested += (sender, e) => Close();
            menu.AccountRequested += (sender, e) => ShowAccountPanel();
            menu.SignOutRequested += (sender, e) => ShowMainMenu();
            menu.ScoresRequested += (sender, e) => ShowPlayerScores();
            MainContent.Content = menu;

        }
        private void ShowPlayerScores()
        {
            MainContent.Content = new PlayerScores();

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
            var menu = new MainMenu();
            menu.PlayRequested += (sender, e) => StartGame("level2.json");
            menu.ExitRequested += (sender, e) => Close();
            menu.AccountRequested += (sender, e) => ShowAccountPanel();
            menu.SignOutRequested += (sender, e) =>
            {
                PlayerSession.SignOut();
                ShowMainMenu();
            };

            MainContent.Content = menu;
            MainContent.Visibility = Visibility.Visible;
            GameCanvas.Visibility = Visibility.Collapsed;
        }

        private void StartGame(string levelpath)
        {
            MainContent.Content = null;
            MainContent.Visibility = Visibility.Collapsed;
            GameCanvas.Visibility = Visibility.Visible;
            
            GameCanvas.Children.Clear();
            RenderOptions.SetBitmapScalingMode(GameCanvas, BitmapScalingMode.NearestNeighbor);
            this.Background = new ImageBrush(new BitmapImage(new Uri("Assets/Images/background.jpg", UriKind.Relative)));

            chosen = Level.Load($"Assets/Levels/{ levelpath}");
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
        }
        public static bool PlayerWin = false;
        private async void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (sponge == null || sponge.isMoving || PlayerWin) return;
            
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
            if (chosen.stats.Steps == 0) chosen.stats.Stopper.Start();
            chosen.Blocks[sponge.Y][sponge.X] = -1;
            chosen.stats.Steps++;
            bool nyert = true;
            foreach (int[] i in chosen.Blocks) if (i.Contains(0)) nyert = false;
            if (nyert)
            {
                PlayerWin = true;
                chosen.stats.Stopper.Stop();
                WinPage win = new WinPage(chosen.stats, GameCanvas);
                win.back+= (s, ev)=> ShowMainMenu();
                GameCanvas.Children.Clear();
                GameCanvas.Children.Add(win);

            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var dpi = VisualTreeHelper.GetDpi(this);
            GameCanvas.LayoutTransform = new ScaleTransform(2.0 / dpi.DpiScaleX, 2.0 / dpi.DpiScaleY);
            
        }
    }
}
