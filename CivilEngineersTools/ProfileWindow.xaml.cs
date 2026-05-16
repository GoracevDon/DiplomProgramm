using System;
using System.Linq;
using System.Windows;
using CivilEngineersTools.Model;

namespace CivilEngineersTools
{
    public partial class ProfileWindow : Window
    {
        private Пользователь _currentUser;

        public ProfileWindow()
        {
            InitializeComponent();
            Loaded += ProfileWindow_Loaded;
        }

        private void ProfileWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadUserData();
        }

        private void LoadUserData()
        {
            try
            {
                _currentUser = DatabaseContext.GetCurrentUser();
                if (_currentUser == null) return;

                var context = DatabaseContext.GetContext();
                var user = context.Пользователь.FirstOrDefault(u => u.Номер == _currentUser.Номер);
                if (user == null) return;

                txtLastName.Text = user.Фамилия;
                txtFirstName.Text = user.Имя;
                txtMiddleName.Text = user.Отчество;
                txtPhone.Text = user.Номер.ToString();
                txtEmail.Text = user.Почта;
                txtRegDate.Text = user.Дата_регистрации.ToString("dd.MM.yyyy HH:mm");
                txtDescription.Text = user.Описание;

                var role = context.Роль.FirstOrDefault(r => r.Код == user.Код_роли);
                txtRole.Text = role?.Название ?? "Неизвестно";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnSavePersonal_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtLastName.Text) || string.IsNullOrWhiteSpace(txtFirstName.Text))
                {
                    MessageBox.Show("Фамилия и имя обязательны для заполнения", "Внимание",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var context = DatabaseContext.GetContext();
                var user = context.Пользователь.FirstOrDefault(u => u.Номер == _currentUser.Номер);
                if (user == null) return;

                user.Фамилия = txtLastName.Text.Trim();
                user.Имя = txtFirstName.Text.Trim();
                user.Отчество = string.IsNullOrWhiteSpace(txtMiddleName.Text) ? null : txtMiddleName.Text.Trim();
                user.Почта = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim();
                user.Описание = string.IsNullOrWhiteSpace(txtDescription.Text) ? null : txtDescription.Text.Trim();

                context.SaveChanges();

                // Обновляем текущего пользователя в контексте
                DatabaseContext.SetCurrentUser(user);

                MessageBox.Show("Данные успешно сохранены!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadUserData();
        }

        private void BtnChangePassword_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string currentPassword = txtCurrentPassword.Password;
                string newPassword = txtNewPassword.Password;
                string confirmPassword = txtConfirmPassword.Password;

                if (string.IsNullOrEmpty(currentPassword) || string.IsNullOrEmpty(newPassword))
                {
                    MessageBox.Show("Заполните все поля", "Внимание",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (newPassword != confirmPassword)
                {
                    MessageBox.Show("Новый пароль и подтверждение не совпадают", "Внимание",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (newPassword.Length < 4)
                {
                    MessageBox.Show("Пароль должен содержать минимум 4 символа", "Внимание",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var context = DatabaseContext.GetContext();
                var user = context.Пользователь.FirstOrDefault(u => u.Номер == _currentUser.Номер);

                if (user == null || user.Пароль != currentPassword)
                {
                    MessageBox.Show("Неверный текущий пароль", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                user.Пароль = newPassword;
                context.SaveChanges();

                MessageBox.Show("Пароль успешно изменён!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                // Очищаем поля
                txtCurrentPassword.Clear();
                txtNewPassword.Clear();
                txtConfirmPassword.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка смены пароля: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnClearPasswords_Click(object sender, RoutedEventArgs e)
        {
            txtCurrentPassword.Clear();
            txtNewPassword.Clear();
            txtConfirmPassword.Clear();
        }
    }
}