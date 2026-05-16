using System;
using System.IO;
using System.Linq;
using System.Windows;
using Microsoft.Win32;
using CivilEngineersTools.Model;

namespace CivilEngineersTools
{
    public partial class AddFileWindow : Window
    {
        private byte[] _fileData;
        private string _fileName;
        private string _extension;
        private int? _editFileId;

        // Конструктор для добавления нового файла
        public AddFileWindow(string fileName, string extension, byte[] fileData)
        {
            InitializeComponent();
            _fileName = fileName;
            _extension = extension;
            _fileData = fileData;
            _editFileId = null;

            txtName.Text = fileName;
            txtFileInfo.Text = $"Файл: {fileName}.{extension}";
            btnOk.IsEnabled = true;
        }

        // Конструктор для редактирования существующего файла
        public AddFileWindow(Файл file)
        {
            InitializeComponent();
            _editFileId = file.Код;
            _fileName = file.Название;
            _extension = file.Расширение;
            _fileData = file.Данные;

            txtName.Text = file.Название;
            txtFileInfo.Text = $"Файл: {file.Название}.{file.Расширение}";

            // Устанавливаем тип файла
            int typeIndex = file.Код_типа - 1;
            if (typeIndex >= 0 && typeIndex < cmbType.Items.Count)
                cmbType.SelectedIndex = typeIndex;

            btnOk.IsEnabled = true;
        }

        private void BtnSelectFile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openDialog = new OpenFileDialog();
            openDialog.Filter = "Все файлы (*.*)|*.*";

            if (openDialog.ShowDialog() == true)
            {
                try
                {
                    _fileData = File.ReadAllBytes(openDialog.FileName);
                    _fileName = Path.GetFileNameWithoutExtension(openDialog.FileName);
                    _extension = Path.GetExtension(openDialog.FileName).TrimStart('.');

                    txtName.Text = _fileName;
                    txtFileInfo.Text = $"Файл: {_fileName}.{_extension}";
                    btnOk.IsEnabled = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка чтения файла: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Border_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effects = DragDropEffects.Copy;
            }
        }

        private void Border_Drop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files != null && files.Length > 0)
            {
                try
                {
                    _fileData = File.ReadAllBytes(files[0]);
                    _fileName = Path.GetFileNameWithoutExtension(files[0]);
                    _extension = Path.GetExtension(files[0]).TrimStart('.');

                    txtName.Text = _fileName;
                    txtFileInfo.Text = $"Файл: {_fileName}.{_extension}";
                    btnOk.IsEnabled = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка чтения файла: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название файла", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_fileData == null || _fileData.Length == 0)
            {
                MessageBox.Show("Выберите файл", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var context = DatabaseContext.GetContext();
                var currentUser = DatabaseContext.GetCurrentUser();
                int typeId = cmbType.SelectedIndex + 1;

                if (_editFileId == null)
                {
                    int maxId = context.Файл.Any() ? context.Файл.Max(f => f.Код) : 0;

                    var newFile = new Файл
                    {
                        Код = maxId + 1,
                        Название = txtName.Text.Trim(),
                        Код_типа = typeId,
                        Номер_пользователя = currentUser.Номер,
                        Дата_создания = DateTime.Now,
                        Расширение = _extension,
                        Данные = _fileData
                    };
                    context.Файл.Add(newFile);
                }
                else
                {
                    var existingFile = context.Файл.FirstOrDefault(f => f.Код == _editFileId);
                    if (existingFile != null)
                    {
                        existingFile.Название = txtName.Text.Trim();
                        existingFile.Код_типа = typeId;
                        existingFile.Расширение = _extension;
                        existingFile.Данные = _fileData;
                        existingFile.Дата_создания = DateTime.Now;
                    }
                }

                context.SaveChanges();
                DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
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