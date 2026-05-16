using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using CivilEngineersTools.CalculatorEngine;

namespace CivilEngineersTools
{
    public partial class CalculationInputWindow : Window
    {
        private string _calculationId;
        private Dictionary<string, TextBox> _inputs = new Dictionary<string, TextBox>();
        private Dictionary<string, ComboBox> _comboBoxes = new Dictionary<string, ComboBox>();
        private BaseCalculator _currentCalculator;

        public CalculationInputWindow(string calculationId)
        {
            InitializeComponent();
            _calculationId = calculationId;
            LoadCalculator();
            //Валидация
            this.Loaded += (s, e) =>
            {
                ValidationHelper.AttachNumberValidation(this);
            };
        }

        private void LoadCalculator()
        {
            switch (_calculationId)
            {
                // Геометрические
                case "area_room":
                case "area_walls":
                case "area_floor":
                case "area_ceiling":
                case "area_roof":
                case "area_facade":
                case "area_finish":
                case "area_glazing":
                case "volume_building":
                case "volume_excavation":
                case "volume_monolithic":
                case "volume_masonry":
                case "volume_concrete":
                case "volume_bulk":
                case "perimeter":
                case "length_walls":
                case "length_pipes":
                case "length_cables":
                case "length_profiles":
                case "length_fence":
                case "count_bricks":
                case "count_tiles":
                case "count_windows":
                case "count_panels":
                case "count_steps":
                    _currentCalculator = new GeometryCalculator(_calculationId);
                    break;

                // Конструктивные
                case "load_dead":
                case "load_live":
                case "load_snow":
                case "load_wind":
                case "beam_bending":
                case "beam_shear":
                case "beam_section":
                case "beam_deflection":
                case "column_compression":
                case "column_eccentric":
                case "column_buckling":
                case "column_base":
                case "foundation_strip":
                case "foundation_pad":
                case "foundation_soil_check":
                case "foundation_rebar":
                case "foundation_punching":
                case "steel_beam":
                case "steel_column":
                case "weld_calculation":
                case "bolt_calculation":
                case "bolt_shear":
                case "rc_beam_rebar":
                case "rc_column":
                case "rc_crack_width":
                case "wood_beam":
                case "wood_support":
                case "rafter_system":
                case "retaining_wall":
                case "anchor_calculation":
                    _currentCalculator = new ConstructiveCalculator(_calculationId);
                    break;

                // Теплотехнические
                case "resistance_single":
                case "resistance_multi":
                case "r_required":
                case "insulation_thickness":
                case "material_lambda":
                case "dew_point":
                case "dew_point_position":
                case "condensation_check":
                case "window_resistance":
                case "window_condensation":
                case "heat_loss_walls":
                case "heat_loss_infiltration":
                case "glazing_factor":
                case "thermal_characteristic":
                case "floor_resistance":
                case "basement_resistance":
                case "reduced_resistance":
                case "thermal_bridge":
                    _currentCalculator = new ThermalCalculator(_calculationId);
                    break;

                // Гидравлические
                case "water_flow_second":
                case "water_flow_day":
                case "pressure_loss":
                case "local_loss":
                case "required_head":
                case "pump_selection":
                case "heating_power":
                case "coolant_flow":
                case "pipe_diameter":
                case "radiator_sections":
                case "heating_hydraulic":
                case "sewer_diameter":
                case "sewer_slope":
                case "sewer_fill":
                case "sewer_capacity":
                case "septic_volume":
                case "rain_flow":
                case "drain_diameter":
                case "drain_depth":
                case "drain_spacing":
                    _currentCalculator = new HydraulicCalculator(_calculationId);
                    break;

                // Вентиляция
                case "air_exchange_rate":
                case "air_flow":
                case "duct_section":
                case "air_speed":
                case "pressure_loss_duct":
                case "fan_selection":
                case "cooling_load":
                case "internal_gains":
                case "cooling_capacity":
                case "silencer_loss":
                case "filter_loss":
                case "equivalent_diameter":
                    _currentCalculator = new VentilationCalculator(_calculationId);
                    break;

                // Электрика
                case "lighting_count":
                case "illuminance":
                case "power_density":
                case "power_load":
                case "current_calc":
                case "cable_section":
                case "voltage_loss":
                case "short_circuit":
                case "grounding_resistance":
                case "grounding_count":
                case "lightning_rod":
                    _currentCalculator = new ElectricCalculator(_calculationId);
                    break;

                // Газоснабжение
                case "gas_flow":
                case "gas_pipe_diameter":
                case "gas_pressure_loss":
                case "gas_equivalent_length":
                    _currentCalculator = new GasCalculator(_calculationId);
                    break;

                // Геотехнические
                case "soil_resistance":
                case "pile_capacity":
                case "foundation_settlement":
                case "frost_depth":
                case "groundwater_level":
                case "filtration_coefficient":
                case "slope_angle":
                    _currentCalculator = new GeotechCalculator(_calculationId);
                    break;

                // Конвертационные
                case "units_converter":
                case "density_converter":
                case "currency_converter":
                case "linear_to_square":
                case "linear_to_cubic":
                case "mass_to_volume":
                    _currentCalculator = new ConversionCalculator(_calculationId);
                    break;

                // Вспомогательные
                case "roof_slope":
                case "weld_leg":
                case "radiators_by_area":
                case "keo_calculation":
                case "expansion_tank":
                case "accumulator_tank":
                    _currentCalculator = new AuxiliaryCalculator(_calculationId);
                    break;

                default:
                    _currentCalculator = null;
                    break;
            }

            if (_currentCalculator != null)
            {
                txtTitle.Text = _currentCalculator.Title;
                spInputs.Children.Clear();
                _inputs.Clear();
                _comboBoxes.Clear();
                _currentCalculator.LoadInputs(spInputs, _inputs, _comboBoxes);
            }
            else
            {
                txtTitle.Text = "Расчет";
                AddInput("parameter1", "Параметр 1:");
                AddInput("parameter2", "Параметр 2:");
            }
        }

        private void AddInput(string name, string label)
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
            spInputs.Children.Add(stack);
            _inputs[name] = textBox;
        }

        private void AddComboBox(string name, string label, string[] items)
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
            spInputs.Children.Add(stack);
            _comboBoxes[name] = comboBox;
        }

        private double GetDoubleValue(string key)
        {
            if (_inputs.TryGetValue(key, out TextBox tb) && double.TryParse(tb.Text.Replace('.', ','), out double value))
                return value;
            if (_inputs.TryGetValue(key, out TextBox tb2) && double.TryParse(tb2.Text, out double value2))
                return value2;
            return 0;
        }

        private string GetStringValue(string key)
        {
            if (_inputs.TryGetValue(key, out TextBox tb))
                return tb.Text.ToLower();
            if (_comboBoxes.TryGetValue(key, out ComboBox cb) && cb.SelectedItem != null)
                return cb.SelectedItem.ToString().ToLower();
            return "";
        }

        private void BtnCalculate_Click(object sender, RoutedEventArgs e)
        {
            // Проверка, что все поля заполнены
            bool hasEmptyFields = false;
            foreach (var input in _inputs)
            {
                if (string.IsNullOrWhiteSpace(input.Value.Text))
                {
                    input.Value.BorderBrush = System.Windows.Media.Brushes.Red;
                    input.Value.BorderThickness = new Thickness(2);
                    hasEmptyFields = true;
                }
                else
                {
                    input.Value.BorderBrush = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFrom("#3E4041");
                    input.Value.BorderThickness = new Thickness(1);
                }
            }

            if (hasEmptyFields)
            {
                MessageBox.Show("Заполните все поля перед расчетом!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_currentCalculator == null)
            {
                txtResult.Text = "Расчет для данного типа будет добавлен позже";
                return;
            }

            var doubleValues = new Dictionary<string, double>();
            var stringValues = new Dictionary<string, string>();

            foreach (var input in _inputs)
            {
                doubleValues[input.Key] = ValidationHelper.GetSafeDouble(input.Value);
            }

            foreach (var cb in _comboBoxes)
            {
                if (cb.Value.SelectedItem != null)
                    stringValues[cb.Key] = cb.Value.SelectedItem.ToString().ToLower();
            }

            string resultText = _currentCalculator.Calculate(doubleValues, stringValues);
            txtResult.Text = resultText;

            if (MessageBox.Show("Сохранить результат в файл?", "Сохранение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                SaveResultToFile(resultText);
            }
        }

        private void SaveResultToFile(string result)
        {
            Microsoft.Win32.SaveFileDialog saveDialog = new Microsoft.Win32.SaveFileDialog();
            saveDialog.Filter = "Word документы (*.docx)|*.docx|Текстовые файлы (*.txt)|*.txt";
            saveDialog.DefaultExt = ".docx";
            saveDialog.FileName = $"Расчет_{_calculationId}_{DateTime.Now:yyyyMMdd_HHmmss}";

            if (saveDialog.ShowDialog() == true)
            {
                string content = $"{txtTitle.Text}\n{DateTime.Now:dd.MM.yyyy HH:mm:ss}\n\nРЕЗУЛЬТАТ:\n{result}\n\nПАРАМЕТРЫ:\n{GetParametersString()}\n\nПрограмма: Инструментарий инженера-строителя";

                if (saveDialog.FileName.EndsWith(".docx"))
                {
                    System.IO.File.WriteAllText(saveDialog.FileName.Replace(".docx", ".txt"), content);
                    MessageBox.Show($"Результат сохранен в текстовый файл!", "Успех");
                }
                else
                {
                    System.IO.File.WriteAllText(saveDialog.FileName, content);
                    MessageBox.Show("Результат сохранен!", "Успех");
                }
            }
        }

        private string GetParametersString()
        {
            string result = "";
            foreach (var input in _inputs)
            {
                if (input.Value != null && !string.IsNullOrEmpty(input.Value.Text))
                    result += $"{input.Key}: {input.Value.Text}\n";
            }
            foreach (var cb in _comboBoxes)
            {
                if (cb.Value != null && cb.Value.SelectedItem != null)
                    result += $"{cb.Key}: {cb.Value.SelectedItem}\n";
            }
            return result;
        }

    }
}