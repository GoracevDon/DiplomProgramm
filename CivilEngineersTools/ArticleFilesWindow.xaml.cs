using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CivilEngineersTools.Model;

namespace CivilEngineersTools
{
    public partial class ArticleFilesWindow : Window
    {
        private Статья _article;
        private ФайлыСтатьи _selectedFileLink;

        public ArticleFilesWindow(Статья article)
        {
            InitializeComponent();
            _article = article;
            txtTitle.Text = $"Файлы статьи: {article.Название}";
            Loaded += ArticleFilesWindow_Loaded;
        }

        private void ArticleFilesWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadFiles();
        }

        private void LoadFiles()
        {
            try
            {
                var context = DatabaseContext.GetContext();
                var files = context.ФайлыСтатьи
                    .Include("Файл")
                    .Include("Файл.ТипФайла")
                    .Where(f => f.Код_статьи == _article.Код)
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
            _selectedFileLink = dgFiles.SelectedItem as ФайлыСтатьи;
            btnRemoveFile.IsEnabled = _selectedFileLink != null;
        }

        private void BtnAddFile_Click(object sender, RoutedEventArgs e)
        {
            // Открываем окно выбора файла из базы
            SelectArticleFileWindow selectWindow = new SelectArticleFileWindow(_article.Код);
            selectWindow.Owner = this;
            if (selectWindow.ShowDialog() == true)
            {
                LoadFiles();
                MessageBox.Show("Файл прикреплен к статье!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnRemoveFile_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedFileLink == null) return;

            MessageBoxResult result = MessageBox.Show($"Открепить файл \"{_selectedFileLink.Файл?.Название}\" от статьи?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var context = DatabaseContext.GetContext();
                    var fileLink = context.ФайлыСтатьи.FirstOrDefault(f => f.Код == _selectedFileLink.Код);
                    if (fileLink != null)
                    {
                        context.ФайлыСтатьи.Remove(fileLink);
                        context.SaveChanges();
                        LoadFiles();
                        MessageBox.Show("Файл откреплен!", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            this.Close();
        }
    }
}