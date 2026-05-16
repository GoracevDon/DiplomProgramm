using System.Windows;

namespace CivilEngineersTools
{
    public partial class ExportFormatWindow : Window
    {
        public string SelectedFormat { get; private set; }

        public ExportFormatWindow()
        {
            InitializeComponent();
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            if (rbJson.IsChecked == true)
                SelectedFormat = "json";
            else
                SelectedFormat = "txt";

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