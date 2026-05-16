using System;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CivilEngineersTools.Model;
using Microsoft.Win32;
using System.Diagnostics;
using System.IO;

namespace CivilEngineersTools
{
    public partial class NSBWindow : Window
    {
        private Статья _selectedArticle;

        public NSBWindow()
        {
            InitializeComponent();
            Loaded += NSBWindow_Loaded;
        }

        private void NSBWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCategories();
        }

        private void LoadCategories()
        {
            try
            {
                var context = DatabaseContext.GetContext();
                var categories = context.КатегорияСтатьи.OrderBy(c => c.Код).ToList();

                categories.Insert(0, new КатегорияСтатьи { Код = 0, Название = "Все категории" });
                lstCategories.ItemsSource = categories;
                lstCategories.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки категорий: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadArticles()
        {
            try
            {
                var context = DatabaseContext.GetContext();

                var selectedCategory = lstCategories.SelectedItem as КатегорияСтатьи;
                var query = context.Статья.Include("КатегорияСтатьи").AsQueryable();

                if (selectedCategory != null && selectedCategory.Код > 0)
                {
                    query = query.Where(a => a.Код_категории == selectedCategory.Код);
                }

                string searchText = txtSearch.Text.Trim().ToLower();
                if (!string.IsNullOrEmpty(searchText))
                {
                    var articlesList = query.ToList();
                    var filtered = articlesList.Where(a =>
                        a.Описание.ToLower().Contains(searchText) ||
                        a.Содержимое.ToLower().Contains(searchText)).ToList();
                    dgArticles.ItemsSource = filtered;
                }
                else
                {
                    dgArticles.ItemsSource = query.ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки статей: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LstCategories_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadArticles();
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadArticles();
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadArticles();
        }

        private void DgArticles_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedArticle = dgArticles.SelectedItem as Статья;
            btnView.IsEnabled = _selectedArticle != null;
            btnDownload.IsEnabled = _selectedArticle != null;
        }

        private void BtnView_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedArticle == null) return;

            ArticleViewWindow viewWindow = new ArticleViewWindow(_selectedArticle);
            viewWindow.Owner = this;
            viewWindow.ShowDialog();
        }

        private void BtnDownload_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedArticle == null) return;

            try
            {
                var context = DatabaseContext.GetContext();
                var fileLinks = context.ФайлыСтатьи
                    .Include("Файл")
                    .Where(f => f.Код_статьи == _selectedArticle.Код)
                    .ToList();

                if (fileLinks.Count == 0)
                {
                    MessageBox.Show("Нет прикрепленных файлов", "Информация",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                // Если несколько файлов, показываем выбор
                Model.Файл selectedFile = null;
                if (fileLinks.Count == 1)
                {
                    selectedFile = fileLinks[0].Файл;
                }
                else
                {
                    SelectFileWindow selectWindow = new SelectFileWindow(fileLinks.Select(f => f.Файл).ToList());
                    selectWindow.Owner = this;
                    if (selectWindow.ShowDialog() == true)
                    {
                        selectedFile = selectWindow.SelectedFile;
                    }
                }

                if (selectedFile != null)
                {
                    Microsoft.Win32.SaveFileDialog saveDialog = new Microsoft.Win32.SaveFileDialog();
                    saveDialog.FileName = $"{selectedFile.Название}.{selectedFile.Расширение}";
                    saveDialog.Filter = $"{selectedFile.Расширение.ToUpper()} файлы (*.{selectedFile.Расширение})|*.{selectedFile.Расширение}|Все файлы (*.*)|*.*";

                    if (saveDialog.ShowDialog() == true)
                    {
                        System.IO.File.WriteAllBytes(saveDialog.FileName, selectedFile.Данные);

                        var result = MessageBox.Show($"Файл сохранен!\n\n{saveDialog.FileName}\n\nОткрыть файл?",
                            "Успех", MessageBoxButton.YesNo, MessageBoxImage.Question);

                        if (result == MessageBoxResult.Yes)
                        {
                            // Предлагаем выбрать программу
                            OpenWithChoice(saveDialog.FileName);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OpenWithChoice(string filePath)
        {
            var result = MessageBox.Show(
                "Нажмите OK для открытия программой по умолчанию,\n" +
                "Отмена - выбрать другую программу.",
                "Выбор программы",
                MessageBoxButton.OKCancel, MessageBoxImage.Question);

            try
            {
                if (result == MessageBoxResult.OK)
                {
                    Process.Start(new ProcessStartInfo { FileName = filePath, UseShellExecute = true });
                }
                else
                {
                    Microsoft.Win32.OpenFileDialog openWithDialog = new Microsoft.Win32.OpenFileDialog();
                    openWithDialog.Title = "Выберите программу для открытия файла";
                    openWithDialog.Filter = "Исполняемые файлы (*.exe)|*.exe|Все файлы (*.*)|*.*";

                    if (openWithDialog.ShowDialog() == true)
                    {
                        Process.Start(new ProcessStartInfo
                        {
                            FileName = openWithDialog.FileName,
                            Arguments = $"\"{filePath}\"",
                            UseShellExecute = false
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия файла: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}