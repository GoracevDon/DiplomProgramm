using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CivilEngineersTools.Model;

namespace CivilEngineersTools
{
    public partial class SelectArticleFileWindow : Window
    {
        private int _articleId;
        private Файл _selectedFile;

        public SelectArticleFileWindow(int articleId)
        {
            InitializeComponent();
            _articleId = articleId;
            Loaded += SelectArticleFileWindow_Loaded;
        }

        private void SelectArticleFileWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadFiles();
        }

        private void LoadFiles()
        {
            try
            {
                var context = DatabaseContext.GetContext();

                var existingFileIds = context.ФайлыСтатьи
                    .Where(f => f.Код_статьи == _articleId)
                    .Select(f => f.Код_файла)
                    .ToList();

                var query = context.Файл
                    .Include("ТипФайла")
                    .Where(f => !existingFileIds.Contains(f.Код));

                string searchText = txtSearch.Text.Trim().ToLower();
                if (!string.IsNullOrEmpty(searchText))
                {
                    query = query.Where(f => f.Название.ToLower().Contains(searchText));
                }

                dgFiles.ItemsSource = query.OrderByDescending(f => f.Дата_создания).ToList();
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

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadFiles();
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadFiles();
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedFile == null) return;

            try
            {
                var context = DatabaseContext.GetContext();

                int maxId = context.ФайлыСтатьи.Any() ? context.ФайлыСтатьи.Max(f => f.Код) : 0;

                var fileLink = new ФайлыСтатьи
                {
                    Код = maxId + 1,
                    Код_файла = _selectedFile.Код,
                    Код_статьи = _articleId
                };
                context.ФайлыСтатьи.Add(fileLink);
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