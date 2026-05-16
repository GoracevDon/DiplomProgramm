using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CivilEngineersTools.Models;
using CivilEngineersTools.Services;

namespace CivilEngineersTools
{
    public partial class WORWindow : Window
    {
        private int _projectId;
        private ObservableCollection<WORItem> _worList = new ObservableCollection<WORItem>();
        private WORItem _selectedItem;
        private ObservableCollection<WorkItem> _workList = new ObservableCollection<WorkItem>();

        public WORWindow(int projectId)
        {
            InitializeComponent();
            _projectId = projectId;
            dgWOR.ItemsSource = _worList;
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                // Загружаем перечень работ (тип 10)
                var workData = ProjectFileService.LoadDataFromProject<WorkListData>(_projectId, 10);
                _workList.Clear();
                foreach (var work in workData.Works)
                {
                    _workList.Add(work);
                }
                cmbWork.ItemsSource = _workList;
                if (cmbWork.Items.Count > 0) cmbWork.SelectedIndex = 0;

                // Загружаем ВОР (тип 11)
                var worData = ProjectFileService.LoadDataFromProject<WORData>(_projectId, 11);
                _worList.Clear();
                foreach (var item in worData.Items)
                {
                    _worList.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CmbWork_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var work = cmbWork.SelectedItem as WorkItem;
            if (work != null)
            {
                // Показываем выбранную работу (для информации)
            }
        }

        private void BtnAddToWOR_Click(object sender, RoutedEventArgs e)
        {
            var work = cmbWork.SelectedItem as WorkItem;
            if (work == null) return;

            if (_worList.Any(w => w.WorkName == work.Name))
            {
                MessageBox.Show("Эта работа уже добавлена в ВОР", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _worList.Add(new WORItem
            {
                WorkName = work.Name,
                Unit = work.Unit,
                Quantity = 0
            });
        }

        private void BtnAddWork_Click(object sender, RoutedEventArgs e)
        {
            var workListWindow = new WorkListWindow(_projectId);
            workListWindow.Owner = this;
            if (workListWindow.ShowDialog() == true)
            {
                LoadData();
            }
        }

        private void DgWOR_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedItem = dgWOR.SelectedItem as WORItem;
            btnDelete.IsEnabled = _selectedItem != null;
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedItem == null) return;

            if (MessageBox.Show($"Удалить работу \"{_selectedItem.WorkName}\" из ВОР?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                _worList.Remove(_selectedItem);
            }
        }

        private void BtnDecrease_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var item = button?.Tag as WORItem;
            if (item != null && item.Quantity > 0)
            {
                item.Quantity--;
                dgWOR.Items.Refresh();
            }
        }

        private void BtnChangeQuantity_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var item = button?.Tag as WORItem;
            if (item == null) return;

            string input = Microsoft.VisualBasic.Interaction.InputBox(
                $"Введите количество для работы \"{item.WorkName}\":",
                "Изменение количества",
                item.Quantity.ToString());

            if (double.TryParse(input, out double newQuantity) && newQuantity >= 0)
            {
                item.Quantity = newQuantity;
                dgWOR.Items.Refresh();
            }
            else
            {
                MessageBox.Show("Введите корректное положительное число", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var data = new WORData
                {
                    Items = _worList.ToList(),
                    LastModified = DateTime.Now
                };

                ProjectFileService.SaveDataToProject(_projectId, data, "Ведомость объёмов работ", 11);
                MessageBox.Show("ВОР сохранён!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}