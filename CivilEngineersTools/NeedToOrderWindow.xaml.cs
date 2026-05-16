using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using CivilEngineersTools.Model;
using CivilEngineersTools.Models;
using CivilEngineersTools.Services;

namespace CivilEngineersTools
{
    public partial class NeedToOrderWindow : Window
    {
        private int _projectId;
        private ObservableCollection<NeedToOrderItem> _needList = new ObservableCollection<NeedToOrderItem>();
        private List<Склад> _warehouses = new List<Склад>();

        public NeedToOrderWindow(int projectId)
        {
            InitializeComponent();
            _projectId = projectId;
            dgNeedToOrder.ItemsSource = _needList;
            LoadWarehouses();
        }

        private void LoadWarehouses()
        {
            try
            {
                var context = DatabaseContext.GetContext();

                var warehouseIds = context.СписокСкладов
                    .Where(w => w.Код_проекта == _projectId)
                    .Select(w => w.Код_склада)
                    .ToList();

                var warehouses = context.Склад
                    .Where(w => warehouseIds.Contains(w.Код))
                    .ToList();

                cmbWarehouse.ItemsSource = warehouses;
                if (cmbWarehouse.Items.Count > 0)
                    cmbWarehouse.SelectedIndex = 0;
                else
                    cmbWarehouse.Items.Add("Нет подключённых складов");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки складов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CmbWarehouse_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (cmbWarehouse.SelectedItem is Склад)
            {
                Calculate();
            }
        }

        private void BtnCalculate_Click(object sender, RoutedEventArgs e)
        {
            Calculate();
        }

        private void Calculate()
        {
            try
            {
                // Загружаем потребность (тип 13)
                var needData = ProjectFileService.LoadDataFromProject<NeedData>(_projectId, 13);
                var needItems = needData.Items;

                if (!needItems.Any())
                {
                    MessageBox.Show("Потребность не рассчитана. Сначала выполните расчёт потребности.", "Внимание",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Получаем остатки со склада
                var stockDict = new Dictionary<string, double>();
                if (cmbWarehouse.SelectedItem is Склад selectedWarehouse)
                {
                    stockDict = GetStockFromWarehouse(selectedWarehouse.Код);
                }

                // Рассчитываем потребность к заказу
                var resultList = new List<NeedToOrderItem>();
                foreach (var need in needItems)
                {
                    double inStock = stockDict.ContainsKey(need.MaterialName) ? stockDict[need.MaterialName] : 0;
                    double toOrder = need.Required - inStock;
                    if (toOrder < 0) toOrder = 0;

                    double price = GetMaterialPrice(need.MaterialName);
                    double total = toOrder * price;

                    resultList.Add(new NeedToOrderItem
                    {
                        MaterialName = need.MaterialName,
                        Unit = need.MaterialUnit,
                        Required = need.Required,
                        InStock = inStock,
                        ToOrder = toOrder,
                        Price = price,
                        Total = total
                    });
                }

                _needList.Clear();
                foreach (var item in resultList.OrderBy(i => i.MaterialName))
                {
                    _needList.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка расчёта: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private Dictionary<string, double> GetStockFromWarehouse(int warehouseId)
        {
            var stock = new Dictionary<string, double>();
            try
            {
                var context = DatabaseContext.GetContext();
                var contents = context.СодержимоеСклада
                    .Include("Товар")
                    .Where(c => c.Код_склада == warehouseId)
                    .ToList();

                foreach (var content in contents)
                {
                    if (content.Товар != null && content.Количество.HasValue)
                    {
                        stock[content.Товар.Название] = content.Количество.Value;
                    }
                }
            }
            catch { }
            return stock;
        }

        private double GetMaterialPrice(string materialName)
        {
            try
            {
                var context = DatabaseContext.GetContext();
                var product = context.Товар.FirstOrDefault(p => p.Название.Contains(materialName));
                if (product != null)
                    return (double)product.Цена;
            }
            catch { }

            // Значения по умолчанию
            if (materialName.Contains("Бетон")) return 4800;
            if (materialName.Contains("Кирпич")) return 16;
            if (materialName.Contains("Песок")) return 850;
            if (materialName.Contains("Щебень")) return 1300;
            if (materialName.Contains("Арматура")) return 65;
            return 100;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var data = new NeedToOrderData
                {
                    Items = _needList.ToList(),
                    LastModified = DateTime.Now,
                    WarehouseId = (cmbWarehouse.SelectedItem as Склад)?.Код ?? 0,
                    WarehouseName = (cmbWarehouse.SelectedItem as Склад)?.Название ?? "Без склада"
                };

                ProjectFileService.SaveDataToProject(_projectId, data, "Потребность к заказу", 14);
                MessageBox.Show("Потребность к заказу сохранена!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }

    // Модель для отображения в таблице
    public class NeedToOrderItem
    {
        public string MaterialName { get; set; }
        public string Unit { get; set; }
        public double Required { get; set; }
        public double InStock { get; set; }
        public double ToOrder { get; set; }
        public double Price { get; set; }
        public double Total { get; set; }
    }

    // Данные для сохранения
    public class NeedToOrderData
    {
        public List<NeedToOrderItem> Items { get; set; } = new List<NeedToOrderItem>();
        public DateTime LastModified { get; set; }
        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; }
    }
}