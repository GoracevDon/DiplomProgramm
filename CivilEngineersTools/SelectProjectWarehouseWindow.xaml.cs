using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CivilEngineersTools.Model;

namespace CivilEngineersTools
{
    public partial class SelectProjectWarehouseWindow : Window
    {
        private int _projectId;
        private Склад _selectedWarehouse;

        public SelectProjectWarehouseWindow(int projectId)
        {
            InitializeComponent();
            _projectId = projectId;
            Loaded += SelectProjectWarehouseWindow_Loaded;
        }

        private void SelectProjectWarehouseWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadWarehouses();
        }

        private void LoadWarehouses()
        {
            try
            {
                var context = DatabaseContext.GetContext();
                var existingWarehouseIds = context.СписокСкладов
                    .Where(w => w.Код_проекта == _projectId)
                    .Select(w => w.Код_склада)
                    .ToList();

                var warehouses = context.Склад
                    .Where(w => !existingWarehouseIds.Contains(w.Код))
                    .OrderBy(w => w.Название)
                    .ToList();

                dgWarehouses.ItemsSource = warehouses;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки складов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DgWarehouses_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedWarehouse = dgWarehouses.SelectedItem as Склад;
            btnOk.IsEnabled = _selectedWarehouse != null;
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedWarehouse == null) return;

            try
            {
                var context = DatabaseContext.GetContext();

                int maxId = context.СписокСкладов.Any() ? context.СписокСкладов.Max(w => w.Код) : 0;

                var warehouseLink = new СписокСкладов
                {
                    Код = maxId + 1,
                    Код_проекта = _projectId,
                    Код_склада = _selectedWarehouse.Код
                };
                context.СписокСкладов.Add(warehouseLink);
                context.SaveChanges();

                DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения склада: {ex.Message}", "Ошибка",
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