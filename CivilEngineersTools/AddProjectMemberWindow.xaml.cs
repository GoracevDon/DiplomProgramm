using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CivilEngineersTools.Model;

namespace CivilEngineersTools
{
    public partial class AddProjectMemberWindow : Window
    {
        private int _projectId;
        private Пользователь _selectedUser;

        public AddProjectMemberWindow(int projectId)
        {
            InitializeComponent();
            _projectId = projectId;
            sliderAccess.ValueChanged += SliderAccess_ValueChanged;
            Loaded += AddProjectMemberWindow_Loaded;
        }

        private void AddProjectMemberWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadUsers();
        }

        private string GetAccessLevelName(int level)
        {
            switch (level)
            {
                case 4: return "Владелец";
                case 3: return "Главный редактор";
                case 2: return "Редактор";
                case 1: return "Гость";
                default: return "Неизвестно";
            }
        }

        private void SliderAccess_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            int level = (int)sliderAccess.Value;
            txtAccessValue.Text = $"Уровень: {level} - {GetAccessLevelName(level)}";
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                var context = DatabaseContext.GetContext();
                string searchText = txtSearch.Text.Trim().ToLower();

                var existingMemberIds = context.УчастникиПроекта
                    .Where(m => m.Код_проекта == _projectId)
                    .Select(m => m.Номер_пользователя)
                    .ToList();

                var query = context.Пользователь
                    .Where(u => !existingMemberIds.Contains(u.Номер));

                if (!string.IsNullOrEmpty(searchText))
                {
                    query = query.Where(u =>
                        u.Фамилия.ToLower().Contains(searchText) ||
                        u.Имя.ToLower().Contains(searchText) ||
                        u.Номер.ToString().Contains(searchText));
                }

                lstUsers.ItemsSource = query.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LstUsers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedUser = lstUsers.SelectedItem as Пользователь;
            btnAdd.IsEnabled = _selectedUser != null;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedUser == null) return;

            try
            {
                var context = DatabaseContext.GetContext();

                int maxId = context.УчастникиПроекта.Any() ? context.УчастникиПроекта.Max(m => m.Код) : 0;

                var newMember = new УчастникиПроекта
                {
                    Код = maxId + 1,
                    Код_проекта = _projectId,
                    Номер_пользователя = _selectedUser.Номер,
                    Уровень_доступа = (int)sliderAccess.Value
                };
                context.УчастникиПроекта.Add(newMember);
                context.SaveChanges();

                DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления: {ex.Message}", "Ошибка",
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