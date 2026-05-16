using System;
using System.Collections.Generic;
using System.Windows.Controls;

namespace CivilEngineersTools.CalculatorEngine
{
    public class GeotechCalculator : BaseCalculator
    {
        private string _calculationId;

        public GeotechCalculator(string calculationId)
        {
            _calculationId = calculationId;
            SetTitle();
        }

        private void SetTitle()
        {
            switch (_calculationId)
            {
                case "soil_resistance": Title = "Расчетное сопротивление грунта"; break;
                case "pile_capacity": Title = "Несущая способность сваи"; break;
                case "foundation_settlement": Title = "Осадка фундамента"; break;
                case "frost_depth": Title = "Глубина промерзания грунта"; break;
                case "groundwater_level": Title = "Уровень грунтовых вод (проверка)"; break;
                case "filtration_coefficient": Title = "Коэффициент фильтрации грунта"; break;
                case "slope_angle": Title = "Угол естественного откоса грунта"; break;
                default: Title = "Геотехнический расчет"; break;
            }
        }

        public override void LoadInputs(StackPanel panel, Dictionary<string, TextBox> inputs, Dictionary<string, ComboBox> comboBoxes)
        {
            switch (_calculationId)
            {
                case "soil_resistance":
                    AddComboBox(panel, comboBoxes, "soil_type", "Тип грунта:", new[] {
                        "Песок крупный", "Песок средней крупности", "Песок мелкий",
                        "Супесь", "Суглинок", "Глина" });
                    AddInput(panel, inputs, "density", "Плотность грунта (т/м³):");
                    AddInput(panel, inputs, "depth", "Глубина заложения фундамента (м):");
                    AddInput(panel, inputs, "width", "Ширина подошвы фундамента (м):");
                    AddInput(panel, inputs, "moisture", "Коэффициент влажности (0-1):");
                    AddComboBox(panel, comboBoxes, "liquidity", "Консистенция (для глинистых):", new[] {
                        "Твердый", "Полутвердый", "Тугопластичный", "Мягкопластичный", "Текучепластичный" });
                    break;

                case "pile_capacity":
                    AddInput(panel, inputs, "pile_length", "Длина сваи (м):");
                    AddInput(panel, inputs, "pile_diameter", "Диаметр сваи (мм):");
                    AddComboBox(panel, comboBoxes, "pile_type", "Тип сваи:", new[] {
                        "Висячая свая", "Свая-стойка" });
                    AddComboBox(panel, comboBoxes, "soil_under_tip", "Грунт под острием:", new[] {
                        "Песок плотный", "Песок средней плотности", "Глина тугопластичная",
                        "Глина полутвердая", "Суглинок", "Скальный грунт" });
                    AddInput(panel, inputs, "lateral_surface_area", "Площадь боковой поверхности (м²):");
                    AddComboBox(panel, comboBoxes, "soil_lateral", "Грунт по боковой поверхности:", new[] {
                        "Песок", "Глина", "Суглинок", "Супесь" });
                    break;

                case "foundation_settlement":
                    AddInput(panel, inputs, "load_settlement", "Давление под подошвой (кПа):");
                    AddInput(panel, inputs, "width_settlement", "Ширина фундамента (м):");
                    AddInput(panel, inputs, "soil_modulus", "Модуль деформации грунта (МПа):");
                    AddInput(panel, inputs, "poisson_ratio", "Коэффициент Пуассона (0.2-0.4):");
                    AddInput(panel, inputs, "layer_thickness", "Мощность сжимаемого слоя (м):");
                    break;

                case "frost_depth":
                    AddComboBox(panel, comboBoxes, "region_frost", "Регион:", new[] {
                        "Москва", "Санкт-Петербург", "Сочи", "Новосибирск",
                        "Екатеринбург", "Казань", "Красноярск", "Владивосток",
                        "Мурманск", "Якутск" });
                    AddComboBox(panel, comboBoxes, "soil_type_frost", "Тип грунта:", new[] {
                        "Песок гравелистый", "Песок крупный", "Песок средней крупности",
                        "Песок мелкий", "Супесь", "Суглинок", "Глина" });
                    AddInput(panel, inputs, "building_heated", "Здание отапливаемое (1-да, 0-нет):");
                    AddInput(panel, inputs, "groundwater_depth_frost", "Глубина грунтовых вод (м):");
                    break;

                case "groundwater_level":
                    AddInput(panel, inputs, "foundation_depth_gw", "Глубина заложения фундамента (м):");
                    AddInput(panel, inputs, "water_level", "Уровень грунтовых вод (м от поверхности):");
                    AddComboBox(panel, comboBoxes, "soil_type_gw", "Тип грунта:", new[] {
                        "Песок", "Суглинок", "Глина" });
                    break;

                case "filtration_coefficient":
                    AddComboBox(panel, comboBoxes, "soil_type_filt", "Тип грунта:", new[] {
                        "Гравий", "Песок крупный", "Песок средний", "Песок мелкий",
                        "Супесь", "Суглинок", "Глина" });
                    AddInput(panel, inputs, "void_ratio", "Коэффициент пористости:");
                    AddInput(panel, inputs, "temperature_water", "Температура воды (°C):");
                    break;

                case "slope_angle":
                    AddComboBox(panel, comboBoxes, "soil_type_slope", "Тип грунта:", new[] {
                        "Насыпной грунт", "Песок сухой", "Песок влажный",
                        "Суглинок сухой", "Суглинок влажный", "Глина", "Скальный грунт" });
                    AddInput(panel, inputs, "slope_height", "Высота откоса (м):");
                    AddInput(panel, inputs, "safety_factor_slope", "Коэффициент запаса устойчивости:");
                    break;
            }
        }

        public override string Calculate(Dictionary<string, double> d, Dictionary<string, string> s)
        {
            double result = 0;

            switch (_calculationId)
            {
                case "soil_resistance":
                    string soilType = GetStringValue(s, "soil_type");
                    double depth = GetValue(d, "depth");
                    double width = GetValue(d, "width");
                    double moisture = GetValue(d, "moisture");
                    string liquidity = GetStringValue(s, "liquidity");
                    double density = GetValue(d, "density");

                    double baseResistance = 200;

                    switch (soilType)
                    {
                        case "песок крупный": baseResistance = 450; break;
                        case "песок средней крупности": baseResistance = 350; break;
                        case "песок мелкий": baseResistance = 250; break;
                        case "супесь": baseResistance = 180; break;
                        case "суглинок": baseResistance = 200; break;
                        case "глина": baseResistance = 250; break;
                    }

                    double moistureCoeff = 1.0;
                    if (moisture > 0.7) moistureCoeff = 0.7;
                    else if (moisture > 0.5) moistureCoeff = 0.85;
                    else moistureCoeff = 1.0;

                    double liquidityCoeff = 1.0;
                    if (soilType == "супесь" || soilType == "суглинок" || soilType == "глина")
                    {
                        switch (liquidity)
                        {
                            case "твердый": liquidityCoeff = 1.0; break;
                            case "полутвердый": liquidityCoeff = 0.85; break;
                            case "тугопластичный": liquidityCoeff = 0.7; break;
                            case "мягкопластичный": liquidityCoeff = 0.5; break;
                            case "текучепластичный": liquidityCoeff = 0.3; break;
                            default: liquidityCoeff = 0.8; break;
                        }
                    }

                    double depthCoeff = 1 + 0.05 * (depth - 2);
                    if (depthCoeff < 0.8) depthCoeff = 0.8;

                    double widthCoeff = 1 + 0.1 * (width - 1);
                    if (widthCoeff < 0.8) widthCoeff = 0.8;

                    result = baseResistance * moistureCoeff * liquidityCoeff * depthCoeff * widthCoeff;

                    return $"РАСЧЕТНОЕ СОПРОТИВЛЕНИЕ ГРУНТА: R = {result:F1} кПа ({result / 100:F2} кгс/см²)\n\n" +
                           $"Исходные данные:\n" +
                           $"Тип грунта: {soilType}\n" +
                           $"Базовое сопротивление: {baseResistance} кПа\n" +
                           $"Глубина заложения: {depth:F1} м (коэф. {depthCoeff:F2})\n" +
                           $"Ширина подошвы: {width:F1} м (коэф. {widthCoeff:F2})\n" +
                           $"Коэффициент влажности: {moistureCoeff:F2}\n" +
                           $"Коэффициент консистенции: {liquidityCoeff:F2}\n\n" +
                           $"Допустимое давление на грунт: {result / 100:F1} кгс/см²\n" +
                           $"{(result / 100 >= 2.0 ? "✅ Грунт хороший" : "⚠️ Грунт слабый, требуется уширение подошвы")}";

                case "pile_capacity":
                    double pileLength = GetValue(d, "pile_length");
                    double pileDiameter = GetValue(d, "pile_diameter") / 1000;
                    string pileType = GetStringValue(s, "pile_type");
                    string soilUnderTip = GetStringValue(s, "soil_under_tip");
                    double lateralArea = GetValue(d, "lateral_surface_area");
                    string soilLateral = GetStringValue(s, "soil_lateral");

                    double tipResistance = 0;
                    switch (soilUnderTip)
                    {
                        case "песок плотный": tipResistance = 2500; break;
                        case "песок средней плотности": tipResistance = 1500; break;
                        case "глина тугопластичная": tipResistance = 1200; break;
                        case "глина полутвердая": tipResistance = 1800; break;
                        case "суглинок": tipResistance = 1000; break;
                        case "скальный грунт": tipResistance = 5000; break;
                        default: tipResistance = 1000; break;
                    }

                    double tipArea = Math.PI * Math.Pow(pileDiameter / 2, 2);
                    double tipCapacity = tipResistance * tipArea;

                    double lateralResistance = 25;
                    if (soilLateral == "глина") lateralResistance = 30;
                    else if (soilLateral == "суглинок") lateralResistance = 28;
                    else if (soilLateral == "супесь") lateralResistance = 20;
                    else lateralResistance = 25;

                    double lateralCapacity = 0;
                    if (lateralArea > 0)
                    {
                        lateralCapacity = lateralArea * lateralResistance;
                    }
                    else if (pileLength > 0 && pileDiameter > 0)
                    {
                        double perimeter = Math.PI * pileDiameter;
                        lateralArea = perimeter * pileLength;
                        lateralCapacity = lateralArea * lateralResistance;
                    }

                    if (pileType == "свая-стойка")
                    {
                        result = tipCapacity;
                    }
                    else
                    {
                        result = tipCapacity + lateralCapacity;
                    }

                    double safetyFactor = 1.4;
                    double allowableCapacity = result / safetyFactor;

                    return $"НЕСУЩАЯ СПОСОБНОСТЬ СВАИ:\n\n" +
                           $"Полная несущая способность: Fd = {result / 1000:F2} т ({result:F0} кН)\n" +
                           $"Допустимая нагрузка (с коэф. 1.4): {allowableCapacity / 1000:F2} т ({allowableCapacity:F0} кН)\n\n" +
                           $"Составляющие:\n" +
                           $"Тип сваи: {pileType}\n" +
                           $"Сопротивление грунта под острием: {tipResistance} кПа\n" +
                           $"Площадь острия: {tipArea:F3} м²\n" +
                           $"Несущая способность острия: {tipCapacity / 1000:F2} т\n" +
                           $"Несущая способность по боковой поверхности: {lateralCapacity / 1000:F2} т\n" +
                           $"Сопротивление по боковой поверхности: {lateralResistance} кПа\n\n" +
                           $"Геометрия сваи:\n" +
                           $"Длина: {pileLength} м\n" +
                           $"Диаметр: {pileDiameter * 1000:F0} мм\n" +
                           $"Площадь боковой поверхности: {lateralArea:F1} м²\n\n" +
                           $"Рекомендуемый шаг свай: {Math.Sqrt(allowableCapacity / 30) * 100:F0} см (при нагрузке 30 кН/м²)";

                case "foundation_settlement":
                    double loadSettlement = GetValue(d, "load_settlement");
                    double widthSettlement = GetValue(d, "width_settlement");
                    double soilModulus = GetValue(d, "soil_modulus") * 1000;
                    double poissonRatio = GetValue(d, "poisson_ratio");
                    double layerThickness = GetValue(d, "layer_thickness");

                    if (poissonRatio == 0) poissonRatio = 0.3;
                    if (layerThickness == 0) layerThickness = widthSettlement * 2;

                    double influenceCoeff = 0.8;
                    double settlement = (loadSettlement * widthSettlement * influenceCoeff * (1 - Math.Pow(poissonRatio, 2))) / soilModulus;

                    double layeredSettlement = 0;
                    if (layerThickness > 0)
                    {
                        double avgStress = loadSettlement;
                        for (int i = 1; i <= 5; i++)
                        {
                            double depthFactor = 1.0 / (1 + i * 0.5);
                            layeredSettlement += (avgStress * depthFactor / soilModulus) * (layerThickness / 5);
                        }
                        result = layeredSettlement * 1000;
                    }
                    else
                    {
                        result = settlement * 1000;
                    }

                    return $"ОСАДКА ФУНДАМЕНТА: S = {result:F1} мм\n\n" +
                           $"Исходные данные:\n" +
                           $"Давление под подошвой: {loadSettlement} кПа\n" +
                           $"Ширина фундамента: {widthSettlement} м\n" +
                           $"Модуль деформации: {soilModulus / 1000:F1} МПа\n" +
                           $"Коэффициент Пуассона: {poissonRatio}\n" +
                           $"Мощность сжимаемого слоя: {layerThickness} м\n\n" +
                           $"Предельно допустимая осадка: 80-100 мм\n" +
                           $"{(result <= 80 ? "✅ Осадка в норме" : "❌ Осадка превышает норму, требуется увеличение подошвы")}";

                case "frost_depth":
                    string regionFrost = GetStringValue(s, "region_frost");
                    string soilTypeFrost = GetStringValue(s, "soil_type_frost");
                    double buildingHeated = GetValue(d, "building_heated");
                    double groundwaterDepthFrost = GetValue(d, "groundwater_depth_frost");

                    double standardDepth = 0;
                    switch (regionFrost)
                    {
                        case "москва": standardDepth = 1.4; break;
                        case "санкт-петербург": standardDepth = 1.2; break;
                        case "сочи": standardDepth = 0.5; break;
                        case "новосибирск": standardDepth = 2.2; break;
                        case "екатеринбург": standardDepth = 1.8; break;
                        case "казань": standardDepth = 1.6; break;
                        case "красноярск": standardDepth = 2.0; break;
                        case "владивосток": standardDepth = 1.5; break;
                        case "мурманск": standardDepth = 2.1; break;
                        case "якутск": standardDepth = 3.0; break;
                        default: standardDepth = 1.5; break;
                    }

                    double soilCoeff = 1.0;
                    switch (soilTypeFrost)
                    {
                        case "песок гравелистый": soilCoeff = 1.2; break;
                        case "песок крупный": soilCoeff = 1.1; break;
                        case "песок средней крупности": soilCoeff = 1.0; break;
                        case "песок мелкий": soilCoeff = 0.9; break;
                        case "супесь": soilCoeff = 0.8; break;
                        case "суглинок": soilCoeff = 0.7; break;
                        case "глина": soilCoeff = 0.6; break;
                        default: soilCoeff = 0.8; break;
                    }

                    result = standardDepth * soilCoeff;

                    if (buildingHeated == 1)
                    {
                        result *= 0.7;
                    }

                    if (groundwaterDepthFrost > 0 && groundwaterDepthFrost < result)
                    {
                        result = groundwaterDepthFrost * 1.1;
                    }

                    double foundationDepth = result + 0.2;

                    return $"НОРМАТИВНАЯ ГЛУБИНА ПРОМЕРЗАНИЯ: df_n = {result:F2} м\n\n" +
                           $"Исходные данные:\n" +
                           $"Регион: {regionFrost}\n" +
                           $"Тип грунта: {soilTypeFrost}\n" +
                           $"Отапливаемое здание: {(buildingHeated == 1 ? "Да" : "Нет")}\n" +
                           $"Глубина грунтовых вод: {(groundwaterDepthFrost > 0 ? $"{groundwaterDepthFrost:F1} м" : "Не указана")}\n\n" +
                           $"Рекомендации:\n" +
                           $"Глубина заложения фундамента: не менее {foundationDepth:F2} м\n" +
                           $"Для пучинистых грунтов рекомендуется закладывать фундамент ниже глубины промерзания на 0.2-0.3 м\n" +
                           $"При высоком уровне грунтовых вод требуется дренаж и гидроизоляция";

                case "groundwater_level":
                    double foundationDepthGW = GetValue(d, "foundation_depth_gw");
                    double waterLevel = GetValue(d, "water_level");
                    string soilTypeGW = GetStringValue(s, "soil_type_gw");

                    if (waterLevel == 0) waterLevel = 5;

                    double criticalDistance = 1.0;
                    if (soilTypeGW == "песок") criticalDistance = 1.0;
                    else if (soilTypeGW == "суглинок") criticalDistance = 0.8;
                    else criticalDistance = 0.5;

                    double waterDistance = foundationDepthGW - waterLevel;
                    result = waterDistance;

                    string riskAssessment = "";
                    if (waterDistance <= 0)
                    {
                        riskAssessment = "⚠️ КРИТИЧЕСКОЕ СОСТОЯНИЕ: Уровень грунтовых вод выше подошвы фундамента! Требуется водопонижение.";
                    }
                    else if (waterDistance < criticalDistance)
                    {
                        riskAssessment = "⚠️ ВЫСОКИЙ РИСК: Уровень грунтовых вод близко к подошве фундамента. Рекомендуется дренаж.";
                    }
                    else
                    {
                        riskAssessment = "✅ УРОВЕНЬ ВОДЫ БЕЗОПАСЕН: Грунтовые воды на достаточной глубине.";
                    }

                    return $"ПРОВЕРКА УРОВНЯ ГРУНТОВЫХ ВОД:\n\n" +
                           $"Глубина заложения фундамента: {foundationDepthGW} м\n" +
                           $"Уровень грунтовых вод: {waterLevel} м\n" +
                           $"Расстояние от УГВ до подошвы: {waterDistance:F2} м\n" +
                           $"Тип грунта: {soilTypeGW}\n" +
                           $"Критическое расстояние: {criticalDistance} м\n\n" +
                           $"{riskAssessment}";

                case "filtration_coefficient":
                    string soilTypeFilt = GetStringValue(s, "soil_type_filt");
                    double voidRatio = GetValue(d, "void_ratio");
                    double tempWater = GetValue(d, "temperature_water");

                    if (tempWater == 0) tempWater = 10;

                    double kf = 0;
                    switch (soilTypeFilt)
                    {
                        case "гравий": kf = 100; break;
                        case "песок крупный": kf = 30; break;
                        case "песок средний": kf = 10; break;
                        case "песок мелкий": kf = 2; break;
                        case "супесь": kf = 0.5; break;
                        case "суглинок": kf = 0.05; break;
                        case "глина": kf = 0.005; break;
                        default: kf = 1; break;
                    }

                    if (voidRatio > 0 && soilTypeFilt.Contains("песок"))
                    {
                        kf = kf * Math.Pow(voidRatio / 0.6, 2);
                    }

                    double tempCoeff = 1 + 0.03 * (tempWater - 10);
                    result = kf * tempCoeff;

                    string classification = "";
                    if (result > 10) classification = "Водопроницаемый грунт";
                    else if (result > 1) classification = "Среднепроницаемый грунт";
                    else if (result > 0.1) classification = "Слабопроницаемый грунт";
                    else classification = "Водоупорный грунт";

                    return $"КОЭФФИЦИЕНТ ФИЛЬТРАЦИИ ГРУНТА: Kф = {result:F3} м/сут\n\n" +
                           $"Тип грунта: {soilTypeFilt}\n" +
                           $"Коэффициент пористости: {voidRatio:F2}\n" +
                           $"Температура воды: {tempWater}°C\n" +
                           $"{classification}\n\n" +
                           $"Применение:\n" +
                           $"- Для расчета притока воды в котлован\n" +
                           $"- Для проектирования дренажных систем\n" +
                           $"- Для расчета осадки фундамента во времени";

                case "slope_angle":
                    string soilTypeSlope = GetStringValue(s, "soil_type_slope");
                    double slopeHeight = GetValue(d, "slope_height");
                    double safetyFactorSlope = GetValue(d, "safety_factor_slope");

                    if (safetyFactorSlope == 0) safetyFactorSlope = 1.3;
                    if (slopeHeight == 0) slopeHeight = 2;

                    double naturalAngle = 0;
                    switch (soilTypeSlope)
                    {
                        case "насыпной грунт": naturalAngle = 35; break;
                        case "песок сухой": naturalAngle = 30; break;
                        case "песок влажный": naturalAngle = 28; break;
                        case "суглинок сухой": naturalAngle = 45; break;
                        case "суглинок влажный": naturalAngle = 35; break;
                        case "глина": naturalAngle = 40; break;
                        case "скальный грунт": naturalAngle = 70; break;
                        default: naturalAngle = 35; break;
                    }

                    double safeAngle = Math.Atan(Math.Tan(naturalAngle * Math.PI / 180) / safetyFactorSlope) * 180 / Math.PI;
                    result = safeAngle;

                    double slopeWidth = slopeHeight / Math.Tan(safeAngle * Math.PI / 180);

                    return $"УГОЛ ЕСТЕСТВЕННОГО ОТКОСА ГРУНТА:\n\n" +
                           $"Естественный откос (без нагрузки): ϕ = {naturalAngle}°\n" +
                           $"Безопасный угол с коэф. запаса {safetyFactorSlope}: β = {result:F1}°\n\n" +
                           $"Тип грунта: {soilTypeSlope}\n" +
                           $"Высота откоса: {slopeHeight} м\n" +
                           $"Ширина откоса: {slopeWidth:F1} м\n" +
                           $"Заложение откоса: 1:{slopeWidth / slopeHeight:F2}\n\n" +
                           $"Рекомендации для котлованов и насыпей:\n" +
                           $"- При высоте откоса до 3 м допускается угол {safeAngle:F0}°\n" +
                           $"- При наличии нагрузки на бровке угол следует уменьшить на 5-10°";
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