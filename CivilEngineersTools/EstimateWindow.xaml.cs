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
    public partial class EstimateWindow : Window
    {
        private int _projectId;
        private ObservableCollection<EstimateItem> _estimateList = new ObservableCollection<EstimateItem>();
        private double _directCosts = 0;
        private double _overheads = 0;
        private double _profit = 0;
        private double _totalWithOverheads = 0;
        private double _vat = 0;
        private double _grandTotal = 0;

        public EstimateWindow(int projectId)
        {
            InitializeComponent();
            _projectId = projectId;
            dgEstimate.ItemsSource = _estimateList;
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                // Загружаем план закупок (тип 16)
                var purchaseData = ProjectFileService.LoadDataFromProject<PurchasePlanData>(_projectId, 16);
                var purchaseItems = purchaseData.Items ?? new List<PurchaseItem>();

                if (!purchaseItems.Any())
                {
                    MessageBox.Show("План закупок не заполнен. Сначала создайте план закупок.", "Внимание",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Формируем смету
                _estimateList.Clear();
                foreach (var item in purchaseItems)
                {
                    _estimateList.Add(new EstimateItem
                    {
                        MaterialName = item.MaterialName,
                        Unit = item.Unit,
                        Quantity = item.Quantity,
                        Price = item.Price,
                        Total = item.Total
                    });
                }

                // Рассчитываем итоги
                _directCosts = _estimateList.Sum(i => i.Total);
                _overheads = _directCosts * 0.12;
                _profit = _directCosts * 0.08;
                _totalWithOverheads = _directCosts + _overheads + _profit;
                _vat = _totalWithOverheads * 0.20;
                _grandTotal = _totalWithOverheads + _vat;

                // Обновляем UI
                UpdateTotalsDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка расчёта сметы: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateTotalsDisplay()
        {
            txtDirectCosts.Text = $"{_directCosts:N2} ₽";
            txtOverheads.Text = $"{_overheads:N2} ₽";
            txtProfit.Text = $"{_profit:N2} ₽";
            txtTotalWithOverheads.Text = $"{_totalWithOverheads:N2} ₽";
            txtVAT.Text = $"{_vat:N2} ₽";
            txtGrandTotal.Text = $"{_grandTotal:N2} ₽";
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            if (!_estimateList.Any())
            {
                MessageBox.Show("Нет данных для экспорта", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "CSV файлы (*.csv)|*.csv";
            saveDialog.FileName = $"Смета_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

            if (saveDialog.ShowDialog() == true)
            {
                try
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("Наименование;Ед.изм;Количество;Цена;Сумма");

                    foreach (var item in _estimateList)
                    {
                        sb.AppendLine($"{item.MaterialName};{item.Unit};{item.Quantity};{item.Price};{item.Total}");
                    }

                    sb.AppendLine();
                    sb.AppendLine($"Прямые затраты;;;{_directCosts}");
                    sb.AppendLine($"Накладные расходы (12%);;;{_overheads}");
                    sb.AppendLine($"Плановые накопления (8%);;;{_profit}");
                    sb.AppendLine($"Итого с НР и ПН;;;{_totalWithOverheads}");
                    sb.AppendLine($"НДС (20%);;;{_vat}");
                    sb.AppendLine($"ВСЕГО ПО СМЕТЕ;;;{_grandTotal}");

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

        //private void BtnPreview_Click(object sender, RoutedEventArgs e)
        //{
        //    if (!_estimateList.Any())
        //    {
        //        MessageBox.Show("Нет данных для предпросмотра", "Информация",
        //            MessageBoxButton.OK, MessageBoxImage.Information);
        //        return;
        //    }

        //    var previewWindow = new EstimatePreviewWindow(_estimateList.ToList(), _directCosts, _overheads,
        //        _profit, _totalWithOverheads, _vat, _grandTotal);
        //    previewWindow.Owner = this;
        //    previewWindow.ShowDialog();
        //}

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var data = new EstimateData
                {
                    Items = _estimateList.ToList(),
                    DirectCosts = _directCosts,
                    Overheads = _overheads,
                    Profit = _profit,
                    TotalWithOverheads = _totalWithOverheads,
                    VAT = _vat,
                    GrandTotal = _grandTotal,
                    LastModified = DateTime.Now
                };

                ProjectFileService.SaveDataToProject(_projectId, data, "Локальная смета", 17);
                MessageBox.Show("Смета сохранена!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    public class EstimateItem
    {
        public string MaterialName { get; set; }
        public string Unit { get; set; }
        public double Quantity { get; set; }
        public double Price { get; set; }
        public double Total { get; set; }
    }

    public class EstimateData
    {
        public List<EstimateItem> Items { get; set; } = new List<EstimateItem>();
        public double DirectCosts { get; set; }
        public double Overheads { get; set; }
        public double Profit { get; set; }
        public double TotalWithOverheads { get; set; }
        public double VAT { get; set; }
        public double GrandTotal { get; set; }
        public DateTime LastModified { get; set; }
    }
}