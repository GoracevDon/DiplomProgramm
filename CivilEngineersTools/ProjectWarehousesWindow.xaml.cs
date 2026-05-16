using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CivilEngineersTools.Model;

namespace CivilEngineersTools
{
    public partial class ProjectWarehousesWindow : Window
    {
        private Проект _project;

        public ProjectWarehousesWindow(Проект project)
        {
            InitializeComponent();
            _project = project;
            Loaded += ProjectWarehousesWindow_Loaded;
        }

        private void ProjectWarehousesWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadWarehouses();
        }

        private void LoadWarehouses()
        {
            try
            {
                var context = DatabaseContext.GetContext();
                var warehouses = context.СписокСкладов
                    .Include("Склад")
                    .Where(w => w.Код_проекта == _project.Код)
                    .ToList();

                dgWarehouses.ItemsSource = warehouses;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки складов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DgWarehouses_SelectionChanged(object sender, SelectionChangedEventArgs e) { }

        private void BtnAddWarehouse_Click(object sender, RoutedEventArgs e)
        {
            SelectProjectWarehouseWindow selectWindow = new SelectProjectWarehouseWindow(_project.Код);
            selectWindow.Owner = this;
            if (selectWindow.ShowDialog() == true)
            {
                LoadWarehouses();
            }
        }

        private void BtnRemoveWarehouse_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var warehouseLink = button?.Tag as СписокСкладов;
            if (warehouseLink == null) return;

            if (MessageBox.Show($"Отключить склад от проекта?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    var context = DatabaseContext.GetContext();
                    var item = context.СписокСкладов.FirstOrDefault(w => w.Код == warehouseLink.Код);
                    if (item != null)
                    {
                        context.СписокСкладов.Remove(item);
                        context.SaveChanges();
                        LoadWarehouses();
                        MessageBox.Show("Склад отключен!", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}