using System;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace CivilEngineersTools
{
    public partial class SettingsWindow : Window
    {
        public SettingsWindow()
        {
            InitializeComponent();
            LoadSettings();
        }

        private void LoadSettings()
        {
            try
            {
                var key = Registry.CurrentUser.OpenSubKey(@"Software\CivilEngineersTools");
                if (key != null)
                {
                    string language = key.GetValue("Language") as string;
                    if (language == "English") cmbLanguage.SelectedIndex = 1;
                    else cmbLanguage.SelectedIndex = 0;

                    string screenMode = key.GetValue("ScreenMode") as string;
                    if (screenMode == "Полноэкранный") cmbScreenMode.SelectedIndex = 1;
                    else if (screenMode == "Оконный без рамок") cmbScreenMode.SelectedIndex = 2;
                    else cmbScreenMode.SelectedIndex = 0;

                    chkSavePosition.IsChecked = (key.GetValue("SavePosition") as string) == "True";
                    chkTopMost.IsChecked = (key.GetValue("TopMost") as string) == "True";
                }
            }
            catch { }
        }

        private void SaveSettings()
        {
            try
            {
                var key = Registry.CurrentUser.CreateSubKey(@"Software\CivilEngineersTools");

                key.SetValue("Language", cmbLanguage.SelectedIndex == 0 ? "Russian" : "English");
                key.SetValue("ScreenMode", ((ComboBoxItem)cmbScreenMode.SelectedItem).Content.ToString());
                key.SetValue("SavePosition", chkSavePosition.IsChecked.ToString());
                key.SetValue("TopMost", chkTopMost.IsChecked.ToString());
            }
            catch { }
        }

        private void ApplySettings()
        {
            // Применяем режим экрана
            string screenMode = ((ComboBoxItem)cmbScreenMode.SelectedItem).Content.ToString();
            if (screenMode == "Полноэкранный")
            {
                Application.Current.MainWindow.WindowState = WindowState.Maximized;
                Application.Current.MainWindow.WindowStyle = WindowStyle.SingleBorderWindow;
            }
            else if (screenMode == "Оконный без рамок")
            {
                Application.Current.MainWindow.WindowState = WindowState.Normal;
                Application.Current.MainWindow.WindowStyle = WindowStyle.None;
            }
            else
            {
                Application.Current.MainWindow.WindowState = WindowState.Normal;
                Application.Current.MainWindow.WindowStyle = WindowStyle.SingleBorderWindow;
            }

            // Применяем "Поверх всех окон"
            Application.Current.MainWindow.Topmost = chkTopMost.IsChecked == true;

            // Здесь можно добавить смену языка (если реализована)
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            SaveSettings();
            ApplySettings();
            DialogResult = true;
            Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}