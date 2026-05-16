using System;
using System.Linq;
using System.Windows;
using CivilEngineersTools.Model;

namespace CivilEngineersTools
{
    public partial class AddUserToWarehouseWindow : Window
    {
        private int _warehouseId;
        private Пользователь _selectedUser;

        public AddUserToWarehouseWindow(int warehouseId)
        {
            InitializeComponent();
            _warehouseId = warehouseId;
            Loaded += AddUserToWarehouseWindow_Loaded;
        }

        private void AddUserToWarehouseWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadUsers();
        }

        private void TxtSearch_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                var context = DatabaseContext.GetContext();
                string searchText = txtSearch.Text.Trim().ToLower();

                // Получаем существующих участников склада
                var existingMemberIds = context.УчастникиСклада
                    .Where(m => m.Код_склада == _warehouseId)
                    .Select(m => m.Номер_пользователя)
                    .ToList();

                // Получаем всех пользователей, которые не являются участниками
                var query = context.Пользователь
                    .Where(u => !existingMemberIds.Contains(u.Номер));

                // Поиск по ФИО (без номера телефона)
                if (!string.IsNullOrEmpty(searchText))
                {
                    query = query.Where(u =>
                        u.Фамилия.ToLower().Contains(searchText) ||
                        u.Имя.ToLower().Contains(searchText) ||
                        (u.Отчество != null && u.Отчество.ToLower().Contains(searchText)));
                }

                lstUsers.ItemsSource = query.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LstUsers_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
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

                int maxId = context.УчастникиСклада.Any() ? context.УчастникиСклада.Max(m => m.Код) : 0;

                var newMember = new УчастникиСклада
                {
                    Код = maxId + 1,
                    Номер_пользователя = _selectedUser.Номер,
                    Код_склада = _warehouseId
                };
                context.УчастникиСклада.Add(newMember);
                context.SaveChanges();

                DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления участника: {ex.Message}", "Ошибка",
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