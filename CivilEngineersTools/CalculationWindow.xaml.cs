using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace CivilEngineersTools
{
    public partial class CalculationWindow : Window
    {
        public CalculationWindow()
        {
            InitializeComponent();
            LoadGeometricCalculations();
        }

        private void LoadGeometricCalculations()
        {
            txtCategoryTitle.Text = "Геометрические расчеты";
            var calculations = new List<CalculationItem>
            {
                // Площадные
                new CalculationItem { Id = "area_room", Name = "Площадь помещения / здания (м²)", Category = "geometric" },
                new CalculationItem { Id = "area_walls", Name = "Площадь стен (с вычетом проемов)", Category = "geometric" },
                new CalculationItem { Id = "area_floor", Name = "Площадь пола", Category = "geometric" },
                new CalculationItem { Id = "area_ceiling", Name = "Площадь потолка", Category = "geometric" },
                new CalculationItem { Id = "area_roof", Name = "Площадь кровли (с учетом уклона)", Category = "geometric" },
                new CalculationItem { Id = "area_facade", Name = "Площадь фасада (с вычетом проемов)", Category = "geometric" },
                new CalculationItem { Id = "area_finish", Name = "Площадь отделки (штукатурка, покраска)", Category = "geometric" },
                new CalculationItem { Id = "area_glazing", Name = "Площадь остекления", Category = "geometric" },
                
                // Объемные
                new CalculationItem { Id = "volume_building", Name = "Строительный объем здания (м³)", Category = "geometric" },
                new CalculationItem { Id = "volume_excavation", Name = "Объем земляных работ (котлован, траншея)", Category = "geometric" },
                new CalculationItem { Id = "volume_monolithic", Name = "Объем монолитных конструкций", Category = "geometric" },
                new CalculationItem { Id = "volume_masonry", Name = "Объем кладки (кирпич, блоки)", Category = "geometric" },
                new CalculationItem { Id = "volume_concrete", Name = "Объем бетонных работ", Category = "geometric" },
                new CalculationItem { Id = "volume_bulk", Name = "Объем сыпучих материалов (песок, щебень)", Category = "geometric" },
                
                // Линейные
                new CalculationItem { Id = "perimeter", Name = "Периметр здания", Category = "geometric" },
                new CalculationItem { Id = "length_walls", Name = "Длина стен", Category = "geometric" },
                new CalculationItem { Id = "length_pipes", Name = "Длина трубопроводов", Category = "geometric" },
                new CalculationItem { Id = "length_cables", Name = "Длина кабельных трасс", Category = "geometric" },
                new CalculationItem { Id = "length_profiles", Name = "Длина профилей, балок", Category = "geometric" },
                new CalculationItem { Id = "length_fence", Name = "Длина забора / ограждения", Category = "geometric" },
                
                // Поштучные
                new CalculationItem { Id = "count_bricks", Name = "Количество кирпичей / блоков", Category = "geometric" },
                new CalculationItem { Id = "count_tiles", Name = "Количество плитки", Category = "geometric" },
                new CalculationItem { Id = "count_windows", Name = "Количество оконных / дверных блоков", Category = "geometric" },
                new CalculationItem { Id = "count_panels", Name = "Количество панелей (ГКЛ, ГВЛ, СИП)", Category = "geometric" },
                new CalculationItem { Id = "count_steps", Name = "Количество ступеней", Category = "geometric" }
            };
            itemsCalculations.ItemsSource = calculations;
        }

        private void LoadConstructiveCalculations()
        {
            txtCategoryTitle.Text = "Конструктивные расчеты";
            var calculations = new List<CalculationItem>
            {
                new CalculationItem { Id = "load_dead", Name = "Постоянные нагрузки (вес конструкций)", Category = "constructive" },
                new CalculationItem { Id = "load_live", Name = "Временные нагрузки (люди, мебель)", Category = "constructive" },
                new CalculationItem { Id = "load_snow", Name = "Снеговая нагрузка (по СП 20.13330)", Category = "constructive" },
                new CalculationItem { Id = "load_wind", Name = "Ветровая нагрузка", Category = "constructive" },
                new CalculationItem { Id = "beam_bending", Name = "Расчет балки на изгибающий момент", Category = "constructive" },
                new CalculationItem { Id = "beam_shear", Name = "Расчет балки на поперечную силу", Category = "constructive" },
                new CalculationItem { Id = "beam_section", Name = "Подбор сечения балки", Category = "constructive" },
                new CalculationItem { Id = "beam_deflection", Name = "Расчет прогиба балки", Category = "constructive" },
                new CalculationItem { Id = "column_compression", Name = "Расчет колонны на центральное сжатие", Category = "constructive" },
                new CalculationItem { Id = "column_eccentric", Name = "Расчет колонны на внецентренное сжатие", Category = "constructive" },
                new CalculationItem { Id = "column_buckling", Name = "Расчет колонны на устойчивость", Category = "constructive" },
                new CalculationItem { Id = "column_base", Name = "Расчет базы колонны", Category = "constructive" },
                new CalculationItem { Id = "foundation_strip", Name = "Определение размеров ленточного фундамента", Category = "constructive" },
                new CalculationItem { Id = "foundation_pad", Name = "Определение размеров столбчатого фундамента", Category = "constructive" },
                new CalculationItem { Id = "foundation_soil_check", Name = "Проверка несущей способности грунта", Category = "constructive" },
                new CalculationItem { Id = "foundation_rebar", Name = "Расчет арматуры фундаментной плиты", Category = "constructive" },
                new CalculationItem { Id = "foundation_punching", Name = "Расчет на продавливание плиты фундамента", Category = "constructive" },
                new CalculationItem { Id = "steel_beam", Name = "Подбор стальной балки по сортаменту", Category = "constructive" },
                new CalculationItem { Id = "steel_column", Name = "Подбор стальной колонны", Category = "constructive" },
                new CalculationItem { Id = "weld_calculation", Name = "Расчет сварного соединения", Category = "constructive" },
                new CalculationItem { Id = "bolt_calculation", Name = "Расчет болтового соединения", Category = "constructive" },
                new CalculationItem { Id = "bolt_shear", Name = "Расчет болтов на срез и смятие", Category = "constructive" },
                new CalculationItem { Id = "rc_beam_rebar", Name = "Расчет арматуры ж/б балки", Category = "constructive" },
                new CalculationItem { Id = "rc_column", Name = "Расчет ж/б колонны на сжатие", Category = "constructive" },
                new CalculationItem { Id = "rc_crack_width", Name = "Ширина раскрытия трещин", Category = "constructive" },
                new CalculationItem { Id = "wood_beam", Name = "Подбор сечения деревянной балки", Category = "constructive" },
                new CalculationItem { Id = "wood_support", Name = "Проверка опорных узлов на смятие", Category = "constructive" },
                new CalculationItem { Id = "rafter_system", Name = "Расчет стропильной системы", Category = "constructive" },
                new CalculationItem { Id = "retaining_wall", Name = "Расчет подпорной стены", Category = "constructive" },
                new CalculationItem { Id = "anchor_calculation", Name = "Расчет крепления оборудования (анкерные болты)", Category = "constructive" }
            };
            itemsCalculations.ItemsSource = calculations;
        }

        private void LoadThermalCalculations()
        {
            txtCategoryTitle.Text = "Теплотехнические расчеты";
            var calculations = new List<CalculationItem>
            {
                new CalculationItem { Id = "resistance_single", Name = "Сопротивление теплопередаче однослойной стены", Category = "thermal" },
                new CalculationItem { Id = "resistance_multi", Name = "Сопротивление теплопередаче многослойной стены", Category = "thermal" },
                new CalculationItem { Id = "r_required", Name = "Требуемое сопротивление теплопередаче", Category = "thermal" },
                new CalculationItem { Id = "insulation_thickness", Name = "Толщина утеплителя", Category = "thermal" },
                new CalculationItem { Id = "material_lambda", Name = "Коэффициент теплопроводности материалов (справочно)", Category = "thermal" },
                new CalculationItem { Id = "dew_point", Name = "Температура точки росы", Category = "thermal" },
                new CalculationItem { Id = "dew_point_position", Name = "Положение точки росы в стене", Category = "thermal" },
                new CalculationItem { Id = "condensation_check", Name = "Проверка конденсата на внутренней поверхности стены", Category = "thermal" },
                new CalculationItem { Id = "window_resistance", Name = "Сопротивление теплопередаче окна", Category = "thermal" },
                new CalculationItem { Id = "window_condensation", Name = "Проверка конденсата на стекле", Category = "thermal" },
                new CalculationItem { Id = "heat_loss_walls", Name = "Теплопотери через ограждающие конструкции", Category = "thermal" },
                new CalculationItem { Id = "heat_loss_infiltration", Name = "Теплопотери на инфильтрацию", Category = "thermal" },
                new CalculationItem { Id = "glazing_factor", Name = "Коэффициент остекления здания", Category = "thermal" },
                new CalculationItem { Id = "thermal_characteristic", Name = "Удельная теплозащитная характеристика здания", Category = "thermal" },
                new CalculationItem { Id = "floor_resistance", Name = "Сопротивление теплопередаче пола по грунту", Category = "thermal" },
                new CalculationItem { Id = "basement_resistance", Name = "Сопротивление теплопередаче пола над подвалом", Category = "thermal" },
                new CalculationItem { Id = "reduced_resistance", Name = "Приведенное сопротивление теплопередаче окна", Category = "thermal" },
                new CalculationItem { Id = "thermal_bridge", Name = "Линейный коэффициент теплопередачи (мостик холода)", Category = "thermal" }
            };
            itemsCalculations.ItemsSource = calculations;
        }

        private void LoadHydraulicCalculations()
        {
            txtCategoryTitle.Text = "Гидравлические расчеты";
            var calculations = new List<CalculationItem>
            {
                new CalculationItem { Id = "water_flow_second", Name = "Секундный расход воды (л/с)", Category = "hydraulic" },
                new CalculationItem { Id = "water_flow_day", Name = "Суточный расход воды (м³/сут)", Category = "hydraulic" },
                new CalculationItem { Id = "pressure_loss", Name = "Потеря напора в трубе по длине", Category = "hydraulic" },
                new CalculationItem { Id = "local_loss", Name = "Местные потери напора", Category = "hydraulic" },
                new CalculationItem { Id = "required_head", Name = "Требуемый напор на вводе", Category = "hydraulic" },
                new CalculationItem { Id = "pump_selection", Name = "Подбор насоса по расходу и напору", Category = "hydraulic" },
                new CalculationItem { Id = "heating_power", Name = "Тепловая мощность системы отопления", Category = "hydraulic" },
                new CalculationItem { Id = "coolant_flow", Name = "Расход теплоносителя", Category = "hydraulic" },
                new CalculationItem { Id = "pipe_diameter", Name = "Диаметр трубы по расходу и скорости", Category = "hydraulic" },
                new CalculationItem { Id = "radiator_sections", Name = "Количество секций радиатора", Category = "hydraulic" },
                new CalculationItem { Id = "heating_hydraulic", Name = "Гидравлический расчет системы отопления", Category = "hydraulic" },
                new CalculationItem { Id = "sewer_diameter", Name = "Диаметр трубы канализации", Category = "hydraulic" },
                new CalculationItem { Id = "sewer_slope", Name = "Уклон трубы канализации", Category = "hydraulic" },
                new CalculationItem { Id = "sewer_fill", Name = "Наполнение трубы канализации", Category = "hydraulic" },
                new CalculationItem { Id = "sewer_capacity", Name = "Пропускная способность трубы", Category = "hydraulic" },
                new CalculationItem { Id = "septic_volume", Name = "Объем септика", Category = "hydraulic" },
                new CalculationItem { Id = "rain_flow", Name = "Расход дождевых вод", Category = "hydraulic" },
                new CalculationItem { Id = "drain_diameter", Name = "Диаметр дренажной трубы", Category = "hydraulic" },
                new CalculationItem { Id = "drain_depth", Name = "Глубина заложения дренажа", Category = "hydraulic" },
                new CalculationItem { Id = "drain_spacing", Name = "Расстояние между дренами", Category = "hydraulic" }
            };
            itemsCalculations.ItemsSource = calculations;
        }

        private void LoadVentilationCalculations()
        {
            txtCategoryTitle.Text = "Вентиляция";
            var calculations = new List<CalculationItem>
            {
                new CalculationItem { Id = "air_exchange_rate", Name = "Кратность воздухообмена", Category = "ventilation" },
                new CalculationItem { Id = "air_flow", Name = "Расход воздуха на приток/вытяжку", Category = "ventilation" },
                new CalculationItem { Id = "duct_section", Name = "Сечение воздуховода", Category = "ventilation" },
                new CalculationItem { Id = "air_speed", Name = "Скорость воздуха в воздуховоде", Category = "ventilation" },
                new CalculationItem { Id = "pressure_loss_duct", Name = "Потери давления в воздуховоде", Category = "ventilation" },
                new CalculationItem { Id = "fan_selection", Name = "Подбор вентилятора", Category = "ventilation" },
                new CalculationItem { Id = "cooling_load", Name = "Теплопоступления от солнечной радиации", Category = "ventilation" },
                new CalculationItem { Id = "internal_gains", Name = "Теплопоступления от людей и оборудования", Category = "ventilation" },
                new CalculationItem { Id = "cooling_capacity", Name = "Холодопроизводительность кондиционера", Category = "ventilation" },
                new CalculationItem { Id = "silencer_loss", Name = "Потеря давления в глушителе шума", Category = "ventilation" },
                new CalculationItem { Id = "filter_loss", Name = "Потеря давления в фильтре", Category = "ventilation" },
                new CalculationItem { Id = "equivalent_diameter", Name = "Эквивалентный диаметр воздуховода", Category = "ventilation" }
            };
            itemsCalculations.ItemsSource = calculations;
        }

        private void LoadElectricCalculations()
        {
            txtCategoryTitle.Text = "Электрика";
            var calculations = new List<CalculationItem>
            {
                new CalculationItem { Id = "lighting_count", Name = "Количество светильников по норме освещенности", Category = "electric" },
                new CalculationItem { Id = "illuminance", Name = "Освещенность помещения", Category = "electric" },
                new CalculationItem { Id = "power_density", Name = "Удельная мощность освещения", Category = "electric" },
                new CalculationItem { Id = "power_load", Name = "Мощность нагрузки", Category = "electric" },
                new CalculationItem { Id = "current_calc", Name = "Расчетный ток в линии", Category = "electric" },
                new CalculationItem { Id = "cable_section", Name = "Сечение кабеля по току", Category = "electric" },
                new CalculationItem { Id = "voltage_loss", Name = "Потеря напряжения в линии", Category = "electric" },
                new CalculationItem { Id = "short_circuit", Name = "Ток короткого замыкания", Category = "electric" },
                new CalculationItem { Id = "grounding_resistance", Name = "Сопротивление одиночного заземлителя", Category = "electric" },
                new CalculationItem { Id = "grounding_count", Name = "Количество заземлителей", Category = "electric" },
                new CalculationItem { Id = "lightning_rod", Name = "Зона защиты молниеотвода", Category = "electric" }
            };
            itemsCalculations.ItemsSource = calculations;
        }

        private void LoadGasCalculations()
        {
            txtCategoryTitle.Text = "Газоснабжение";
            var calculations = new List<CalculationItem>
            {
                new CalculationItem { Id = "gas_flow", Name = "Часовой расход газа", Category = "gas" },
                new CalculationItem { Id = "gas_pipe_diameter", Name = "Диаметр газопровода", Category = "gas" },
                new CalculationItem { Id = "gas_pressure_loss", Name = "Потеря давления в газопроводе", Category = "gas" },
                new CalculationItem { Id = "gas_equivalent_length", Name = "Эквивалентная длина газопровода", Category = "gas" }
            };
            itemsCalculations.ItemsSource = calculations;
        }

        private void LoadGeotechCalculations()
        {
            txtCategoryTitle.Text = "Геотехнические расчеты";
            var calculations = new List<CalculationItem>
            {
                new CalculationItem { Id = "soil_resistance", Name = "Расчетное сопротивление грунта", Category = "geotech" },
                new CalculationItem { Id = "pile_capacity", Name = "Несущая способность сваи", Category = "geotech" },
                new CalculationItem { Id = "foundation_settlement", Name = "Осадка фундамента", Category = "geotech" },
                new CalculationItem { Id = "frost_depth", Name = "Глубина промерзания грунта", Category = "geotech" },
                new CalculationItem { Id = "groundwater_level", Name = "Уровень грунтовых вод (проверка)", Category = "geotech" },
                new CalculationItem { Id = "filtration_coefficient", Name = "Коэффициент фильтрации грунта", Category = "geotech" },
                new CalculationItem { Id = "slope_angle", Name = "Угол естественного откоса грунта", Category = "geotech" }
            };
            itemsCalculations.ItemsSource = calculations;
        }

        private void LoadConversionCalculations()
        {
            txtCategoryTitle.Text = "Конвертационные расчеты";
            var calculations = new List<CalculationItem>
            {
                new CalculationItem { Id = "units_converter", Name = "Конвертер единиц измерения", Category = "conversion" },
                new CalculationItem { Id = "density_converter", Name = "Конвертер плотностей (объем → вес)", Category = "conversion" },
                new CalculationItem { Id = "currency_converter", Name = "Конвертер валют", Category = "conversion" },
                new CalculationItem { Id = "linear_to_square", Name = "Перевод погонных метров в квадратные", Category = "conversion" },
                new CalculationItem { Id = "linear_to_cubic", Name = "Перевод погонных метров в кубические", Category = "conversion" },
                new CalculationItem { Id = "mass_to_volume", Name = "Расчет объема по массе и плотности", Category = "conversion" }
            };
            itemsCalculations.ItemsSource = calculations;
        }

        private void LoadAuxiliaryCalculations()
        {
            txtCategoryTitle.Text = "Вспомогательные расчеты";
            var calculations = new List<CalculationItem>
            {
                new CalculationItem { Id = "roof_slope", Name = "Пересчет уклона кровли (проценты ↔ градусы)", Category = "auxiliary" },
                new CalculationItem { Id = "weld_leg", Name = "Расчет катета сварного шва", Category = "auxiliary" },
                new CalculationItem { Id = "radiators_by_area", Name = "Расчет количества радиаторов по площади", Category = "auxiliary" },
                new CalculationItem { Id = "keo_calculation", Name = "Коэффициент естественной освещенности (КЕО)", Category = "auxiliary" },
                new CalculationItem { Id = "expansion_tank", Name = "Расчет объема расширительного бака", Category = "auxiliary" },
                new CalculationItem { Id = "accumulator_tank", Name = "Расчет объема бака-аккумулятора", Category = "auxiliary" }
            };
            itemsCalculations.ItemsSource = calculations;
        }

        private void BtnGeometric_Click(object sender, RoutedEventArgs e) => LoadGeometricCalculations();
        private void BtnConstructive_Click(object sender, RoutedEventArgs e) => LoadConstructiveCalculations();
        private void BtnThermal_Click(object sender, RoutedEventArgs e) => LoadThermalCalculations();
        private void BtnHydraulic_Click(object sender, RoutedEventArgs e) => LoadHydraulicCalculations();
        private void BtnVentilation_Click(object sender, RoutedEventArgs e) => LoadVentilationCalculations();
        private void BtnElectric_Click(object sender, RoutedEventArgs e) => LoadElectricCalculations();
        private void BtnGas_Click(object sender, RoutedEventArgs e) => LoadGasCalculations();
        private void BtnGeotech_Click(object sender, RoutedEventArgs e) => LoadGeotechCalculations();
        private void BtnConversion_Click(object sender, RoutedEventArgs e) => LoadConversionCalculations();
        private void BtnAuxiliary_Click(object sender, RoutedEventArgs e) => LoadAuxiliaryCalculations();

        private void CalculationItem_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag != null)
            {
                string calcId = button.Tag.ToString();
                CalculationInputWindow inputWindow = new CalculationInputWindow(calcId);
                inputWindow.Owner = this;
                inputWindow.ShowDialog();
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }

    public class CalculationItem
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
    }
}