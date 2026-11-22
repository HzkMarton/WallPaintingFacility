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

namespace WallPaintingFacility
{
    /// <summary>
    /// Interaction logic for MainMenu.xaml
    /// </summary>
    public partial class MainMenu : UserControl
    {
        public event EventHandler PlayRequested;
        public event EventHandler ExitRequested;
        public event EventHandler AccountRequested;
        
        public MainMenu()
        {
            InitializeComponent();

        }
        private void Play_Click(object sender, RoutedEventArgs e)
        {
            PlayRequested?.Invoke(this, EventArgs.Empty);
        }
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            ExitRequested?.Invoke(this, EventArgs.Empty);
        }
        private void Login_Click(object sender, RoutedEventArgs e)
        {
            AccountRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
