using System;
using System.Collections.Generic;
using System.Windows.Controls;

namespace CivilEngineersTools.CalculatorEngine
{
    public class ThermalCalculator : BaseCalculator
    {
        private string _calculationId;

        public ThermalCalculator(string calculationId)
        {
            _calculationId = calculationId;
            SetTitle();
        }

        private void SetTitle()
        {
            switch (_calculationId)
            {
                case "resistance_single": Title = "Сопротивление теплопередаче однослойной стены"; break;
                case "resistance_multi": Title = "Сопротивление теплопередаче многослойной стены"; break;
                case "r_required": Title = "Требуемое сопротивление теплопередаче"; break;
                case "insulation_thickness": Title = "Толщина утеплителя"; break;
                case "material_lambda": Title = "Коэффициент теплопроводности материалов"; break;
                case "dew_point": Title = "Температура точки росы"; break;
                case "dew_point_position": Title = "Положение точки росы в стене"; break;
                case "condensation_check": Title = "Проверка конденсата на внутренней поверхности"; break;
                case "window_resistance": Title = "Сопротивление теплопередаче окна"; break;
                case "window_condensation": Title = "Проверка конденсата на стекле"; break;
                case "heat_loss_walls": Title = "Теплопотери через ограждающие конструкции"; break;
                case "heat_loss_infiltration": Title = "Теплопотери на инфильтрацию"; break;
                case "glazing_factor": Title = "Коэффициент остекления здания"; break;
                case "thermal_characteristic": Title = "Удельная теплозащитная характеристика"; break;
                case "floor_resistance": Title = "Сопротивление теплопередаче пола по грунту"; break;
                case "basement_resistance": Title = "Сопротивление теплопередаче пола над подвалом"; break;
                case "reduced_resistance": Title = "Приведенное сопротивление теплопередаче окна"; break;
                case "thermal_bridge": Title = "Линейный коэффициент теплопередачи (мостик холода)"; break;
                default: Title = "Теплотехнический расчет"; break;
            }
        }

        public override void LoadInputs(StackPanel panel, Dictionary<string, TextBox> inputs, Dictionary<string, ComboBox> comboBoxes)
        {
            switch (_calculationId)
            {
                case "resistance_single":
                    AddInput(panel, inputs, "thickness", "Толщина стены (м):");
                    AddComboBox(panel, comboBoxes, "material_single", "Материал:", new[] {
                        "Кирпич керамический", "Кирпич силикатный", "Бетон тяжелый",
                        "Газобетон D500", "Дерево сосна", "Минераловатная плита",
                        "Пенополистирол", "Керамзитобетон" });
                    break;

                case "resistance_multi":
                    AddInput(panel, inputs, "layers_count", "Количество слоев (1-5):");
                    for (int i = 1; i <= 5; i++)
                    {
                        AddInput(panel, inputs, $"layer_{i}_thickness", $"Слой {i} - толщина (м):");
                        AddComboBox(panel, comboBoxes, $"layer_{i}_material", $"Слой {i} - материал:", new[] {
                            "Кирпич керамический", "Кирпич силикатный", "Бетон тяжелый",
                            "Газобетон D500", "Дерево сосна", "Минераловатная плита",
                            "Пенополистирол", "Штукатурка цементная", "Гипсокартон" });
                    }
                    AddInput(panel, inputs, "r_in", "Сопротивление внутр. поверхности (0.13 по умолч.):");
                    AddInput(panel, inputs, "r_out", "Сопротивление наруж. поверхности (0.04 по умолч.):");
                    break;

                case "r_required":
                    AddInput(panel, inputs, "gsop", "Градусо-сутки отопительного периода (ГСОП):");
                    AddComboBox(panel, comboBoxes, "building_type", "Тип здания:", new[] {
                        "Жилое", "Общественное", "Производственное" });
                    break;

                case "insulation_thickness":
                    AddInput(panel, inputs, "r_required_ins", "Требуемое сопротивление (м²·К/Вт):");
                    AddInput(panel, inputs, "wall_thickness", "Толщина несущей стены (м):");
                    AddComboBox(panel, comboBoxes, "wall_material", "Материал стены:", new[] {
                        "Кирпич керамический", "Кирпич силикатный", "Бетон тяжелый",
                        "Газобетон D500", "Дерево сосна" });
                    AddComboBox(panel, comboBoxes, "insulation_material", "Утеплитель:", new[] {
                        "Минераловатная плита", "Пенополистирол", "Экструдированный пенополистирол",
                        "Пенополиуретан", "Базальтовая вата" });
                    break;

                case "material_lambda":
                    AddComboBox(panel, comboBoxes, "material_lambda_select", "Материал:", new[] {
                        "Кирпич керамический", "Кирпич силикатный", "Бетон тяжелый",
                        "Бетон легкий", "Газобетон D500", "Газобетон D400",
                        "Дерево сосна", "Дерево дуб", "Минераловатная плита",
                        "Пенополистирол", "Экструдированный пенополистирол",
                        "Пенополиуретан", "Штукатурка цементная", "Гипсокартон",
                        "Керамзитобетон", "Железобетон", "Стекловата" });
                    break;

                case "dew_point":
                    AddInput(panel, inputs, "temperature", "Температура воздуха (°C):");
                    AddInput(panel, inputs, "humidity", "Относительная влажность (%):");
                    AddInput(panel, inputs, "wall_temp", "Температура внутренней поверхности стены (°C):");
                    break;

                case "dew_point_position":
                    AddInput(panel, inputs, "temp_indoor", "Температура внутри (°C):");
                    AddInput(panel, inputs, "temp_outdoor", "Температура снаружи (°C):");
                    AddInput(panel, inputs, "humidity_indoor", "Влажность внутри (%):");
                    AddInput(panel, inputs, "r_total", "Общее сопротивление теплопередаче (м²·К/Вт):");
                    AddInput(panel, inputs, "r_internal", "Сопротивление внутр. поверхности (0.13):");
                    break;

                case "condensation_check":
                    AddInput(panel, inputs, "temp_indoor_cond", "Температура воздуха внутри (°C):");
                    AddInput(panel, inputs, "humidity_cond", "Влажность воздуха (%):");
                    AddInput(panel, inputs, "surface_temp", "Температура поверхности стены (°C):");
                    break;

                case "window_resistance":
                    AddInput(panel, inputs, "chambers_count", "Количество камер:");
                    AddInput(panel, inputs, "glass_units", "Количество стеклопакетов:");
                    AddComboBox(panel, comboBoxes, "profile_type", "Тип профиля:", new[] {
                        "Деревянный", "ПВХ", "Алюминиевый" });
                    break;

                case "window_condensation":
                    AddInput(panel, inputs, "temp_indoor_win", "Температура внутри (°C):");
                    AddInput(panel, inputs, "humidity_win", "Влажность (%) :");
                    AddInput(panel, inputs, "window_resistance_val", "Сопротивление окна (м²·К/Вт):");
                    AddInput(panel, inputs, "temp_outdoor_win", "Температура снаружи (°C):");
                    break;

                case "heat_loss_walls":
                    AddInput(panel, inputs, "area", "Площадь ограждения (м²):");
                    AddInput(panel, inputs, "r", "Сопротивление теплопередаче (м²·К/Вт):");
                    AddInput(panel, inputs, "indoor_temp", "Температура внутри (°C):");
                    AddInput(panel, inputs, "outdoor_temp", "Температура снаружи (°C):");
                    AddInput(panel, inputs, "heating_days", "Длительность отопительного периода (дней):");
                    break;

                case "heat_loss_infiltration":
                    AddInput(panel, inputs, "room_volume", "Объем помещения (м³):");
                    AddInput(panel, inputs, "air_exchange_rate", "Кратность воздухообмена:");
                    AddInput(panel, inputs, "temp_indoor_inf", "Температура внутри (°C):");
                    AddInput(panel, inputs, "temp_outdoor_inf", "Температура снаружи (°C):");
                    break;

                case "glazing_factor":
                    AddInput(panel, inputs, "total_windows_area", "Общая площадь окон (м²):");
                    AddInput(panel, inputs, "total_facade_area", "Общая площадь фасадов (м²):");
                    break;

                case "thermal_characteristic":
                    AddInput(panel, inputs, "total_heat_loss", "Общие теплопотери здания (Вт):");
                    AddInput(panel, inputs, "building_volume", "Объем здания (м³):");
                    AddInput(panel, inputs, "temp_delta", "Разница температур (°C):");
                    break;

                case "floor_resistance":
                    AddInput(panel, inputs, "floor_thickness", "Толщина пола (м):");
                    AddComboBox(panel, comboBoxes, "floor_material", "Материал пола:", new[] {
                        "Бетон", "Дерево", "Керамзитобетон" });
                    AddInput(panel, inputs, "insulation_thickness_floor", "Толщина утеплителя (м):");
                    break;

                case "basement_resistance":
                    AddInput(panel, inputs, "floor_thickness_base", "Толщина перекрытия (м):");
                    AddComboBox(panel, comboBoxes, "floor_material_base", "Материал перекрытия:", new[] {
                        "Железобетон", "Дерево", "Монолитная плита" });
                    AddInput(panel, inputs, "insulation_thickness_base", "Толщина утеплителя (м):");
                    AddInput(panel, inputs, "basement_temp", "Температура в подвале (°C):");
                    break;

                case "reduced_resistance":
                    AddInput(panel, inputs, "window_area_red", "Площадь окна (м²):");
                    AddInput(panel, inputs, "wall_area_red", "Площадь стены (м²):");
                    AddInput(panel, inputs, "window_r", "Сопротивление окна (м²·К/Вт):");
                    AddInput(panel, inputs, "wall_r", "Сопротивление стены (м²·К/Вт):");
                    break;

                case "thermal_bridge":
                    AddInput(panel, inputs, "wall_r_bridge", "Сопротивление стены (м²·К/Вт):");
                    AddInput(panel, inputs, "bridge_length", "Длина мостика холода (м):");
                    AddInput(panel, inputs, "bridge_coefficient", "Линейный коэффициент (0.05-0.5):");
                    break;
            }
        }

        public override string Calculate(Dictionary<string, double> d, Dictionary<string, string> s)
        {
            double result = 0;

            switch (_calculationId)
            {
                case "resistance_single":
                    double thickness = GetValue(d, "thickness");
                    string material = GetStringValue(s, "material_single");
                    double lambda = GetLambda(material);
                    result = thickness / lambda;
                    double normValue = 3.2;
                    return $"Сопротивление теплопередаче: R = {result:F3} м²·К/Вт\n" +
                           $"Материал: {material}\n" +
                           $"Коэффициент теплопроводности: λ = {lambda:F2} Вт/м·К\n" +
                           $"Нормативное значение: {normValue} м²·К/Вт\n" +
                           $"{(result >= normValue ? "✅ Соответствует нормам" : "❌ Требуется утепление")}";

                case "resistance_multi":
                    int layersCount = (int)GetValue(d, "layers_count");
                    if (layersCount < 1) layersCount = 1;
                    if (layersCount > 5) layersCount = 5;
                    double totalR = 0;
                    string layersInfo = "";
                    for (int i = 1; i <= layersCount; i++)
                    {
                        double layerThickness = GetValue(d, $"layer_{i}_thickness");
                        string layerMaterial = GetStringValue(s, $"layer_{i}_material");
                        double layerLambda = GetLambda(layerMaterial);
                        double layerR = layerThickness / layerLambda;
                        if (layerThickness > 0) totalR += layerR;
                        layersInfo += $"\nСлой {i}: {layerMaterial}, {layerThickness:F2}м, R={layerR:F3}";
                    }
                    double rIn = GetValue(d, "r_in");
                    double rOut = GetValue(d, "r_out");
                    if (rIn == 0) rIn = 0.13;
                    if (rOut == 0) rOut = 0.04;
                    totalR += rIn + rOut;
                    result = totalR;
                    return $"Общее сопротивление теплопередаче: R_общ = {result:F3} м²·К/Вт\n" +
                           $"Состав конструкции:{layersInfo}\n" +
                           $"Внутренняя поверхность: R_вн = {rIn:F2}\n" +
                           $"Наружная поверхность: R_нар = {rOut:F2}\n" +
                           $"{(result >= 3.2 ? "✅ Соответствует нормам" : "❌ Требуется дополнительное утепление")}";

                case "r_required":
                    double gsop = GetValue(d, "gsop");
                    string buildingTypeReq = GetStringValue(s, "building_type");
                    if (gsop == 0) gsop = 4000;
                    if (buildingTypeReq == "жилое")
                        result = 0.00035 * gsop + 1.4;
                    else if (buildingTypeReq == "общественное")
                        result = 0.0003 * gsop + 1.2;
                    else
                        result = 0.00025 * gsop + 1.0;
                    return $"Требуемое сопротивление теплопередаче: R_тр = {result:F3} м²·К/Вт\n" +
                           $"ГСОП = {gsop:F0} °C·сут\n" +
                           $"Тип здания: {buildingTypeReq}";

                case "insulation_thickness":
                    double rRequiredIns = GetValue(d, "r_required_ins");
                    double wallThicknessIns = GetValue(d, "wall_thickness");
                    string wallMaterialIns = GetStringValue(s, "wall_material");
                    string insulationMaterialIns = GetStringValue(s, "insulation_material");
                    double wallLambdaIns = GetLambda(wallMaterialIns);
                    double insulationLambdaIns = GetLambda(insulationMaterialIns);
                    double rWallIns = wallThicknessIns / wallLambdaIns;
                    if (rRequiredIns == 0) rRequiredIns = 3.2;
                    result = (rRequiredIns - rWallIns) * insulationLambdaIns;
                    if (result < 0) result = 0;
                    return $"Требуемая толщина утеплителя: {result:F3} м ({result * 1000:F1} мм)\n" +
                           $"Сопротивление стены без утеплителя: R_ст = {rWallIns:F3}\n" +
                           $"Требуемое сопротивление: R_тр = {rRequiredIns:F2}\n" +
                           $"Рекомендуется принять: {Math.Ceiling(result * 1000 / 10) * 10:F0} мм";

                case "material_lambda":
                    string materialLambdaSelect = GetStringValue(s, "material_lambda_select");
                    result = GetLambda(materialLambdaSelect);
                    return $"Коэффициент теплопроводности {materialLambdaSelect}: λ = {result:F3} Вт/м·К\n" +
                           $"Условия эксплуатации: А (нормальная влажность)";

                case "dew_point":
                    double tempAir = GetValue(d, "temperature");
                    double humidity = GetValue(d, "humidity");
                    double wallTemp = GetValue(d, "wall_temp");
                    if (humidity == 0) humidity = 60;
                    if (tempAir == 0) tempAir = 20;
                    double aConstDew = 17.27;
                    double bConstDew = 237.7;
                    double alpha = aConstDew * tempAir / (bConstDew + tempAir) + Math.Log(humidity / 100);
                    double dewPoint = bConstDew * alpha / (aConstDew - alpha);
                    result = dewPoint;
                    string condensationRisk = wallTemp > 0 ? (wallTemp > dewPoint ? "✅ Конденсат не образуется" : "⚠️ Риск образования конденсата") : "";
                    return $"Температура точки росы: {dewPoint:F1} °C\n" +
                           $"При влажности {humidity:F0}% и температуре {tempAir:F0}°C\n" +
                           $"Температура стены: {wallTemp:F1} °C\n" +
                           $"{condensationRisk}";

                case "dew_point_position":
                    double tIn = GetValue(d, "temp_indoor");
                    double tOut = GetValue(d, "temp_outdoor");
                    double humIn = GetValue(d, "humidity_indoor");
                    double rTotal = GetValue(d, "r_total");
                    double rInternal = GetValue(d, "r_internal");
                    if (tIn == 0) tIn = 20;
                    if (tOut == 0) tOut = -25;
                    if (humIn == 0) humIn = 60;
                    if (rInternal == 0) rInternal = 0.13;

                    double aConstPos = 17.27;
                    double bConstPos = 237.7;
                    double alphaDew = aConstPos * tIn / (bConstPos + tIn) + Math.Log(humIn / 100);
                    double dewPointPos = bConstPos * alphaDew / (aConstPos - alphaDew);
                    double deltaT = tIn - tOut;
                    double rDewPoint = (tIn - dewPointPos) * rTotal / deltaT;
                    double position = rDewPoint / rTotal;
                    result = position;
                    return $"Положение точки росы: {result:P1} толщины стены\n" +
                           $"Расстояние от внутренней поверхности: {rDewPoint:F3} м²·К/Вт\n" +
                           $"Температура точки росы: {dewPointPos:F1} °C\n" +
                           $"{(position > 0.3 ? "✅ Конденсат маловероятен" : "⚠️ Возможно выпадение конденсата в толще стены")}";

                case "condensation_check":
                    double tInCond = GetValue(d, "temp_indoor_cond");
                    double humCond = GetValue(d, "humidity_cond");
                    double surfaceTemp = GetValue(d, "surface_temp");
                    if (tInCond == 0) tInCond = 20;
                    if (humCond == 0) humCond = 60;
                    double aConst = 17.27;
                    double bConst = 237.7;
                    double alphaCond = aConst * tInCond / (bConst + tInCond) + Math.Log(humCond / 100);
                    double dewPointCond = bConst * alphaCond / (aConst - alphaCond);
                    result = surfaceTemp - dewPointCond;
                    return $"Температура точки росы: {dewPointCond:F1} °C\n" +
                           $"Температура поверхности: {surfaceTemp:F1} °C\n" +
                           $"Разница: {result:F1} °C\n" +
                           $"{(result > 0 ? "✅ Конденсат не выпадает" : "❌ Возможно выпадение конденсата")}";

                case "window_resistance":
                    int chambers = (int)GetValue(d, "chambers_count");
                    int glassUnits = (int)GetValue(d, "glass_units");
                    string profileTypeWin = GetStringValue(s, "profile_type");
                    if (chambers == 0) chambers = 2;
                    if (glassUnits == 0) glassUnits = 2;
                    result = 0.3 + chambers * 0.05 + glassUnits * 0.1;
                    if (profileTypeWin == "деревянный") result += 0.05;
                    if (profileTypeWin == "алюминиевый") result -= 0.05;
                    return $"Сопротивление теплопередаче окна: R_ок = {result:F2} м²·К/Вт\n" +
                           $"Количество камер: {chambers}\n" +
                           $"Стеклопакет: {glassUnits}-камерный\n" +
                           $"Профиль: {profileTypeWin}";

                case "window_condensation":
                    double tInWin = GetValue(d, "temp_indoor_win");
                    double humWin = GetValue(d, "humidity_win");
                    double winR = GetValue(d, "window_resistance_val");
                    double tOutWin = GetValue(d, "temp_outdoor_win");
                    if (tInWin == 0) tInWin = 20;
                    if (tOutWin == 0) tOutWin = -25;
                    if (winR == 0) winR = 0.5;
                    double aConstWin = 17.27;
                    double bConstWin = 237.7;
                    double alphaWin = aConstWin * tInWin / (bConstWin + tInWin) + Math.Log(humWin / 100);
                    double dewPointWin = bConstWin * alphaWin / (aConstWin - alphaWin);
                    double rInternalWin = 0.13;
                    double glassTemp = tInWin - rInternalWin * (tInWin - tOutWin) / winR;
                    result = glassTemp - dewPointWin;
                    return $"Температура стекла: {glassTemp:F1} °C\n" +
                           $"Температура точки росы: {dewPointWin:F1} °C\n" +
                           $"Разница: {result:F1} °C\n" +
                           $"{(result > 0 ? "✅ Конденсат на стекле не образуется" : "❌ Возможно запотевание окна")}";

                case "heat_loss_walls":
                    double area = GetValue(d, "area");
                    double r = GetValue(d, "r");
                    double tInHeat = GetValue(d, "indoor_temp");
                    double tOutHeat = GetValue(d, "outdoor_temp");
                    double heatingDays = GetValue(d, "heating_days");
                    if (tInHeat == 0) tInHeat = 20;
                    if (tOutHeat == 0) tOutHeat = -25;
                    if (heatingDays == 0) heatingDays = 220;
                    double deltaTHeat = tInHeat - tOutHeat;
                    double heatLoss = area * deltaTHeat / r;
                    double yearlyLoss = heatLoss * 24 * heatingDays / 1000000;
                    double costPerMWh = 3500;
                    double yearlyCost = yearlyLoss * costPerMWh;
                    result = heatLoss;
                    return $"Теплопотери: {heatLoss:F0} Вт ({heatLoss / 1000:F2} кВт)\n" +
                           $"Годовые теплопотери: {yearlyLoss:F1} МВт·ч\n" +
                           $"Потери тепла на 1 м²: {heatLoss / area:F1} Вт/м²\n" +
                           $"Ориентировочная стоимость отопления в год: {yearlyCost:F0} ₽";

                case "heat_loss_infiltration":
                    double roomVolume = GetValue(d, "room_volume");
                    double airExchange = GetValue(d, "air_exchange_rate");
                    double tInInf = GetValue(d, "temp_indoor_inf");
                    double tOutInf = GetValue(d, "temp_outdoor_inf");
                    if (airExchange == 0) airExchange = 0.5;
                    if (tInInf == 0) tInInf = 20;
                    if (tOutInf == 0) tOutInf = -25;
                    double deltaTInf = tInInf - tOutInf;
                    double heatLossInf = 0.28 * roomVolume * airExchange * deltaTInf;
                    result = heatLossInf;
                    return $"Теплопотери на инфильтрацию: {heatLossInf:F0} Вт\n" +
                           $"Объем помещения: {roomVolume} м³\n" +
                           $"Кратность воздухообмена: {airExchange} 1/ч\n" +
                           $"ΔT = {deltaTInf}°C";

                case "glazing_factor":
                    double windowsArea = GetValue(d, "total_windows_area");
                    double facadesArea = GetValue(d, "total_facade_area");
                    if (facadesArea == 0) facadesArea = 1;
                    result = windowsArea / facadesArea * 100;
                    return $"Коэффициент остекления: {result:F1}%\n" +
                           $"Площадь окон: {windowsArea} м²\n" +
                           $"Площадь фасадов: {facadesArea} м²\n" +
                           $"Нормативное значение для жилых зданий: не более 18%";

                case "thermal_characteristic":
                    double totalHeatLoss = GetValue(d, "total_heat_loss");
                    double buildingVol = GetValue(d, "building_volume");
                    double tempDeltaChar = GetValue(d, "temp_delta");
                    if (tempDeltaChar == 0) tempDeltaChar = 45;
                    result = totalHeatLoss / (buildingVol * tempDeltaChar);
                    double normValueChar = 0.28;
                    return $"Удельная теплозащитная характеристика: {result:F3} Вт/(м³·°C)\n" +
                           $"Нормативное значение: {normValueChar} Вт/(м³·°C)\n" +
                           $"{(result <= normValueChar ? "✅ Соответствует нормам" : "❌ Превышает норму")}";

                case "floor_resistance":
                    double floorThick = GetValue(d, "floor_thickness");
                    string floorMaterial = GetStringValue(s, "floor_material");
                    double floorLambda = GetLambda(floorMaterial);
                    double insulationThickFloor = GetValue(d, "insulation_thickness_floor");
                    double insulationLambdaFloor = GetLambda("Минераловатная плита");
                    double rFloor = floorThick / floorLambda;
                    if (insulationThickFloor > 0)
                        rFloor += insulationThickFloor / insulationLambdaFloor;
                    result = rFloor;
                    return $"Сопротивление теплопередаче пола: R_пол = {result:F3} м²·К/Вт\n" +
                           $"Нормативное значение для полов: 2.0-2.5 м²·К/Вт";

                case "basement_resistance":
                    double floorThickBase = GetValue(d, "floor_thickness_base");
                    string floorMaterialBase = GetStringValue(s, "floor_material_base");
                    double floorLambdaBase = GetLambda(floorMaterialBase);
                    double insulationThickBase = GetValue(d, "insulation_thickness_base");
                    double basementTemp = GetValue(d, "basement_temp");
                    if (basementTemp == 0) basementTemp = 5;
                    double rBase = floorThickBase / floorLambdaBase;
                    if (insulationThickBase > 0)
                        rBase += insulationThickBase / GetLambda("Минераловатная плита");
                    result = rBase;
                    return $"Сопротивление теплопередаче перекрытия над подвалом: R = {result:F3} м²·К/Вт\n" +
                           $"Температура в подвале: {basementTemp}°C";

                case "reduced_resistance":
                    double winAreaRed = GetValue(d, "window_area_red");
                    double wallAreaRed = GetValue(d, "wall_area_red");
                    double winRRed = GetValue(d, "window_r");
                    double wallRRed = GetValue(d, "wall_r");
                    double totalArea = winAreaRed + wallAreaRed;
                    if (totalArea == 0) totalArea = 1;
                    result = totalArea / (winAreaRed / winRRed + wallAreaRed / wallRRed);
                    return $"Приведенное сопротивление теплопередаче: R_пр = {result:F3} м²·К/Вт\n" +
                           $"Площадь окна: {winAreaRed} м² (R={winRRed})\n" +
                           $"Площадь стены: {wallAreaRed} м² (R={wallRRed})";

                case "thermal_bridge":
                    double wallRBridge = GetValue(d, "wall_r_bridge");
                    double bridgeLength = GetValue(d, "bridge_length");
                    double bridgeCoeff = GetValue(d, "bridge_coefficient");
                    if (bridgeCoeff == 0) bridgeCoeff = 0.1;
                    double additionalLoss = bridgeCoeff * bridgeLength;
                    double reducedR = 1 / (1 / wallRBridge + additionalLoss);
                    result = reducedR;
                    return $"Сопротивление с учетом мостиков холода: R = {result:F3} м²·К/Вт\n" +
                           $"Потери через мостики: {additionalLoss:F2} Вт/°C\n" +
                           $"Длина мостиков: {bridgeLength} м\n" +
                           $"Линейный коэффициент: {bridgeCoeff} Вт/(м·°C)";
            }

            return "Расчет не найден";
        }

        private double GetLambda(string material)
        {
            switch (material)
            {
                case "кирпич керамический": return 0.56;
                case "кирпич силикатный": return 0.70;
                case "бетон тяжелый": return 1.28;
                case "бетон легкий": return 0.50;
                case "газобетон d500": return 0.12;
                case "газобетон d400": return 0.10;
                case "дерево сосна": return 0.14;
                case "дерево дуб": return 0.19;
                case "минераловатная плита": return 0.045;
                case "пенополистирол": return 0.041;
                case "экструдированный пенополистирол": return 0.032;
                case "пенополиуретан": return 0.028;
                case "базальтовая вата": return 0.040;
                case "штукатурка цементная": return 0.76;
                case "гипсокартон": return 0.22;
                case "керамзитобетон": return 0.47;
                case "железобетон": return 1.92;
                case "стекловата": return 0.045;
                default: return 0.045;
            }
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