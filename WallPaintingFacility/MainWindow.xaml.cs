using System;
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
            menu.PlayRequested += (sender, e) => StartGame();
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
            menu.PlayRequested += (sender, e) => StartGame();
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

        private void StartGame()
        {
            MainContent.Content = null;
            MainContent.Visibility = Visibility.Collapsed;
            GameCanvas.Visibility = Visibility.Visible;

            GameCanvas.Children.Clear();
            RenderOptions.SetBitmapScalingMode(GameCanvas, BitmapScalingMode.NearestNeighbor);
            this.Background = new ImageBrush(new BitmapImage(new Uri("Assets/Images/background.jpg", UriKind.Relative)));

            chosen = Level.Load("Assets/Levels/level1.json");

            chosen.TileX = chosen.Blocks[0].Length;
            chosen.TileY = chosen.Blocks.Length;

            foreach (var rect in chosen.Paint())
            {
                GameCanvas.Children.Add(rect);
            }

            sponge = new Sponge();
            GameCanvas.Children.Add(sponge.Texture);
        }
        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (sponge == null || sponge.isMoving) return;
            switch (e.Key)
            {
                case Key.A:
                case Key.Left:
                    sponge.MoveLeft(chosen, GameCanvas);
                    break;
                case Key.D:
                case Key.Right:
                    sponge.MoveRight(chosen, GameCanvas);
                    break;
                case Key.W:
                case Key.Up:
                    sponge.MoveUp(chosen, GameCanvas);
                    break;
                case Key.S:
                case Key.Down:
                    sponge.MoveDown(chosen, GameCanvas);
                    break;
            }


        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var dpi = VisualTreeHelper.GetDpi(this);
            GameCanvas.LayoutTransform = new ScaleTransform(2.0 / dpi.DpiScaleX, 2.0 / dpi.DpiScaleY);
        }
    }
}
