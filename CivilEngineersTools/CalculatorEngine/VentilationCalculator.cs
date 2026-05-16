using System;
using System.Collections.Generic;
using System.Windows.Controls;

namespace CivilEngineersTools.CalculatorEngine
{
    public class VentilationCalculator : BaseCalculator
    {
        private string _calculationId;

        public VentilationCalculator(string calculationId)
        {
            _calculationId = calculationId;
            SetTitle();
        }

        private void SetTitle()
        {
            switch (_calculationId)
            {
                case "air_exchange_rate": Title = "Кратность воздухообмена"; break;
                case "air_flow": Title = "Расход воздуха на приток/вытяжку"; break;
                case "duct_section": Title = "Сечение воздуховода"; break;
                case "air_speed": Title = "Скорость воздуха в воздуховоде"; break;
                case "pressure_loss_duct": Title = "Потери давления в воздуховоде"; break;
                case "fan_selection": Title = "Подбор вентилятора"; break;
                case "cooling_load": Title = "Теплопоступления от солнечной радиации"; break;
                case "internal_gains": Title = "Теплопоступления от людей и оборудования"; break;
                case "cooling_capacity": Title = "Холодопроизводительность кондиционера"; break;
                case "silencer_loss": Title = "Потеря давления в глушителе шума"; break;
                case "filter_loss": Title = "Потеря давления в фильтре"; break;
                case "equivalent_diameter": Title = "Эквивалентный диаметр воздуховода"; break;
                default: Title = "Вентиляционный расчет"; break;
            }
        }

        public override void LoadInputs(StackPanel panel, Dictionary<string, TextBox> inputs, Dictionary<string, ComboBox> comboBoxes)
        {
            switch (_calculationId)
            {
                case "air_exchange_rate":
                    AddInput(panel, inputs, "room_volume", "Объем помещения (м³):");
                    AddComboBox(panel, comboBoxes, "room_type", "Тип помещения:", new[] {
                        "Жилая комната", "Кухня", "Ванная", "Туалет",
                        "Офис", "Склад", "Производство", "Спальня", "Гостиная" });
                    AddInput(panel, inputs, "people_count", "Количество человек:");
                    break;

                case "air_flow":
                    AddInput(panel, inputs, "room_volume_flow", "Объем помещения (м³):");
                    AddInput(panel, inputs, "air_exchange_rate_flow", "Кратность воздухообмена:");
                    AddInput(panel, inputs, "people_count_flow", "Количество человек:");
                    AddInput(panel, inputs, "norm_per_person", "Норма на человека (м³/ч):");
                    break;

                case "duct_section":
                    AddInput(panel, inputs, "air_flow_duct", "Расход воздуха (м³/ч):");
                    AddInput(panel, inputs, "velocity_duct", "Скорость воздуха (м/с):");
                    AddComboBox(panel, comboBoxes, "duct_type", "Тип воздуховода:", new[] {
                        "Круглый", "Прямоугольный" });
                    AddInput(panel, inputs, "height_ratio", "Соотношение сторон (для прямоугольного, h/w):");
                    break;

                case "air_speed":
                    AddInput(panel, inputs, "air_flow_speed", "Расход воздуха (м³/ч):");
                    AddInput(panel, inputs, "duct_area", "Площадь сечения воздуховода (м²):");
                    break;

                case "pressure_loss_duct":
                    AddInput(panel, inputs, "air_flow_loss", "Расход воздуха (м³/ч):");
                    AddInput(panel, inputs, "duct_length", "Длина воздуховода (м):");
                    AddInput(panel, inputs, "duct_diameter", "Диаметр воздуховода (мм):");
                    AddInput(panel, inputs, "local_resistance_sum", "Сумма коэффициентов местных сопротивлений:");
                    break;

                case "fan_selection":
                    AddInput(panel, inputs, "air_flow_fan", "Расход воздуха (м³/ч):");
                    AddInput(panel, inputs, "pressure_loss_fan", "Потери давления (Па):");
                    AddInput(panel, inputs, "duct_length_fan", "Длина воздуховода (м):");
                    AddComboBox(panel, comboBoxes, "room_type_fan", "Тип помещения:", new[] {
                        "Квартира", "Коттедж", "Офис", "Ресторан", "Склад", "Бассейн" });
                    break;

                case "cooling_load":
                    AddInput(panel, inputs, "window_area", "Площадь остекления (м²):");
                    AddInput(panel, inputs, "solar_radiation", "Солнечная радиация (Вт/м²):");
                    AddInput(panel, inputs, "shading_coeff", "Коэффициент затенения:");
                    AddComboBox(panel, comboBoxes, "window_orientation", "Ориентация окон:", new[] {
                        "Север", "Юг", "Восток", "Запад" });
                    break;

                case "internal_gains":
                    AddInput(panel, inputs, "people_count_gains", "Количество человек:");
                    AddInput(panel, inputs, "equipment_power", "Мощность оборудования (кВт):");
                    AddInput(panel, inputs, "lighting_power", "Мощность освещения (кВт):");
                    AddComboBox(panel, comboBoxes, "activity_type", "Тип активности:", new[] {
                        "Сидячая работа", "Легкая работа", "Средняя работа", "Тяжелая работа" });
                    break;

                case "cooling_capacity":
                    AddInput(panel, inputs, "total_heat_gain", "Суммарные теплопоступления (кВт):");
                    AddInput(panel, inputs, "safety_factor", "Коэффициент запаса (1.1-1.3):");
                    AddComboBox(panel, comboBoxes, "ac_type", "Тип кондиционера:", new[] {
                        "Сплит-система", "Мульти-сплит", "Канальный", "Кассетный" });
                    break;

                case "silencer_loss":
                    AddInput(panel, inputs, "air_flow_silencer", "Расход воздуха (м³/ч):");
                    AddInput(panel, inputs, "silencer_size", "Типоразмер глушителя (мм):");
                    AddInput(panel, inputs, "silencer_length", "Длина глушителя (м):");
                    break;

                case "filter_loss":
                    AddInput(panel, inputs, "air_flow_filter", "Расход воздуха (м³/ч):");
                    AddComboBox(panel, comboBoxes, "filter_class", "Класс фильтра:", new[] {
                        "G3", "G4", "F5", "F6", "F7", "F8", "F9" });
                    break;

                case "equivalent_diameter":
                    AddInput(panel, inputs, "duct_width", "Ширина воздуховода (мм):");
                    AddInput(panel, inputs, "duct_height", "Высота воздуховода (мм):");
                    break;
            }
        }

        public override string Calculate(Dictionary<string, double> d, Dictionary<string, string> s)
        {
            double result = 0;

            switch (_calculationId)
            {
                case "air_exchange_rate":
                    double roomVolume = GetValue(d, "room_volume");
                    string roomType = GetStringValue(s, "room_type");
                    int peopleCount = (int)GetValue(d, "people_count");

                    double airExchangeRate = 0;
                    double airByPeople = 0;
                    string recRate = "";

                    switch (roomType)
                    {
                        case "жилая комната":
                            airExchangeRate = 0.35;
                            airByPeople = peopleCount * 30;
                            recRate = $"Норма: не менее 0.35 1/ч, но не менее 30 м³/ч на человека";
                            break;
                        case "спальня":
                            airExchangeRate = 0.35;
                            airByPeople = peopleCount * 30;
                            recRate = "Норма: 30 м³/ч на человека";
                            break;
                        case "гостиная":
                            airExchangeRate = 0.35;
                            airByPeople = peopleCount * 30;
                            recRate = "Норма: 30 м³/ч на человека";
                            break;
                        case "кухня":
                            airExchangeRate = 60;
                            recRate = "Норма: 60-90 м³/ч при электрической плите, 90-110 м³/ч при газовой";
                            break;
                        case "ванная":
                            airExchangeRate = 25;
                            recRate = "Норма: 25 м³/ч";
                            break;
                        case "туалет":
                            airExchangeRate = 25;
                            recRate = "Норма: 25 м³/ч";
                            break;
                        case "офис":
                            airExchangeRate = 40;
                            recRate = "Норма: 40 м³/ч на человека";
                            break;
                        case "склад":
                            airExchangeRate = 1;
                            recRate = "Норма: 1-2 1/ч";
                            break;
                        case "производство":
                            airExchangeRate = 3;
                            recRate = "Норма: 3-10 1/ч в зависимости от вредностей";
                            break;
                        default:
                            airExchangeRate = 1;
                            recRate = "Норма: уточните по СП";
                            break;
                    }

                    double airByRate = roomVolume * airExchangeRate;

                    if ((roomType == "жилая комната" || roomType == "спальня" || roomType == "гостиная") && peopleCount > 0)
                    {
                        result = Math.Max(airByRate, airByPeople);
                        return $"Необходимый воздухообмен: {result:F0} м³/ч\n" +
                               $"Объем помещения: {roomVolume} м³\n" +
                               $"Кратность: {airExchangeRate} 1/ч\n" +
                               $"По кратности: {airByRate:F0} м³/ч\n" +
                               $"По людям: {airByPeople:F0} м³/ч ({peopleCount} чел × 30)\n" +
                               $"{recRate}\n" +
                               $"Рекомендуемая производительность вентиляции: {Math.Ceiling(result / 50) * 50} м³/ч";
                    }
                    else
                    {
                        result = airByRate;
                        return $"Необходимый воздухообмен: {result:F0} м³/ч\n" +
                               $"Объем помещения: {roomVolume} м³\n" +
                               $"Тип помещения: {roomType}\n" +
                               $"Кратность: {airExchangeRate} 1/ч\n" +
                               $"{recRate}\n" +
                               $"Рекомендуемая производительность вентиляции: {Math.Ceiling(result / 50) * 50} м³/ч";
                    }

                case "air_flow":
                    double roomVolumeFlow = GetValue(d, "room_volume_flow");
                    double airExchangeRateFlow = GetValue(d, "air_exchange_rate_flow");
                    int peopleCountFlow = (int)GetValue(d, "people_count_flow");
                    double normPerPerson = GetValue(d, "norm_per_person");
                    if (normPerPerson == 0) normPerPerson = 30;
                    double byRate = roomVolumeFlow * airExchangeRateFlow;
                    double byPeople = peopleCountFlow * normPerPerson;
                    result = Math.Max(byRate, byPeople);
                    return $"Расход воздуха: {result:F0} м³/ч\n" +
                           $"По кратности: {byRate:F0} м³/ч\n" +
                           $"По людям: {byPeople:F0} м³/ч\n" +
                           $"Рекомендуемый диаметр воздуховода: {Math.Ceiling(Math.Sqrt(result / 3600 / 3) * 100) / 10:F0} мм";

                case "duct_section":
                    double airFlowDuct = GetValue(d, "air_flow_duct");
                    double velocityDuct = GetValue(d, "velocity_duct");
                    string ductType = GetStringValue(s, "duct_type");
                    double heightRatio = GetValue(d, "height_ratio");

                    if (velocityDuct == 0) velocityDuct = 4;

                    double airFlowM3S = airFlowDuct / 3600;
                    double requiredArea = airFlowM3S / velocityDuct;

                    if (ductType == "круглый")
                    {
                        result = Math.Sqrt(4 * requiredArea / Math.PI) * 1000;
                        double standardDiam = 100;
                        if (result <= 100) standardDiam = 100;
                        else if (result <= 125) standardDiam = 125;
                        else if (result <= 160) standardDiam = 160;
                        else if (result <= 200) standardDiam = 200;
                        else if (result <= 250) standardDiam = 250;
                        else if (result <= 315) standardDiam = 315;
                        else if (result <= 400) standardDiam = 400;
                        else standardDiam = Math.Ceiling(result / 50) * 50;

                        return $"Диаметр круглого воздуховода: d = {result:F1} мм\n" +
                               $"Расход воздуха: {airFlowDuct} м³/ч\n" +
                               $"Скорость: {velocityDuct} м/с\n" +
                               $"Сечение: {requiredArea * 10000:F1} см²\n" +
                               $"Рекомендуемый стандартный диаметр: {standardDiam} мм\n" +
                               $"Фактическая скорость: {airFlowM3S / (Math.PI * Math.Pow(standardDiam / 1000, 2) / 4):F2} м/с";
                    }
                    else
                    {
                        if (heightRatio == 0) heightRatio = 2;
                        double height = Math.Sqrt(requiredArea * heightRatio);
                        double width = requiredArea / height;
                        result = height * 1000;
                        double standardHeight = 100;
                        if (height <= 100) standardHeight = 100;
                        else if (height <= 150) standardHeight = 150;
                        else if (height <= 200) standardHeight = 200;
                        else if (height <= 250) standardHeight = 250;
                        else if (height <= 300) standardHeight = 300;
                        else standardHeight = Math.Ceiling(height / 50) * 50;

                        double standardWidth = requiredArea / (standardHeight / 1000);
                        standardWidth = Math.Ceiling(standardWidth * 1000 / 50) * 50;

                        return $"Размер прямоугольного воздуховода: {standardHeight} x {standardWidth:F0} мм\n" +
                               $"Расчетная высота: {height * 1000:F1} мм\n" +
                               $"Расчетная ширина: {width * 1000:F1} мм\n" +
                               $"Расход воздуха: {airFlowDuct} м³/ч\n" +
                               $"Скорость: {velocityDuct} м/с\n" +
                               $"Сечение: {requiredArea * 10000:F1} см²";
                    }

                case "air_speed":
                    double airFlowSpeed = GetValue(d, "air_flow_speed");
                    double ductArea = GetValue(d, "duct_area");
                    if (ductArea == 0) ductArea = 0.01;
                    result = airFlowSpeed / 3600 / ductArea;
                    return $"Скорость воздуха: v = {result:F2} м/с\n" +
                           $"Расход воздуха: {airFlowSpeed} м³/ч\n" +
                           $"Площадь сечения: {ductArea * 10000:F1} см²\n" +
                           $"Рекомендуемая скорость: 2-5 м/с для магистралей, 1-3 м/с для ответвлений\n" +
                           $"{(result >= 2 && result <= 5 ? "✅ Скорость в норме" : "⚠️ Рекомендуется изменить сечение")}";

                case "pressure_loss_duct":
                    double airFlowLoss = GetValue(d, "air_flow_loss");
                    double ductLengthLoss = GetValue(d, "duct_length");
                    double ductDiameterLoss = GetValue(d, "duct_diameter");
                    double localResSum = GetValue(d, "local_resistance_sum");

                    if (ductDiameterLoss == 0) ductDiameterLoss = 200;
                    double velocityLoss = airFlowLoss / 3600 / (Math.PI * Math.Pow(ductDiameterLoss / 1000, 2) / 4);
                    double lambdaLoss = 0.02;
                    double reynoldsLoss = velocityLoss * (ductDiameterLoss / 1000) / 1.5e-5;
                    if (reynoldsLoss < 2000) lambdaLoss = 64 / reynoldsLoss;
                    else if (reynoldsLoss < 100000) lambdaLoss = 0.3164 / Math.Pow(reynoldsLoss, 0.25);
                    else lambdaLoss = 0.02;

                    double linearLoss = lambdaLoss * ductLengthLoss / (ductDiameterLoss / 1000) * (velocityLoss * velocityLoss / (2 * 9.81));
                    double localLoss = localResSum * (velocityLoss * velocityLoss / (2 * 9.81));
                    result = linearLoss + localLoss;

                    return $"Потери давления в воздуховоде: ΔP = {result:F1} Па\n" +
                           $"Линейные потери: {linearLoss:F1} Па\n" +
                           $"Местные потери: {localLoss:F1} Па (Σζ = {localResSum})\n" +
                           $"Скорость воздуха: {velocityLoss:F2} м/с\n" +
                           $"Длина воздуховода: {ductLengthLoss} м\n" +
                           $"Диаметр: {ductDiameterLoss:F0} мм\n" +
                           $"Число Рейнольдса: {reynoldsLoss:F0}";

                case "fan_selection":
                    double airFlowFan = GetValue(d, "air_flow_fan");
                    double pressureLossFan = GetValue(d, "pressure_loss_fan");
                    double ductLengthFan = GetValue(d, "duct_length_fan");
                    string roomTypeFan = GetStringValue(s, "room_type_fan");

                    if (pressureLossFan == 0) pressureLossFan = 50;
                    if (ductLengthFan > 0) pressureLossFan += ductLengthFan * 0.8;

                    double safetyFactorFan = 1.15;
                    double requiredFlowFan = airFlowFan * safetyFactorFan;
                    double requiredPressureFan = pressureLossFan * safetyFactorFan;
                    result = requiredFlowFan;

                    double fanPower = requiredFlowFan * requiredPressureFan / (3600 * 0.6) / 1000;

                    string powerRecommendation = "";
                    if (fanPower < 0.1) powerRecommendation = "Рекомендуется осевой вентилятор";
                    else if (fanPower < 0.5) powerRecommendation = "Рекомендуется центробежный вентилятор";
                    else powerRecommendation = "Рекомендуется промышленный вентилятор";

                    return $"РЕКОМЕНДУЕМЫЕ ПАРАМЕТРЫ ВЕНТИЛЯТОРА:\n" +
                           $"Производительность: {Math.Ceiling(requiredFlowFan / 50) * 50:F0} м³/ч\n" +
                           $"Давление: {Math.Ceiling(requiredPressureFan / 10) * 10:F0} Па\n" +
                           $"Расчетная мощность: {fanPower:F2} кВт\n" +
                           $"{powerRecommendation}\n" +
                           $"Тип помещения: {roomTypeFan}\n" +
                           $"Исходный расход: {airFlowFan} м³/ч\n" +
                           $"Уровень шума: {Math.Ceiling(requiredFlowFan / 200) * 5 + 25} дБА (ориентировочно)";

                case "cooling_load":
                    double windowAreaCool = GetValue(d, "window_area");
                    double solarRadiation = GetValue(d, "solar_radiation");
                    double shadingCoeff = GetValue(d, "shading_coeff");
                    string windowOrientation = GetStringValue(s, "window_orientation");

                    if (solarRadiation == 0)
                    {
                        if (windowOrientation == "север") solarRadiation = 50;
                        else if (windowOrientation == "юг") solarRadiation = 400;
                        else if (windowOrientation == "восток") solarRadiation = 300;
                        else solarRadiation = 250;
                    }
                    if (shadingCoeff == 0) shadingCoeff = 0.7;

                    result = windowAreaCool * solarRadiation * shadingCoeff;
                    return $"Теплопоступления от солнечной радиации: Q_солн = {result:F0} Вт ({result / 1000:F2} кВт)\n" +
                           $"Площадь остекления: {windowAreaCool} м²\n" +
                           $"Ориентация: {windowOrientation} (радиация {solarRadiation} Вт/м²)\n" +
                           $"Коэффициент затенения: {shadingCoeff}";

                case "internal_gains":
                    int peopleCountGains = (int)GetValue(d, "people_count_gains");
                    double equipmentPower = GetValue(d, "equipment_power") * 1000;
                    double lightingPower = GetValue(d, "lighting_power") * 1000;
                    string activityType = GetStringValue(s, "activity_type");

                    double heatPerPerson = 120;
                    if (activityType == "сидячая работа") heatPerPerson = 120;
                    else if (activityType == "легкая работа") heatPerPerson = 150;
                    else if (activityType == "средняя работа") heatPerPerson = 200;
                    else heatPerPerson = 250;

                    double peopleHeat = peopleCountGains * heatPerPerson;
                    double equipmentHeat = equipmentPower * 0.8;
                    double lightingHeat = lightingPower * 0.9;
                    result = peopleHeat + equipmentHeat + lightingHeat;

                    return $"Теплопоступления от внутренних источников: Q_вн = {result:F0} Вт ({result / 1000:F2} кВт)\n" +
                           $"От людей: {peopleHeat:F0} Вт ({peopleCountGains} чел × {heatPerPerson} Вт)\n" +
                           $"От оборудования: {equipmentHeat:F0} Вт ({(equipmentPower / 1000):F1} кВт × 0.8)\n" +
                           $"От освещения: {lightingHeat:F0} Вт ({(lightingPower / 1000):F1} кВт × 0.9)";

                case "cooling_capacity":
                    double totalHeatGain = GetValue(d, "total_heat_gain") * 1000;
                    double safetyFactorCap = GetValue(d, "safety_factor");
                    string acType = GetStringValue(s, "ac_type");
                    if (safetyFactorCap == 0) safetyFactorCap = 1.2;

                    result = totalHeatGain * safetyFactorCap / 1000;
                    double btus = result * 3412;

                    string acRecommendation = "";
                    if (result < 2.5) acRecommendation = "Рекомендуется оконный кондиционер";
                    else if (result < 4) acRecommendation = "Рекомендуется сплит-система 2.5-3.5 кВт";
                    else if (result < 7) acRecommendation = "Рекомендуется сплит-система 5-7 кВт";
                    else acRecommendation = "Рекомендуется мульти-сплит или канальная система";

                    return $"Холодопроизводительность кондиционера: Q_хол = {result:F1} кВт ({btus:F0} BTU)\n" +
                           $"Тип кондиционера: {acType}\n" +
                           $"Теплопоступления: {totalHeatGain / 1000:F1} кВт\n" +
                           $"Коэффициент запаса: {safetyFactorCap}\n" +
                           $"{acRecommendation}";

                case "silencer_loss":
                    double airFlowSilencer = GetValue(d, "air_flow_silencer");
                    double silencerSize = GetValue(d, "silencer_size");
                    double silencerLength = GetValue(d, "silencer_length");
                    if (silencerSize == 0) silencerSize = 200;
                    if (silencerLength == 0) silencerLength = 1;

                    double velocitySilencer = airFlowSilencer / 3600 / (Math.PI * Math.Pow(silencerSize / 1000, 2) / 4);
                    result = 15 * Math.Pow(velocitySilencer, 1.5) * silencerLength;

                    return $"Потеря давления в глушителе шума: ΔP = {result:F0} Па\n" +
                           $"Расход воздуха: {airFlowSilencer} м³/ч\n" +
                           $"Типоразмер: {silencerSize} мм\n" +
                           $"Длина: {silencerLength} м\n" +
                           $"Скорость: {velocitySilencer:F1} м/с";

                case "filter_loss":
                    double airFlowFilter = GetValue(d, "air_flow_filter");
                    string filterClass = GetStringValue(s, "filter_class");

                    double filterResistance = 30;
                    if (filterClass == "g3") filterResistance = 30;
                    else if (filterClass == "g4") filterResistance = 45;
                    else if (filterClass == "f5") filterResistance = 80;
                    else if (filterClass == "f6") filterResistance = 120;
                    else if (filterClass == "f7") filterResistance = 180;
                    else if (filterClass == "f8") filterResistance = 250;
                    else if (filterClass == "f9") filterResistance = 300;

                    double velocityFilter = airFlowFilter / 3600 / 0.5;
                    result = filterResistance * Math.Pow(velocityFilter / 2.5, 1.2);

                    return $"Потеря давления в фильтре: ΔP = {result:F0} Па\n" +
                           $"Класс фильтра: {filterClass} (номинальное сопротивление {filterResistance} Па)\n" +
                           $"Расход воздуха: {airFlowFilter} м³/ч\n" +
                           $"Рекомендуемая замена фильтра при падении производительности на 20%";

                case "equivalent_diameter":
                    double ductWidth = GetValue(d, "duct_width");
                    double ductHeight = GetValue(d, "duct_height");
                    if (ductWidth == 0) ductWidth = 200;
                    if (ductHeight == 0) ductHeight = 200;

                    result = 1.3 * Math.Pow(Math.Pow(ductWidth * ductHeight, 3) / Math.Pow((ductWidth + ductHeight), 2), 0.2);

                    return $"Эквивалентный диаметр: d_экв = {result:F1} мм\n" +
                           $"Размер воздуховода: {ductWidth:F0} x {ductHeight:F0} мм\n" +
                           $"Площадь сечения: {ductWidth * ductHeight / 1000000:F3} м²\n" +
                           $"Периметр: {2 * (ductWidth + ductHeight) / 1000:F2} м\n" +
                           $"Рекомендуется использовать для подбора воздуховодов с известным сечением";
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