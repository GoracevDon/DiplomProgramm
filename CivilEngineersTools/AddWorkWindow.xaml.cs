using System;
using System.Windows;

namespace CivilEngineersTools
{
    public partial class AddWorkWindow : Window
    {
        public string WorkName { get; private set; }
        public string Unit { get; private set; }
        public double Quantity { get; private set; }

        public AddWorkWindow()
        {
            InitializeComponent();
            cmbUnit.SelectedIndex = 0;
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

            if (!double.TryParse(txtQuantity.Text, out double quantity) || quantity <= 0)
            {
                MessageBox.Show("Введите корректное количество", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            WorkName = txtName.Text.Trim();
            Unit = cmbUnit.Text.Trim();
            Quantity = quantity;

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