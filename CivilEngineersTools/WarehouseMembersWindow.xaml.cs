using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CivilEngineersTools.Model;

namespace CivilEngineersTools
{
    public partial class WarehouseMembersWindow : Window
    {
        private Склад _warehouse;

        public WarehouseMembersWindow(Склад warehouse)
        {
            InitializeComponent();
            _warehouse = warehouse;
            txtTitle.Text = $"Участники склада: {warehouse.Название}";
            Loaded += WarehouseMembersWindow_Loaded;
        }

        private void WarehouseMembersWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadMembers();
        }

        private void LoadMembers()
        {
            try
            {
                var context = DatabaseContext.GetContext();
                string searchText = txtSearch.Text.Trim().ToLower();

                // Получаем всех участников с их пользователями
                var members = context.УчастникиСклада
                    .Include("Пользователь")
                    .Where(m => m.Код_склада == _warehouse.Код)
                    .ToList();

                // Поиск на клиенте (поддерживается ToString для номера телефона)
                if (!string.IsNullOrEmpty(searchText))
                {
                    var filtered = members.Where(m =>
                        m.Пользователь.Фамилия.ToLower().Contains(searchText) ||
                        m.Пользователь.Имя.ToLower().Contains(searchText) ||
                        (m.Пользователь.Отчество != null && m.Пользователь.Отчество.ToLower().Contains(searchText)) ||
                        m.Пользователь.Номер.ToString().Contains(searchText)
                    ).ToList();

                    dgMembers.ItemsSource = filtered;
                }
                else
                {
                    dgMembers.ItemsSource = members;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки участников: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAddMember_Click(object sender, RoutedEventArgs e)
        {
            AddUserToWarehouseWindow addWindow = new AddUserToWarehouseWindow(_warehouse.Код);
            addWindow.Owner = this;
            if (addWindow.ShowDialog() == true)
            {
                LoadMembers();
            }
        }

        private void BtnRemoveMember_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var member = button?.Tag as УчастникиСклада;
            if (member == null) return;

            MessageBoxResult result = MessageBox.Show($"Удалить пользователя {member.Пользователь?.Фамилия} {member.Пользователь?.Имя} из участников склада?",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var context = DatabaseContext.GetContext();
                    var item = context.УчастникиСклада.FirstOrDefault(m => m.Код == member.Код);
                    if (item != null)
                    {
                        context.УчастникиСклада.Remove(item);
                        context.SaveChanges();
                        LoadMembers();
                        MessageBox.Show("Участник удален!", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadMembers();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}