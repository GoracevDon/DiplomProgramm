using System;
using System.Linq;
using System.Windows;
using CivilEngineersTools.Model;

namespace CivilEngineersTools
{
    public partial class AddProductToWarehouseWindow : Window
    {
        private int _warehouseId;
        private Товар _selectedProduct;

        public AddProductToWarehouseWindow(int warehouseId)
        {
            InitializeComponent();
            _warehouseId = warehouseId;
            Loaded += AddProductToWarehouseWindow_Loaded;
        }

        private void AddProductToWarehouseWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                var context = DatabaseContext.GetContext();
                cmbProduct.ItemsSource = context.Товар.ToList();
                cmbProduct.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товаров: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CmbProduct_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            _selectedProduct = cmbProduct.SelectedItem as Товар;
            if (_selectedProduct != null)
            {
                txtProductInfo.Text = $"Артикул: {_selectedProduct.Артикул}\n" +
                                      $"Категория: {_selectedProduct.КатегорияТовара?.Название}\n" +
                                      $"Поставщик: {_selectedProduct.Поставщик?.Название}\n" +
                                      $"Цена: {_selectedProduct.Цена:F2} ₽\n" +
                                      $"Вес: {_selectedProduct.Вес} г";
            }
            else
            {
                txtProductInfo.Text = "Выберите товар";
            }
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedProduct == null)
            {
                MessageBox.Show("Выберите товар", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Введите корректное количество", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var context = DatabaseContext.GetContext();

                var existing = context.СодержимоеСклада
                    .FirstOrDefault(c => c.Код_склада == _warehouseId && c.Артикул_товара == _selectedProduct.Артикул);

                if (existing != null)
                {
                    existing.Количество = (existing.Количество ?? 0) + quantity;
                }
                else
                {
                    int maxId = context.СодержимоеСклада.Any() ? context.СодержимоеСклада.Max(c => c.Код) : 0;

                    var newItem = new СодержимоеСклада
                    {
                        Код = maxId + 1,
                        Артикул_товара = _selectedProduct.Артикул,
                        Код_склада = _warehouseId,
                        Количество = quantity
                    };
                    context.СодержимоеСклада.Add(newItem);
                }

                context.SaveChanges();
                DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления товара: {ex.Message}", "Ошибка",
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