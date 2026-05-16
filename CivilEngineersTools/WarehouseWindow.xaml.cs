using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CivilEngineersTools.Model;

namespace CivilEngineersTools
{
    public partial class WarehouseWindow : Window
    {
        private Склад _selectedWarehouse;

        public WarehouseWindow()
        {
            InitializeComponent();
            Loaded += WarehouseWindow_Loaded;
        }

        private void WarehouseWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadWarehouses();
        }

        private void LoadWarehouses()
        {
            try
            {
                var context = DatabaseContext.GetContext();
                var currentUser = DatabaseContext.GetCurrentUser();

                var userWarehouses = context.УчастникиСклада
                    .Where(u => u.Номер_пользователя == currentUser.Номер)
                    .Select(u => u.Склад)
                    .ToList();

                lstWarehouses.ItemsSource = userWarehouses;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки складов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LstWarehouses_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedWarehouse = lstWarehouses.SelectedItem as Склад;
            btnOpen.IsEnabled = _selectedWarehouse != null;
            btnManageMembers.IsEnabled = _selectedWarehouse != null;
            btnDeleteWarehouse.IsEnabled = _selectedWarehouse != null;
        }

        private void BtnAddWarehouse_Click(object sender, RoutedEventArgs e)
        {
            AddWarehouseWindow addWindow = new AddWarehouseWindow();
            addWindow.Owner = this;
            if (addWindow.ShowDialog() == true)
            {
                LoadWarehouses();
                MessageBox.Show("Склад успешно добавлен!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnDeleteWarehouse_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedWarehouse == null) return;

            MessageBoxResult result = MessageBox.Show($"Удалить склад \"{_selectedWarehouse.Название}\"?\n\nВсе содержимое склада и связи будут удалены.",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var context = DatabaseContext.GetContext();

                    var warehouse = context.Склад.FirstOrDefault(w => w.Код == _selectedWarehouse.Код);
                    if (warehouse != null)
                    {
                        // Удаляем связи участников склада
                        var members = context.УчастникиСклада.Where(m => m.Код_склада == _selectedWarehouse.Код).ToList();
                        foreach (var member in members)
                        {
                            context.УчастникиСклада.Remove(member);
                        }

                        // Удаляем содержимое склада
                        var contents = context.СодержимоеСклада.Where(c => c.Код_склада == _selectedWarehouse.Код).ToList();
                        foreach (var content in contents)
                        {
                            context.СодержимоеСклада.Remove(content);
                        }

                        // Удаляем связи склада с проектами
                        var projectLinks = context.СписокСкладов.Where(l => l.Код_склада == _selectedWarehouse.Код).ToList();
                        foreach (var link in projectLinks)
                        {
                            context.СписокСкладов.Remove(link);
                        }

                        // Удаляем сам склад
                        context.Склад.Remove(warehouse);
                        context.SaveChanges();

                        LoadWarehouses();
                        MessageBox.Show("Склад удален!", "Успех",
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

        private void BtnOpenWarehouse_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedWarehouse == null) return;

            WarehouseContentWindow contentWindow = new WarehouseContentWindow(_selectedWarehouse);
            contentWindow.Owner = this;
            contentWindow.ShowDialog();
        }

        private void BtnManageMembers_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedWarehouse == null) return;

            WarehouseMembersWindow membersWindow = new WarehouseMembersWindow(_selectedWarehouse);
            membersWindow.Owner = this;
            membersWindow.ShowDialog();
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}