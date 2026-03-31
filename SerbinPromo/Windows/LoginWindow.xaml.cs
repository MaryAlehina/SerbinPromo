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
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }
        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                txtError.Text = "Введите логин и пароль";
                return;
            }

            var user = Database.GetUser(login);

            if (user != null && user.Password == password)
            {
                // Открываем соответствующее окно в зависимости от роли
                Window mainWindow = null;

                switch (user.Role)
                {
                    case "supervisor":
                        mainWindow = new SupervisorWindow(user);
                        break;
                    case "admin":
                        mainWindow = new AdminWindow(user);
                        break;
                    case "promoter":
                        mainWindow = new PromoWindow(user);
                        break;
                    default:
                        txtError.Text = "Неизвестная роль пользователя";
                        return;
                }

                mainWindow.Show();
                this.Close();
            }
            else
            {
                txtError.Text = "Неверный логин или пароль";
            }
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            var registerWindow = new RegisterWindow();
            registerWindow.ShowDialog();
        }
    }
}