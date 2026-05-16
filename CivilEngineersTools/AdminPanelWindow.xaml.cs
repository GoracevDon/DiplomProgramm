using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CivilEngineersTools.Model;

namespace CivilEngineersTools
{
    public partial class AdminPanelWindow : Window
    {
        private Пользователь _currentUser;
        private Товар _selectedProduct;
        private Поставщик _selectedSupplier;
        private КатегорияТовара _selectedCategory;
        private Материал _selectedMaterial;
        private Статья _selectedArticle;
        private КатегорияСтатьи _selectedArticleCategory;
        private Пользователь _selectedUser;

        public AdminPanelWindow()
        {
            InitializeComponent();
            Loaded += AdminPanelWindow_Loaded;
        }

        private void AdminPanelWindow_Loaded(object sender, RoutedEventArgs e)
        {
            _currentUser = DatabaseContext.GetCurrentUser();

            // Показываем вкладку пользователей только для главного администратора
            if (_currentUser != null && _currentUser.Код_роли == 1)
            {
                tabUsers.Visibility = Visibility.Visible;
            }

            LoadProducts();
            LoadSuppliers();
            LoadCategories();
            LoadMaterials();
            LoadArticles();
            LoadArticleCategories();
            LoadUsers();
        }

        // ========== ТОВАРЫ ==========
        private void LoadProducts()
        {
            try
            {
                var context = DatabaseContext.GetContext();
                var products = context.Товар
                    .Include("КатегорияТовара")
                    .Include("Поставщик")
                    .Include("Материал")
                    .OrderBy(p => p.Артикул)
                    .ToList();
                dgProducts.ItemsSource = products;
                txtProductsStatus.Text = $"Всего товаров: {products.Count}";
            }
            catch (Exception ex)
            {
                txtProductsStatus.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void DgProducts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedProduct = dgProducts.SelectedItem as Товар;
            btnEditProduct.IsEnabled = _selectedProduct != null;
            btnDeleteProduct.IsEnabled = _selectedProduct != null;
        }

        private void BtnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            EditProductWindow editWindow = new EditProductWindow();
            editWindow.Owner = this;
            if (editWindow.ShowDialog() == true)
            {
                LoadProducts();
            }
        }

        private void BtnEditProduct_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedProduct == null) return;

            EditProductWindow editWindow = new EditProductWindow(_selectedProduct);
            editWindow.Owner = this;
            if (editWindow.ShowDialog() == true)
            {
                LoadProducts();
            }
        }

        private void BtnDeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedProduct == null) return;

            if (MessageBox.Show($"Удалить товар \"{_selectedProduct.Название}\"?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    var context = DatabaseContext.GetContext();
                    var product = context.Товар.FirstOrDefault(p => p.Артикул == _selectedProduct.Артикул);
                    if (product != null)
                    {
                        context.Товар.Remove(product);
                        context.SaveChanges();
                        LoadProducts();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // ========== ПОСТАВЩИКИ ==========
        private void LoadSuppliers()
        {
            try
            {
                var context = DatabaseContext.GetContext();
                var suppliers = context.Поставщик.OrderBy(s => s.Код).ToList();
                dgSuppliers.ItemsSource = suppliers;
                txtSuppliersStatus.Text = $"Всего поставщиков: {suppliers.Count}";
            }
            catch (Exception ex)
            {
                txtSuppliersStatus.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void DgSuppliers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedSupplier = dgSuppliers.SelectedItem as Поставщик;
            btnEditSupplier.IsEnabled = _selectedSupplier != null;
            btnDeleteSupplier.IsEnabled = _selectedSupplier != null;
        }

        private void BtnAddSupplier_Click(object sender, RoutedEventArgs e)
        {
            AddSimpleEntityWindow addWindow = new AddSimpleEntityWindow("Поставщик");
            addWindow.Owner = this;
            if (addWindow.ShowDialog() == true)
            {
                LoadSuppliers();
            }
        }

        private void BtnEditSupplier_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedSupplier == null) return;

            AddSimpleEntityWindow editWindow = new AddSimpleEntityWindow("Поставщик", _selectedSupplier.Код, _selectedSupplier.Название);
            editWindow.Owner = this;
            if (editWindow.ShowDialog() == true)
            {
                LoadSuppliers();
            }
        }

        private void BtnDeleteSupplier_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedSupplier == null) return;

            if (MessageBox.Show($"Удалить поставщика \"{_selectedSupplier.Название}\"?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    var context = DatabaseContext.GetContext();
                    var supplier = context.Поставщик.FirstOrDefault(s => s.Код == _selectedSupplier.Код);
                    if (supplier != null)
                    {
                        context.Поставщик.Remove(supplier);
                        context.SaveChanges();
                        LoadSuppliers();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // ========== КАТЕГОРИИ ТОВАРОВ ==========
        private void LoadCategories()
        {
            try
            {
                var context = DatabaseContext.GetContext();
                var categories = context.КатегорияТовара.OrderBy(c => c.Код).ToList();
                dgCategories.ItemsSource = categories;
                txtCategoriesStatus.Text = $"Всего категорий: {categories.Count}";
            }
            catch (Exception ex)
            {
                txtCategoriesStatus.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void DgCategories_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedCategory = dgCategories.SelectedItem as КатегорияТовара;
            btnEditCategory.IsEnabled = _selectedCategory != null;
            btnDeleteCategory.IsEnabled = _selectedCategory != null;
        }

        private void BtnAddCategory_Click(object sender, RoutedEventArgs e)
        {
            AddSimpleEntityWindow addWindow = new AddSimpleEntityWindow("Категория товаров");
            addWindow.Owner = this;
            if (addWindow.ShowDialog() == true)
            {
                LoadCategories();
            }
        }

        private void BtnEditCategory_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedCategory == null) return;

            AddSimpleEntityWindow editWindow = new AddSimpleEntityWindow("Категория товаров", _selectedCategory.Код, _selectedCategory.Название);
            editWindow.Owner = this;
            if (editWindow.ShowDialog() == true)
            {
                LoadCategories();
            }
        }

        private void BtnDeleteCategory_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedCategory == null) return;

            if (MessageBox.Show($"Удалить категорию \"{_selectedCategory.Название}\"?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    var context = DatabaseContext.GetContext();
                    var category = context.КатегорияТовара.FirstOrDefault(c => c.Код == _selectedCategory.Код);
                    if (category != null)
                    {
                        context.КатегорияТовара.Remove(category);
                        context.SaveChanges();
                        LoadCategories();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // ========== МАТЕРИАЛЫ ==========
        private void LoadMaterials()
        {
            try
            {
                var context = DatabaseContext.GetContext();
                var materials = context.Материал.OrderBy(m => m.Код).ToList();
                dgMaterials.ItemsSource = materials;
                txtMaterialsStatus.Text = $"Всего материалов: {materials.Count}";
            }
            catch (Exception ex)
            {
                txtMaterialsStatus.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void DgMaterials_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedMaterial = dgMaterials.SelectedItem as Материал;
            btnEditMaterial.IsEnabled = _selectedMaterial != null;
            btnDeleteMaterial.IsEnabled = _selectedMaterial != null;
        }

        private void BtnAddMaterial_Click(object sender, RoutedEventArgs e)
        {
            AddSimpleEntityWindow addWindow = new AddSimpleEntityWindow("Материал");
            addWindow.Owner = this;
            if (addWindow.ShowDialog() == true)
            {
                LoadMaterials();
            }
        }

        private void BtnEditMaterial_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedMaterial == null) return;

            AddSimpleEntityWindow editWindow = new AddSimpleEntityWindow("Материал", _selectedMaterial.Код, _selectedMaterial.Название);
            editWindow.Owner = this;
            if (editWindow.ShowDialog() == true)
            {
                LoadMaterials();
            }
        }

        private void BtnDeleteMaterial_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedMaterial == null) return;

            if (MessageBox.Show($"Удалить материал \"{_selectedMaterial.Название}\"?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    var context = DatabaseContext.GetContext();
                    var material = context.Материал.FirstOrDefault(m => m.Код == _selectedMaterial.Код);
                    if (material != null)
                    {
                        context.Материал.Remove(material);
                        context.SaveChanges();
                        LoadMaterials();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // ========== СТАТЬИ НСБ ==========
        private List<Статья> _allArticles; // Сохраняем список статей

        private void LoadArticles()
        {
            try
            {
                var context = DatabaseContext.GetContext();
                _allArticles = context.Статья
                    .Include("КатегорияСтатьи")
                    .OrderBy(a => a.Код)
                    .ToList();

                // Создаем анонимный список с дополнительным полем HasFiles
                var articlesWithFiles = _allArticles.Select(a => new
                {
                    a.Код,
                    a.Название,
                    a.Описание,
                    a.Содержимое,
                    a.Код_категории,
                    КатегорияСтатьи = a.КатегорияСтатьи,
                    ЕстьФайл = context.ФайлыСтатьи.Any(f => f.Код_статьи == a.Код) ? "Да" : "Нет"
                }).ToList();

                dgArticles.ItemsSource = articlesWithFiles;
                txtArticlesStatus.Text = $"Всего статей: {_allArticles.Count}";
            }
            catch (Exception ex)
            {
                txtArticlesStatus.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void DgArticles_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgArticles.SelectedItem != null)
            {
                // Получаем выбранный анонимный объект и находим соответствующую статью
                dynamic selected = dgArticles.SelectedItem;
                int articleCode = selected.Код;
                _selectedArticle = _allArticles.FirstOrDefault(a => a.Код == articleCode);
            }
            else
            {
                _selectedArticle = null;
            }

            btnEditArticle.IsEnabled = _selectedArticle != null;
            btnDeleteArticle.IsEnabled = _selectedArticle != null;
            btnManageFiles.IsEnabled = _selectedArticle != null;
        }

        private void BtnAddArticle_Click(object sender, RoutedEventArgs e)
        {
            EditArticleWindow editWindow = new EditArticleWindow();
            editWindow.Owner = this;
            if (editWindow.ShowDialog() == true)
            {
                LoadArticles();
            }
        }

        private void BtnEditArticle_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedArticle == null) return;

            EditArticleWindow editWindow = new EditArticleWindow(_selectedArticle);
            editWindow.Owner = this;
            if (editWindow.ShowDialog() == true)
            {
                LoadArticles();
            }
        }

        private void BtnDeleteArticle_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedArticle == null) return;

            if (MessageBox.Show($"Удалить статью \"{_selectedArticle.Название}\"?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    var context = DatabaseContext.GetContext();
                    var article = context.Статья.FirstOrDefault(a => a.Код == _selectedArticle.Код);
                    if (article != null)
                    {
                        context.Статья.Remove(article);
                        context.SaveChanges();
                        LoadArticles();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnManageFiles_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedArticle == null) return;

            ArticleFilesWindow filesWindow = new ArticleFilesWindow(_selectedArticle);
            filesWindow.Owner = this;
            filesWindow.ShowDialog();
        }

        // ========== КАТЕГОРИИ СТАТЕЙ ==========
        private void LoadArticleCategories()
        {
            try
            {
                var context = DatabaseContext.GetContext();
                var categories = context.КатегорияСтатьи.OrderBy(c => c.Код).ToList();
                dgArticleCategories.ItemsSource = categories;
                txtArticleCategoriesStatus.Text = $"Всего категорий: {categories.Count}";
            }
            catch (Exception ex)
            {
                txtArticleCategoriesStatus.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void DgArticleCategories_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedArticleCategory = dgArticleCategories.SelectedItem as КатегорияСтатьи;
            btnEditArticleCategory.IsEnabled = _selectedArticleCategory != null;
            btnDeleteArticleCategory.IsEnabled = _selectedArticleCategory != null;
        }

        private void BtnAddArticleCategory_Click(object sender, RoutedEventArgs e)
        {
            AddSimpleEntityWindow addWindow = new AddSimpleEntityWindow("Категория статей");
            addWindow.Owner = this;
            if (addWindow.ShowDialog() == true)
            {
                LoadArticleCategories();
            }
        }

        private void BtnEditArticleCategory_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedArticleCategory == null) return;

            AddSimpleEntityWindow editWindow = new AddSimpleEntityWindow("Категория статей", _selectedArticleCategory.Код, _selectedArticleCategory.Название);
            editWindow.Owner = this;
            if (editWindow.ShowDialog() == true)
            {
                LoadArticleCategories();
            }
        }

        private void BtnDeleteArticleCategory_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedArticleCategory == null) return;

            if (MessageBox.Show($"Удалить категорию \"{_selectedArticleCategory.Название}\"?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    var context = DatabaseContext.GetContext();
                    var category = context.КатегорияСтатьи.FirstOrDefault(c => c.Код == _selectedArticleCategory.Код);
                    if (category != null)
                    {
                        context.КатегорияСтатьи.Remove(category);
                        context.SaveChanges();
                        LoadArticleCategories();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // ========== ПОЛЬЗОВАТЕЛИ ==========
        private void LoadUsers()
        {
            try
            {
                var context = DatabaseContext.GetContext();
                var users = context.Пользователь
                    .Include("Роль")
                    .OrderBy(u => u.Номер)
                    .ToList();
                dgUsers.ItemsSource = users;
                txtUsersStatus.Text = $"Всего пользователей: {users.Count}";
            }
            catch (Exception ex)
            {
                txtUsersStatus.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void DgUsers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedUser = dgUsers.SelectedItem as Пользователь;
            btnEditUser.IsEnabled = _selectedUser != null;
            btnDeleteUser.IsEnabled = _selectedUser != null && _selectedUser.Номер != _currentUser?.Номер;
        }

        private void BtnAddUser_Click(object sender, RoutedEventArgs e)
        {
            EditUserWindow editWindow = new EditUserWindow();
            editWindow.Owner = this;
            if (editWindow.ShowDialog() == true)
            {
                LoadUsers();
            }
        }

        private void BtnEditUser_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedUser == null) return;

            EditUserWindow editWindow = new EditUserWindow(_selectedUser);
            editWindow.Owner = this;
            if (editWindow.ShowDialog() == true)
            {
                LoadUsers();
            }
        }

        private void BtnDeleteUser_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedUser == null) return;

            if (MessageBox.Show($"Удалить пользователя {_selectedUser.Фамилия} {_selectedUser.Имя}?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    var context = DatabaseContext.GetContext();
                    var user = context.Пользователь.FirstOrDefault(u => u.Номер == _selectedUser.Номер);
                    if (user != null)
                    {
                        context.Пользователь.Remove(user);
                        context.SaveChanges();
                        LoadUsers();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}