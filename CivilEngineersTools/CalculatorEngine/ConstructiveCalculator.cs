using System;
using System.Collections.Generic;
using System.Windows.Controls;

namespace CivilEngineersTools.CalculatorEngine
{
    public class ConstructiveCalculator : BaseCalculator
    {
        private string _calculationId;

        public ConstructiveCalculator(string calculationId)
        {
            _calculationId = calculationId;
            SetTitle();
        }

        private void SetTitle()
        {
            switch (_calculationId)
            {
                case "load_dead": Title = "Постоянные нагрузки"; break;
                case "load_live": Title = "Временные нагрузки"; break;
                case "load_snow": Title = "Снеговая нагрузка"; break;
                case "load_wind": Title = "Ветровая нагрузка"; break;
                case "beam_bending": Title = "Расчет балки на изгибающий момент"; break;
                case "beam_shear": Title = "Расчет балки на поперечную силу"; break;
                case "beam_section": Title = "Подбор сечения балки"; break;
                case "beam_deflection": Title = "Расчет прогиба балки"; break;
                case "column_compression": Title = "Расчет колонны на центральное сжатие"; break;
                case "column_eccentric": Title = "Расчет колонны на внецентренное сжатие"; break;
                case "column_buckling": Title = "Расчет колонны на устойчивость"; break;
                case "column_base": Title = "Расчет базы колонны"; break;
                case "foundation_strip": Title = "Размеры ленточного фундамента"; break;
                case "foundation_pad": Title = "Размеры столбчатого фундамента"; break;
                case "foundation_soil_check": Title = "Проверка несущей способности грунта"; break;
                case "foundation_rebar": Title = "Расчет арматуры фундамента"; break;
                case "foundation_punching": Title = "Расчет на продавливание фундамента"; break;
                case "steel_beam": Title = "Подбор стальной балки"; break;
                case "steel_column": Title = "Подбор стальной колонны"; break;
                case "weld_calculation": Title = "Расчет сварного соединения"; break;
                case "bolt_calculation": Title = "Расчет болтового соединения"; break;
                case "bolt_shear": Title = "Расчет болтов на срез и смятие"; break;
                case "rc_beam_rebar": Title = "Расчет арматуры ж/б балки"; break;
                case "rc_column": Title = "Расчет ж/б колонны на сжатие"; break;
                case "rc_crack_width": Title = "Ширина раскрытия трещин"; break;
                case "wood_beam": Title = "Подбор сечения деревянной балки"; break;
                case "wood_support": Title = "Проверка опорных узлов на смятие"; break;
                case "rafter_system": Title = "Расчет стропильной системы"; break;
                case "retaining_wall": Title = "Расчет подпорной стены"; break;
                case "anchor_calculation": Title = "Расчет анкерных болтов"; break;
                default: Title = "Конструктивный расчет"; break;
            }
        }

        public override void LoadInputs(StackPanel panel, Dictionary<string, TextBox> inputs, Dictionary<string, ComboBox> comboBoxes)
        {
            switch (_calculationId)
            {
                case "load_dead":
                    AddInput(panel, inputs, "concrete_volume", "Объем бетона (м³):");
                    AddInput(panel, inputs, "concrete_density", "Плотность бетона (кг/м³):");
                    AddInput(panel, inputs, "steel_weight", "Вес арматуры (кг):");
                    AddInput(panel, inputs, "floor_area", "Площадь перекрытия (м²):");
                    AddInput(panel, inputs, "floor_thickness", "Толщина перекрытия (мм):");
                    AddInput(panel, inputs, "roof_area", "Площадь кровли (м²):");
                    AddInput(panel, inputs, "roof_mass", "Масса кровли (кг/м²):");
                    break;

                case "load_live":
                    AddInput(panel, inputs, "room_area_live", "Площадь помещения (м²):");
                    AddComboBox(panel, comboBoxes, "room_purpose", "Назначение:", new[] {
                        "Жилая комната", "Офис", "Склад", "Магазин", "Чердак", "Балкон" });
                    AddInput(panel, inputs, "people_count_live", "Количество человек:");
                    AddInput(panel, inputs, "equipment_weight", "Вес оборудования (кг):");
                    break;

                case "load_snow":
                    AddInput(panel, inputs, "roof_area", "Площадь кровли (м²):");
                    AddInput(panel, inputs, "snow_region", "Снеговой район (1-8):");
                    AddInput(panel, inputs, "roof_angle", "Угол наклона кровли (градусы):");
                    break;

                case "load_wind":
                    AddInput(panel, inputs, "building_height", "Высота здания (м):");
                    AddInput(panel, inputs, "wind_region", "Ветровой район (1-7):");
                    AddComboBox(panel, comboBoxes, "building_type_wind", "Тип местности:", new[] { "Город", "Поле", "Берег" });
                    AddInput(panel, inputs, "facade_area", "Площадь фасада (м²):");
                    break;

                case "beam_bending":
                    AddInput(panel, inputs, "load", "Нагрузка (кН/м):");
                    AddInput(panel, inputs, "span", "Пролет (м):");
                    break;

                case "beam_shear":
                    AddInput(panel, inputs, "load_shear", "Нагрузка (кН/м):");
                    AddInput(panel, inputs, "span_shear", "Пролет (м):");
                    break;

                case "beam_section":
                    AddInput(panel, inputs, "moment", "Изгибающий момент (кН·м):");
                    AddComboBox(panel, comboBoxes, "material_beam", "Материал:", new[] { "Сталь С235", "Сталь С245", "Сталь С255", "Древесина" });
                    break;

                case "beam_deflection":
                    AddInput(panel, inputs, "load_def", "Нагрузка (кН/м):");
                    AddInput(panel, inputs, "span_def", "Пролет (м):");
                    AddInput(panel, inputs, "e_modulus", "Модуль упругости (МПа):");
                    AddInput(panel, inputs, "moment_inertia", "Момент инерции (см⁴):");
                    break;

                case "column_compression":
                    AddInput(panel, inputs, "load_col", "Нагрузка (кН):");
                    AddInput(panel, inputs, "area_col", "Площадь сечения (см²):");
                    AddComboBox(panel, comboBoxes, "steel_grade", "Марка стали:", new[] { "С235", "С245", "С255", "С345" });
                    break;

                case "column_eccentric":
                    AddInput(panel, inputs, "load_ecc", "Нагрузка (кН):");
                    AddInput(panel, inputs, "moment_ecc", "Момент (кН·м):");
                    AddInput(panel, inputs, "area_ecc", "Площадь сечения (см²):");
                    AddInput(panel, inputs, "section_modulus", "Момент сопротивления (см³):");
                    break;

                case "column_buckling":
                    AddInput(panel, inputs, "length_col", "Длина колонны (м):");
                    AddInput(panel, inputs, "radius_gyration", "Радиус инерции (см):");
                    AddInput(panel, inputs, "load_buck", "Нагрузка (кН):");
                    AddInput(panel, inputs, "e_modulus_buck", "Модуль упругости (МПа):");
                    break;

                case "column_base":
                    AddInput(panel, inputs, "load_base", "Нагрузка на колонну (кН):");
                    AddInput(panel, inputs, "concrete_class_base", "Класс бетона фундамента:");
                    AddInput(panel, inputs, "plate_thickness", "Толщина опорной плиты (мм):");
                    break;

                case "foundation_strip":
                    AddInput(panel, inputs, "load_strip", "Нагрузка на 1 п.м. (кН/м):");
                    AddInput(panel, inputs, "soil_resistance_strip", "Сопротивление грунта (кПа):");
                    AddInput(panel, inputs, "depth_strip", "Глубина заложения (м):");
                    AddInput(panel, inputs, "wall_mass", "Вес стены с учетом фундамента (кН/м):");
                    break;

                case "foundation_pad":
                    AddInput(panel, inputs, "load_pad", "Нагрузка на фундамент (кН):");
                    AddInput(panel, inputs, "soil_resistance_pad", "Сопротивление грунта (кПа):");
                    AddInput(panel, inputs, "depth_pad", "Глубина заложения (м):");
                    break;

                case "foundation_soil_check":
                    AddInput(panel, inputs, "load_soil", "Нагрузка на фундамент (кН):");
                    AddInput(panel, inputs, "foundation_area", "Площадь подошвы (м²):");
                    AddInput(panel, inputs, "soil_resistance_check", "Расчетное сопротивление грунта (кПа):");
                    break;

                case "foundation_rebar":
                    AddInput(panel, inputs, "moment_rebar", "Изгибающий момент (кН·м):");
                    AddInput(panel, inputs, "height_rebar", "Высота сечения (мм):");
                    AddInput(panel, inputs, "concrete_class_rebar", "Класс бетона:");
                    AddComboBox(panel, comboBoxes, "rebar_class", "Класс арматуры:", new[] { "А400", "А500", "А600" });
                    break;

                case "foundation_punching":
                    AddInput(panel, inputs, "load_punch", "Концентрированная нагрузка (кН):");
                    AddInput(panel, inputs, "plate_thickness_punch", "Толщина плиты (мм):");
                    AddInput(panel, inputs, "column_width", "Ширина колонны (мм):");
                    AddInput(panel, inputs, "concrete_class_punch", "Класс бетона:");
                    break;

                case "steel_beam":
                    AddInput(panel, inputs, "moment_steel", "Изгибающий момент (кН·м):");
                    AddComboBox(panel, comboBoxes, "steel_grade_beam", "Марка стали:", new[] { "С235", "С245", "С255", "С345" });
                    AddInput(panel, inputs, "span_steel", "Пролет (м):");
                    break;

                case "steel_column":
                    AddInput(panel, inputs, "load_steel_col", "Нагрузка (кН):");
                    AddInput(panel, inputs, "height_steel_col", "Высота колонны (м):");
                    AddComboBox(panel, comboBoxes, "steel_grade_col", "Марка стали:", new[] { "С235", "С245", "С255", "С345" });
                    break;

                case "weld_calculation":
                    AddInput(panel, inputs, "force_weld", "Усилие (кН):");
                    AddInput(panel, inputs, "thickness_weld", "Толщина деталей (мм):");
                    AddComboBox(panel, comboBoxes, "weld_type", "Тип шва:", new[] { "Угловой", "Стыковой" });
                    AddInput(panel, inputs, "weld_length", "Длина шва (мм):");
                    break;

                case "bolt_calculation":
                    AddInput(panel, inputs, "force_bolt", "Усилие (кН):");
                    AddInput(panel, inputs, "bolt_diameter", "Диаметр болта (мм):");
                    AddInput(panel, inputs, "bolts_count", "Количество болтов:");
                    AddComboBox(panel, comboBoxes, "bolt_class", "Класс прочности:", new[] { "4.6", "5.6", "8.8", "10.9" });
                    break;

                case "bolt_shear":
                    AddInput(panel, inputs, "force_shear", "Поперечная сила (кН):");
                    AddInput(panel, inputs, "bolt_diameter_shear", "Диаметр болта (мм):");
                    AddInput(panel, inputs, "bolts_count_shear", "Количество болтов:");
                    AddInput(panel, inputs, "thickness_shear", "Толщина соединяемых элементов (мм):");
                    break;

                case "rc_beam_rebar":
                    AddInput(panel, inputs, "moment_rc", "Изгибающий момент (кН·м):");
                    AddInput(panel, inputs, "width_rc", "Ширина сечения (мм):");
                    AddInput(panel, inputs, "height_rc", "Высота сечения (мм):");
                    AddInput(panel, inputs, "concrete_class_rc", "Класс бетона:");
                    break;

                case "rc_column":
                    AddInput(panel, inputs, "load_rc_col", "Нагрузка (кН):");
                    AddInput(panel, inputs, "width_rc_col", "Ширина сечения (мм):");
                    AddInput(panel, inputs, "height_rc_col", "Высота сечения (мм):");
                    AddInput(panel, inputs, "concrete_class_rc_col", "Класс бетона:");
                    break;

                case "rc_crack_width":
                    AddInput(panel, inputs, "moment_crack", "Изгибающий момент (кН·м):");
                    AddInput(panel, inputs, "rebar_area", "Площадь арматуры (мм²):");
                    AddInput(panel, inputs, "concrete_class_crack", "Класс бетона:");
                    break;

                case "wood_beam":
                    AddInput(panel, inputs, "span_wood", "Пролет (м):");
                    AddInput(panel, inputs, "load_wood", "Нагрузка (кН/м):");
                    AddComboBox(panel, comboBoxes, "wood_grade", "Сорт древесины:", new[] { "1 сорт", "2 сорт", "3 сорт" });
                    break;

                case "wood_support":
                    AddInput(panel, inputs, "load_support", "Опорная реакция (кН):");
                    AddInput(panel, inputs, "support_width", "Ширина опоры (мм):");
                    AddInput(panel, inputs, "beam_width", "Ширина балки (мм):");
                    break;

                case "rafter_system":
                    AddInput(panel, inputs, "span_rafter", "Пролет (м):");
                    AddInput(panel, inputs, "step_rafter", "Шаг стропил (м):");
                    AddInput(panel, inputs, "roof_angle_rafter", "Угол кровли (градусы):");
                    AddInput(panel, inputs, "snow_load_rafter", "Снеговая нагрузка (кПа):");
                    break;

                case "retaining_wall":
                    AddInput(panel, inputs, "wall_height_ret", "Высота стены (м):");
                    AddInput(panel, inputs, "soil_density", "Плотность грунта (т/м³):");
                    AddInput(panel, inputs, "soil_angle", "Угол внутреннего трения (градусы):");
                    AddInput(panel, inputs, "load_surcharge", "Пригрузка на поверхности (кПа):");
                    break;

                case "anchor_calculation":
                    AddInput(panel, inputs, "load_anchor", "Нагрузка на болт (кН):");
                    AddInput(panel, inputs, "anchor_diameter", "Диаметр анкера (мм):");
                    AddInput(panel, inputs, "embedment_depth", "Глубина заделки (мм):");
                    AddInput(panel, inputs, "concrete_class_anchor", "Класс бетона:");
                    break;
            }
        }

        public override string Calculate(Dictionary<string, double> d, Dictionary<string, string> s)
        {
            double result = 0;

            switch (_calculationId)
            {
                case "load_dead":
                    double concreteMass = GetValue(d, "concrete_volume") * GetValue(d, "concrete_density");
                    double floorMass = GetValue(d, "floor_area") * GetValue(d, "floor_thickness") / 1000 * 2500;
                    double roofMassVal = GetValue(d, "roof_area") * GetValue(d, "roof_mass");
                    result = (concreteMass + GetValue(d, "steel_weight") + floorMass + roofMassVal) * 9.81 / 1000;
                    return $"Постоянная нагрузка: {result:F2} кН\nБетон: {concreteMass / 1000:F1} т\nПерекрытие: {floorMass / 1000:F1} т\nКровля: {roofMassVal / 1000:F1} т";

                case "load_live":
                    double roomAreaLive = GetValue(d, "room_area_live");
                    string roomPurpose = GetStringValue(s, "room_purpose");
                    double normLive = 150;
                    if (roomPurpose == "жилая комната") normLive = 150;
                    else if (roomPurpose == "офис") normLive = 200;
                    else if (roomPurpose == "склад") normLive = 400;
                    else if (roomPurpose == "магазин") normLive = 400;
                    else if (roomPurpose == "чердак") normLive = 70;
                    else if (roomPurpose == "балкон") normLive = 200;
                    int peopleCountLive = (int)GetValue(d, "people_count_live");
                    double peopleLoad = peopleCountLive * 0.75;
                    double equipmentLoadVal = GetValue(d, "equipment_weight") / 1000;
                    result = roomAreaLive * normLive / 1000 + peopleLoad + equipmentLoadVal;
                    return $"Временная нагрузка: {result:F2} кН\nТип помещения: {roomPurpose}\nНормативная нагрузка: {normLive} кг/м²\nНагрузка от людей: {peopleLoad:F2} кН\nНагрузка от оборудования: {equipmentLoadVal:F2} кН";

                case "load_snow":
                    double[] snowLoads = { 0.5, 0.7, 1.0, 1.2, 1.5, 1.8, 2.0, 2.2 };
                    int region = (int)GetValue(d, "snow_region");
                    if (region < 1) region = 1;
                    if (region > 8) region = 8;
                    double snowLoad = snowLoads[region - 1];
                    double angleSnow = GetValue(d, "roof_angle");
                    double coeffSnow = angleSnow <= 30 ? 1 : (angleSnow >= 60 ? 0 : (60 - angleSnow) / 30);
                    result = snowLoad * coeffSnow * GetValue(d, "roof_area");
                    return $"Снеговая нагрузка: {result:F2} кН\nСнеговой район: {region}\nНормативная нагрузка: {snowLoad} кПа\nУгол кровли: {angleSnow}°\nКоэффициент: {coeffSnow:F2}";

                case "load_wind":
                    double[] windLoads = { 0.17, 0.23, 0.28, 0.38, 0.48, 0.60, 0.73 };
                    int windRegion = (int)GetValue(d, "wind_region");
                    if (windRegion < 1) windRegion = 1;
                    if (windRegion > 7) windRegion = 7;
                    double windNorm = windLoads[windRegion - 1];
                    double heightCoeffWind = GetValue(d, "building_height") <= 5 ? 0.75 : (GetValue(d, "building_height") <= 10 ? 1.0 : 1.25);
                    string terrain = GetStringValue(s, "building_type_wind");
                    double terrainCoeff = terrain == "город" ? 1.0 : (terrain == "поле" ? 1.2 : 0.9);
                    double windPressure = windNorm * heightCoeffWind * terrainCoeff;
                    result = windPressure * GetValue(d, "facade_area");
                    return $"Ветровая нагрузка: {result:F2} кН\nВетровой район: {windRegion}\nНормативное давление: {windNorm} кПа\nДавление на фасад: {windPressure:F3} кПа\nПлощадь фасада: {GetValue(d, "facade_area"):F1} м²";

                case "beam_bending":
                    double beamLoad = GetValue(d, "load");
                    double beamSpan = GetValue(d, "span");
                    result = (beamLoad * beamSpan * beamSpan) / 8;
                    return $"Максимальный изгибающий момент: M_max = {result:F2} кН·м\nНагрузка: {beamLoad} кН/м\nПролет: {beamSpan} м";

                case "beam_shear":
                    double loadShear = GetValue(d, "load_shear");
                    double spanShear = GetValue(d, "span_shear");
                    result = (loadShear * spanShear) / 2;
                    return $"Поперечная сила на опоре: Q = {result:F2} кН\nНагрузка: {loadShear} кН/м\nПролет: {spanShear} м";

                case "beam_section":
                    double momentBeam = GetValue(d, "moment");
                    string materialBeam = GetStringValue(s, "material_beam");
                    double ryBeam = 235;
                    if (materialBeam == "сталь с235") ryBeam = 235;
                    else if (materialBeam == "сталь с245") ryBeam = 245;
                    else if (materialBeam == "сталь с255") ryBeam = 255;
                    else if (materialBeam == "древесина") ryBeam = 13;
                    double requiredW = momentBeam * 1000 / ryBeam;
                    result = requiredW;
                    string profileRec = "";
                    if (materialBeam == "древесина")
                    {
                        double heightWood = Math.Pow(requiredW * 6, 1.0 / 3.0);
                        profileRec = $"\nРекомендуемое сечение бруса: {Math.Ceiling(heightWood * 10) / 10:F1} x {Math.Ceiling(heightWood * 10) / 10:F1} см";
                    }
                    else
                    {
                        profileRec = $"\nРекомендуемый двутавр: №{Math.Ceiling(result / 50)}";
                    }
                    return $"Требуемый момент сопротивления: W_x = {result:F1} см³{profileRec}";

                case "beam_deflection":
                    double loadDef = GetValue(d, "load_def") * 1000;
                    double spanDef = GetValue(d, "span_def");
                    double eMod = GetValue(d, "e_modulus") * 1000;
                    double momentInertiaVal = GetValue(d, "moment_inertia") / 10000;
                    result = (5 * loadDef * Math.Pow(spanDef, 4)) / (384 * eMod * momentInertiaVal) * 1000;
                    double allowedDef = spanDef * 1000 / 200;
                    return $"Прогиб балки: f = {result:F1} мм\nДопустимый прогиб: {allowedDef:F1} мм\n{(result <= allowedDef ? "✅ Условие выполнено" : "❌ Требуется увеличение сечения")}";

                case "column_compression":
                    double loadCol = GetValue(d, "load_col");
                    double areaCol = GetValue(d, "area_col") / 100;
                    string steelGradeCol = GetStringValue(s, "steel_grade");
                    double ryCol = 235;
                    if (steelGradeCol == "с245") ryCol = 245;
                    else if (steelGradeCol == "с255") ryCol = 255;
                    else if (steelGradeCol == "с345") ryCol = 345;
                    double capacityCol = areaCol * ryCol * 100;
                    double utilizationCol = loadCol * 1000 / capacityCol;
                    return $"Коэффициент использования: {utilizationCol:F2}\nНесущая способность: {capacityCol / 1000:F2} кН\n{(utilizationCol <= 1 ? "✅ Прочность обеспечена" : "❌ Требуется увеличение сечения")}";

                case "column_eccentric":
                    double loadEcc = GetValue(d, "load_ecc") * 1000;
                    double momentEcc = GetValue(d, "moment_ecc") * 1000000;
                    double areaEcc = GetValue(d, "area_ecc") / 100 * 10000;
                    double sectionModulusVal = GetValue(d, "section_modulus") / 1000;
                    double stressAxial = loadEcc / areaEcc;
                    double stressBending = momentEcc / sectionModulusVal;
                    result = stressAxial + stressBending;
                    double strengthLimit = 235;
                    return $"Напряжение в колонне: {result:F1} МПа\nОсевое напряжение: {stressAxial:F1} МПа\nИзгибное напряжение: {stressBending:F1} МПа\nПредел текучести: {strengthLimit} МПа\n{(result <= strengthLimit ? "✅ Прочность обеспечена" : "❌ Требуется увеличение сечения")}";

                case "column_buckling":
                    double lengthColBuck = GetValue(d, "length_col");
                    double radiusGyrationVal = GetValue(d, "radius_gyration") / 100;
                    double loadBuck = GetValue(d, "load_buck") * 1000;
                    double eModBuck = GetValue(d, "e_modulus_buck") * 1000000;
                    double lambdaBuck = lengthColBuck / radiusGyrationVal;
                    double criticalForce = (Math.PI * Math.PI * eModBuck * Math.Pow(radiusGyrationVal, 2) * Math.PI * Math.Pow(radiusGyrationVal, 2)) / (lengthColBuck * lengthColBuck);
                    double stabilityFactor = loadBuck / criticalForce;
                    return $"Гибкость колонны: λ = {lambdaBuck:F1}\nКоэффициент устойчивости: {stabilityFactor:F2}\nКритическая сила: {criticalForce / 1000:F1} кН\n{(stabilityFactor <= 1 ? "✅ Устойчивость обеспечена" : "❌ Требуется увеличение сечения")}";

                case "foundation_strip":
                    double loadStrip = GetValue(d, "load_strip");
                    double soilResStrip = GetValue(d, "soil_resistance_strip");
                    double depthStrip = GetValue(d, "depth_strip");
                    double wallMassStrip = GetValue(d, "wall_mass");
                    double requiredWidth = (loadStrip + wallMassStrip) / (soilResStrip - 20 * depthStrip);
                    result = requiredWidth;
                    return $"Требуемая ширина подошвы ленточного фундамента: {result:F2} м\nНагрузка: {loadStrip:F1} кН/м\nВес стены: {wallMassStrip:F1} кН/м\nСопротивление грунта: {soilResStrip} кПа\nГлубина заложения: {depthStrip:F2} м";

                case "foundation_pad":
                    double loadPad = GetValue(d, "load_pad");
                    double soilResPad = GetValue(d, "soil_resistance_pad");
                    double depthPad = GetValue(d, "depth_pad");
                    result = Math.Sqrt(loadPad / (soilResPad - 20 * depthPad));
                    return $"Требуемый размер подошвы столбчатого фундамента: {result:F2} x {result:F2} м\nНагрузка: {loadPad} кН\nСопротивление грунта: {soilResPad} кПа";

                case "foundation_soil_check":
                    double loadSoil = GetValue(d, "load_soil");
                    double foundationArea = GetValue(d, "foundation_area");
                    double soilResCheck = GetValue(d, "soil_resistance_check");
                    double actualPressure = loadSoil / foundationArea;
                    result = actualPressure / soilResCheck;
                    return $"Фактическое давление на грунт: {actualPressure:F1} кПа\nДопустимое: {soilResCheck} кПа\nКоэффициент использования: {result:F2}\n{(result <= 1 ? "✅ Несущая способность обеспечена" : "❌ Требуется увеличение площади фундамента")}";

                case "foundation_rebar":
                    double momentRebarVal = GetValue(d, "moment_rebar") * 1000000;
                    double heightRebarVal = GetValue(d, "height_rebar");
                    string rebarClassVal = GetStringValue(s, "rebar_class");
                    double rsRebar = rebarClassVal == "а400" ? 355 : (rebarClassVal == "а500" ? 435 : 520);
                    double d0Rebar = heightRebarVal - 50;
                    double asRequired = momentRebarVal / (0.9 * d0Rebar * rsRebar);
                    result = asRequired;
                    double recommendedRebar = Math.Ceiling(result / 50) * 50;
                    return $"Требуемая площадь арматуры: {result:F0} мм²\nРекомендуемое армирование: {recommendedRebar:F0} мм² ({recommendedRebar / 50:F0} стержней ø10 или {Math.Ceiling(recommendedRebar / 78.5)} стержней ø10)";

                case "foundation_punching":
                    double loadPunch = GetValue(d, "load_punch") * 1000;
                    double plateThickness = GetValue(d, "plate_thickness_punch");
                    double columnWidthVal = GetValue(d, "column_width");
                    double concreteClassPunch = GetValue(d, "concrete_class_punch");
                    double rbPunch = 8.5;
                    double perimeter = (columnWidthVal / 1000 + plateThickness / 1000) * 4;
                    double capacityPunch = perimeter * plateThickness / 1000 * rbPunch * 1000;
                    result = loadPunch / capacityPunch;
                    return $"Проверка на продавливание: {result:F2}\nНагрузка: {loadPunch / 1000:F1} кН\nНесущая способность: {capacityPunch / 1000:F1} кН\n{(result <= 1 ? "✅ Продавливание не произойдет" : "❌ Требуется увеличение толщины плиты")}";

                case "steel_beam":
                    double momentSteelVal = GetValue(d, "moment_steel") * 1000000;
                    string steelGradeBeamVal = GetStringValue(s, "steel_grade_beam");
                    double rySteelVal = steelGradeBeamVal == "с235" ? 235 : (steelGradeBeamVal == "с245" ? 245 : (steelGradeBeamVal == "с255" ? 255 : 345));
                    double requiredWSteel = momentSteelVal / (rySteelVal * 1000);
                    result = requiredWSteel;
                    return $"Требуемый момент сопротивления: W_x = {result:F1} см³\nРекомендуемый двутавр: №{Math.Ceiling(result / 40)}";

                case "steel_column":
                    double loadSteelCol = GetValue(d, "load_steel_col") * 1000;
                    double heightSteelCol = GetValue(d, "height_steel_col");
                    string steelGradeColVal = GetStringValue(s, "steel_grade_col");
                    double rySteelCol = steelGradeColVal == "с235" ? 235 : (steelGradeColVal == "с245" ? 245 : (steelGradeColVal == "с255" ? 255 : 345));
                    double requiredAreaSteel = loadSteelCol / (rySteelCol * 1000);
                    result = requiredAreaSteel * 100;
                    return $"Требуемая площадь сечения колонны: {result:F1} см²\nРекомендуемый профиль: труба {Math.Ceiling(Math.Sqrt(result))}x{Math.Ceiling(Math.Sqrt(result))} мм или двутавр №{Math.Ceiling(result / 5)}";

                case "weld_calculation":
                    double forceWeldVal = GetValue(d, "force_weld") * 1000;
                    double thicknessWeldVal = GetValue(d, "thickness_weld");
                    string weldTypeVal = GetStringValue(s, "weld_type");
                    double weldLengthVal = GetValue(d, "weld_length");
                    double legLengthWeld = weldTypeVal == "угловой" ? thicknessWeldVal * 0.7 : thicknessWeldVal;
                    double weldStrengthVal = forceWeldVal / (legLengthWeld * weldLengthVal) / 180;
                    result = legLengthWeld;
                    return $"Рекомендуемый катет шва: {Math.Ceiling(result)} мм\nПрочность шва: {weldStrengthVal:F2}\n{(weldStrengthVal <= 1 ? "✅ Прочность обеспечена" : "❌ Требуется увеличение катета или длины шва")}";

                case "bolt_calculation":
                    double forceBolt = GetValue(d, "force_bolt") * 1000;
                    double boltDiameter = GetValue(d, "bolt_diameter");
                    int boltsCountVal = (int)GetValue(d, "bolts_count");
                    string boltClass = GetStringValue(s, "bolt_class");
                    double resistanceBolt = boltClass == "4.6" ? 160 : (boltClass == "5.6" ? 210 : (boltClass == "8.8" ? 320 : 400));
                    double boltArea = Math.PI * Math.Pow(boltDiameter / 2, 2);
                    double capacityBolt = boltArea * resistanceBolt * boltsCountVal;
                    result = forceBolt / capacityBolt;
                    return $"Коэффициент использования болтов: {result:F2}\nНесущая способность: {capacityBolt / 1000:F2} кН\n{(result <= 1 ? "✅ Прочность обеспечена" : "❌ Требуется увеличить количество болтов или диаметр")}";

                case "bolt_shear":
                    double forceShearVal = GetValue(d, "force_shear") * 1000;
                    double boltDiameterShear = GetValue(d, "bolt_diameter_shear");
                    int boltsCountShear = (int)GetValue(d, "bolts_count_shear");
                    double thicknessShear = GetValue(d, "thickness_shear");
                    double boltAreaShear = Math.PI * Math.Pow(boltDiameterShear / 2, 2);
                    double shearResistance = 150;
                    double bearingResistance = 450 * thicknessShear * boltDiameterShear;
                    double capacityShear = Math.Min(boltAreaShear * shearResistance * boltsCountShear, bearingResistance * boltsCountShear);
                    result = forceShearVal / capacityShear;
                    return $"Коэффициент использования на срез/смятие: {result:F2}\nНесущая способность: {capacityShear / 1000:F2} кН\n{(result <= 1 ? "✅ Прочность обеспечена" : "❌ Требуется увеличение болтов")}";

                case "wood_beam":
                    double spanWoodVal = GetValue(d, "span_wood");
                    double loadWoodVal = GetValue(d, "load_wood");
                    string woodGradeVal = GetStringValue(s, "wood_grade");
                    double[] woodResist = { 14, 12, 10 };
                    int gradeIndexWood = woodGradeVal == "1 сорт" ? 0 : (woodGradeVal == "2 сорт" ? 1 : 2);
                    double rWoodVal = woodResist[gradeIndexWood] * 1000;
                    double mWoodVal = loadWoodVal * spanWoodVal * spanWoodVal / 8 * 1000;
                    double requiredWWoodVal = mWoodVal / rWoodVal;
                    double heightWoodVal = Math.Pow(requiredWWoodVal * 6, 1.0 / 3.0);
                    result = heightWoodVal;
                    return $"Требуемое сечение балки: {Math.Ceiling(heightWoodVal * 10) / 10:F1} x {Math.Ceiling(heightWoodVal * 10) / 10:F1} см\nСорт древесины: {woodGradeVal}\nМомент: {mWoodVal / 1000:F2} кН·м";

                case "wood_support":
                    double loadSupport = GetValue(d, "load_support") * 1000;
                    double supportWidth = GetValue(d, "support_width");
                    double beamWidthVal = GetValue(d, "beam_width");
                    double contactArea = supportWidth * beamWidthVal;
                    double stressSupport = loadSupport / contactArea;
                    double limitStress = 4.5;
                    result = stressSupport / limitStress;
                    return $"Напряжение смятия: {stressSupport:F2} МПа\nДопустимое: {limitStress} МПа\nКоэффициент: {result:F2}\n{(result <= 1 ? "✅ Опорный узел прочен" : "❌ Требуется увеличение опорной площадки")}";

                case "rafter_system":
                    double spanRafterVal = GetValue(d, "span_rafter");
                    double stepRafterVal = GetValue(d, "step_rafter");
                    double angleRafterVal = GetValue(d, "roof_angle_rafter");
                    double snowLoadRafterVal = GetValue(d, "snow_load_rafter");
                    double loadPerM2Rafter = (snowLoadRafterVal * Math.Cos(angleRafterVal * Math.PI / 180) + 0.3) * stepRafterVal;
                    double mRafterVal = loadPerM2Rafter * spanRafterVal * spanRafterVal / 8;
                    double requiredWRafterVal = mRafterVal * 1000 / 13;
                    double sectionHRafter = Math.Pow(requiredWRafterVal * 6, 1.0 / 3.0);
                    result = sectionHRafter;
                    return $"Требуемое сечение стропил: {Math.Ceiling(sectionHRafter * 10) / 10:F1} x 5 см\nНагрузка на стропило: {loadPerM2Rafter:F2} кН/м\nРекомендуемый шаг: {stepRafterVal:F1} м";

                case "retaining_wall":
                    double wallHeightRet = GetValue(d, "wall_height_ret");
                    double soilDensityVal = GetValue(d, "soil_density") * 9.81;
                    double soilAngleVal = GetValue(d, "soil_angle") * Math.PI / 180;
                    double loadSurchargeVal = GetValue(d, "load_surcharge");
                    double ka = Math.Pow(Math.Tan(45 * Math.PI / 180 - soilAngleVal / 2), 2);
                    double earthPressure = ka * soilDensityVal * Math.Pow(wallHeightRet, 2) / 2;
                    double surchargePressure = ka * loadSurchargeVal * wallHeightRet;
                    double totalMoment = earthPressure * wallHeightRet / 3 + surchargePressure * wallHeightRet / 2;
                    result = totalMoment;
                    return $"Опрокидывающий момент: {result:F1} кН·м\nАктивное давление грунта: {earthPressure:F1} кН\nДавление от пригрузки: {surchargePressure:F1} кН\nКоэффициент активного давления: {ka:F3}";

                case "anchor_calculation":
                    double loadAnchorVal = GetValue(d, "load_anchor") * 1000;
                    double anchorDiameter = GetValue(d, "anchor_diameter");
                    double embedmentDepthVal = GetValue(d, "embedment_depth");
                    double concreteClassAnchor = GetValue(d, "concrete_class_anchor");
                    double anchorArea = Math.PI * Math.Pow(anchorDiameter / 2, 2);
                    double anchorStress = loadAnchorVal / anchorArea;
                    double pulloutCapacity = 0.5 * Math.Pow(concreteClassAnchor, 0.5) * embedmentDepthVal * anchorDiameter;
                    result = anchorStress / 235;
                    return $"Напряжение в анкере: {anchorStress:F1} МПа\nКоэффициент использования по прочности: {result:F2}\nНесущая способность на вырыв: {pulloutCapacity:F1} Н\n{(result <= 1 ? "✅ Прочность обеспечена" : "❌ Требуется увеличение диаметра")}";
            }

            return "Расчет не найден";
        }

        private double GetValue(Dictionary<string, double> d, string key)
        {
            return d.ContainsKey(key) ? d[key] : 0;
        }

        private string GetStringValue(Dictionary<string, string> s, string key)
        {
            return s.ContainsKey(key) ? s[key] : "";
        }
    }
}