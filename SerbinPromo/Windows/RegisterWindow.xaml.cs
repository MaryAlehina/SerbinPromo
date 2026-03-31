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
using System.Windows.Shapes;

namespace SerbinPromo.Windows
{
    /// <summary>
    /// Логика взаимодействия для RegisterWindow.xaml
    /// </summary>
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }
        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password;
            string confirmPassword = txtConfirmPassword.Password;
            string fullName = txtFullName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();

            // Проверка заполнения
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(fullName))
            {
                txtError.Text = "Заполните все обязательные поля";
                return;
            }

            // Проверка пароля
            if (password != confirmPassword)
            {
                txtError.Text = "Пароли не совпадают";
                return;
            }

            // Проверка существования пользователя
            if (Database.GetUser(login) != null)
            {
                txtError.Text = "Пользователь с таким логином уже существует";
                return;
            }

            // Создание нового пользователя
            var newUser = new User
            {
                Login = login,
                Password = password,
                FullName = fullName,
                Role = "promoter", // Только промоутеры могут регистрироваться
                Phone = phone,
                Email = email,
                RegistrationDate = DateTime.Now,
                IsActive = true
            };

            Database.AddUser(newUser);

            MessageBox.Show("Регистрация успешна! Теперь вы можете войти в систему.",
                          "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

            this.Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}