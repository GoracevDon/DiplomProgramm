using System;
using System.Linq;
using System.Windows;
using CivilEngineersTools.Model;

namespace CivilEngineersTools
{
    public partial class AddWarehouseWindow : Window
    {
        public AddWarehouseWindow()
        {
            InitializeComponent();
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название склада", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var context = DatabaseContext.GetContext();
                var currentUser = DatabaseContext.GetCurrentUser();

                int maxId = context.Склад.Any() ? context.Склад.Max(w => w.Код) : 0;

                var newWarehouse = new Склад
                {
                    Код = maxId + 1,
                    Название = txtName.Text.Trim(),
                    Описание = txtDescription.Text.Trim()
                };
                context.Склад.Add(newWarehouse);
                context.SaveChanges();

                var member = new УчастникиСклада
                {
                    Код = context.УчастникиСклада.Any() ? context.УчастникиСклада.Max(m => m.Код) + 1 : 1,
                    Номер_пользователя = currentUser.Номер,
                    Код_склада = newWarehouse.Код
                };
                context.УчастникиСклада.Add(member);
                context.SaveChanges();

                DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания склада: {ex.Message}", "Ошибка",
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