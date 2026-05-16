using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CivilEngineersTools.Model;

namespace CivilEngineersTools
{
    public partial class JoinProjectWindow : Window
    {
        public Проект SelectedProject { get; private set; }

        public JoinProjectWindow()
        {
            InitializeComponent();
            Loaded += JoinProjectWindow_Loaded;
        }

        private void JoinProjectWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadProjects();
        }

        private void LoadProjects()
        {
            try
            {
                var context = DatabaseContext.GetContext();
                var currentUser = DatabaseContext.GetCurrentUser();

                var userProjectIds = context.УчастникиПроекта
                    .Where(m => m.Номер_пользователя == currentUser.Номер)
                    .Select(m => m.Код_проекта)
                    .ToList();

                var query = context.Проект.Where(p => !userProjectIds.Contains(p.Код));

                string searchText = txtSearch.Text.Trim().ToLower();
                if (!string.IsNullOrEmpty(searchText))
                {
                    query = query.Where(p => p.Название.ToLower().Contains(searchText));
                }

                dgProjects.ItemsSource = query.OrderBy(p => p.Название).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки проектов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadProjects();
        }

        private void DgProjects_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SelectedProject = dgProjects.SelectedItem as Проект;
            btnJoin.IsEnabled = SelectedProject != null;
        }

        private void BtnJoin_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedProject == null) return;

            try
            {
                var context = DatabaseContext.GetContext();
                var currentUser = DatabaseContext.GetCurrentUser();

                int maxCode = context.УчастникиПроекта.Any() ? context.УчастникиПроекта.Max(m => m.Код) : 0;

                var member = new УчастникиПроекта
                {
                    Код = maxCode + 1,
                    Код_проекта = SelectedProject.Код,
                    Номер_пользователя = currentUser.Номер,
                    Уровень_доступа = 5
                };
                context.УчастникиПроекта.Add(member);
                context.SaveChanges();

                DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка присоединения: {ex.Message}", "Ошибка",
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