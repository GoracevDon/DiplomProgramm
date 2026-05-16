using System.Windows;
using System.Windows.Controls;

namespace CivilEngineersTools
{
    public partial class AddEditWorkWindow : Window
    {
        public string WorkName { get; private set; }
        public string Unit { get; private set; }

        public AddEditWorkWindow()
        {
            InitializeComponent();
            cmbUnit.SelectedIndex = 0;
        }

        public AddEditWorkWindow(string workName, string unit)
        {
            InitializeComponent();
            txtName.Text = workName;

            for (int i = 0; i < cmbUnit.Items.Count; i++)
            {
                var item = cmbUnit.Items[i] as ComboBoxItem;
                if (item != null && item.Content.ToString() == unit)
                {
                    cmbUnit.SelectedIndex = i;
                    break;
                }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите наименование работы", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cmbUnit.SelectedItem == null || string.IsNullOrWhiteSpace(cmbUnit.Text))
            {
                MessageBox.Show("Выберите единицу измерения", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            WorkName = txtName.Text.Trim();
            Unit = cmbUnit.Text.Trim();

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