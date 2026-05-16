using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CivilEngineersTools.Model;

namespace CivilEngineersTools
{
    public partial class CatalogWindow : Window
    {
        public CatalogWindow()
        {
            InitializeComponent();
            Loaded += CatalogWindow_Loaded;
        }

        private void CatalogWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadFilters();
            LoadProducts();
        }

        private void LoadFilters()
        {
            if (cmbCategory == null || cmbSupplier == null || cmbMaterial == null)
                return;

            try
            {
                var context = DatabaseContext.GetContext();

                // Категории
                var categories = context.КатегорияТовара.OrderBy(c => c.Название).ToList();
                cmbCategory.Items.Clear();
                cmbCategory.Items.Add(new ComboBoxItem { Content = "Все категории", Tag = 0 });
                foreach (var cat in categories)
                {
                    cmbCategory.Items.Add(new ComboBoxItem { Content = cat.Название, Tag = cat.Код });
                }
                cmbCategory.SelectedIndex = 0;

                // Поставщики
                var suppliers = context.Поставщик.OrderBy(s => s.Название).ToList();
                cmbSupplier.Items.Clear();
                cmbSupplier.Items.Add(new ComboBoxItem { Content = "Все поставщики", Tag = 0 });
                foreach (var sup in suppliers)
                {
                    cmbSupplier.Items.Add(new ComboBoxItem { Content = sup.Название, Tag = sup.Код });
                }
                cmbSupplier.SelectedIndex = 0;

                // Материалы
                var materials = context.Материал.OrderBy(m => m.Название).ToList();
                cmbMaterial.Items.Clear();
                cmbMaterial.Items.Add(new ComboBoxItem { Content = "Все материалы", Tag = 0 });
                foreach (var mat in materials)
                {
                    cmbMaterial.Items.Add(new ComboBoxItem { Content = mat.Название, Tag = mat.Код });
                }
                cmbMaterial.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки фильтров: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadProducts()
        {
            try
            {
                // Проверка, что элементы управления инициализированы
                if (cmbCategory == null || cmbSupplier == null || cmbMaterial == null || txtSearch == null || itemsProducts == null)
                    return;

                var context = DatabaseContext.GetContext();

                var query = context.Товар
                    .Include("Поставщик")
                    .Include("КатегорияТовара")
                    .Include("Материал")
                    .AsQueryable();

                // Поиск по названию
                string searchText = txtSearch.Text.Trim().ToLower();
                if (!string.IsNullOrEmpty(searchText))
                {
                    query = query.Where(p => p.Название.ToLower().Contains(searchText));
                }

                // Фильтр по категории
                if (cmbCategory.SelectedIndex > 0 && cmbCategory.SelectedItem != null)
                {
                    var selected = cmbCategory.SelectedItem as ComboBoxItem;
                    if (selected != null && (int)selected.Tag > 0)
                        query = query.Where(p => p.Код_категории == (int)selected.Tag);
                }

                // Фильтр по поставщику
                if (cmbSupplier.SelectedIndex > 0 && cmbSupplier.SelectedItem != null)
                {
                    var selected = cmbSupplier.SelectedItem as ComboBoxItem;
                    if (selected != null && (int)selected.Tag > 0)
                        query = query.Where(p => p.Код_поставщика == (int)selected.Tag);
                }

                // Фильтр по материалу
                if (cmbMaterial.SelectedIndex > 0 && cmbMaterial.SelectedItem != null)
                {
                    var selected = cmbMaterial.SelectedItem as ComboBoxItem;
                    if (selected != null && (int)selected.Tag > 0)
                        query = query.Where(p => p.Код_материала == (int)selected.Tag);
                }

                var products = query.OrderBy(p => p.Название).ToList();
                itemsProducts.ItemsSource = products;
                txtStatus.Text = $"Найдено товаров: {products.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки товаров: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                txtStatus.Text = "Ошибка загрузки";
            }
        }

        private void TxtSearch_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            LoadProducts();
        }

        private void CmbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadProducts();
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadProducts();
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}