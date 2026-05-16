using System;
using System.Linq;
using System.Windows;
using CivilEngineersTools.Model;

namespace CivilEngineersTools
{
    public partial class EditArticleWindow : Window
    {
        private Статья _editingArticle;

        public EditArticleWindow()
        {
            InitializeComponent();
            Loaded += EditArticleWindow_Loaded;
        }

        public EditArticleWindow(Статья article)
        {
            InitializeComponent();
            _editingArticle = article;
            Loaded += EditArticleWindow_Loaded;
        }

        private void EditArticleWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCategories();

            if (_editingArticle != null)
            {
                txtTitle.Text = _editingArticle.Название;
                txtDescription.Text = _editingArticle.Описание;
                txtContent.Text = _editingArticle.Содержимое;

                if (cmbCategory.Items.Cast<КатегорияСтатьи>().Any(c => c.Код == _editingArticle.Код_категории))
                    cmbCategory.SelectedItem = cmbCategory.Items.Cast<КатегорияСтатьи>().First(c => c.Код == _editingArticle.Код_категории);
            }
        }

        private void LoadCategories()
        {
            try
            {
                var context = DatabaseContext.GetContext();
                cmbCategory.ItemsSource = context.КатегорияСтатьи.OrderBy(c => c.Название).ToList();
                if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки категорий: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название статьи", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                MessageBox.Show("Введите описание статьи", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtContent.Text))
            {
                MessageBox.Show("Введите содержимое статьи", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cmbCategory.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var context = DatabaseContext.GetContext();
                var currentUser = DatabaseContext.GetCurrentUser();
                var category = cmbCategory.SelectedItem as КатегорияСтатьи;

                if (_editingArticle == null)
                {
                    int maxCode = context.Статья.Any() ? context.Статья.Max(a => a.Код) : 0;
                    var newArticle = new Статья
                    {
                        Код = maxCode + 1,
                        Название = txtTitle.Text.Trim(),
                        Описание = txtDescription.Text.Trim(),
                        Содержимое = txtContent.Text,
                        Код_категории = category.Код,
                        Номер_пользователя = currentUser.Номер
                    };
                    context.Статья.Add(newArticle);
                }
                else
                {
                    var article = context.Статья.FirstOrDefault(a => a.Код == _editingArticle.Код);
                    if (article != null)
                    {
                        article.Название = txtTitle.Text.Trim();
                        article.Описание = txtDescription.Text.Trim();
                        article.Содержимое = txtContent.Text;
                        article.Код_категории = category.Код;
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