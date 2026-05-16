using System;
using System.Linq;
using System.Windows;
using CivilEngineersTools.Model;

namespace CivilEngineersTools
{
    public partial class EditUserWindow : Window
    {
        private Пользователь _editingUser;

        public EditUserWindow()
        {
            InitializeComponent();
            Loaded += EditUserWindow_Loaded;
        }

        public EditUserWindow(Пользователь user)
        {
            InitializeComponent();
            _editingUser = user;
            Loaded += EditUserWindow_Loaded;
        }

        private void EditUserWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadRoles();

            if (_editingUser != null)
            {
                txtLastName.Text = _editingUser.Фамилия;
                txtFirstName.Text = _editingUser.Имя;
                txtMiddleName.Text = _editingUser.Отчество;
                txtPhone.Text = _editingUser.Номер.ToString();
                txtEmail.Text = _editingUser.Почта;
                txtPassword.Text = _editingUser.Пароль;

                if (cmbRole.Items.Cast<Роль>().Any(r => r.Код == _editingUser.Код_роли))
                    cmbRole.SelectedItem = cmbRole.Items.Cast<Роль>().First(r => r.Код == _editingUser.Код_роли);
            }
        }

        private void LoadRoles()
        {
            try
            {
                var context = DatabaseContext.GetContext();
                cmbRole.ItemsSource = context.Роль.OrderBy(r => r.Код).ToList();
                if (cmbRole.Items.Count > 0) cmbRole.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки ролей: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Введите фамилию", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Введите имя", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Выберите роль", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var context = DatabaseContext.GetContext();
                var role = cmbRole.SelectedItem as Роль;

                if (_editingUser == null)
                {
                    if (!int.TryParse(txtPhone.Text, out int phone))
                    {
                        MessageBox.Show("Введите корректный номер телефона", "Внимание",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    if (context.Пользователь.Any(u => u.Номер == phone))
                    {
                        MessageBox.Show("Пользователь с таким номером уже существует", "Внимание",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    string password = string.IsNullOrWhiteSpace(txtPassword.Text) ? "1234" : txtPassword.Text;

                    var newUser = new Пользователь
                    {
                        Номер = phone,
                        Фамилия = txtLastName.Text.Trim(),
                        Имя = txtFirstName.Text.Trim(),
                        Отчество = string.IsNullOrWhiteSpace(txtMiddleName.Text) ? null : txtMiddleName.Text.Trim(),
                        Почта = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim(),
                        Пароль = password,
                        Код_роли = role.Код,
                        Дата_регистрации = DateTime.Now,
                        Описание = null
                    };
                    context.Пользователь.Add(newUser);
                }
                else
                {
                    var user = context.Пользователь.FirstOrDefault(u => u.Номер == _editingUser.Номер);
                    if (user != null)
                    {
                        user.Фамилия = txtLastName.Text.Trim();
                        user.Имя = txtFirstName.Text.Trim();
                        user.Отчество = string.IsNullOrWhiteSpace(txtMiddleName.Text) ? null : txtMiddleName.Text.Trim();
                        user.Почта = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim();
                        user.Код_роли = role.Код;
                        if (!string.IsNullOrWhiteSpace(txtPassword.Text))
                            user.Пароль = txtPassword.Text;
                    }
                }

                context.SaveChanges();
                DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            this.Close();
        }
    }
}