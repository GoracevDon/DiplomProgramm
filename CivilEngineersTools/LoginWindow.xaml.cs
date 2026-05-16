using System;
using System.Linq;
using System.Windows;
using CivilEngineersTools.Model;

namespace CivilEngineersTools
{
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
                txtError.Text = "Введите номер телефона и пароль";
                return;
            }

            try
            {
                var context = DatabaseContext.GetContext();

                if (!int.TryParse(login, out int phoneNumber))
                {
                    txtError.Text = "Номер телефона должен содержать только цифры";
                    return;
                }

                var user = context.Пользователь
                    .FirstOrDefault(u => u.Номер == phoneNumber && u.Пароль == password);

                if (user != null)
                {
                    DatabaseContext.SetCurrentUser(user);
                    MainWindow mainWindow = new MainWindow();
                    mainWindow.Show();
                    this.Close();
                }
                else
                {
                    txtError.Text = "Неверный номер телефона или пароль";
                }
            }
            catch (Exception ex)
            {
                txtError.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            RegisterWindow registerWindow = new RegisterWindow();
            registerWindow.ShowDialog();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}