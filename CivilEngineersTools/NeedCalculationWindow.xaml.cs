using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using CivilEngineersTools.Models;
using CivilEngineersTools.Services;

namespace CivilEngineersTools
{
    public partial class NeedCalculationWindow : Window
    {
        private int _projectId;
        private ObservableCollection<NeedItem> _needList = new ObservableCollection<NeedItem>();

        public NeedCalculationWindow(int projectId)
        {
            InitializeComponent();
            _projectId = projectId;
            dgNeed.ItemsSource = _needList;
            Calculate();
        }

        private void Calculate()
        {
            try
            {
                // Загружаем ВОР (тип 11)
                var worData = ProjectFileService.LoadDataFromProject<WORData>(_projectId, 11);
                var worItems = worData.Items;

                // Загружаем нормы расхода (тип 12)
                var normsData = ProjectFileService.LoadDataFromProject<NormsData>(_projectId, 12);
                var normItems = normsData.Items;

                if (!worItems.Any())
                {
                    MessageBox.Show("ВОР не заполнен. Сначала создайте ВОР.", "Внимание",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!normItems.Any())
                {
                    MessageBox.Show("Нормы расхода не заполнены. Сначала создайте нормы расхода.", "Внимание",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Словарь для суммирования потребности по материалам
                var needDict = new Dictionary<string, NeedItem>();

                foreach (var norm in normItems)
                {
                    // Находим соответствующую работу в ВОР
                    var worItem = worItems.FirstOrDefault(w => w.WorkName == norm.WorkName);
                    if (worItem == null) continue;

                    double required = worItem.Quantity * norm.Rate;

                    if (needDict.ContainsKey(norm.MaterialName))
                    {
                        needDict[norm.MaterialName].Required += required;
                    }
                    else
                    {
                        needDict[norm.MaterialName] = new NeedItem
                        {
                            MaterialName = norm.MaterialName,
                            //Unit = norm.MaterialUnit,
                            MaterialUnit = norm.MaterialUnit,
                            Required = required
                        };
                    }
                }

                _needList.Clear();
                foreach (var item in needDict.Values.OrderBy(i => i.MaterialName))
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

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var data = new NeedData
                {
                    Items = _needList.ToList(),
                    LastModified = DateTime.Now
                };

                ProjectFileService.SaveDataToProject(_projectId, data, "Потребность в материалах", 13);
                MessageBox.Show("Потребность сохранена!", "Успех",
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