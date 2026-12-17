using System;
using System.Windows;
using ObuvStore.Models;
using ObuvStore.Services;

namespace ObuvStore.Views
{
    public partial class LoginWindow : Window
    {
        private DatabaseService db = new DatabaseService();

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password.Trim();

            if (login == "" || password == "")
            {
                MessageBox.Show("Введите логин и пароль.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                AppUser user = db.AuthenticateUser(login, password);
                if (user != null)
                {
                    new ProductsWindow(user).Show();
                    Close();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль.", "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к базе данных: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            AppUser guest = new AppUser();
            guest.Id = 0;
            guest.RoleName = "Гость";
            guest.FullName = "Гость";

            new ProductsWindow(guest).Show();
            Close();
        }
    }
}
