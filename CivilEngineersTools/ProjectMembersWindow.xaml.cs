using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CivilEngineersTools.Model;

namespace CivilEngineersTools
{
    public partial class ProjectMembersWindow : Window
    {
        private Проект _project;

        public ProjectMembersWindow(Проект project)
        {
            InitializeComponent();
            _project = project;
            dgMembers.LoadingRow += DgMembers_LoadingRow;
            Loaded += ProjectMembersWindow_Loaded;
        }

        private void ProjectMembersWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadMembers();
        }

        private void LoadMembers()
        {
            try
            {
                var context = DatabaseContext.GetContext();
                string searchText = txtSearch.Text.Trim().ToLower();

                var members = context.УчастникиПроекта
                    .Include("Пользователь")
                    .Where(m => m.Код_проекта == _project.Код)
                    .ToList();

                if (!string.IsNullOrEmpty(searchText))
                {
                    members = members.Where(m =>
                        m.Пользователь.Фамилия.ToLower().Contains(searchText) ||
                        m.Пользователь.Имя.ToLower().Contains(searchText) ||
                        m.Пользователь.Номер.ToString().Contains(searchText)).ToList();
                }

                dgMembers.ItemsSource = members;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки участников: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DgMembers_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            var member = e.Row.DataContext as УчастникиПроекта;
            if (member != null)
            {
                e.Row.ToolTip = GetAccessLevelDescription(member.Уровень_доступа);
            }
        }

        private string GetAccessLevelDescription(int level)
        {
            switch (level)
            {
                case 4:
                    return "Владелец проекта\n✓ Полный доступ\n✓ Удаление проекта\n✓ Управление участниками\n✓ Редактирование любых документов";
                case 3:
                    return "Главный редактор\n✓ Создание/изменение документов\n✓ Импорт/экспорт файлов\n✗ Удаление проекта\n✗ Управление участниками";
                case 2:
                    return "Редактор\n✓ Создание/изменение документов\n✓ Импорт файлов\n✗ Удаление проекта\n✗ Управление участниками";
                case 1:
                    return "Гость\n✓ Только просмотр файлов\n✗ Редактирование\n✗ Создание документов";
                default:
                    return $"Уровень доступа: {level}";
            }
        }

        private void BtnAddMember_Click(object sender, RoutedEventArgs e)
        {
            AddProjectMemberWindow addWindow = new AddProjectMemberWindow(_project.Код);
            addWindow.Owner = this;
            if (addWindow.ShowDialog() == true)
            {
                LoadMembers();
            }
        }

        private void BtnRemoveMember_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var member = button?.Tag as УчастникиПроекта;
            if (member == null) return;

            if (MessageBox.Show($"Удалить участника из проекта?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    var context = DatabaseContext.GetContext();
                    var item = context.УчастникиПроекта.FirstOrDefault(m => m.Код == member.Код);
                    if (item != null)
                    {
                        context.УчастникиПроекта.Remove(item);
                        context.SaveChanges();
                        LoadMembers();
                        MessageBox.Show("Участник удален!", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadMembers();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}