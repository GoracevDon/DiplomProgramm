using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CivilEngineersTools.Models;
using CivilEngineersTools.Services;
using CivilEngineersTools.Model;

namespace CivilEngineersTools
{
    public partial class NormsWindow : Window
    {
        private int _projectId;
        private ObservableCollection<NormItem> _normsList = new ObservableCollection<NormItem>();
        private NormItem _selectedNorm;
        private ObservableCollection<WORItem> _worList = new ObservableCollection<WORItem>();

        public NormsWindow(int projectId)
        {
            InitializeComponent();
            _projectId = projectId;
            dgNorms.ItemsSource = _normsList;
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                // Загружаем ВОР (тип 11) для выбора работ
                var worData = ProjectFileService.LoadDataFromProject<WORData>(_projectId, 11);
                _worList.Clear();
                foreach (var item in worData.Items)
                {
                    _worList.Add(item);
                }
                cmbWork.ItemsSource = _worList;
                if (cmbWork.Items.Count > 0) cmbWork.SelectedIndex = 0;

                // Загружаем справочники материалов
                LoadMaterialSources();

                // Загружаем нормы расхода (тип 12)
                var normsData = ProjectFileService.LoadDataFromProject<NormsData>(_projectId, 12);
                _normsList.Clear();
                foreach (var item in normsData.Items)
                {
                    _normsList.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadMaterialSources()
        {
            // Общие материалы (из кода)
            var commonMaterials = MaterialDictionary.GetCommonMaterials();
            cmbMaterialCommon.ItemsSource = commonMaterials;
            if (cmbMaterialCommon.Items.Count > 0) cmbMaterialCommon.SelectedIndex = 0;

            // Товары из базы данных
            try
            {
                var context = DatabaseContext.GetContext();
                var products = context.Товар.OrderBy(p => p.Название).ToList();
                cmbMaterialProduct.ItemsSource = products;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товаров: {ex.Message}", "Ошибка");
            }
        }

        private void RbSource_Checked(object sender, RoutedEventArgs e)
        {
            if (cmbMaterialCommon == null || cmbMaterialProduct == null) return;

            if (rbCommon.IsChecked == true)
            {
                cmbMaterialCommon.Visibility = Visibility.Visible;
                cmbMaterialProduct.Visibility = Visibility.Collapsed;
            }
            else
            {
                cmbMaterialCommon.Visibility = Visibility.Collapsed;
                cmbMaterialProduct.Visibility = Visibility.Visible;
            }
        }

        private void BtnAddNorm_Click(object sender, RoutedEventArgs e)
        {
            var work = cmbWork.SelectedItem as WORItem;
            if (work == null)
            {
                MessageBox.Show("Выберите работу", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string materialName = "";
            if (rbCommon.IsChecked == true)
            {
                materialName = cmbMaterialCommon.Text;
                if (string.IsNullOrWhiteSpace(materialName))
                {
                    MessageBox.Show("Выберите материал", "Внимание",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }
            else
            {
                var product = cmbMaterialProduct.SelectedItem as Товар;
                if (product == null)
                {
                    MessageBox.Show("Выберите товар", "Внимание",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                materialName = product.Название;
            }

            string unit = cmbUnit.Text;
            if (string.IsNullOrWhiteSpace(unit))
            {
                MessageBox.Show("Выберите единицу измерения", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка на дубликат (одна работа + один материал)
            if (_normsList.Any(n => n.WorkName == work.WorkName && n.MaterialName == materialName))
            {
                MessageBox.Show("Норма для этой работы и материала уже существует", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _normsList.Add(new NormItem
            {
                WorkName = work.WorkName,
                MaterialName = materialName,
                MaterialUnit = unit,
                Rate = 0
            });
        }

        private void BtnAddMaterial_Click(object sender, RoutedEventArgs e)
        {
            // Добавление нового общего материала
            string input = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите название нового материала:",
                "Добавление материала",
                "");

            if (!string.IsNullOrWhiteSpace(input))
            {
                var commonMaterials = MaterialDictionary.GetCommonMaterials().ToList();
                commonMaterials.Add(input.Trim());
                cmbMaterialCommon.ItemsSource = commonMaterials;
                cmbMaterialCommon.SelectedItem = input.Trim();
                MessageBox.Show("Материал добавлен в список общих материалов", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void DgNorms_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedNorm = dgNorms.SelectedItem as NormItem;
            btnDelete.IsEnabled = _selectedNorm != null;
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedNorm == null) return;

            if (MessageBox.Show($"Удалить норму для материала \"{_selectedNorm.MaterialName}\"?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                _normsList.Remove(_selectedNorm);
            }
        }

        private void BtnDecrease_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var norm = button?.Tag as NormItem;
            if (norm != null && norm.Rate > 0)
            {
                norm.Rate -= 0.01;
                dgNorms.Items.Refresh();
            }
        }

        private void BtnChangeRate_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var norm = button?.Tag as NormItem;
            if (norm == null) return;

            string input = Microsoft.VisualBasic.Interaction.InputBox(
                $"Введите норму расхода для материала \"{norm.MaterialName}\":",
                "Изменение нормы",
                norm.Rate.ToString());

            if (double.TryParse(input, out double newRate) && newRate >= 0)
            {
                norm.Rate = newRate;
                dgNorms.Items.Refresh();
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
                var data = new NormsData
                {
                    Items = _normsList.ToList(),
                    LastModified = DateTime.Now
                };

                ProjectFileService.SaveDataToProject(_projectId, data, "Нормы расхода материалов", 12);
                MessageBox.Show("Нормы расхода сохранены!", "Успех",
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