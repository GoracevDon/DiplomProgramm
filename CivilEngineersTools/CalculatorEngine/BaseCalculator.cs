using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace CivilEngineersTools
{
    public abstract class BaseCalculator
    {
        public string Title { get; protected set; }

        public abstract void LoadInputs(StackPanel panel, Dictionary<string, TextBox> inputs, Dictionary<string, ComboBox> comboBoxes);

        public abstract string Calculate(Dictionary<string, double> doubleValues, Dictionary<string, string> stringValues);

        protected void AddInput(StackPanel panel, Dictionary<string, TextBox> inputs, string name, string label)
        {
            var stack = new StackPanel { Margin = new Thickness(0, 0, 0, 15) };
            stack.Children.Add(new TextBlock
            {
                Text = label,
                Foreground = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFrom("#3E4041"),
                Margin = new Thickness(0, 0, 0, 5)
            });
            var textBox = new TextBox
            {
                Name = name,
                Height = 35,
                BorderBrush = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFrom("#3E4041"),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(10, 0, 10, 0)
            };
            stack.Children.Add(textBox);
            panel.Children.Add(stack);
            inputs[name] = textBox;
        }

        protected void AddComboBox(StackPanel panel, Dictionary<string, ComboBox> comboBoxes, string name, string label, string[] items)
        {
            var stack = new StackPanel { Margin = new Thickness(0, 0, 0, 15) };
            stack.Children.Add(new TextBlock
            {
                Text = label,
                Foreground = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFrom("#3E4041"),
                Margin = new Thickness(0, 0, 0, 5)
            });
            var comboBox = new ComboBox
            {
                Name = name,
                Height = 35,
                BorderBrush = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFrom("#3E4041"),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(10, 0, 10, 0)
            };
            foreach (var item in items)
                comboBox.Items.Add(item);
            comboBox.SelectedIndex = 0;
            stack.Children.Add(comboBox);
            panel.Children.Add(stack);
            comboBoxes[name] = comboBox;
        }
    }
}