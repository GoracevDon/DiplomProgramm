using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using CivilEngineersTools.Models;
using CivilEngineersTools.Services;

namespace CivilEngineersTools
{
    public partial class PurchasePlanWindow : Window
    {
        private int _projectId;
        private ObservableCollection<PurchaseItem> _purchaseList = new ObservableCollection<PurchaseItem>();
        private List<NeedToOrderItem> _needToOrderItems = new List<NeedToOrderItem>();
        private double _currentQuantity = 1;
        private double _currentPrice = 0;
        private NeedToOrderItem _selectedMaterial;

        public PurchasePlanWindow(int projectId)
        {
            InitializeComponent();
            _projectId = projectId;
            dgPurchasePlan.ItemsSource = _purchaseList;
            dpPurchaseDate.SelectedDate = DateTime.Now;  
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                // Загружаем потребность к заказу (тип 14)
                var needToOrderData = ProjectFileService.LoadDataFromProject<NeedToOrderData>(_projectId, 14);
                _needToOrderItems = needToOrderData.Items ?? new List<NeedToOrderItem>();

                // Заполняем выпадающий список материалами, которые нужно заказать
                var materialsToOrder = _needToOrderItems.Where(n => n.ToOrder > 0).ToList();
                cmbMaterial.ItemsSource = materialsToOrder;
                if (cmbMaterial.Items.Count > 0) cmbMaterial.SelectedIndex = 0;

                // Загружаем план закупок (тип 16)
                var purchaseData = ProjectFileService.LoadDataFromProject<PurchasePlanData>(_projectId, 16);
                _purchaseList.Clear();
                foreach (var item in purchaseData.Items)
                {
                    _purchaseList.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CmbMaterial_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedMaterial = cmbMaterial.SelectedItem as NeedToOrderItem;
            if (_selectedMaterial != null)
            {
                _currentQuantity = _selectedMaterial.ToOrder;
                txtQuantity.Text = _currentQuantity.ToString();
                _currentPrice = _selectedMaterial.Price;
            }
        }

        private void BtnDecreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            if (_currentQuantity > 0) _currentQuantity--;
            txtQuantity.Text = _currentQuantity.ToString();
        }

        private void BtnIncreaseQuantity_Click(object sender, RoutedEventArgs e)
        {
            _currentQuantity++;
            txtQuantity.Text = _currentQuantity.ToString();
        }

        private void BtnChangeQuantity_Click(object sender, RoutedEventArgs e)
        {
            string input = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите количество:",
                "Изменение количества",
                _currentQuantity.ToString());

            if (double.TryParse(input, out double newQuantity) && newQuantity >= 0)
            {
                _currentQuantity = newQuantity;
                txtQuantity.Text = _currentQuantity.ToString();
            }
            else
            {
                MessageBox.Show("Введите корректное положительное число", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnAddToPlan_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedMaterial == null)
            {
                MessageBox.Show("Выберите материал", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!dpPurchaseDate.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите дату покупки", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_currentQuantity <= 0)
            {
                MessageBox.Show("Количество должно быть больше 0", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка на дубликат
            var existing = _purchaseList.FirstOrDefault(p => p.MaterialName == _selectedMaterial.MaterialName);
            if (existing != null)
            {
                MessageBox.Show("Этот материал уже есть в плане закупок. Отредактируйте существующую запись.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            double total = _currentQuantity * _currentPrice;

            _purchaseList.Add(new PurchaseItem
            {
                MaterialName = _selectedMaterial.MaterialName,
                Quantity = _currentQuantity,
                Unit = _selectedMaterial.Unit,
                Price = _currentPrice,
                Total = total,
                PurchaseDate = dpPurchaseDate.SelectedDate.Value
            });
        }

        private void BtnAutoFill_Click(object sender, RoutedEventArgs e)
        {
            var materialsToOrder = _needToOrderItems.Where(n => n.ToOrder > 0).ToList();
            if (!materialsToOrder.Any())
            {
                MessageBox.Show("Нет материалов, требующих заказа", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            _purchaseList.Clear();
            foreach (var material in materialsToOrder)
            {
                _purchaseList.Add(new PurchaseItem
                {
                    MaterialName = material.MaterialName,
                    Quantity = material.ToOrder,
                    Unit = material.Unit,
                    Price = material.Price,
                    Total = material.ToOrder * material.Price,
                    PurchaseDate = DateTime.Now.AddDays(7)
                });
            }

            MessageBox.Show($"Добавлено {_purchaseList.Count} позиций", "Успех",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnImport_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openDialog = new OpenFileDialog();
            openDialog.Filter = "CSV файлы (*.csv)|*.csv|Excel файлы (*.xlsx)|*.xlsx";
            openDialog.Title = "Импорт плана закупок";

            if (openDialog.ShowDialog() == true)
            {
                MessageBox.Show("Импорт из внешних файлов будет реализован в следующей версии.\n" +
                                "Ожидаемый формат: Материал,Количество,Ед.изм,Цена,Дата", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            if (!_purchaseList.Any())
            {
                MessageBox.Show("Нет данных для экспорта", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "CSV файлы (*.csv)|*.csv";
            saveDialog.FileName = $"План_закупок_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

            if (saveDialog.ShowDialog() == true)
            {
                try
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("Материал;Количество;Ед.изм;Цена;Сумма;Дата");

                    foreach (var item in _purchaseList)
                    {
                        sb.AppendLine($"{item.MaterialName};{item.Quantity};{item.Unit};{item.Price};{item.Total};{item.PurchaseDate:dd.MM.yyyy}");
                    }

                    File.WriteAllText(saveDialog.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show($"Экспорт завершён:\n{saveDialog.FileName}", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnEditItem_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var item = button?.Tag as PurchaseItem;
            if (item == null) return;

            string input = Microsoft.VisualBasic.Interaction.InputBox(
                $"Введите новое количество для \"{item.MaterialName}\":",
                "Редактирование количества",
                item.Quantity.ToString());

            if (double.TryParse(input, out double newQuantity) && newQuantity > 0)
            {
                item.Quantity = newQuantity;
                item.Total = newQuantity * item.Price;
                dgPurchasePlan.Items.Refresh();

                MessageBox.Show("Количество обновлено", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Введите корректное положительное число", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnDeleteItem_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var item = button?.Tag as PurchaseItem;
            if (item == null) return;

            if (MessageBox.Show($"Удалить \"{item.MaterialName}\" из плана закупок?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                _purchaseList.Remove(item);
            }
        }

        private void DgPurchasePlan_SelectionChanged(object sender, SelectionChangedEventArgs e) { }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var data = new PurchasePlanData
                {
                    Items = _purchaseList.ToList(),
                    LastModified = DateTime.Now
                };

                ProjectFileService.SaveDataToProject(_projectId, data, "План закупок материалов", 16);
                MessageBox.Show("План закупок сохранён!", "Успех",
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
}