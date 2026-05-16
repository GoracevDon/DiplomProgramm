using System;
using System.Linq;
using System.Windows;
using CivilEngineersTools.Model;

namespace CivilEngineersTools
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            string phone = txtPhone.Text.Trim();
            string password = txtPassword.Password;
            string confirmPassword = txtConfirmPassword.Password;
            string lastName = txtLastName.Text.Trim();
            string firstName = txtFirstName.Text.Trim();
            string middleName = string.IsNullOrEmpty(txtMiddleName.Text.Trim()) ? null : txtMiddleName.Text.Trim();
            string email = string.IsNullOrEmpty(txtEmail.Text.Trim()) ? null : txtEmail.Text.Trim();

            if (string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(lastName) || string.IsNullOrEmpty(firstName))
            {
                txtError.Text = "Заполните все обязательные поля (*)";
                return;
            }

            if (password != confirmPassword)
            {
                txtError.Text = "Пароли не совпадают";
                return;
            }

            if (password.Length < 4)
            {
                txtError.Text = "Пароль должен содержать минимум 4 символа";
                return;
            }

            if (!int.TryParse(phone, out int phoneNumber))
            {
                txtError.Text = "Номер телефона должен содержать только цифры";
                return;
            }

            try
            {
                var context = DatabaseContext.GetContext();

                if (context.Пользователь.Any(u => u.Номер == phoneNumber))
                {
                    txtError.Text = "Пользователь с таким номером уже существует";
                    return;
                }

                var newUser = new Пользователь
                {
                    Номер = phoneNumber,
                    Почта = email,
                    Фамилия = lastName,
                    Имя = firstName,
                    Отчество = middleName,
                    Дата_регистрации = DateTime.Now,
                    Описание = null,
                    Код_роли = 2,
                    Пароль = password
                };

                context.Пользователь.Add(newUser);
                context.SaveChanges();

                MessageBox.Show("Регистрация успешно завершена!", "Успех",
                               MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                txtError.Text = $"Ошибка регистрации: {ex.Message}";
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}