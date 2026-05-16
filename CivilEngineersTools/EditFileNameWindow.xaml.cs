using System.Windows;

namespace CivilEngineersTools
{
    public partial class EditFileNameWindow : Window
    {
        public string NewFileName { get; private set; }

        public EditFileNameWindow(string currentFileName)
        {
            InitializeComponent();
            txtFileName.Text = currentFileName;
            txtFileName.Focus();
            txtFileName.SelectAll();
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFileName.Text))
            {
                MessageBox.Show("Название не может быть пустым!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            NewFileName = txtFileName.Text.Trim();
            DialogResult = true;
            this.Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            this.Close();
        }
    }
}