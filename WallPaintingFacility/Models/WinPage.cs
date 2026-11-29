using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WallPaintingFacility.Models
{
    internal class WinPage:Border
    {
        public Stats stats {  get; set; }
        private StackPanel panel;
        public event EventHandler back;
        public WinPage(Stats stats, Canvas canvas)
        {
            this.stats = stats;
            this.Background = (SolidColorBrush)new BrushConverter().ConvertFromString("#40392D");
            this.BorderBrush = (SolidColorBrush)new BrushConverter().ConvertFromString("#C4AD83");
            this.BorderThickness = new System.Windows.Thickness(2);
            this.CornerRadius = new System.Windows.CornerRadius(5);
            this.MinWidth = 300;
            this.panel = new StackPanel();
            
            Label winlb = new Label();
            winlb.FontSize = 25;
            winlb.Foreground = (SolidColorBrush)new BrushConverter().ConvertFromString("#F5CB76");
            winlb.Content = $"Nyertél!";
            winlb.Padding = new System.Windows.Thickness(20, 10, 20, 10);
            winlb.FontFamily = new FontFamily("Georgia");
            panel.Children.Add(winlb);

            Label time = new Label();
            time.FontSize = 18;
            time.Foreground = (SolidColorBrush)new BrushConverter().ConvertFromString("#F5CB76");
            time.Content = $"Idő: {stats.Stopper.Elapsed.TotalSeconds:f2}s";
            time.Padding = new System.Windows.Thickness(20,10,20,10 );
            time.FontFamily = new FontFamily("Georgia");
            panel.Children.Add(time);
            Label steps = new Label();
            steps.FontSize = 18;
            steps.Foreground = (SolidColorBrush)new BrushConverter().ConvertFromString("#F5CB76");
            steps.Content = $"Lépések: {stats.Steps}";
            steps.Padding = new System.Windows.Thickness(20, 10, 20, 10);
            steps.FontFamily = new FontFamily("Georgia");
            panel.Children.Add(steps);
            Button menu = new Button();
            menu.Content = "Vissza";
            menu.Style = (Style)Application.Current.FindResource("WesternButtonStyle");
            menu.Click += GoBack;
            panel.Children.Add(menu);
            this.Child = panel;
            this.Loaded += (s, e) =>
            {
                Canvas.SetLeft(this, canvas.ActualWidth / 2 - this.ActualWidth / 2);
            };
        }

        private void GoBack(object sender, RoutedEventArgs e)
        {
            MainWindow.PlayerWin = false;
            back?.Invoke(this, EventArgs.Empty);
        }
    }
}
