using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using CivilEngineersTools.Services;

namespace CivilEngineersTools
{
    public partial class ScheduleWindow : Window
    {
        private int _projectId;
        private ObservableCollection<ScheduleItem> _scheduleList = new ObservableCollection<ScheduleItem>();
        private List<WORItem> _worList = new List<WORItem>();
        private int _currentDuration = 1;

        public ScheduleWindow(int projectId)
        {
            InitializeComponent();
            _projectId = projectId;
            dgSchedule.ItemsSource = _scheduleList;
            dpStartDate.SelectedDate = DateTime.Now.AddDays(7);
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                var worData = ProjectFileService.LoadDataFromProject<WORData>(_projectId, 11);
                _worList = worData.Items;
                cmbWork.ItemsSource = _worList;
                if (cmbWork.Items.Count > 0) cmbWork.SelectedIndex = 0;

                var scheduleData = ProjectFileService.LoadDataFromProject<ScheduleData>(_projectId, 15);
                _scheduleList.Clear();
                foreach (var item in scheduleData.Items)
                {
                    _scheduleList.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DpStartDate_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateEndDate();
        }

        private void UpdateEndDate()
        {
            if (dpStartDate.SelectedDate.HasValue)
            {
                var endDate = dpStartDate.SelectedDate.Value.AddDays(_currentDuration);
                txtEndDate.Text = endDate.ToString("dd.MM.yyyy");
            }
        }
        private void RecalculateSchedule()
        {
            if (_scheduleList.Count == 0) return;

            for (int i = 1; i < _scheduleList.Count; i++)
            {
                _scheduleList[i].StartDate = _scheduleList[i - 1].EndDate;
                _scheduleList[i].EndDate = _scheduleList[i].StartDate.AddDays(_scheduleList[i].Duration);
            }
            dgSchedule.Items.Refresh();
        }

        private void BtnDecreaseDuration_Click(object sender, RoutedEventArgs e)
        {
            if (_currentDuration > 1) _currentDuration--;
            txtDuration.Text = _currentDuration.ToString();
            UpdateEndDate();
        }

        private void BtnIncreaseDuration_Click(object sender, RoutedEventArgs e)
        {
            _currentDuration++;
            txtDuration.Text = _currentDuration.ToString();
            UpdateEndDate();
        }

        private void BtnChangeDuration_Click(object sender, RoutedEventArgs e)
        {
            string input = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите длительность в днях:",
                "Изменение длительности",
                _currentDuration.ToString());

            if (int.TryParse(input, out int newDuration) && newDuration > 0)
            {
                _currentDuration = newDuration;
                txtDuration.Text = _currentDuration.ToString();
                UpdateEndDate();
            }
            else
            {
                MessageBox.Show("Введите корректное положительное число", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnAddToSchedule_Click(object sender, RoutedEventArgs e)
        {
            var work = cmbWork.SelectedItem as WORItem;
            if (work == null)
            {
                MessageBox.Show("Выберите работу", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!dpStartDate.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите дату начала", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_scheduleList.Any(s => s.WorkName == work.WorkName))
            {
                MessageBox.Show("Эта работа уже добавлена в календарный план", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var startDate = dpStartDate.SelectedDate.Value;
            var endDate = startDate.AddDays(_currentDuration);

            _scheduleList.Add(new ScheduleItem
            {
                WorkName = work.WorkName,
                Duration = _currentDuration,
                StartDate = startDate,
                EndDate = endDate
            });
            RecalculateSchedule();
        }

        private void BtnImport_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openDialog = new OpenFileDialog();
            openDialog.Filter = "CSV файлы (*.csv)|*.csv|Excel файлы (*.xlsx)|*.xlsx";
            openDialog.Title = "Импорт календарного плана";

            if (openDialog.ShowDialog() == true)
            {
                MessageBox.Show("Импорт из внешних файлов будет реализован в следующей версии.\n" +
                                "Ожидаемый формат: Работа,Длительность,ДатаНачала", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnAutoGenerate_Click(object sender, RoutedEventArgs e)
        {
            if (!_worList.Any())
            {
                MessageBox.Show("ВОР не заполнен. Сначала создайте ВОР.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _scheduleList.Clear();
            DateTime currentDate = DateTime.Now.AddDays(7);

            foreach (var work in _worList)
            {
                int duration = (int)(work.Quantity / 50) + 2;
                if (duration < 2) duration = 2;

                var endDate = currentDate.AddDays(duration);
                _scheduleList.Add(new ScheduleItem
                {
                    WorkName = work.WorkName,
                    Duration = duration,
                    StartDate = currentDate,
                    EndDate = endDate
                });
                currentDate = endDate;
            }
        }

        private void DgSchedule_SelectionChanged(object sender, SelectionChangedEventArgs e) { }

        private void BtnEditItem_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var item = button?.Tag as ScheduleItem;
            if (item == null) return;

            string input = Microsoft.VisualBasic.Interaction.InputBox(
                $"Введите длительность для работы \"{item.WorkName}\" в днях:",
                "Редактирование длительности",
                item.Duration.ToString());

            if (int.TryParse(input, out int newDuration) && newDuration > 0)
            {
                item.Duration = newDuration;
                item.EndDate = item.StartDate.AddDays(newDuration);
                dgSchedule.Items.Refresh();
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
            var item = button?.Tag as ScheduleItem;
            if (item == null) return;

            if (MessageBox.Show($"Удалить работу \"{item.WorkName}\" из календарного плана?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                _scheduleList.Remove(item);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var data = new ScheduleData
                {
                    Items = _scheduleList.ToList(),
                    LastModified = DateTime.Now
                };

                ProjectFileService.SaveDataToProject(_projectId, data, "Календарный план работ", 15);
                MessageBox.Show("Календарный план сохранён!", "Успех",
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

    
    public class ScheduleItem
    {
        public string WorkName { get; set; }
        public int Duration { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }

   
    public class WORItem
    {
        public string WorkName { get; set; }
        public string Unit { get; set; }
        public double Quantity { get; set; }
    }

    public class WORData
    {
        public List<WORItem> Items { get; set; } = new List<WORItem>();
        public DateTime LastModified { get; set; }
    }

    public class ScheduleData
    {
        public List<ScheduleItem> Items { get; set; } = new List<ScheduleItem>();
        public DateTime LastModified { get; set; }
    }
}