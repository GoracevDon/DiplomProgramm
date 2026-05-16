using System;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Web.WebView2.Wpf;

namespace CivilEngineersTools
{
    public partial class CalendarWindow : Window
    {
        public CalendarWindow()
        {
            InitializeComponent();
            Loaded += CalendarWindow_Loaded;
        }

        private async void CalendarWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                await webView.EnsureCoreWebView2Async(null);

                // Блокируем всплывающие окна и редиректы
                webView.CoreWebView2.NewWindowRequested += (s, args) =>
                {
                    args.Handled = true;
                    webView.CoreWebView2.Navigate(args.Uri);
                };

                if (cmbTools.SelectedIndex == -1)
                    cmbTools.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}\n\nУбедитесь, что установлен WebView2 Runtime",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void CmbTools_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbTools.SelectedItem != null && webView.CoreWebView2 != null)
            {
                ComboBoxItem item = (ComboBoxItem)cmbTools.SelectedItem;
                string url = item.Tag.ToString();

                // Для Microsoft Project используем прямой URL
                if (url == "https://www.office.com/launch/project")
                {
                    url = "https://project.microsoft.com/";
                }

                webView.CoreWebView2.Navigate(url);
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}