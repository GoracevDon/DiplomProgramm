using System;
using System.Windows;
using Microsoft.Web.WebView2.Wpf;

namespace CivilEngineersTools
{
    public partial class ExcelEditorWindow : Window
    {
        public ExcelEditorWindow()
        {
            InitializeComponent();
            Loaded += ExcelEditorWindow_Loaded;
        }

        private async void ExcelEditorWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                await webView.EnsureCoreWebView2Async(null);
                webView.CoreWebView2.Navigate("https://www.office.com/launch/excel");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки редактора: {ex.Message}\n\nУбедитесь, что установлен WebView2 Runtime",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}