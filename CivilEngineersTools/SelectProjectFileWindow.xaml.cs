using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CivilEngineersTools.Model;

namespace CivilEngineersTools
{
    public partial class SelectProjectFileWindow : Window
    {
        private int _projectId;
        private Файл _selectedFile;

        public SelectProjectFileWindow(int projectId)
        {
            InitializeComponent();
            _projectId = projectId;
            Loaded += SelectProjectFileWindow_Loaded;
        }

        private void SelectProjectFileWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadFiles();
        }

        private void LoadFiles()
        {
            try
            {
                var context = DatabaseContext.GetContext();
                var existingFileIds = context.СписокФайлов
                    .Where(f => f.Код_проекта == _projectId)
                    .Select(f => f.Код_файла)
                    .ToList();

                var files = context.Файл
                    .Include("ТипФайла")
                    .Where(f => !existingFileIds.Contains(f.Код))
                    .OrderByDescending(f => f.Дата_создания)
                    .ToList();

                dgFiles.ItemsSource = files;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки файлов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DgFiles_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedFile = dgFiles.SelectedItem as Файл;
            btnOk.IsEnabled = _selectedFile != null;
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedFile == null) return;

            try
            {
                var context = DatabaseContext.GetContext();

                int maxId = context.СписокФайлов.Any() ? context.СписокФайлов.Max(f => f.Код) : 0;

                var fileLink = new СписокФайлов
                {
                    Код = maxId + 1,
                    Код_проекта = _projectId,
                    Код_файла = _selectedFile.Код,
                    Дата_добавления = DateTime.Now
                };
                context.СписокФайлов.Add(fileLink);
                context.SaveChanges();

                DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка прикрепления файла: {ex.Message}", "Ошибка",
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