using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace CivilEngineersTools
{
    public static class ValidationHelper
    {
        // Разрешенные символы для числового ввода
        private static readonly Regex _numberRegex = new Regex(@"^[0-9.,-]*$");

        // Привязка обработчиков для всех TextBox в окне
        public static void AttachNumberValidation(Window window)
        {
            var allTextBoxes = FindVisualChildren<TextBox>(window);
            foreach (var textBox in allTextBoxes)
            {
                if (textBox.Name != null && !textBox.Name.StartsWith("txt")) // не трогаем текстовые поля без чисел
                {
                    textBox.PreviewTextInput += NumberValidationTextBox;
                    textBox.PreviewKeyDown += NumberValidationKeyDown;
                    textBox.LostFocus += NumberValidationLostFocus;
                }
            }
        }

        // Привязка для конкретного TextBox
        public static void AttachNumberValidation(TextBox textBox)
        {
            textBox.PreviewTextInput += NumberValidationTextBox;
            textBox.PreviewKeyDown += NumberValidationKeyDown;
            textBox.LostFocus += NumberValidationLostFocus;
        }

        // Отвязка
        public static void DetachNumberValidation(TextBox textBox)
        {
            textBox.PreviewTextInput -= NumberValidationTextBox;
            textBox.PreviewKeyDown -= NumberValidationKeyDown;
            textBox.LostFocus -= NumberValidationLostFocus;
        }

        // Валидация ввода
        private static void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            string newText = textBox.Text.Insert(textBox.CaretIndex, e.Text);

            // Разрешаем только цифры, запятую, точку и минус
            if (!_numberRegex.IsMatch(e.Text))
            {
                e.Handled = true;
                return;
            }

            // Проверка на несколько минусов
            if (e.Text == "-" && newText.CountOccurrences('-') > 1)
            {
                e.Handled = true;
                return;
            }

            // Проверка на несколько запятых/точек
            if ((e.Text == "," || e.Text == ".") &&
                (newText.CountOccurrences(',') + newText.CountOccurrences('.')) > 1)
            {
                e.Handled = true;
                return;
            }
        }

        private static void NumberValidationKeyDown(object sender, KeyEventArgs e)
        {
            // Разрешаем Backspace, Delete, Enter, Tab, Esc и стрелки
            if (e.Key == Key.Back || e.Key == Key.Delete || e.Key == Key.Enter ||
                e.Key == Key.Tab || e.Key == Key.Escape || e.Key == Key.Space ||
                e.Key == Key.Left || e.Key == Key.Right || e.Key == Key.Home || e.Key == Key.End)
            {
                return;
            }

            // Запрещаем Ctrl+V без проверки
            if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control && e.Key == Key.V)
            {
                return;
            }
        }

        private static void NumberValidationLostFocus(object sender, RoutedEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (string.IsNullOrWhiteSpace(textBox.Text))
            {
                textBox.Text = "0";
                return;
            }

            // Замена точки на запятую для русской локали
            string normalized = textBox.Text.Replace('.', ',');

            if (double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out double value))
            {
                textBox.Text = value.ToString(CultureInfo.CurrentCulture);
            }
            else
            {
                textBox.Text = "0";
            }
        }

        // Вспомогательный метод для подсчета вхождений
        private static int CountOccurrences(this string str, char character)
        {
            int count = 0;
            foreach (char c in str)
            {
                if (c == character) count++;
            }
            return count;
        }

        // Поиск всех дочерних элементов типа T
        private static IEnumerable<T> FindVisualChildren<T>(DependencyObject depObj) where T : DependencyObject
        {
            if (depObj != null)
            {
                for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
                {
                    DependencyObject child = VisualTreeHelper.GetChild(depObj, i);
                    if (child != null && child is T)
                    {
                        yield return (T)child;
                    }

                    foreach (T childOfChild in FindVisualChildren<T>(child))
                    {
                        yield return childOfChild;
                    }
                }
            }
        }

        // Проверка обязательных полей
        public static bool ValidateRequiredFields(Window window, params string[] fieldNames)
        {
            bool isValid = true;
            string errorMessage = "";

            foreach (string fieldName in fieldNames)
            {
                var control = window.FindName(fieldName) as TextBox;
                if (control != null && string.IsNullOrWhiteSpace(control.Text))
                {
                    control.BorderBrush = System.Windows.Media.Brushes.Red;
                    control.BorderThickness = new Thickness(2);
                    isValid = false;
                    errorMessage += $"• {fieldName}\n";
                }
                else if (control != null)
                {
                    control.BorderBrush = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFrom("#3E4041");
                    control.BorderThickness = new Thickness(1);
                }
            }

            if (!isValid)
            {
                MessageBox.Show($"Заполните обязательные поля:\n{errorMessage}",
                    "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

            return isValid;
        }

        // Получение безопасного double значения
        public static double GetSafeDouble(TextBox textBox, double defaultValue = 0)
        {
            if (textBox == null || string.IsNullOrWhiteSpace(textBox.Text))
                return defaultValue;

            string normalized = textBox.Text.Replace('.', ',');
            if (double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out double value))
                return value;

            return defaultValue;
        }

        // Получение безопасного int значения
        public static int GetSafeInt(TextBox textBox, int defaultValue = 0)
        {
            if (textBox == null || string.IsNullOrWhiteSpace(textBox.Text))
                return defaultValue;

            if (int.TryParse(textBox.Text, out int value))
                return value;

            return defaultValue;
        }

        // Получение безопасного выбранного значения ComboBox
        public static string GetSafeComboBoxValue(ComboBox comboBox, string defaultValue = "")
        {
            if (comboBox == null || comboBox.SelectedItem == null)
                return defaultValue;

            return comboBox.SelectedItem.ToString();
        }
    }
}