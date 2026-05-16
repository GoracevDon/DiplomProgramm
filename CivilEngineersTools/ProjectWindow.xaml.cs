using System;
using System.IO;
using System.Linq;
using System.Windows;
using CivilEngineersTools.Model;
using CivilEngineersTools.Services;

namespace CivilEngineersTools
{
    public partial class ProjectWindow : Window
    {
        private Проект _project;
        private int _userAccessLevel;

        public ProjectWindow(Проект project)
        {
            InitializeComponent();
            _project = project;
            txtProjectName.Text = _project.Название;

            LoadUserAccessLevel();
        }

        private void LoadUserAccessLevel()
        {
            try
            {
                var context = DatabaseContext.GetContext();
                var currentUser = DatabaseContext.GetCurrentUser();

                var member = context.УчастникиПроекта
                    .FirstOrDefault(m => m.Код_проекта == _project.Код && m.Номер_пользователя == currentUser.Номер);

                _userAccessLevel = member?.Уровень_доступа ?? 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки прав доступа: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                _userAccessLevel = 1;
            }
        }

        private string GetAccessLevelName(int level)
        {
            switch (level)
            {
                case 4: return "Владелец";
                case 3: return "Главный редактор";
                case 2: return "Редактор";
                case 1: return "Гость";
                default: return "Неизвестно";
            }
        }

        private void ShowAccessDeniedMessage(int requiredLevel)
        {
            string requiredName = GetAccessLevelName(requiredLevel);
            string currentName = GetAccessLevelName(_userAccessLevel);

            MessageBox.Show(
                $"Недостаточный уровень доступа.\n\nВаш уровень: {_userAccessLevel} ({currentName})\nТребуется уровень: {requiredLevel} ({requiredName})",
                "Доступ запрещён",
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        // ========== ОТКРЫТИЕ ДОКУМЕНТОВ ==========

        private void BtnWorkList_Click(object sender, RoutedEventArgs e)
        {
            if (_userAccessLevel < 2) { ShowAccessDeniedMessage(2); return; }
            var window = new WorkListWindow(_project.Код);
            window.Owner = this;
            window.ShowDialog();
            txtStatus.Text = "Перечень работ обновлён";
        }

        private void BtnWOR_Click(object sender, RoutedEventArgs e)
        {
            if (_userAccessLevel < 2) { ShowAccessDeniedMessage(2); return; }
            var window = new WORWindow(_project.Код);
            window.Owner = this;
            window.ShowDialog();
            txtStatus.Text = "ВОР обновлён";
        }

        private void BtnNorms_Click(object sender, RoutedEventArgs e)
        {
            if (_userAccessLevel < 2) { ShowAccessDeniedMessage(2); return; }
            var window = new NormsWindow(_project.Код);
            window.Owner = this;
            window.ShowDialog();
            txtStatus.Text = "Нормы расхода обновлены";
        }

        private void BtnNeedCalc_Click(object sender, RoutedEventArgs e)
        {
            if (_userAccessLevel < 2) { ShowAccessDeniedMessage(2); return; }
            var window = new NeedCalculationWindow(_project.Код);
            window.Owner = this;
            window.ShowDialog();
            txtStatus.Text = "Потребность рассчитана";
        }

        private void BtnNeedToOrder_Click(object sender, RoutedEventArgs e)
        {
            if (_userAccessLevel < 2) { ShowAccessDeniedMessage(2); return; }
            var window = new NeedToOrderWindow(_project.Код);
            window.Owner = this;
            window.ShowDialog();
            txtStatus.Text = "Потребность к заказу рассчитана";
        }

        private void BtnSchedule_Click(object sender, RoutedEventArgs e)
        {
            if (_userAccessLevel < 2) { ShowAccessDeniedMessage(2); return; }
            var window = new ScheduleWindow(_project.Код);
            window.Owner = this;
            window.ShowDialog();
            txtStatus.Text = "Календарный план обновлён";
        }

        private void BtnPurchasePlan_Click(object sender, RoutedEventArgs e)
        {
            if (_userAccessLevel < 2) { ShowAccessDeniedMessage(2); return; }
            var window = new PurchasePlanWindow(_project.Код);
            window.Owner = this;
            window.ShowDialog();
            txtStatus.Text = "План закупок обновлён";
        }

        private void BtnEstimate_Click(object sender, RoutedEventArgs e)
        {
            if (_userAccessLevel < 2) { ShowAccessDeniedMessage(2); return; }
            var window = new EstimateWindow(_project.Код);
            window.Owner = this;
            window.ShowDialog();
            txtStatus.Text = "Смета сформирована";
        }

        // ========== ЧЕРТЕЖИ ==========

        private void BtnDrawings_Click(object sender, RoutedEventArgs e)
        {
            if (_userAccessLevel < 2) { ShowAccessDeniedMessage(2); return; }

            Microsoft.Win32.OpenFileDialog openDialog = new Microsoft.Win32.OpenFileDialog();
            openDialog.Filter = "Изображения (*.png;*.jpg;*.jpeg;*.bmp;*.gif)|*.png;*.jpg;*.jpeg;*.bmp;*.gif|Все файлы (*.*)|*.*";
            openDialog.Title = "Выберите чертежи";
            openDialog.Multiselect = true;

            if (openDialog.ShowDialog() == true)
            {
                try
                {
                    var context = DatabaseContext.GetContext();
                    var currentUser = DatabaseContext.GetCurrentUser();

                    foreach (string filePath in openDialog.FileNames)
                    {
                        byte[] fileData = File.ReadAllBytes(filePath);
                        string fileName = Path.GetFileNameWithoutExtension(filePath);
                        string extension = Path.GetExtension(filePath).TrimStart('.');

                        int maxFileId = context.Файл.Any() ? context.Файл.Max(f => f.Код) : 0;
                        var file = new Файл
                        {
                            Код = maxFileId + 1,
                            Название = fileName,
                            Код_типа = 1, // Чертеж
                            Номер_пользователя = currentUser.Номер,
                            Дата_создания = DateTime.Now,
                            Расширение = extension,
                            Данные = fileData
                        };
                        context.Файл.Add(file);

                        int maxLinkId = context.СписокФайлов.Any() ? context.СписокФайлов.Max(l => l.Код) : 0;
                        var link = new СписокФайлов
                        {
                            Код = maxLinkId + 1,
                            Код_проекта = _project.Код,
                            Код_файла = file.Код,
                            Дата_добавления = DateTime.Now
                        };
                        context.СписокФайлов.Add(link);
                        context.SaveChanges();
                    }

                    MessageBox.Show($"Импортировано чертежей: {openDialog.FileNames.Length}", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    txtStatus.Text = $"Импортировано чертежей: {openDialog.FileNames.Length}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка импорта чертежей: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // ========== ВСПОМОГАТЕЛЬНЫЕ ФУНКЦИИ ==========

        private void BtnMembers_Click(object sender, RoutedEventArgs e)
        {
            if (_userAccessLevel < 3)
            {
                ShowAccessDeniedMessage(3);
                return;
            }
            var window = new ProjectMembersWindow(_project);
            window.Owner = this;
            window.ShowDialog();
        }

        private void BtnWarehouses_Click(object sender, RoutedEventArgs e)
        {
            if (_userAccessLevel < 2) { ShowAccessDeniedMessage(2); return; }
            var window = new ProjectWarehousesWindow(_project);
            window.Owner = this;
            window.ShowDialog();
        }

        private void BtnAllFiles_Click(object sender, RoutedEventArgs e)
        {
            var window = new ProjectFilesWindow(_project);
            window.Owner = this;
            window.ShowDialog();
        }

        private void BtnExportProject_Click(object sender, RoutedEventArgs e)
        {
            if (_userAccessLevel < 1) { ShowAccessDeniedMessage(1); return; }

            try
            {
                var context = DatabaseContext.GetContext();
                var files = context.СписокФайлов
                    .Include("Файл")
                    .Where(f => f.Код_проекта == _project.Код)
                    .Select(f => f.Файл)
                    .ToList();

                if (!files.Any())
                {
                    MessageBox.Show("Нет документов для экспорта", "Информация",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var formatWindow = new ExportFormatWindow();
                formatWindow.Owner = this;

                if (formatWindow.ShowDialog() != true)
                    return;

                string exportFormat = formatWindow.SelectedFormat;

                using (var dialog = new System.Windows.Forms.FolderBrowserDialog())
                {
                    dialog.Description = "Выберите папку для сохранения документов";
                    dialog.ShowNewFolderButton = true;

                    if (dialog.ShowDialog() != System.Windows.Forms.DialogResult.OK)
                        return;

                    string exportPath = dialog.SelectedPath;

                    foreach (var file in files)
                    {
                        string fileName;
                        string fullPath;

                        if (exportFormat == "json")
                        {
                            fileName = $"{file.Название}.json";
                            fullPath = System.IO.Path.Combine(exportPath, fileName);
                            System.IO.File.WriteAllBytes(fullPath, file.Данные);
                        }
                        else
                        {
                            string content = System.Text.Encoding.UTF8.GetString(file.Данные);
                            string readableContent = ConvertToReadableFormat(content, file.Код_типа);

                            fileName = $"{file.Название}.txt";
                            fullPath = System.IO.Path.Combine(exportPath, fileName);
                            System.IO.File.WriteAllText(fullPath, readableContent, System.Text.Encoding.UTF8);
                        }
                    }

                    MessageBox.Show($"Документы экспортированы в папку:\n{exportPath}",
                        "Экспорт завершён", MessageBoxButton.OK, MessageBoxImage.Information);

                    System.Diagnostics.Process.Start("explorer.exe", exportPath);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string ConvertToReadableFormat(string json, int fileTypeId)
        {
            try
            {
                var obj = Newtonsoft.Json.Linq.JObject.Parse(json);

                string typeName = GetFileTypeName(fileTypeId);
                string result = $"{typeName}\n";
                result += new string('=', 60) + "\n";
                result += $"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}\n";
                result += new string('-', 60) + "\n\n";

                if (obj["Items"] != null)
                {
                    var items = obj["Items"].Children();

                    foreach (var item in items)
                    {
                        if (fileTypeId == 10 || fileTypeId == 11)
                        {
                            result += $"Работа: {item["WorkName"] ?? item["Name"]}\n";
                            result += $"Единица измерения: {item["Unit"]}\n";
                            result += $"Количество: {item["Quantity"]}\n";
                            result += new string('-', 40) + "\n";
                        }
                        else if (fileTypeId == 12)
                        {
                            result += $"Работа: {item["WorkName"]}\n";
                            result += $"Материал: {item["MaterialName"]}\n";
                            result += $"Норма: {item["Rate"]} {item["MaterialUnit"]}\n";
                            result += new string('-', 40) + "\n";
                        }
                        else if (fileTypeId == 13 || fileTypeId == 14)
                        {
                            result += $"Материал: {item["MaterialName"]}\n";
                            result += $"Требуется: {item["Required"]} {item["Unit"]}\n";
                            if (item["InStock"] != null)
                                result += $"На складе: {item["InStock"]} {item["Unit"]}\n";
                            if (item["ToOrder"] != null)
                                result += $"К заказу: {item["ToOrder"]} {item["Unit"]}\n";
                            if (item["Price"] != null)
                                result += $"Цена: {item["Price"]} руб.\n";
                            if (item["Total"] != null)
                                result += $"Сумма: {item["Total"]} руб.\n";
                            result += new string('-', 40) + "\n";
                        }
                        else if (fileTypeId == 15)
                        {
                            result += $"Работа: {item["WorkName"]}\n";
                            result += $"Длительность: {item["Duration"]} дней\n";
                            result += $"Начало: {item["StartDate"]}\n";
                            result += $"Окончание: {item["EndDate"]}\n";
                            result += new string('-', 40) + "\n";
                        }
                        else if (fileTypeId == 16)
                        {
                            result += $"Материал: {item["MaterialName"]}\n";
                            result += $"Количество: {item["Quantity"]} {item["Unit"]}\n";
                            result += $"Цена: {item["Price"]} руб.\n";
                            result += $"Сумма: {item["Total"]} руб.\n";
                            result += $"Дата покупки: {item["PurchaseDate"]}\n";
                            result += new string('-', 40) + "\n";
                        }
                        else if (fileTypeId == 17)
                        {
                            result += $"Материал: {item["MaterialName"]}\n";
                            result += $"Количество: {item["Quantity"]} {item["Unit"]}\n";
                            result += $"Цена: {item["Price"]} руб.\n";
                            result += $"Сумма: {item["Total"]} руб.\n";
                            result += new string('-', 40) + "\n";
                        }
                        else
                        {
                            result += item.ToString() + "\n";
                        }
                    }

                    if (fileTypeId == 17 && obj["GrandTotal"] != null)
                    {
                        result += $"\n{'=',60}\n";
                        result += $"Прямые затраты: {obj["DirectCosts"]} руб.\n";
                        result += $"Накладные расходы (12%): {obj["Overheads"]} руб.\n";
                        result += $"Плановые накопления (8%): {obj["Profit"]} руб.\n";
                        result += $"Итого с НР и ПН: {obj["TotalWithOverheads"]} руб.\n";
                        result += $"НДС (20%): {obj["VAT"]} руб.\n";
                        result += $"ВСЕГО ПО СМЕТЕ: {obj["GrandTotal"]} руб.\n";
                    }
                }
                else
                {
                    result = json;
                }

                return result;
            }
            catch
            {
                return json;
            }
        }

        private string GetFileTypeName(int fileTypeId)
        {
            switch (fileTypeId)
            {
                case 1: return "ЧЕРТЕЖ";
                case 10: return "ПЕРЕЧЕНЬ РАБОТ";
                case 11: return "ВЕДОМОСТЬ ОБЪЕМОВ РАБОТ (ВОР)";
                case 12: return "НОРМЫ РАСХОДА МАТЕРИАЛОВ";
                case 13: return "ПОТРЕБНОСТЬ В МАТЕРИАЛАХ";
                case 14: return "ПОТРЕБНОСТЬ К ЗАКАЗУ";
                case 15: return "КАЛЕНДАРНЫЙ ПЛАН РАБОТ";
                case 16: return "ПЛАН ЗАКУПОК МАТЕРИАЛОВ";
                case 17: return "ЛОКАЛЬНАЯ СМЕТА";
                default: return "ДОКУМЕНТ";
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}