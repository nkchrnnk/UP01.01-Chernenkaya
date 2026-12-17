using System;
using System.Linq;
using System.Windows;
using ObuvStore.Models;

namespace ObuvStore.Views
{
    public partial class LoginWindow : Window
    {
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
                using (var db = new ObuvDB_ChernenkayaEntities2())
                {
                    var u = db.Users.FirstOrDefault(x => x.Login == login && x.Password == password);
                    if (u != null)
                    {
                        var user = new AppUser
                        {
                            Id = u.Id,
                            RoleName = u.Roles.Name,
                            FullName = $"{u.LastName} {u.FirstName} {u.MiddleName}".Trim()
                        };
                        new ProductsWindow(user).Show();
                        Close();
                    }
                    else
                    {
                        MessageBox.Show("Неверный логин или пароль.", "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к базе данных: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            var guest = new AppUser
            {
                Id = 0,
                RoleName = "Гость",
                FullName = "Гость"
            };
            new ProductsWindow(guest).Show();
            Close();
        }
    }
}
