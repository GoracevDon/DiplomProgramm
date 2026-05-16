using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using CivilEngineersTools.Model;
using System.Data.Entity;

namespace CivilEngineersTools
{
    public partial class FileManagerWindow : Window
    {
        private Файл _selectedFile;

        public FileManagerWindow()
        {
            InitializeComponent();
            this.Loaded += (s, e) => LoadFiles();
        }
        private void FileManagerWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadFiles();
        }

        private void LoadFiles()
        {
            // Проверка, что элементы управления инициализированы
            if (cmbType == null || cmbExtension == null || txtSearch == null || dgFiles == null)
                return;

            try
            {
                var context = DatabaseContext.GetContext();
                var currentUser = DatabaseContext.GetCurrentUser();

                if (currentUser == null) return;

                var query = context.Файл
                    .Where(f => f.Номер_пользователя == currentUser.Номер);

                // Поиск
                string searchText = txtSearch.Text.Trim().ToLower();
                if (!string.IsNullOrEmpty(searchText))
                {
                    query = query.Where(f => f.Название.ToLower().Contains(searchText));
                }

                // Фильтр по типу
                if (cmbType.SelectedIndex > 0)
                {
                    int typeId = cmbType.SelectedIndex;
                    query = query.Where(f => f.Код_типа == typeId);
                }

                // Фильтр по расширению
                if (cmbExtension.SelectedIndex > 0 && cmbExtension.SelectedItem != null)
                {
                    var selectedItem = cmbExtension.SelectedItem as ComboBoxItem;
                    if (selectedItem != null)
                    {
                        string ext = selectedItem.Content.ToString().TrimStart('.');
                        query = query.Where(f => f.Расширение == ext);
                    }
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
            btnEdit.IsEnabled = _selectedFile != null;
            btnDownload.IsEnabled = _selectedFile != null;
            btnDelete.IsEnabled = _selectedFile != null;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openDialog = new OpenFileDialog();
            openDialog.Filter = "Все файлы (*.*)|*.*";
            openDialog.Title = "Выберите файл для добавления";

            if (openDialog.ShowDialog() == true)
            {
                try
                {
                    byte[] fileData = File.ReadAllBytes(openDialog.FileName);
                    string fileName = Path.GetFileNameWithoutExtension(openDialog.FileName);
                    string extension = Path.GetExtension(openDialog.FileName).TrimStart('.');

                    AddFileWindow addWindow = new AddFileWindow(fileName, extension, fileData);
                    addWindow.Owner = this;
                    if (addWindow.ShowDialog() == true)
                    {
                        LoadFiles();
                        MessageBox.Show("Файл успешно добавлен!", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка добавления файла: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedFile == null) return;

            // Диалоговое окно для изменения названия
            EditFileNameWindow editWindow = new EditFileNameWindow(_selectedFile.Название);
            editWindow.Owner = this;
            if (editWindow.ShowDialog() == true && !string.IsNullOrWhiteSpace(editWindow.NewFileName))
            {
                try
                {
                    var context = DatabaseContext.GetContext();
                    var file = context.Файл.FirstOrDefault(f => f.Код == _selectedFile.Код);
                    if (file != null)
                    {
                        file.Название = editWindow.NewFileName.Trim();
                        context.SaveChanges();
                        LoadFiles();
                        MessageBox.Show("Название файла изменено!", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка редактирования: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnDownload_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedFile == null) return;

            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.FileName = $"{_selectedFile.Название}.{_selectedFile.Расширение}";
            saveDialog.Filter = $"{_selectedFile.Расширение.ToUpper()} файлы (*.{_selectedFile.Расширение})|*.{_selectedFile.Расширение}|Все файлы (*.*)|*.*";

            if (saveDialog.ShowDialog() == true)
            {
                try
                {
                    // Сохраняем бинарные данные в файл
                    File.WriteAllBytes(saveDialog.FileName, _selectedFile.Данные);
                    MessageBox.Show($"Файл сохранен:\n{saveDialog.FileName}", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения файла: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedFile == null) return;

            MessageBoxResult result = MessageBox.Show($"Удалить файл \"{_selectedFile.Название}\"?\n\nЭто действие нельзя отменить.",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var context = DatabaseContext.GetContext();
                    var file = context.Файл.FirstOrDefault(f => f.Код == _selectedFile.Код);
                    if (file != null)
                    {
                        context.Файл.Remove(file);
                        context.SaveChanges();
                        LoadFiles();
                        MessageBox.Show("Файл удален!", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления файла: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadFiles();
        }

        private void CmbType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadFiles();
        }

        private void CmbExtension_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadFiles();
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadFiles();
        }
        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}