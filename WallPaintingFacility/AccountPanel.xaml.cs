using System;
using System.Windows;
using System.Windows.Controls;

namespace WallPaintingFacility
{
    public partial class AccountPanel : UserControl
    {
        public event EventHandler BackRequested;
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

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string name = LoginNameBox.Text;
            string password = LoginPasswordBox.Password;

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter your name and password.");
                return;
            }

            LoginRequested?.Invoke(this, EventArgs.Empty);
        }

        private void SignUp_Click(object sender, RoutedEventArgs e)
        {
            string name = SignUpNameBox.Text;
            string password = SignUpPasswordBox.Password;

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please fill in every field.");
                return;
            }

            SignUpRequested?.Invoke(this, EventArgs.Empty);
        }
            private void PasswordInput_PasswordChanged(object sender,RoutedEventArgs e)
        {
            var input = (PasswordBox)sender;

            input.Tag = input.Password.Length == 0
                ? "Password"
                : null;
        }
    }
}