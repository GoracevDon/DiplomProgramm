using System;
using System.Linq;
using System.Windows;
using CivilEngineersTools.Model;

namespace CivilEngineersTools
{
    public partial class CreateProjectWindow : Window
    {
        public CreateProjectWindow()
        {
            InitializeComponent();
        }

        private void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название проекта", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var context = DatabaseContext.GetContext();
                var currentUser = DatabaseContext.GetCurrentUser();

                int maxCode = context.Проект.Any() ? context.Проект.Max(p => p.Код) : 0;

                var newProject = new Проект
                {
                    Код = maxCode + 1,
                    Название = txtName.Text.Trim(),
                    Описание = string.IsNullOrWhiteSpace(txtDescription.Text) ? "" : txtDescription.Text.Trim()
                };
                context.Проект.Add(newProject);
                context.SaveChanges();

                // Добавляем текущего пользователя как участника с уровнем доступа 10 (владелец)
                int maxMemberCode = context.УчастникиПроекта.Any() ? context.УчастникиПроекта.Max(m => m.Код) : 0;
                var member = new УчастникиПроекта
                {
                    Код = maxMemberCode + 1,
                    Код_проекта = newProject.Код,
                    Номер_пользователя = currentUser.Номер,
                    Уровень_доступа = 10
                };
                context.УчастникиПроекта.Add(member);
                context.SaveChanges();

                DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания проекта: {ex.Message}", "Ошибка",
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