using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CivilEngineersTools.Model;

namespace CivilEngineersTools
{
    public partial class WarehouseContentWindow : Window
    {
        private Склад _warehouse;
        private СодержимоеСклада _selectedItem;

        public WarehouseContentWindow(Склад warehouse)
        {
            InitializeComponent();
            _warehouse = warehouse;
            txtTitle.Text = $"Склад: {warehouse.Название}";
            Loaded += WarehouseContentWindow_Loaded;
        }

        private void WarehouseContentWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadFilters();
            LoadContent();
        }

        private void LoadFilters()
        {
            try
            {
                var context = DatabaseContext.GetContext();

                var categories = context.КатегорияТовара.ToList();
                cmbCategory.Items.Clear();
                cmbCategory.Items.Add(new ComboBoxItem { Content = "Все категории", Tag = 0 });
                foreach (var cat in categories)
                {
                    cmbCategory.Items.Add(new ComboBoxItem { Content = cat.Название, Tag = cat.Код });
                }
                cmbCategory.SelectedIndex = 0;

                var suppliers = context.Поставщик.ToList();
                cmbSupplier.Items.Clear();
                cmbSupplier.Items.Add(new ComboBoxItem { Content = "Все поставщики", Tag = 0 });
                foreach (var sup in suppliers)
                {
                    cmbSupplier.Items.Add(new ComboBoxItem { Content = sup.Название, Tag = sup.Код });
                }
                cmbSupplier.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки фильтров: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadContent()
        {
            try
            {
                if (cmbCategory == null || cmbSupplier == null || txtSearch == null || dgProducts == null)
                    return;

                var context = DatabaseContext.GetContext();

                var query = context.СодержимоеСклада
                    .Include("Товар")
                    .Include("Товар.КатегорияТовара")
                    .Include("Товар.Поставщик")
                    .Where(c => c.Код_склада == _warehouse.Код);

                string searchText = txtSearch.Text.Trim().ToLower();
                if (!string.IsNullOrEmpty(searchText))
                {
                    query = query.Where(c => c.Товар.Название.ToLower().Contains(searchText));
                }

                if (cmbCategory.SelectedIndex > 0 && cmbCategory.SelectedItem != null)
                {
                    var selected = cmbCategory.SelectedItem as ComboBoxItem;
                    if (selected != null && (int)selected.Tag > 0)
                        query = query.Where(c => c.Товар.Код_категории == (int)selected.Tag);
                }

                if (cmbSupplier.SelectedIndex > 0 && cmbSupplier.SelectedItem != null)
                {
                    var selected = cmbSupplier.SelectedItem as ComboBoxItem;
                    if (selected != null && (int)selected.Tag > 0)
                        query = query.Where(c => c.Товар.Код_поставщика == (int)selected.Tag);
                }

                dgProducts.ItemsSource = query.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки содержимого: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DgProducts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedItem = dgProducts.SelectedItem as СодержимоеСклада;
            btnRemoveProduct.IsEnabled = _selectedItem != null;
        }

        private void BtnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            AddProductToWarehouseWindow addWindow = new AddProductToWarehouseWindow(_warehouse.Код);
            addWindow.Owner = this;
            if (addWindow.ShowDialog() == true)
            {
                LoadContent();
                MessageBox.Show("Товар добавлен на склад!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnRemoveProduct_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedItem == null) return;

            MessageBoxResult result = MessageBox.Show($"Удалить товар \"{_selectedItem.Товар?.Название}\" со склада?",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var context = DatabaseContext.GetContext();
                    var item = context.СодержимоеСклада.FirstOrDefault(c => c.Код == _selectedItem.Код);
                    if (item != null)
                    {
                        context.СодержимоеСклада.Remove(item);
                        context.SaveChanges();
                        LoadContent();
                        MessageBox.Show("Товар удален со склада!", "Успех",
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

        private void BtnIncreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var item = button?.Tag as СодержимоеСклада;
            if (item == null) return;

            try
            {
                var context = DatabaseContext.GetContext();
                var dbItem = context.СодержимоеСклада.FirstOrDefault(c => c.Код == item.Код);
                if (dbItem != null)
                {
                    dbItem.Количество = (dbItem.Количество ?? 0) + 1;
                    context.SaveChanges();
                    LoadContent();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnDecreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var item = button?.Tag as СодержимоеСклада;
            if (item == null) return;

            try
            {
                var context = DatabaseContext.GetContext();
                var dbItem = context.СодержимоеСклада.FirstOrDefault(c => c.Код == item.Код);
                if (dbItem != null && dbItem.Количество > 0)
                {
                    dbItem.Количество = dbItem.Количество - 1;
                    context.SaveChanges();
                    LoadContent();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadContent();
        }

        private void CmbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadContent();
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadContent();
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}