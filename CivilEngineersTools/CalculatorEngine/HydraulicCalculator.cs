using System;
using System.Collections.Generic;
using System.Windows.Controls;

namespace CivilEngineersTools.CalculatorEngine
{
    public class HydraulicCalculator : BaseCalculator
    {
        private string _calculationId;

        public HydraulicCalculator(string calculationId)
        {
            _calculationId = calculationId;
            SetTitle();
        }

        private void SetTitle()
        {
            switch (_calculationId)
            {
                case "water_flow_second": Title = "Секундный расход воды"; break;
                case "water_flow_day": Title = "Суточный расход воды"; break;
                case "pressure_loss": Title = "Потеря напора в трубе по длине"; break;
                case "local_loss": Title = "Местные потери напора"; break;
                case "required_head": Title = "Требуемый напор на вводе"; break;
                case "pump_selection": Title = "Подбор насоса по расходу и напору"; break;
                case "heating_power": Title = "Тепловая мощность системы отопления"; break;
                case "coolant_flow": Title = "Расход теплоносителя"; break;
                case "pipe_diameter": Title = "Диаметр трубы по расходу и скорости"; break;
                case "radiator_sections": Title = "Количество секций радиатора"; break;
                case "heating_hydraulic": Title = "Гидравлический расчет системы отопления"; break;
                case "sewer_diameter": Title = "Диаметр трубы канализации"; break;
                case "sewer_slope": Title = "Уклон трубы канализации"; break;
                case "sewer_fill": Title = "Наполнение трубы канализации"; break;
                case "sewer_capacity": Title = "Пропускная способность трубы"; break;
                case "septic_volume": Title = "Объем септика"; break;
                case "rain_flow": Title = "Расход дождевых вод"; break;
                case "drain_diameter": Title = "Диаметр дренажной трубы"; break;
                case "drain_depth": Title = "Глубина заложения дренажа"; break;
                case "drain_spacing": Title = "Расстояние между дренами"; break;
                default: Title = "Гидравлический расчет"; break;
            }
        }

        public override void LoadInputs(StackPanel panel, Dictionary<string, TextBox> inputs, Dictionary<string, ComboBox> comboBoxes)
        {
            switch (_calculationId)
            {
                case "water_flow_second":
                    AddInput(panel, inputs, "devices_count", "Количество водоразборных приборов:");
                    AddInput(panel, inputs, "probability", "Вероятность одновременной работы (0.005-0.05):");
                    AddComboBox(panel, comboBoxes, "building_type_flow", "Тип здания:", new[] { "Жилой дом", "Офис", "Производство" });
                    break;

                case "water_flow_day":
                    AddInput(panel, inputs, "people_count_day", "Количество человек:");
                    AddInput(panel, inputs, "water_rate", "Норма водопотребления (л/чел·сут):");
                    AddComboBox(panel, comboBoxes, "water_type", "Тип водоснабжения:", new[] { "Холодное", "Горячее", "Холодное+Горячее" });
                    break;

                case "pressure_loss":
                    AddInput(panel, inputs, "length", "Длина трубы (м):");
                    AddInput(panel, inputs, "diameter", "Диаметр трубы (мм):");
                    AddInput(panel, inputs, "flow", "Расход (л/с):");
                    AddComboBox(panel, comboBoxes, "pipe_material", "Материал трубы:", new[] { "Сталь", "Чугун", "Полипропилен", "Металлопластик", "Медь" });
                    break;

                case "local_loss":
                    AddInput(panel, inputs, "velocity", "Скорость потока (м/с):");
                    AddInput(panel, inputs, "local_losses_sum", "Сумма коэффициентов местных сопротивлений:");
                    AddComboBox(panel, comboBoxes, "fitting_type", "Тип арматуры:", new[] { "Поворот 90°", "Тройник", "Задвижка", "Клапан", "Обратный клапан", "Фильтр" });
                    AddInput(panel, inputs, "fittings_count", "Количество:");
                    break;

                case "required_head":
                    AddInput(panel, inputs, "building_height_head", "Высота здания (м):");
                    AddInput(panel, inputs, "floor_count", "Количество этажей:");
                    AddInput(panel, inputs, "device_height", "Высота установки прибора (м):");
                    AddInput(panel, inputs, "free_head", "Свободный напор у прибора (м):");
                    AddInput(panel, inputs, "total_loss", "Суммарные потери напора (м):");
                    break;

                case "pump_selection":
                    AddInput(panel, inputs, "required_flow", "Требуемый расход (м³/ч):");
                    AddInput(panel, inputs, "required_pressure", "Требуемый напор (м):");
                    AddInput(panel, inputs, "pipe_length_pump", "Длина трубопровода (м):");
                    AddComboBox(panel, comboBoxes, "pump_type", "Тип насоса:", new[] { "Центробежный", "Погружной", "Повысительный" });
                    break;

                case "heating_power":
                    AddInput(panel, inputs, "building_volume_heat", "Объем здания (м³):");
                    AddInput(panel, inputs, "temp_indoor_heat", "Температура внутри (°C):");
                    AddInput(panel, inputs, "temp_outdoor_heat", "Температура снаружи (°C):");
                    AddInput(panel, inputs, "heat_loss_coeff", "Коэффициент теплопотерь (0.3-1.0):");
                    AddInput(panel, inputs, "building_area_heat", "Площадь здания (м²):");
                    break;

                case "coolant_flow":
                    AddInput(panel, inputs, "power_coolant", "Тепловая мощность (кВт):");
                    AddInput(panel, inputs, "temp_supply", "Температура подачи (°C):");
                    AddInput(panel, inputs, "temp_return", "Температура обратки (°C):");
                    break;

                case "pipe_diameter":
                    AddInput(panel, inputs, "flow_diam", "Расход (л/с):");
                    AddInput(panel, inputs, "velocity_rec", "Рекомендуемая скорость (м/с):");
                    AddComboBox(panel, comboBoxes, "pipe_type_diam", "Тип системы:", new[] { "Водоснабжение", "Отопление", "Канализация" });
                    break;

                case "radiator_sections":
                    AddInput(panel, inputs, "room_area_rad", "Площадь помещения (м²):");
                    AddInput(panel, inputs, "section_power", "Мощность секции (Вт):");
                    AddInput(panel, inputs, "room_height_rad", "Высота помещения (м):");
                    AddInput(panel, inputs, "window_count_rad", "Количество окон:");
                    AddInput(panel, inputs, "outer_walls_rad", "Количество наружных стен:");
                    AddComboBox(panel, comboBoxes, "room_type_rad", "Тип помещения:", new[] { "Угловое", "Рядовое", "Торцевое" });
                    break;

                case "heating_hydraulic":
                    AddInput(panel, inputs, "coolant_flow_rate", "Расход теплоносителя (кг/с):");
                    AddInput(panel, inputs, "pipe_length_hydr", "Длина участка (м):");
                    AddInput(panel, inputs, "pipe_diameter_hydr", "Диаметр трубы (мм):");
                    AddInput(panel, inputs, "local_coeff_sum", "Сумма КМС на участке:");
                    break;

                case "sewer_diameter":
                    AddInput(panel, inputs, "waste_flow", "Расход сточных вод (л/с):");
                    AddComboBox(panel, comboBoxes, "sewer_type", "Тип канализации:", new[] { "Бытовая", "Ливневая", "Производственная" });
                    break;

                case "sewer_slope":
                    AddInput(panel, inputs, "pipe_diameter_slope", "Диаметр трубы (мм):");
                    AddComboBox(panel, comboBoxes, "pipe_material_slope", "Материал трубы:", new[] { "Чугун", "Пластик", "Керамика" });
                    break;

                case "sewer_fill":
                    AddInput(panel, inputs, "pipe_diameter_fill", "Диаметр трубы (мм):");
                    AddInput(panel, inputs, "water_height", "Высота слоя воды (мм):");
                    break;

                case "sewer_capacity":
                    AddInput(panel, inputs, "pipe_diameter_cap", "Диаметр трубы (мм):");
                    AddInput(panel, inputs, "slope_cap", "Уклон трубы:");
                    AddInput(panel, inputs, "fill_factor", "Коэффициент наполнения:");
                    break;

                case "septic_volume":
                    AddInput(panel, inputs, "people_count_sep", "Количество человек:");
                    AddInput(panel, inputs, "water_consumption_sep", "Расход воды на человека (л/сут):");
                    AddInput(panel, inputs, "settling_days", "Время отстаивания (сутки):");
                    AddComboBox(panel, comboBoxes, "septic_type", "Тип септика:", new[] { "Накопительный", "Переливной", "С биологической очисткой" });
                    break;

                case "rain_flow":
                    AddInput(panel, inputs, "area_rain", "Площадь водосбора (м²):");
                    AddInput(panel, inputs, "intensity", "Интенсивность осадков (л/с·га):");
                    AddInput(panel, inputs, "runoff_coeff", "Коэффициент стока (0.5-0.95):");
                    AddComboBox(panel, comboBoxes, "roof_type_rain", "Тип кровли:", new[] { "Плоская", "Скатная", "Мягкая" });
                    break;

                case "drain_diameter":
                    AddInput(panel, inputs, "drain_flow", "Расход дренажных вод (л/с):");
                    AddInput(panel, inputs, "drain_slope", "Уклон дренажной трубы:");
                    break;

                case "drain_depth":
                    AddInput(panel, inputs, "frost_depth_drain", "Глубина промерзания (м):");
                    AddInput(panel, inputs, "groundwater_level", "Уровень грунтовых вод (м):");
                    AddInput(panel, inputs, "protection_layer", "Защитный слой (0.3-0.5 м):");
                    break;

                case "drain_spacing":
                    AddInput(panel, inputs, "drain_depth_spacing", "Глубина заложения дрен (м):");
                    AddInput(panel, inputs, "soil_filter_coeff", "Коэффициент фильтрации грунта (м/сут):");
                    AddInput(panel, inputs, "excess_water", "Избыток воды (мм/сут):");
                    break;
            }
        }

        public override string Calculate(Dictionary<string, double> d, Dictionary<string, string> s)
        {
            double result = 0;

            switch (_calculationId)
            {
                case "water_flow_second":
                    int devicesCount = (int)GetValue(d, "devices_count");
                    double probability = GetValue(d, "probability");
                    if (probability == 0) probability = 0.01;
                    if (devicesCount == 0) devicesCount = 10;
                    double alpha = 0.2;
                    double total = devicesCount * probability;
                    if (total > 0) alpha = 0.2 + 0.3 * Math.Sqrt(total);
                    result = 0.2 * alpha * Math.Sqrt(devicesCount);
                    return $"Секундный расход воды: {result:F3} л/с ({result * 3.6:F2} м³/ч)\n" +
                           $"Количество приборов: {devicesCount}\n" +
                           $"Вероятность: {probability:F3}\n" +
                           $"Коэффициент α: {alpha:F2}\n" +
                           $"Рекомендуемый диаметр ввода: {Math.Ceiling(Math.Sqrt(result / 1.5) * 100) / 10:F1} мм";

                case "water_flow_day":
                    int peopleCount = (int)GetValue(d, "people_count_day");
                    double waterRate = GetValue(d, "water_rate");
                    string waterType = GetStringValue(s, "water_type");
                    if (waterRate == 0) waterRate = 200;
                    if (peopleCount == 0) peopleCount = 3;
                    result = peopleCount * waterRate / 1000;
                    if (waterType == "холодное+горячее") result *= 1.5;
                    return $"Суточный расход воды: {result:F2} м³/сут\n" +
                           $"Количество человек: {peopleCount}\n" +
                           $"Норма водопотребления: {waterRate} л/чел·сут\n" +
                           $"Тип водоснабжения: {waterType}\n" +
                           $"Месячный расход: {result * 30:F1} м³/мес\n" +
                           $"Годовой расход: {result * 365:F1} м³/год";

                case "pressure_loss":
                    double length = GetValue(d, "length");
                    double diameter = GetValue(d, "diameter") / 1000;
                    double flowRate = GetValue(d, "flow") / 1000;
                    string pipeMaterial = GetStringValue(s, "pipe_material");
                    double velocity = (4 * flowRate) / (Math.PI * diameter * diameter);
                    double lambda = 0.02;
                    double roughness = 0.002;
                    if (pipeMaterial == "сталь") roughness = 0.002;
                    else if (pipeMaterial == "чугун") roughness = 0.0025;
                    else if (pipeMaterial == "полипропилен") roughness = 0.00001;
                    else if (pipeMaterial == "металлопластик") roughness = 0.00001;
                    else if (pipeMaterial == "медь") roughness = 0.0005;
                    double reynolds = velocity * diameter / 1e-6;
                    if (reynolds < 2000) lambda = 64 / reynolds;
                    else if (reynolds < 100000) lambda = 0.3164 / Math.Pow(reynolds, 0.25);
                    else lambda = 0.11 * Math.Pow(roughness / diameter, 0.25);
                    result = lambda * (length / diameter) * (velocity * velocity / (2 * 9.81));
                    return $"Потеря напора по длине: h_l = {result:F2} м\n" +
                           $"Скорость потока: {velocity:F2} м/с\n" +
                           $"Число Рейнольдса: {reynolds:F0} ({(reynolds < 2000 ? "ламинарный" : "турбулентный")})\n" +
                           $"Коэффициент гидравлического трения: λ = {lambda:F4}\n" +
                           $"Длина: {length} м, Диаметр: {diameter * 1000:F0} мм\n" +
                           $"Материал: {pipeMaterial}";

                case "local_loss":
                    double velocityLocal = GetValue(d, "velocity");
                    double localSum = GetValue(d, "local_losses_sum");
                    string fittingType = GetStringValue(s, "fitting_type");
                    int fittingsCount = (int)GetValue(d, "fittings_count");
                    if (fittingsCount == 0) fittingsCount = 1;
                    double zeta = 0;
                    if (fittingType == "поворот 90°") zeta = 1.1;
                    else if (fittingType == "тройник") zeta = 1.5;
                    else if (fittingType == "задвижка") zeta = 0.5;
                    else if (fittingType == "клапан") zeta = 4.0;
                    else if (fittingType == "обратный клапан") zeta = 2.5;
                    else if (fittingType == "фильтр") zeta = 3.0;
                    if (localSum == 0) localSum = zeta * fittingsCount;
                    result = localSum * (velocityLocal * velocityLocal) / (2 * 9.81);
                    return $"Местные потери напора: h_м = {result:F2} м\n" +
                           $"Сумма КМС: Σζ = {localSum:F1}\n" +
                           $"Скорость потока: {velocityLocal:F2} м/с\n" +
                           $"Тип арматуры: {fittingType} (ζ={zeta})\n" +
                           $"Количество: {fittingsCount} шт.";

                case "required_head":
                    double buildingHeight = GetValue(d, "building_height_head");
                    int floorCount = (int)GetValue(d, "floor_count");
                    double deviceHeight = GetValue(d, "device_height");
                    double freeHead = GetValue(d, "free_head");
                    double totalLoss = GetValue(d, "total_loss");
                    if (freeHead == 0) freeHead = 3;
                    double geometricHeight = buildingHeight + (floorCount > 0 ? (floorCount - 1) * 3 : 0) + deviceHeight;
                    result = geometricHeight + totalLoss + freeHead;
                    return $"Требуемый напор на вводе: H_тр = {result:F1} м\n" +
                           $"Геометрическая высота: {geometricHeight:F1} м\n" +
                           $"Потери напора: {totalLoss:F1} м\n" +
                           $"Свободный напор: {freeHead} м\n" +
                           $"Количество этажей: {floorCount}";

                case "pump_selection":
                    double requiredFlow = GetValue(d, "required_flow");
                    double requiredPressure = GetValue(d, "required_pressure");
                    double pipeLengthPump = GetValue(d, "pipe_length_pump");
                    string pumpType = GetStringValue(s, "pump_type");
                    if (pipeLengthPump > 0) requiredPressure += pipeLengthPump * 0.05;
                    double safetyFactorFlow = 1.1;
                    double safetyFactorPressure = 1.15;
                    result = requiredFlow * safetyFactorFlow;
                    double pumpHead = requiredPressure * safetyFactorPressure;
                    double pumpPower = result * pumpHead * 9.81 / (3600 * 0.6);
                    return $"РЕКОМЕНДУЕМЫЕ ПАРАМЕТРЫ НАСОСА:\n" +
                           $"Производительность: {Math.Ceiling(result)} м³/ч\n" +
                           $"Напор: {Math.Ceiling(pumpHead)} м\n" +
                           $"Расчетная мощность: {pumpPower:F1} кВт\n" +
                           $"Тип насоса: {pumpType}\n" +
                           $"Расход: {requiredFlow} м³/ч, Напор: {requiredPressure} м\n" +
                           $"Рекомендуемый диаметр патрубков: 25-32 мм";

                case "heating_power":
                    double volumeHeat = GetValue(d, "building_volume_heat");
                    double tInHeat = GetValue(d, "temp_indoor_heat");
                    double tOutHeat = GetValue(d, "temp_outdoor_heat");
                    double heatLossCoeffCalc = GetValue(d, "heat_loss_coeff");
                    double buildingAreaHeat = GetValue(d, "building_area_heat");
                    if (heatLossCoeffCalc == 0) heatLossCoeffCalc = 0.5;
                    if (tInHeat == 0) tInHeat = 20;
                    if (tOutHeat == 0) tOutHeat = -25;
                    double deltaTHeatCalc = tInHeat - tOutHeat;
                    double powerByVolume = volumeHeat * deltaTHeatCalc * heatLossCoeffCalc;
                    double powerByArea = buildingAreaHeat * 80;
                    result = Math.Max(powerByVolume, powerByArea);
                    double boilerPowerCalc = Math.Ceiling(result / 1000) * 1000;
                    return $"Тепловая мощность системы: Q = {result:F0} Вт ({result / 1000:F1} кВт)\n" +
                           $"Объем здания: {volumeHeat} м³\n" +
                           $"Площадь здания: {buildingAreaHeat} м²\n" +
                           $"ΔT = {deltaTHeatCalc}°C\n" +
                           $"Рекомендуемая мощность котла: {boilerPowerCalc / 1000:F0} кВт\n" +
                           $"Расход газа (при КПД 92%): {boilerPowerCalc * 0.105 / 1000:F2} м³/ч\n" +
                           $"Расход электроэнергии: {result / 1000 * 0.3:F1} кВт·ч (тепловой насос)";

                case "coolant_flow":
                    double powerCoolant = GetValue(d, "power_coolant");
                    double tSupply = GetValue(d, "temp_supply");
                    double tReturn = GetValue(d, "temp_return");
                    if (tSupply == 0) tSupply = 75;
                    if (tReturn == 0) tReturn = 65;
                    double deltaT = tSupply - tReturn;
                    result = powerCoolant / (4.187 * deltaT);
                    return $"Расход теплоносителя: G = {result:F3} кг/с ({result * 3.6:F2} м³/ч)\n" +
                           $"Тепловая мощность: {powerCoolant} кВт\n" +
                           $"ΔT = {deltaT}°C (подача {tSupply}°C, обратка {tReturn}°C)\n" +
                           $"Рекомендуемый диаметр трубы: {Math.Ceiling(Math.Sqrt(result * 4 / (Math.PI * 0.8)) * 100) / 10:F0} мм";

                case "pipe_diameter":
                    double flowDiam = GetValue(d, "flow_diam");
                    double velocityRecPipe = GetValue(d, "velocity_rec");
                    string pipeTypeDiamCalc = GetStringValue(s, "pipe_type_diam");
                    if (velocityRecPipe == 0)
                    {
                        if (pipeTypeDiamCalc == "водоснабжение") velocityRecPipe = 1.2;
                        else if (pipeTypeDiamCalc == "отопление") velocityRecPipe = 0.8;
                        else velocityRecPipe = 0.7;
                    }
                    double flowM3 = flowDiam / 1000;
                    double requiredAreaPipe = flowM3 / velocityRecPipe;
                    result = Math.Sqrt(4 * requiredAreaPipe / Math.PI) * 1000;
                    double standardDiams = 15;
                    if (result <= 15) standardDiams = 15;
                    else if (result <= 20) standardDiams = 20;
                    else if (result <= 25) standardDiams = 25;
                    else if (result <= 32) standardDiams = 32;
                    else if (result <= 40) standardDiams = 40;
                    else if (result <= 50) standardDiams = 50;
                    else if (result <= 65) standardDiams = 65;
                    else if (result <= 80) standardDiams = 80;
                    else standardDiams = Math.Ceiling(result / 10) * 10;
                    return $"Расчетный диаметр трубы: d = {result:F1} мм\n" +
                           $"Рекомендуемый стандартный диаметр: DN{standardDiams} мм\n" +
                           $"Расход: {flowDiam} л/с\n" +
                           $"Скорость: {velocityRecPipe:F1} м/с\n" +
                           $"Тип системы: {pipeTypeDiamCalc}";

                case "radiator_sections":
                    double roomAreaRad = GetValue(d, "room_area_rad");
                    double sectionPowerVal = GetValue(d, "section_power");
                    double roomHeightRad = GetValue(d, "room_height_rad");
                    double windowCountRad = GetValue(d, "window_count_rad");
                    double outerWallsRad = GetValue(d, "outer_walls_rad");
                    string roomTypeRad = GetStringValue(s, "room_type_rad");
                    if (sectionPowerVal == 0) sectionPowerVal = 180;
                    if (roomHeightRad == 0) roomHeightRad = 2.7;
                    double baseHeatRad = roomAreaRad * roomHeightRad * 40;
                    double windowAddRad = windowCountRad * 100;
                    double wallsAddRad = (outerWallsRad - 1) * 50;
                    double cornerAddRad = roomTypeRad == "угловое" ? 0.1 : (roomTypeRad == "торцевое" ? 0.05 : 0);
                    double totalHeatRad = (baseHeatRad + windowAddRad + wallsAddRad) * (1 + cornerAddRad);
                    result = Math.Ceiling(totalHeatRad / sectionPowerVal);
                    return $"Требуется секций радиатора: {result}\n" +
                           $"Теплопотребность: {totalHeatRad:F0} Вт\n" +
                           $"Площадь: {roomAreaRad} м², Высота: {roomHeightRad} м\n" +
                           $"Мощность секции: {sectionPowerVal} Вт\n" +
                           $"Окна: {windowCountRad}, Наружные стены: {outerWallsRad}\n" +
                           $"Рекомендуется установить: {Math.Min(12, result)} секций\n" +
                           $"{(result > 12 ? "⚠️ Рекомендуется установить два радиатора" : "")}";

                case "sewer_diameter":
                    double wasteFlow = GetValue(d, "waste_flow");
                    string sewerType = GetStringValue(s, "sewer_type");
                    double recommendedDiam = 50;
                    if (sewerType == "бытовая")
                    {
                        if (wasteFlow <= 0.5) recommendedDiam = 50;
                        else if (wasteFlow <= 1) recommendedDiam = 100;
                        else recommendedDiam = 150;
                    }
                    else if (sewerType == "ливневая")
                    {
                        if (wasteFlow <= 1) recommendedDiam = 100;
                        else if (wasteFlow <= 3) recommendedDiam = 150;
                        else recommendedDiam = 200;
                    }
                    else
                    {
                        recommendedDiam = 150;
                    }
                    result = recommendedDiam;
                    return $"Рекомендуемый диаметр трубы: {result} мм\n" +
                           $"Расход сточных вод: {wasteFlow:F2} л/с\n" +
                           $"Тип канализации: {sewerType}\n" +
                           $"Минимальный уклон: 1/{result}";

                case "sewer_slope":
                    double pipeDiameterSlope = GetValue(d, "pipe_diameter_slope");
                    if (pipeDiameterSlope == 0) pipeDiameterSlope = 100;
                    double minSlope = 1.0 / pipeDiameterSlope;
                    result = minSlope;
                    double recommendedSlope = Math.Max(minSlope, 0.02);
                    return $"Минимальный уклон трубы: i_min = 1/{pipeDiameterSlope:F0} = {minSlope:F3}\n" +
                           $"Рекомендуемый уклон: {recommendedSlope:F3} ({recommendedSlope * 1000:F1}‰)\n" +
                           $"Диаметр трубы: {pipeDiameterSlope:F0} мм";

                case "sewer_fill":
                    double pipeDiameterFill = GetValue(d, "pipe_diameter_fill");
                    double waterHeightVal = GetValue(d, "water_height");
                    if (pipeDiameterFill == 0) pipeDiameterFill = 100;
                    result = waterHeightVal / pipeDiameterFill;
                    return $"Наполнение трубы: h/D = {result:F2} ({(result * 100):F0}%)\n" +
                           $"Высота слоя воды: {waterHeightVal} мм\n" +
                           $"Диаметр трубы: {pipeDiameterFill:F0} мм\n" +
                           $"Нормативное значение: не более 0.6 для самотечной канализации\n" +
                           $"{(result <= 0.6 ? "✅ Условие выполнено" : "❌ Требуется увеличение диаметра")}";

                case "sewer_capacity":
                    double pipeDiameterCap = GetValue(d, "pipe_diameter_cap") / 1000;
                    double slopeCap = GetValue(d, "slope_cap");
                    double fillFactor = GetValue(d, "fill_factor");
                    if (slopeCap == 0) slopeCap = 0.02;
                    if (fillFactor == 0) fillFactor = 0.5;
                    double areaPipe = Math.PI * Math.Pow(pipeDiameterCap, 2) / 4;
                    double hydraulicRadius = pipeDiameterCap / 4;
                    double velocityCap = (1 / 0.013) * Math.Pow(hydraulicRadius, 2.0 / 3.0) * Math.Sqrt(slopeCap);
                    result = velocityCap * areaPipe * fillFactor * 1000;
                    return $"Пропускная способность трубы: Q = {result:F2} л/с\n" +
                           $"Диаметр: {pipeDiameterCap * 1000:F0} мм\n" +
                           $"Скорость потока: {velocityCap:F2} м/с\n" +
                           $"Уклон: {slopeCap:F3}\n" +
                           $"Наполнение: {fillFactor}";

                case "septic_volume":
                    int peopleCountSep = (int)GetValue(d, "people_count_sep");
                    double waterConsSep = GetValue(d, "water_consumption_sep");
                    double settlingDaysSep = GetValue(d, "settling_days");
                    string septicTypeVal = GetStringValue(s, "septic_type");
                    if (peopleCountSep == 0) peopleCountSep = 3;
                    if (waterConsSep == 0) waterConsSep = 200;
                    if (settlingDaysSep == 0) settlingDaysSep = 3;
                    double dailyFlowSep = peopleCountSep * waterConsSep;
                    double volumeSep = dailyFlowSep * settlingDaysSep / 1000;
                    double reserveFactorSep = septicTypeVal == "накопительный" ? 1.5 : 1.2;
                    result = volumeSep * reserveFactorSep;
                    return $"Объем септика: V = {result:F1} м³\n" +
                           $"Количество человек: {peopleCountSep}\n" +
                           $"Суточный расход: {dailyFlowSep} л/сут\n" +
                           $"Время отстаивания: {settlingDaysSep} сут\n" +
                           $"Тип септика: {septicTypeVal}\n" +
                           $"Рекомендуемый септик: {Math.Ceiling(result)} м³\n" +
                           $"Размеры (глубина 2м): {Math.Sqrt(Math.Ceiling(result) / 2):F1} x {Math.Sqrt(Math.Ceiling(result) / 2):F1} м";

                case "rain_flow":
                    double areaRainCalc = GetValue(d, "area_rain");
                    double intensityRain = GetValue(d, "intensity");
                    double runoffCoeffRain = GetValue(d, "runoff_coeff");
                    string roofTypeRainCalc = GetStringValue(s, "roof_type_rain");
                    if (runoffCoeffRain == 0)
                    {
                        if (roofTypeRainCalc == "плоская") runoffCoeffRain = 0.85;
                        else if (roofTypeRainCalc == "скатная") runoffCoeffRain = 0.9;
                        else runoffCoeffRain = 0.8;
                    }
                    if (intensityRain == 0) intensityRain = 80;
                    result = areaRainCalc * intensityRain * runoffCoeffRain / 10000;
                    double pipeDiamRainCalc = Math.Sqrt(result / 1.5) * 100;
                    return $"Расход дождевых вод: Q_лив = {result:F2} л/с ({result * 3.6:F1} м³/ч)\n" +
                           $"Площадь водосбора: {areaRainCalc} м²\n" +
                           $"Интенсивность осадков: {intensityRain} л/с·га\n" +
                           $"Коэффициент стока: {runoffCoeffRain:F2}\n" +
                           $"Тип кровли: {roofTypeRainCalc}\n" +
                           $"Рекомендуемый диаметр ливневой трубы: {Math.Ceiling(pipeDiamRainCalc / 10) * 10:F0} мм";

                case "drain_diameter":
                    double drainFlow = GetValue(d, "drain_flow");
                    double drainSlope = GetValue(d, "drain_slope");
                    if (drainSlope == 0) drainSlope = 0.005;
                    double drainDiamCalc = Math.Pow(drainFlow / (0.5 * Math.Sqrt(drainSlope)), 0.375) * 1000;
                    result = Math.Ceiling(drainDiamCalc / 10) * 10;
                    return $"Рекомендуемый диаметр дренажной трубы: {result} мм\n" +
                           $"Расход: {drainFlow} л/с\n" +
                           $"Уклон: {drainSlope:F3}";

                case "drain_depth":
                    double frostDepthDrain = GetValue(d, "frost_depth_drain");
                    double groundwaterLevelDrain = GetValue(d, "groundwater_level");
                    double protectionLayerDrain = GetValue(d, "protection_layer");
                    if (protectionLayerDrain == 0) protectionLayerDrain = 0.5;
                    result = frostDepthDrain + protectionLayerDrain;
                    if (groundwaterLevelDrain > 0 && groundwaterLevelDrain < result)
                        result = groundwaterLevelDrain - 0.5;
                    return $"Рекомендуемая глубина заложения дренажа: {result:F2} м\n" +
                           $"Глубина промерзания: {frostDepthDrain} м\n" +
                           $"Уровень грунтовых вод: {groundwaterLevelDrain} м\n" +
                           $"Защитный слой: {protectionLayerDrain} м";

                case "drain_spacing":
                    double drainDepthSpacing = GetValue(d, "drain_depth_spacing");
                    double filterCoeff = GetValue(d, "soil_filter_coeff");
                    double excessWaterVal = GetValue(d, "excess_water");
                    if (filterCoeff == 0) filterCoeff = 0.5;
                    if (excessWaterVal == 0) excessWaterVal = 5;
                    result = Math.Sqrt(8 * filterCoeff * drainDepthSpacing / excessWaterVal);
                    return $"Рекомендуемое расстояние между дренами: {result:F1} м\n" +
                           $"Глубина заложения: {drainDepthSpacing} м\n" +
                           $"Коэффициент фильтрации: {filterCoeff} м/сут\n" +
                           $"Избыток воды: {excessWaterVal} мм/сут";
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