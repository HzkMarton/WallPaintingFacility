using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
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
            if (sponge.isMoving) return;
            switch (e.Key)
            {
                case Key.Left:
                    sponge.MoveLeft(chosen, GameCanvas);
                    break;
                case Key.Right:
                    sponge.MoveRight(chosen, GameCanvas);
                    break;
                case Key.Up:
                    sponge.MoveUp(chosen, GameCanvas);
                    break;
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
