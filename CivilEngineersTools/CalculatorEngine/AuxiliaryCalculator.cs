using System;
using System.Collections.Generic;
using System.Windows.Controls;

namespace CivilEngineersTools.CalculatorEngine
{
    public class AuxiliaryCalculator : BaseCalculator
    {
        private string _calculationId;

        public AuxiliaryCalculator(string calculationId)
        {
            _calculationId = calculationId;
            SetTitle();
        }

        private void SetTitle()
        {
            switch (_calculationId)
            {
                case "roof_slope": Title = "Пересчет уклона кровли"; break;
                case "weld_leg": Title = "Расчет катета сварного шва"; break;
                case "radiators_by_area": Title = "Расчет количества радиаторов по площади"; break;
                case "keo_calculation": Title = "Коэффициент естественной освещенности (КЕО)"; break;
                case "expansion_tank": Title = "Расчет объема расширительного бака"; break;
                case "accumulator_tank": Title = "Расчет объема бака-аккумулятора"; break;
                default: Title = "Вспомогательный расчет"; break;
            }
        }

        public override void LoadInputs(StackPanel panel, Dictionary<string, TextBox> inputs, Dictionary<string, ComboBox> comboBoxes)
        {
            switch (_calculationId)
            {
                case "roof_slope":
                    AddInput(panel, inputs, "value_slope", "Значение:");
                    AddComboBox(panel, comboBoxes, "direction", "Направление:", new[] {
                        "Проценты → Градусы", "Градусы → Проценты" });
                    AddComboBox(panel, comboBoxes, "roof_type", "Тип кровли:", new[] {
                        "Металлочерепица", "Профнастил", "Ондулин", "Шифер",
                        "Мягкая кровля", "Керамическая черепица", "Фальцевая кровля" });
                    break;

                case "weld_leg":
                    AddInput(panel, inputs, "thickness1", "Толщина детали 1 (мм):");
                    AddInput(panel, inputs, "thickness2", "Толщина детали 2 (мм):");
                    AddInput(panel, inputs, "load_weld", "Нагрузка на шов (кН):");
                    AddInput(panel, inputs, "weld_length", "Длина шва (мм):");
                    AddComboBox(panel, comboBoxes, "steel_grade_weld", "Марка стали:", new[] {
                        "С235", "С245", "С255", "С345" });
                    AddComboBox(panel, comboBoxes, "weld_position", "Положение шва:", new[] {
                        "Нижнее", "Вертикальное", "Потолочное" });
                    AddComboBox(panel, comboBoxes, "weld_type_aux", "Тип шва:", new[] {
                        "Угловой", "Стыковой" });
                    break;

                case "radiators_by_area":
                    AddInput(panel, inputs, "room_area_rad_aux", "Площадь помещения (м²):");
                    AddInput(panel, inputs, "room_height_rad_aux", "Высота помещения (м):");
                    AddInput(panel, inputs, "window_count_rad_aux", "Количество окон:");
                    AddInput(panel, inputs, "section_power_rad", "Мощность секции (Вт):");
                    AddComboBox(panel, comboBoxes, "room_type_rad_aux", "Тип помещения:", new[] {
                        "Угловое", "Рядовое", "Торцевое" });
                    AddComboBox(panel, comboBoxes, "heating_system", "Тип системы:", new[] {
                        "Центральное", "Автономное" });
                    break;

                case "keo_calculation":
                    AddInput(panel, inputs, "window_area_keo", "Площадь окон (м²):");
                    AddInput(panel, inputs, "room_area_keo", "Площадь помещения (м²):");
                    AddInput(panel, inputs, "light_loss_coeff", "Коэффициент светопотерь (0.5-0.8):");
                    AddInput(panel, inputs, "sky_coeff", "Коэффициент яркости неба:");
                    AddComboBox(panel, comboBoxes, "window_orientation_keo", "Ориентация окон:", new[] {
                        "Север", "Юг", "Восток", "Запад" });
                    break;

                case "expansion_tank":
                    AddInput(panel, inputs, "system_volume", "Объем системы отопления (л):");
                    AddInput(panel, inputs, "temp_min", "Минимальная температура (°C):");
                    AddInput(panel, inputs, "temp_max", "Максимальная температура (°C):");
                    AddInput(panel, inputs, "pressure_max", "Максимальное давление (бар):");
                    AddInput(panel, inputs, "pressure_pre", "Начальное давление (бар):");
                    AddComboBox(panel, comboBoxes, "coolant_type", "Тип теплоносителя:", new[] {
                        "Вода", "Антифриз этиленгликоль", "Антифриз пропиленгликоль" });
                    AddComboBox(panel, comboBoxes, "heating_type_aux", "Тип системы:", new[] {
                        "Радиаторная", "Теплый пол", "Смешанная" });
                    break;

                case "accumulator_tank":
                    AddInput(panel, inputs, "boiler_power", "Мощность котла (кВт):");
                    AddInput(panel, inputs, "burn_time", "Время горения одной загрузки (ч):");
                    AddInput(panel, inputs, "delta_temp", "Разница температур подачи и обратки (°C):");
                    AddInput(panel, inputs, "system_loss", "Теплопотери системы (кВт):");
                    break;
            }
        }

        public override string Calculate(Dictionary<string, double> d, Dictionary<string, string> s)
        {
            double result = 0;

            switch (_calculationId)
            {
                case "roof_slope":
                    double valueSlope = GetValue(d, "value_slope");
                    string direction = GetStringValue(s, "direction");
                    string roofType = GetStringValue(s, "roof_type");

                    string recommendedSlope = "";
                    switch (roofType)
                    {
                        case "металлочерепица": recommendedSlope = "Рекомендуемый уклон: 14-20° (25-36%)"; break;
                        case "профнастил": recommendedSlope = "Рекомендуемый уклон: 12-25° (21-47%)"; break;
                        case "ондулин": recommendedSlope = "Рекомендуемый уклон: 10-15° (18-27%)"; break;
                        case "шифер": recommendedSlope = "Рекомендуемый уклон: 20-30° (36-58%)"; break;
                        case "мягкая кровля": recommendedSlope = "Рекомендуемый уклон: 11-18° (19-32%)"; break;
                        case "керамическая черепица": recommendedSlope = "Рекомендуемый уклон: 22-30° (40-58%)"; break;
                        case "фальцевая кровля": recommendedSlope = "Рекомендуемый уклон: 7-12° (12-21%)"; break;
                        default: recommendedSlope = "Рекомендуемый уклон: 15-25° (27-47%)"; break;
                    }

                    if (direction.Contains("Проценты → Градусы"))
                    {
                        result = Math.Atan(valueSlope / 100) * 180 / Math.PI;
                        return $"ПЕРЕСЧЕТ УКЛОНА КРОВЛИ:\n\n" +
                               $"Результат: {valueSlope}% = {result:F1}°\n\n" +
                               $"Тип кровли: {roofType}\n" +
                               $"{recommendedSlope}\n\n" +
                               $"Справочные значения:\n" +
                               $"5% = 2.9°\n" +
                               $"10% = 5.7°\n" +
                               $"15% = 8.5°\n" +
                               $"20% = 11.3°\n" +
                               $"25% = 14.0°\n" +
                               $"30% = 16.7°\n" +
                               $"40% = 21.8°\n" +
                               $"50% = 26.6°\n" +
                               $"60% = 31.0°\n" +
                               $"70% = 35.0°\n" +
                               $"80% = 38.7°\n" +
                               $"100% = 45.0°";
                    }
                    else
                    {
                        result = Math.Tan(valueSlope * Math.PI / 180) * 100;
                        return $"ПЕРЕСЧЕТ УКЛОНА КРОВЛИ:\n\n" +
                               $"Результат: {valueSlope}° = {result:F1}%\n\n" +
                               $"Тип кровли: {roofType}\n" +
                               $"{recommendedSlope}\n\n" +
                               $"Справочные значения:\n" +
                               $"5° = 8.7%\n" +
                               $"10° = 17.6%\n" +
                               $"15° = 26.8%\n" +
                               $"20° = 36.4%\n" +
                               $"25° = 46.6%\n" +
                               $"30° = 57.7%\n" +
                               $"35° = 70.0%\n" +
                               $"40° = 83.9%\n" +
                               $"45° = 100.0%";
                    }

                case "weld_leg":
                    double thickness1 = GetValue(d, "thickness1");
                    double thickness2 = GetValue(d, "thickness2");
                    double loadWeldVal = GetValue(d, "load_weld");
                    double weldLengthVal = GetValue(d, "weld_length");
                    string steelGradeWeld = GetStringValue(s, "steel_grade_weld");
                    string weldPosition = GetStringValue(s, "weld_position");
                    string weldTypeAux = GetStringValue(s, "weld_type_aux");

                    double weldStrength = 180;
                    switch (steelGradeWeld)
                    {
                        case "с235": weldStrength = 180; break;
                        case "с245": weldStrength = 190; break;
                        case "с255": weldStrength = 195; break;
                        case "с345": weldStrength = 220; break;
                        default: weldStrength = 180; break;
                    }

                    double positionCoeff = 1.0;
                    switch (weldPosition)
                    {
                        case "нижнее": positionCoeff = 1.0; break;
                        case "вертикальное": positionCoeff = 0.85; break;
                        case "потолочное": positionCoeff = 0.7; break;
                        default: positionCoeff = 1.0; break;
                    }

                    double minThickness = Math.Min(thickness1, thickness2);
                    double minLegByThickness = minThickness * 0.7;
                    double requiredLegByLoad = 0;

                    if (weldLengthVal > 0 && loadWeldVal > 0)
                    {
                        double effectiveLength = weldLengthVal;
                        if (weldTypeAux == "угловой") effectiveLength = weldLengthVal * 0.7;
                        requiredLegByLoad = (loadWeldVal * 1000) / (effectiveLength * weldStrength * positionCoeff);
                    }

                    result = Math.Max(minLegByThickness, requiredLegByLoad);
                    double recommendedLeg = Math.Ceiling(result);

                    string recommendation = "";
                    if (requiredLegByLoad > minLegByThickness * 1.2)
                    {
                        recommendation = "⚠️ По нагрузке требуется увеличенный катет. Рекомендуется увеличить длину шва или толщину деталей.";
                    }
                    else if (requiredLegByLoad > minLegByThickness)
                    {
                        recommendation = "✅ Катет достаточен по нагрузке, но близок к пределу.";
                    }
                    else
                    {
                        recommendation = "✅ Катет выбран по минимальной толщине деталей, нагрузка не является критичной.";
                    }

                    return $"РАСЧЕТ КАТЕТА СВАРНОГО ШВА:\n\n" +
                           $"РЕКОМЕНДУЕМЫЙ КАТЕТ ШВА: K = {recommendedLeg} мм\n\n" +
                           $"Исходные данные:\n" +
                           $"Толщина детали 1: {thickness1} мм\n" +
                           $"Толщина детали 2: {thickness2} мм\n" +
                           $"Минимальная толщина: {minThickness} мм\n" +
                           $"Расчет по толщине: K_min = {minLegByThickness:F1} мм\n" +
                           $"Нагрузка на шов: {loadWeldVal} кН\n" +
                           $"Длина шва: {weldLengthVal} мм\n" +
                           $"Расчет по нагрузке: K_тр = {requiredLegByLoad:F1} мм\n" +
                           $"Марка стали: {steelGradeWeld} (Rw = {weldStrength} МПа)\n" +
                           $"Положение шва: {weldPosition} (коэф. {positionCoeff})\n" +
                           $"Тип шва: {weldTypeAux}\n\n" +
                           $"{recommendation}\n\n" +
                           $"ГОСТ 5264-80 рекомендует катет шва не менее 4 мм и не более 1.2 × min_thickness\n" +
                           $"Рекомендуемый катет: {Math.Max(4, Math.Min(recommendedLeg, minThickness * 1.2))} мм";

                case "radiators_by_area":
                    double roomAreaRadAux = GetValue(d, "room_area_rad_aux");
                    double roomHeightRadAux = GetValue(d, "room_height_rad_aux");
                    double windowCountRadAux = GetValue(d, "window_count_rad_aux");
                    double sectionPowerRad = GetValue(d, "section_power_rad");
                    string roomTypeRadAux = GetStringValue(s, "room_type_rad_aux");
                    string heatingSystem = GetStringValue(s, "heating_system");

                    if (sectionPowerRad == 0) sectionPowerRad = 180;
                    if (roomHeightRadAux == 0) roomHeightRadAux = 2.7;

                    double basePower = roomAreaRadAux * 100;
                    double heightCorrection = roomHeightRadAux / 2.7;
                    double windowCorrection = 1 + windowCountRadAux * 0.1;
                    double roomCorrection = roomTypeRadAux == "угловое" ? 1.2 : (roomTypeRadAux == "торцевое" ? 1.1 : 1.0);
                    double systemCorrection = heatingSystem == "центральное" ? 1.0 : 0.9;

                    double requiredPower = basePower * heightCorrection * windowCorrection * roomCorrection * systemCorrection;
                    result = Math.Ceiling(requiredPower / sectionPowerRad);

                    return $"РАСЧЕТ КОЛИЧЕСТВА РАДИАТОРОВ ПО ПЛОЩАДИ:\n\n" +
                           $"Требуется секций радиатора: {result}\n\n" +
                           $"Исходные данные:\n" +
                           $"Площадь помещения: {roomAreaRadAux} м²\n" +
                           $"Высота потолков: {roomHeightRadAux} м\n" +
                           $"Количество окон: {windowCountRadAux}\n" +
                           $"Тип помещения: {roomTypeRadAux}\n" +
                           $"Система отопления: {heatingSystem}\n" +
                           $"Мощность одной секции: {sectionPowerRad} Вт\n\n" +
                           $"Расчет:\n" +
                           $"Базовая мощность: {basePower} Вт\n" +
                           $"Коррекция высоты: {heightCorrection:F2}\n" +
                           $"Коррекция окон: {windowCorrection:F2}\n" +
                           $"Коррекция расположения: {roomCorrection:F2}\n" +
                           $"Требуемая мощность: {requiredPower:F0} Вт\n\n" +
                           $"Рекомендуется установить {Math.Min(12, result)} секций";

                case "keo_calculation":
                    double windowAreaKeo = GetValue(d, "window_area_keo");
                    double roomAreaKeo = GetValue(d, "room_area_keo");
                    double lightLossCoeff = GetValue(d, "light_loss_coeff");
                    double skyCoeff = GetValue(d, "sky_coeff");
                    string windowOrientationKeo = GetStringValue(s, "window_orientation_keo");

                    if (lightLossCoeff == 0) lightLossCoeff = 0.65;
                    if (skyCoeff == 0)
                    {
                        if (windowOrientationKeo == "север") skyCoeff = 1.2;
                        else if (windowOrientationKeo == "юг") skyCoeff = 0.8;
                        else skyCoeff = 1.0;
                    }

                    double windowToFloorRatio = windowAreaKeo / roomAreaKeo;
                    double keo = windowToFloorRatio * 100 * lightLossCoeff * skyCoeff;
                    result = keo;

                    string normKeo = "";
                    if (keo >= 0.5) normKeo = "✅ КЕО соответствует нормам для жилых помещений";
                    else if (keo >= 0.3) normKeo = "⚠️ КЕО ниже нормы, рекомендуется дополнительное освещение";
                    else normKeo = "❌ КЕО значительно ниже нормы, требуется искусственное освещение";

                    return $"КОЭФФИЦИЕНТ ЕСТЕСТВЕННОЙ ОСВЕЩЕННОСТИ (КЕО):\n\n" +
                           $"Расчетное значение КЕО: e = {result:F2}%\n\n" +
                           $"Исходные данные:\n" +
                           $"Площадь окон: {windowAreaKeo} м²\n" +
                           $"Площадь помещения: {roomAreaKeo} м²\n" +
                           $"Отношение площадь окон/площадь пола: {windowToFloorRatio:F3}\n" +
                           $"Коэффициент светопотерь: {lightLossCoeff}\n" +
                           $"Коэффициент яркости неба: {skyCoeff}\n" +
                           $"Ориентация окон: {windowOrientationKeo}\n\n" +
                           $"{normKeo}\n\n" +
                           $"Нормы КЕО:\n" +
                           $"- Жилые комнаты: не менее 0.5%\n" +
                           $"- Кухни: не менее 0.5%\n" +
                           $"- Детские комнаты: не менее 1.0%\n" +
                           $"- Офисы: не менее 1.5%";

                case "expansion_tank":
                    double systemVolumeExp = GetValue(d, "system_volume");
                    double tempMinExp = GetValue(d, "temp_min");
                    double tempMaxExp = GetValue(d, "temp_max");
                    double pressureMaxExp = GetValue(d, "pressure_max");
                    double pressurePreExp = GetValue(d, "pressure_pre");
                    string coolantTypeExp = GetStringValue(s, "coolant_type");
                    string heatingTypeAux = GetStringValue(s, "heating_type_aux");

                    if (systemVolumeExp == 0)
                    {
                        if (heatingTypeAux == "радиаторная") systemVolumeExp = 100;
                        else if (heatingTypeAux == "теплый пол") systemVolumeExp = 150;
                        else systemVolumeExp = 120;
                    }

                    if (tempMinExp == 0) tempMinExp = 10;
                    if (tempMaxExp == 0) tempMaxExp = 90;
                    if (pressureMaxExp == 0) pressureMaxExp = 3;
                    if (pressurePreExp == 0) pressurePreExp = 1.5;

                    double expansionCoeffExp = 0;
                    if (coolantTypeExp == "вода")
                    {
                        expansionCoeffExp = 0.00021 * (tempMaxExp - tempMinExp);
                    }
                    else if (coolantTypeExp == "антифриз этиленгликоль")
                    {
                        expansionCoeffExp = 0.00024 * (tempMaxExp - tempMinExp);
                    }
                    else
                    {
                        expansionCoeffExp = 0.00023 * (tempMaxExp - tempMinExp);
                    }

                    double safetyFactorExp = 1.1;
                    double tankVolume = systemVolumeExp * expansionCoeffExp * safetyFactorExp;

                    double pressureFactor = (pressureMaxExp + 1) / (pressureMaxExp - pressurePreExp);
                    double tankVolumeWithPressure = tankVolume * pressureFactor;

                    result = Math.Ceiling(tankVolumeWithPressure / 5) * 5;

                    string heatingRecommendation = "";
                    if (heatingTypeAux == "радиаторная")
                    {
                        heatingRecommendation = "Для радиаторной системы бак можно разместить в котельной";
                    }
                    else if (heatingTypeAux == "теплый пол")
                    {
                        heatingRecommendation = "Для теплого пола требуется дополнительный бак при большой площади";
                    }

                    return $"РАСЧЕТ ОБЪЕМА РАСШИРИТЕЛЬНОГО БАКА:\n\n" +
                           $"РЕКОМЕНДУЕМЫЙ БАК: V_бак = {result} л\n\n" +
                           $"Исходные данные:\n" +
                           $"Объем системы отопления: {systemVolumeExp} л\n" +
                           $"Тип системы: {heatingTypeAux}\n" +
                           $"Теплоноситель: {coolantTypeExp}\n" +
                           $"Температура min: {tempMinExp}°C\n" +
                           $"Температура max: {tempMaxExp}°C\n" +
                           $"ΔT = {tempMaxExp - tempMinExp}°C\n" +
                           $"Коэффициент расширения: {expansionCoeffExp:F5}\n" +
                           $"Максимальное давление: {pressureMaxExp} бар\n" +
                           $"Начальное давление: {pressurePreExp} бар\n\n" +
                           $"Расчет:\n" +
                           $"Без учета давления: {tankVolume:F1} л\n" +
                           $"С учетом давления: {tankVolumeWithPressure:F1} л\n\n" +
                           $"{heatingRecommendation}\n\n" +
                           $"ПРИМЕЧАНИЕ:\n" +
                           $"• Для систем объемом до 100 л достаточно бака 12-18 л\n" +
                           $"• Для систем 100-200 л рекомендуется бак 24-35 л\n" +
                           $"• Для систем более 200 л необходим расчет индивидуально\n" +
                           $"• Бак должен быть установлен выше котла";

                case "accumulator_tank":
                    double boilerPowerAcc = GetValue(d, "boiler_power");
                    double burnTime = GetValue(d, "burn_time");
                    double deltaTempAcc = GetValue(d, "delta_temp");
                    double systemLossAcc = GetValue(d, "system_loss");

                    if (burnTime == 0) burnTime = 4;
                    if (deltaTempAcc == 0) deltaTempAcc = 30;
                    if (boilerPowerAcc == 0) boilerPowerAcc = 24;

                    double heatStorage = boilerPowerAcc * burnTime;
                    double netHeat = heatStorage - systemLossAcc * burnTime;
                    double waterCapacity = (netHeat * 1000) / (1.163 * deltaTempAcc);
                    result = Math.Ceiling(waterCapacity / 50) * 50;

                    return $"РАСЧЕТ ОБЪЕМА БАКА-АККУМУЛЯТОРА:\n\n" +
                           $"РЕКОМЕНДУЕМЫЙ БАК: V_бак = {result} л\n\n" +
                           $"Исходные данные:\n" +
                           $"Мощность котла: {boilerPowerAcc} кВт\n" +
                           $"Время горения загрузки: {burnTime} ч\n" +
                           $"ΔT подачи и обратки: {deltaTempAcc}°C\n" +
                           $"Теплопотери системы: {systemLossAcc} кВт\n\n" +
                           $"Расчет:\n" +
                           $"Аккумулированное тепло: {heatStorage:F1} кВт·ч\n" +
                           $"Полезное тепло: {netHeat:F1} кВт·ч\n" +
                           $"Требуемая теплоемкость: {waterCapacity:F0} л\n\n" +
                           $"ПРИМЕЧАНИЕ:\n" +
                           $"• Бак-аккумулятор позволяет работать котлу в оптимальном режиме\n" +
                           $"• Увеличивает КПД системы на 10-15%\n" +
                           $"• Рекомендуемая теплоизоляция бака: не менее 80 мм";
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