using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CivilEngineersTools.Model;

namespace CivilEngineersTools
{
    public partial class ProjectFilesWindow : Window
    {
        private Проект _project;
        private СписокФайлов _selectedFileLink;

        public ProjectFilesWindow(Проект project)
        {
            InitializeComponent();
            _project = project;
            Loaded += ProjectFilesWindow_Loaded;
        }

        private void ProjectFilesWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadFiles();
        }

        private void LoadFiles()
        {
            try
            {
                var context = DatabaseContext.GetContext();
                var files = context.СписокФайлов
                    .Include("Файл")
                    .Include("Файл.ТипФайла")
                    .Where(f => f.Код_проекта == _project.Код)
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
            _selectedFileLink = dgFiles.SelectedItem as СписокФайлов;
            btnRemoveFile.IsEnabled = _selectedFileLink != null;
        }

        private void BtnAddFile_Click(object sender, RoutedEventArgs e)
        {
            SelectProjectFileWindow selectWindow = new SelectProjectFileWindow(_project.Код);
            selectWindow.Owner = this;
            if (selectWindow.ShowDialog() == true)
            {
                LoadFiles();
                MessageBox.Show("Файл прикреплен к проекту!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnRemoveFile_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedFileLink == null) return;

            MessageBoxResult result = MessageBox.Show($"Открепить файл от проекта?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var context = DatabaseContext.GetContext();
                    var fileLink = context.СписокФайлов.FirstOrDefault(f => f.Код == _selectedFileLink.Код);
                    if (fileLink != null)
                    {
                        context.СписокФайлов.Remove(fileLink);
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

        private void BtnViewImage_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var fileLink = button?.Tag as СписокФайлов;
            if (fileLink?.Файл == null) return;

            if (fileLink.Файл.Код_типа == 1) // Чертеж
            {
                try
                {
                    string tempFile = Path.GetTempFileName() + "." + fileLink.Файл.Расширение;
                    File.WriteAllBytes(tempFile, fileLink.Файл.Данные);

                    var imageWindow = new ImageViewerWindow(tempFile);
                    imageWindow.Owner = this;
                    imageWindow.ShowDialog();

                    File.Delete(tempFile);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка открытия изображения: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}