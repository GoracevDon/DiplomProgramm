using System;
using System.Linq;
using System.Windows;
using CivilEngineersTools.Model;

namespace CivilEngineersTools
{
    public partial class AddSimpleEntityWindow : Window
    {
        private string _entityType;
        private int? _editId;

        public AddSimpleEntityWindow(string entityType)
        {
            InitializeComponent();
            _entityType = entityType;
            txtTitle.Text = $"Добавление {entityType}";
            txtLabel.Text = "Название *";
        }

        public AddSimpleEntityWindow(string entityType, int editId, string currentName)
        {
            InitializeComponent();
            _entityType = entityType;
            _editId = editId;
            txtTitle.Text = $"Редактирование {entityType}";
            txtLabel.Text = "Название *";
            txtName.Text = currentName;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var context = DatabaseContext.GetContext();

                switch (_entityType)
                {
                    case "Поставщик":
                        if (_editId == null)
                        {
                            int maxCode = context.Поставщик.Any() ? context.Поставщик.Max(s => s.Код) : 0;
                            context.Поставщик.Add(new Поставщик { Код = maxCode + 1, Название = txtName.Text.Trim() });
                        }
                        else
                        {
                            var item = context.Поставщик.FirstOrDefault(s => s.Код == _editId);
                            if (item != null) item.Название = txtName.Text.Trim();
                        }
                        break;

                    case "Категория товаров":
                        if (_editId == null)
                        {
                            int maxCode = context.КатегорияТовара.Any() ? context.КатегорияТовара.Max(c => c.Код) : 0;
                            context.КатегорияТовара.Add(new КатегорияТовара { Код = maxCode + 1, Название = txtName.Text.Trim() });
                        }
                        else
                        {
                            var item = context.КатегорияТовара.FirstOrDefault(c => c.Код == _editId);
                            if (item != null) item.Название = txtName.Text.Trim();
                        }
                        break;

                    case "Материал":
                        if (_editId == null)
                        {
                            int maxCode = context.Материал.Any() ? context.Материал.Max(m => m.Код) : 0;
                            context.Материал.Add(new Материал { Код = maxCode + 1, Название = txtName.Text.Trim() });
                        }
                        else
                        {
                            var item = context.Материал.FirstOrDefault(m => m.Код == _editId);
                            if (item != null) item.Название = txtName.Text.Trim();
                        }
                        break;

                    case "Категория статей":
                        if (_editId == null)
                        {
                            int maxCode = context.КатегорияСтатьи.Any() ? context.КатегорияСтатьи.Max(c => c.Код) : 0;
                            context.КатегорияСтатьи.Add(new КатегорияСтатьи { Код = maxCode + 1, Название = txtName.Text.Trim() });
                        }
                        else
                        {
                            var item = context.КатегорияСтатьи.FirstOrDefault(c => c.Код == _editId);
                            if (item != null) item.Название = txtName.Text.Trim();
                        }
                        break;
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