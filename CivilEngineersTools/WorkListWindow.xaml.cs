using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CivilEngineersTools.Models;
using CivilEngineersTools.Services;

namespace CivilEngineersTools
{
    public partial class WorkListWindow : Window
    {
        private int _projectId;
        private ObservableCollection<WorkItem> _workList = new ObservableCollection<WorkItem>();
        private WorkItem _selectedWork;

        public WorkListWindow(int projectId)
        {
            InitializeComponent();
            _projectId = projectId;
            dgWorkList.ItemsSource = _workList;
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                var data = ProjectFileService.LoadDataFromProject<WorkListData>(_projectId, 10);
                _workList.Clear();
                foreach (var work in data.Works)
                {
                    _workList.Add(work);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DgWorkList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedWork = dgWorkList.SelectedItem as WorkItem;
            btnEdit.IsEnabled = _selectedWork != null;
            btnDelete.IsEnabled = _selectedWork != null;
        }

        private void BtnAddWork_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddEditWorkWindow();
            addWindow.Owner = this;
            if (addWindow.ShowDialog() == true)
            {
                _workList.Add(new WorkItem
                {
                    Name = addWindow.WorkName,
                    Unit = addWindow.Unit
                });
            }
        }

        private void BtnEditWork_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedWork == null) return;

            var editWindow = new AddEditWorkWindow(_selectedWork.Name, _selectedWork.Unit);
            editWindow.Owner = this;
            editWindow.Title = "Редактирование работы";
            if (editWindow.ShowDialog() == true)
            {
                _selectedWork.Name = editWindow.WorkName;
                _selectedWork.Unit = editWindow.Unit;
                dgWorkList.Items.Refresh();
            }
        }

        private void BtnDeleteWork_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedWork == null) return;

            if (MessageBox.Show($"Удалить работу \"{_selectedWork.Name}\"?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                _workList.Remove(_selectedWork);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var data = new WorkListData
                {
                    Works = _workList.ToList(),
                    LastModified = DateTime.Now
                };

                ProjectFileService.SaveDataToProject(_projectId, data, "Перечень работ", 10);
                MessageBox.Show("Перечень работ сохранён!", "Успех",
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