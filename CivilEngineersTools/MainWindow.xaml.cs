using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CivilEngineersTools.Model;

namespace CivilEngineersTools
{
    public partial class MainWindow : Window
    {
        private Пользователь _currentUser;

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            _currentUser = DatabaseContext.GetCurrentUser();

            if (_currentUser != null)
            {
                txtUserName.Text = $"{_currentUser.Фамилия} {_currentUser.Имя}";

                if (_currentUser.Код_роли == 1 || _currentUser.Код_роли == 3)
                {
                    btnAdminMode.Visibility = Visibility.Visible;
                }
            }

            LoadRecentProjects();
        }

        private void LoadRecentProjects()
        {
            try
            {
                var context = DatabaseContext.GetContext();
                var projects = context.УчастникиПроекта
                    .Where(u => u.Номер_пользователя == _currentUser.Номер)
                    .OrderByDescending(p => p.Проект.Код)
                    .Take(5)
                    .Select(p => p.Проект)
                    .ToList();

                lstRecentProjects.ItemsSource = projects;
                lstRecentProjects.DisplayMemberPath = "Название";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки проектов: {ex.Message}");
            }
        }

        private void ClearContent()
        {
            contentGrid.Children.Clear();
        }

        private void BtnToolsTab_Click(object sender, RoutedEventArgs e)
        {
            btnToolsTab.Background = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFrom("#EB6E03");
            btnProjectsTab.Background = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFrom("#3E4041");
            spTools.Visibility = Visibility.Visible;
            spProjects.Visibility = Visibility.Collapsed;
        }

        private void BtnProjectsTab_Click(object sender, RoutedEventArgs e)
        {
            btnProjectsTab.Background = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFrom("#EB6E03");
            btnToolsTab.Background = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFrom("#3E4041");
            spTools.Visibility = Visibility.Collapsed;
            spProjects.Visibility = Visibility.Visible;
        }

        private void BtnTextModule_Click(object sender, RoutedEventArgs e)
        {
            TextEditorWindow textEditor = new TextEditorWindow();
            textEditor.Owner = this;
            textEditor.Show();
        }

        private void BtnCalcModule_Click(object sender, RoutedEventArgs e)
        {
            CalculationWindow calcWindow = new CalculationWindow();
            calcWindow.Owner = this;
            calcWindow.ShowDialog();
        }

        private void BtnTableModule_Click(object sender, RoutedEventArgs e)
        {
            ExcelEditorWindow excelEditor = new ExcelEditorWindow();
            excelEditor.Owner = this;
            excelEditor.Show();
        }

        private void BtnCalendarModule_Click(object sender, RoutedEventArgs e)
        {
            CalendarWindow calendar = new CalendarWindow();
            calendar.Owner = this;
            calendar.Show();
        }

        private void BtnFileManager_Click(object sender, RoutedEventArgs e)
        {
            FileManagerWindow fileManager = new FileManagerWindow();
            fileManager.Owner = this;
            fileManager.ShowDialog();
        }

        private void BtnWarehouse_Click(object sender, RoutedEventArgs e)
        {
            WarehouseWindow warehouse = new WarehouseWindow();
            warehouse.Owner = this;
            warehouse.ShowDialog();
        }

        private void BtnNSB_Click(object sender, RoutedEventArgs e)
        {
            NSBWindow nsbWindow = new NSBWindow();
            nsbWindow.Owner = this;
            nsbWindow.ShowDialog();
        }

        private void BtnCatalogs_Click(object sender, RoutedEventArgs e)
        {
            CatalogWindow catalog = new CatalogWindow();
            catalog.Owner = this;
            catalog.ShowDialog();
        }

        private void BtnCreateProject_Click(object sender, RoutedEventArgs e)
        {
            CreateProjectWindow createWindow = new CreateProjectWindow();
            createWindow.Owner = this;
            if (createWindow.ShowDialog() == true)
            {
                LoadRecentProjects();
                MessageBox.Show("Проект успешно создан!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnJoinProject_Click(object sender, RoutedEventArgs e)
        {
            JoinProjectWindow joinWindow = new JoinProjectWindow();
            joinWindow.Owner = this;
            if (joinWindow.ShowDialog() == true && joinWindow.SelectedProject != null)
            {
                ProjectWindow projectWindow = new ProjectWindow(joinWindow.SelectedProject);
                projectWindow.Owner = this;
                projectWindow.ShowDialog();
            }
        }

        private void LstRecentProjects_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstRecentProjects.SelectedItem != null)
            {
                Проект selectedProject = lstRecentProjects.SelectedItem as Проект;
                ProjectWindow projectWindow = new ProjectWindow(selectedProject);
                projectWindow.Owner = this;
                projectWindow.ShowDialog();
                lstRecentProjects.SelectedItem = null;
            }
        }

        private void BtnAdminMode_Click(object sender, RoutedEventArgs e)
        {
            AdminPanelWindow adminPanel = new AdminPanelWindow();
            adminPanel.Owner = this;
            adminPanel.ShowDialog();
        }

        private void BtnProfile_Click(object sender, RoutedEventArgs e)
        {
            ProfileWindow profileWindow = new ProfileWindow();
            profileWindow.Owner = this;
            profileWindow.ShowDialog();
        }

        private void BtnSettings_Click(object sender, RoutedEventArgs e)
        {
            SettingsWindow settingsWindow = new SettingsWindow();
            settingsWindow.Owner = this;
            settingsWindow.ShowDialog();
        }

        private void BtnHelp_Click(object sender, RoutedEventArgs e)
        {
            HelpWindow helpWindow = new HelpWindow();
            helpWindow.Owner = this;
            helpWindow.ShowDialog();
        }

        private void BtnAbout_Click(object sender, RoutedEventArgs e)
        {
            AboutWindow aboutWindow = new AboutWindow();
            aboutWindow.Owner = this;
            aboutWindow.ShowDialog();
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            DatabaseContext.DisposeContext();
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}