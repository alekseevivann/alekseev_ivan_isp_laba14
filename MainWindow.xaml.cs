using System.Windows;

namespace LoginApp
{
    public partial class MainWindow : Window
    {
        // Правильные учетные данные
        private const string CorrectUsername = "student";
        private const string CorrectPassword = "12345";

        public MainWindow()
        {
            InitializeComponent();
            UsernameTextBox.Text = CorrectUsername; // Для демонстрации
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text;
            string password = PasswordBox.Password;

            if (username == CorrectUsername && password == CorrectPassword)
            {
                MessageBox.Show($"Добро пожаловать {username}",
                    "Успешный вход",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Неверные данные",
                    "Ошибка входа",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}