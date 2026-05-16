using System;
using System.Linq;
using System.Windows;
using CivilEngineersTools.Model;

namespace CivilEngineersTools
{
    public partial class EditProductWindow : Window
    {
        private Товар _editingProduct;

        public EditProductWindow()
        {
            InitializeComponent();
            Loaded += EditProductWindow_Loaded;
        }

        public EditProductWindow(Товар product)
        {
            InitializeComponent();
            _editingProduct = product;
            Loaded += EditProductWindow_Loaded;
        }

        private void EditProductWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadComboBoxes();

            if (_editingProduct != null)
            {
                txtArticle.Text = _editingProduct.Артикул.ToString();
                txtName.Text = _editingProduct.Название;
                txtPrice.Text = _editingProduct.Цена.ToString();
                txtWeight.Text = _editingProduct.Вес.ToString();

                if (cmbCategory.Items.Cast<КатегорияТовара>().Any(c => c.Код == _editingProduct.Код_категории))
                    cmbCategory.SelectedItem = cmbCategory.Items.Cast<КатегорияТовара>().First(c => c.Код == _editingProduct.Код_категории);

                if (cmbSupplier.Items.Cast<Поставщик>().Any(s => s.Код == _editingProduct.Код_поставщика))
                    cmbSupplier.SelectedItem = cmbSupplier.Items.Cast<Поставщик>().First(s => s.Код == _editingProduct.Код_поставщика);

                if (cmbMaterial.Items.Cast<Материал>().Any(m => m.Код == _editingProduct.Код_материала))
                    cmbMaterial.SelectedItem = cmbMaterial.Items.Cast<Материал>().First(m => m.Код == _editingProduct.Код_материала);
            }
        }

        private void LoadComboBoxes()
        {
            try
            {
                var context = DatabaseContext.GetContext();

                cmbCategory.ItemsSource = context.КатегорияТовара.OrderBy(c => c.Название).ToList();
                cmbSupplier.ItemsSource = context.Поставщик.OrderBy(s => s.Название).ToList();
                cmbMaterial.ItemsSource = context.Материал.OrderBy(m => m.Название).ToList();

                if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
                if (cmbSupplier.Items.Count > 0) cmbSupplier.SelectedIndex = 0;
                if (cmbMaterial.Items.Count > 0) cmbMaterial.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название товара", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Введите корректную цену", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(txtWeight.Text, out int weight))
            {
                weight = 0;
            }

            if (cmbCategory.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cmbSupplier.SelectedItem == null)
            {
                MessageBox.Show("Выберите поставщика", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cmbMaterial.SelectedItem == null)
            {
                MessageBox.Show("Выберите материал", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var context = DatabaseContext.GetContext();
                var category = cmbCategory.SelectedItem as КатегорияТовара;
                var supplier = cmbSupplier.SelectedItem as Поставщик;
                var material = cmbMaterial.SelectedItem as Материал;

                if (_editingProduct == null)
                {
                    var maxArticle = context.Товар.Any() ? context.Товар.Max(p => p.Артикул) : 1000;
                    var newProduct = new Товар
                    {
                        Артикул = maxArticle + 1,
                        Название = txtName.Text.Trim(),
                        Цена = price,
                        Вес = weight,
                        Код_категории = category.Код,
                        Код_поставщика = supplier.Код,
                        Код_материала = material.Код,
                        Описание = ""
                    };
                    context.Товар.Add(newProduct);
                }
                else
                {
                    var product = context.Товар.FirstOrDefault(p => p.Артикул == _editingProduct.Артикул);
                    if (product != null)
                    {
                        product.Название = txtName.Text.Trim();
                        product.Цена = price;
                        product.Вес = weight;
                        product.Код_категории = category.Код;
                        product.Код_поставщика = supplier.Код;
                        product.Код_материала = material.Код;
                    }
                }

                context.SaveChanges();
                DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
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