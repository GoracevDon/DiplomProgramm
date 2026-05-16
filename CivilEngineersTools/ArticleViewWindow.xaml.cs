using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using Microsoft.Win32;
using CivilEngineersTools.Model;
using System.Windows.Controls;

namespace CivilEngineersTools
{
    public partial class ArticleViewWindow : Window
    {
        private Статья _article;

        public ArticleViewWindow(Статья article)
        {
            InitializeComponent();
            _article = article;

            txtTitle.Text = article.Название;
            txtCategory.Text = article.КатегорияСтатьи?.Название ?? "Без категории";
            txtContent.Text = article.Содержимое;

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

                lstFiles.ItemsSource = files;

                if (files.Count == 0)
                {
                    lstFiles.Visibility = Visibility.Collapsed;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки файлов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnOpenFile_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var fileLink = button?.Tag as ФайлыСтатьи;
            if (fileLink?.Файл == null) return;

            OpenFileWithChoice(fileLink.Файл);
        }

        private void LstFiles_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            var selected = lstFiles.SelectedItem as ФайлыСтатьи;
            if (selected?.Файл != null)
            {
                OpenFileWithChoice(selected.Файл);
            }
        }

        private void OpenFileWithChoice(Файл file)
        {
            try
            {
                // Создаем временный файл
                string tempFile = Path.GetTempFileName() + "." + file.Расширение;
                File.WriteAllBytes(tempFile, file.Данные);

                // Предлагаем пользователю выбрать программу
                var result = MessageBox.Show(
                    $"Файл \"{file.Название}.{file.Расширение}\" будет открыт.\n\n" +
                    "Нажмите OK для открытия программой по умолчанию,\n" +
                    "Отмена - выбрать другую программу.",
                    "Выбор программы",
                    MessageBoxButton.OKCancel, MessageBoxImage.Question);

                if (result == MessageBoxResult.OK)
                {
                    // Открываем программой по умолчанию
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = tempFile,
                        UseShellExecute = true
                    });
                }
                else
                {
                    // Открываем диалог выбора программы
                    var openWithDialog = new OpenFileDialog();
                    openWithDialog.Title = "Выберите программу для открытия файла";
                    openWithDialog.Filter = "Исполняемые файлы (*.exe)|*.exe|Все файлы (*.*)|*.*";

                    if (openWithDialog.ShowDialog() == true)
                    {
                        Process.Start(new ProcessStartInfo
                        {
                            FileName = openWithDialog.FileName,
                            Arguments = $"\"{tempFile}\"",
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

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}