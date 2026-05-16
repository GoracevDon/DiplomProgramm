using System;
using System.Collections.Generic;
using System.Windows.Controls;

namespace CivilEngineersTools.CalculatorEngine
{
    public class ElectricCalculator : BaseCalculator
    {
        private string _calculationId;

        public ElectricCalculator(string calculationId)
        {
            _calculationId = calculationId;
            SetTitle();
        }

        private void SetTitle()
        {
            switch (_calculationId)
            {
                case "lighting_count": Title = "Количество светильников по норме освещенности"; break;
                case "illuminance": Title = "Освещенность помещения"; break;
                case "power_density": Title = "Удельная мощность освещения"; break;
                case "power_load": Title = "Мощность нагрузки"; break;
                case "current_calc": Title = "Расчетный ток в линии"; break;
                case "cable_section": Title = "Сечение кабеля по току"; break;
                case "voltage_loss": Title = "Потеря напряжения в линии"; break;
                case "short_circuit": Title = "Ток короткого замыкания"; break;
                case "grounding_resistance": Title = "Сопротивление одиночного заземлителя"; break;
                case "grounding_count": Title = "Количество заземлителей"; break;
                case "lightning_rod": Title = "Зона защиты молниеотвода"; break;
                default: Title = "Электрический расчет"; break;
            }
        }

        public override void LoadInputs(StackPanel panel, Dictionary<string, TextBox> inputs, Dictionary<string, ComboBox> comboBoxes)
        {
            switch (_calculationId)
            {
                case "lighting_count":
                    AddInput(panel, inputs, "room_area_light", "Площадь помещения (м²):");
                    AddInput(panel, inputs, "illuminance_norm", "Норма освещенности (лк):");
                    AddInput(panel, inputs, "lamp_flux", "Световой поток лампы (лм):");
                    AddInput(panel, inputs, "utilization_factor", "Коэффициент использования (0.4-0.7):");
                    AddInput(panel, inputs, "room_height_light", "Высота помещения (м):");
                    AddComboBox(panel, comboBoxes, "room_type_light", "Тип помещения:", new[] {
                        "Жилая комната", "Офис", "Кухня", "Ванная", "Коридор", "Склад", "Производство" });
                    AddComboBox(panel, comboBoxes, "lamp_type", "Тип ламп:", new[] {
                        "Светодиодная", "Люминесцентная", "Лампа накаливания", "Галогенная" });
                    break;

                case "illuminance":
                    AddInput(panel, inputs, "lamp_flux_ill", "Световой поток лампы (лм):");
                    AddInput(panel, inputs, "lamps_count", "Количество светильников:");
                    AddInput(panel, inputs, "room_area_ill", "Площадь помещения (м²):");
                    AddInput(panel, inputs, "utilization_factor_ill", "Коэффициент использования:");
                    AddInput(panel, inputs, "maintenance_factor", "Коэффициент запаса (0.7-0.9):");
                    break;

                case "power_density":
                    AddInput(panel, inputs, "total_power", "Общая мощность освещения (Вт):");
                    AddInput(panel, inputs, "room_area_density", "Площадь помещения (м²):");
                    break;

                case "power_load":
                    AddInput(panel, inputs, "device_power", "Мощность прибора (кВт):");
                    AddInput(panel, inputs, "device_count", "Количество приборов:");
                    AddInput(panel, inputs, "simultaneity", "Коэффициент одновременности (0-1):");
                    AddComboBox(panel, comboBoxes, "load_type", "Тип нагрузки:", new[] { "Освещение", "Розетки", "Электроприборы", "Смешанная" });
                    break;

                case "current_calc":
                    AddInput(panel, inputs, "power_curr", "Мощность (кВт):");
                    AddInput(panel, inputs, "voltage_curr", "Напряжение (В):");
                    AddInput(panel, inputs, "cos_phi", "Коэффициент мощности (cos φ):");
                    AddComboBox(panel, comboBoxes, "phase", "Фаза:", new[] { "1 фаза (220В)", "3 фазы (380В)" });
                    break;

                case "cable_section":
                    AddInput(panel, inputs, "current_cable", "Ток (А):");
                    AddComboBox(panel, comboBoxes, "wire_material", "Материал жил:", new[] { "Медь", "Алюминий" });
                    AddInput(panel, inputs, "cable_length", "Длина кабеля (м):");
                    AddInput(panel, inputs, "voltage_loss_allowed", "Допустимые потери напряжения (%):");
                    AddComboBox(panel, comboBoxes, "installation_method", "Способ прокладки:", new[] {
                        "Открыто", "В трубе", "В коробе", "В земле" });
                    AddComboBox(panel, comboBoxes, "insulation_type", "Тип изоляции:", new[] { "ПВХ", "СПЭ", "Резина" });
                    break;

                case "voltage_loss":
                    AddInput(panel, inputs, "current_loss", "Ток (А):");
                    AddInput(panel, inputs, "length_loss", "Длина линии (м):");
                    AddInput(panel, inputs, "section_loss", "Сечение кабеля (мм²):");
                    AddInput(panel, inputs, "voltage_loss_val", "Напряжение (В):");
                    AddInput(panel, inputs, "cos_phi_loss", "Коэффициент мощности (cos φ):");
                    AddComboBox(panel, comboBoxes, "phase_loss", "Фаза:", new[] { "1 фаза (220В)", "3 фазы (380В)" });
                    break;

                case "short_circuit":
                    AddInput(panel, inputs, "voltage_sc", "Напряжение (В):");
                    AddInput(panel, inputs, "cable_length_sc", "Длина кабеля (м):");
                    AddInput(panel, inputs, "cable_section_sc", "Сечение кабеля (мм²):");
                    AddInput(panel, inputs, "transformer_power", "Мощность трансформатора (кВА):");
                    break;

                case "grounding_resistance":
                    AddInput(panel, inputs, "soil_resistivity", "Удельное сопротивление грунта (Ом·м):");
                    AddInput(panel, inputs, "electrode_length", "Длина электрода (м):");
                    AddInput(panel, inputs, "electrode_diameter", "Диаметр электрода (мм):");
                    AddComboBox(panel, comboBoxes, "soil_type", "Тип грунта:", new[] {
                        "Чернозем", "Глина", "Суглинок", "Песок", "Скальный", "Торф" });
                    break;

                case "grounding_count":
                    AddInput(panel, inputs, "required_resistance", "Требуемое сопротивление (Ом):");
                    AddInput(panel, inputs, "single_resistance", "Сопротивление одного электрода (Ом):");
                    AddInput(panel, inputs, "utilization_factor_g", "Коэффициент использования (0.6-0.9):");
                    AddInput(panel, inputs, "distance_between", "Расстояние между электродами (м):");
                    break;

                case "lightning_rod":
                    AddInput(panel, inputs, "rod_height", "Высота молниеотвода (м):");
                    AddInput(panel, inputs, "building_height_light", "Высота защищаемого здания (м):");
                    AddInput(panel, inputs, "protection_level", "Уровень защиты (1-3):");
                    break;
            }
        }

        public override string Calculate(Dictionary<string, double> d, Dictionary<string, string> s)
        {
            double result = 0;

            switch (_calculationId)
            {
                case "lighting_count":
                    double roomArea = GetValue(d, "room_area_light");
                    double illuminanceNorm = GetValue(d, "illuminance_norm");
                    double lampFlux = GetValue(d, "lamp_flux");
                    double utilizationFactor = GetValue(d, "utilization_factor");
                    double roomHeightLight = GetValue(d, "room_height_light");
                    string roomTypeLight = GetStringValue(s, "room_type_light");
                    string lampType = GetStringValue(s, "lamp_type");

                    if (utilizationFactor == 0) utilizationFactor = 0.55;
                    if (illuminanceNorm == 0)
                    {
                        switch (roomTypeLight)
                        {
                            case "жилая комната": illuminanceNorm = 150; break;
                            case "офис": illuminanceNorm = 300; break;
                            case "кухня": illuminanceNorm = 200; break;
                            case "ванная": illuminanceNorm = 100; break;
                            case "коридор": illuminanceNorm = 75; break;
                            case "склад": illuminanceNorm = 100; break;
                            case "производство": illuminanceNorm = 300; break;
                            default: illuminanceNorm = 200; break;
                        }
                    }
                    if (lampFlux == 0)
                    {
                        if (lampType == "светодиодная") lampFlux = 1000;
                        else if (lampType == "люминесцентная") lampFlux = 800;
                        else if (lampType == "лампа накаливания") lampFlux = 700;
                        else lampFlux = 1000;
                    }

                    double requiredLumens = illuminanceNorm * roomArea;
                    double safetyFactorLight = 1.2;
                    result = Math.Ceiling(requiredLumens * safetyFactorLight / (lampFlux * utilizationFactor));

                    double powerPerLamp = 0;
                    if (lampType == "светодиодная") powerPerLamp = 10;
                    else if (lampType == "люминесцентная") powerPerLamp = 18;
                    else if (lampType == "лампа накаливания") powerPerLamp = 60;
                    else powerPerLamp = 10;
                    double totalPower = result * powerPerLamp;

                    return $"Требуется светильников: {result}\n" +
                           $"Тип помещения: {roomTypeLight}\n" +
                           $"Норма освещенности: {illuminanceNorm} лк\n" +
                           $"Площадь: {roomArea} м²\n" +
                           $"Световой поток лампы: {lampFlux} лм\n" +
                           $"Коэффициент использования: {utilizationFactor}\n" +
                           $"Тип ламп: {lampType}\n" +
                           $"Общая потребляемая мощность: {totalPower} Вт\n" +
                           $"Рекомендуемое расположение: {Math.Ceiling(Math.Sqrt(result))} x {Math.Ceiling(result / Math.Ceiling(Math.Sqrt(result)))} светильников";

                case "illuminance":
                    double lampFluxIll = GetValue(d, "lamp_flux_ill");
                    int lampsCount = (int)GetValue(d, "lamps_count");
                    double roomAreaIll = GetValue(d, "room_area_ill");
                    double utilizationFactorIll = GetValue(d, "utilization_factor_ill");
                    double maintenanceFactor = GetValue(d, "maintenance_factor");
                    if (utilizationFactorIll == 0) utilizationFactorIll = 0.55;
                    if (maintenanceFactor == 0) maintenanceFactor = 0.8;

                    result = (lampFluxIll * lampsCount * utilizationFactorIll * maintenanceFactor) / roomAreaIll;
                    return $"Освещенность помещения: E = {result:F0} лк\n" +
                           $"Световой поток: {lampFluxIll} лм\n" +
                           $"Количество светильников: {lampsCount}\n" +
                           $"Площадь: {roomAreaIll} м²\n" +
                           $"Коэффициент использования: {utilizationFactorIll}\n" +
                           $"Коэффициент запаса: {maintenanceFactor}";

                case "power_density":
                    double totalPowerDens = GetValue(d, "total_power");
                    double roomAreaDens = GetValue(d, "room_area_density");
                    result = totalPowerDens / roomAreaDens;
                    return $"Удельная мощность освещения: P_уд = {result:F1} Вт/м²\n" +
                           $"Общая мощность: {totalPowerDens} Вт\n" +
                           $"Площадь помещения: {roomAreaDens} м²\n" +
                           $"Нормативное значение: 8-12 Вт/м² (для LED)";

                case "power_load":
                    double devicePower = GetValue(d, "device_power");
                    int devices = (int)GetValue(d, "device_count");
                    double simultaneity = GetValue(d, "simultaneity");
                    string loadType = GetStringValue(s, "load_type");
                    if (simultaneity == 0) simultaneity = 0.8;
                    if (devicePower == 0) devicePower = 1;
                    if (devices == 0) devices = 1;
                    result = devicePower * devices * simultaneity;
                    return $"Общая мощность нагрузки: P = {result:F2} кВт\n" +
                           $"Количество приборов: {devices} шт.\n" +
                           $"Мощность прибора: {devicePower} кВт\n" +
                           $"Коэффициент одновременности: {simultaneity}\n" +
                           $"Тип нагрузки: {loadType}\n" +
                           $"Ток (220В, cosφ=0.95): {result * 1000 / 220 / 0.95:F1} А\n" +
                           $"Ток (380В): {result * 1000 / 380 / 1.73:F1} А\n" +
                           $"Рекомендуемый вводной автомат: {Math.Ceiling(result * 1000 / 220 / 0.95 / 6) * 6} А";

                case "current_calc":
                    double powerCurr = GetValue(d, "power_curr");
                    double voltageCurr = GetValue(d, "voltage_curr");
                    double cosPhiCurr = GetValue(d, "cos_phi");
                    string phaseCurr = GetStringValue(s, "phase");
                    if (cosPhiCurr == 0) cosPhiCurr = 0.95;
                    if (voltageCurr == 0) voltageCurr = 220;
                    if (phaseCurr.Contains("3"))
                    {
                        result = powerCurr * 1000 / (voltageCurr * 1.73 * cosPhiCurr);
                        return $"Расчетный ток (3 фазы): I = {result:F1} А\n" +
                               $"Мощность: {powerCurr} кВт\n" +
                               $"Напряжение: {voltageCurr} В\n" +
                               $"cos φ: {cosPhiCurr}\n" +
                               $"Рекомендуемый автоматический выключатель: {Math.Ceiling(result / 6) * 6} А\n" +
                               $"Рекомендуемое сечение кабеля (медь): {Math.Ceiling(result / 10) * 1.5:F1} мм²";
                    }
                    else
                    {
                        result = powerCurr * 1000 / (voltageCurr * cosPhiCurr);
                        return $"Расчетный ток (1 фаза): I = {result:F1} А\n" +
                               $"Мощность: {powerCurr} кВт\n" +
                               $"Напряжение: {voltageCurr} В\n" +
                               $"cos φ: {cosPhiCurr}\n" +
                               $"Рекомендуемый автоматический выключатель: {Math.Ceiling(result / 6) * 6} А\n" +
                               $"Рекомендуемое сечение кабеля (медь): {Math.Ceiling(result / 10) * 1.5:F1} мм²";
                    }

                case "cable_section":
                    double currentCable = GetValue(d, "current_cable");
                    string wireMaterial = GetStringValue(s, "wire_material");
                    double lengthCable = GetValue(d, "cable_length");
                    double voltageLossAllowed = GetValue(d, "voltage_loss_allowed");
                    string installationMethod = GetStringValue(s, "installation_method");
                    if (voltageLossAllowed == 0) voltageLossAllowed = 5;
                    double density = wireMaterial == "медь" ? 10 : 8;
                    double correctionTemp = 0.87;
                    double correctionInstall = 0.8;
                    if (installationMethod == "открыто") correctionInstall = 1.0;
                    else if (installationMethod == "в трубе") correctionInstall = 0.8;
                    else if (installationMethod == "в коробе") correctionInstall = 0.85;
                    else if (installationMethod == "в земле") correctionInstall = 1.1;

                    double sectionByCurrent = currentCable / (density * correctionTemp * correctionInstall);
                    double sectionByLoss = 2 * currentCable * lengthCable * 0.0175 * 100 / (voltageLossAllowed * 220);
                    result = Math.Max(sectionByCurrent, sectionByLoss);

                    double[] standardSections = { 1.5, 2.5, 4, 6, 10, 16, 25, 35, 50, 70, 95, 120 };
                    double selectedSection = standardSections[0];
                    foreach (var sct in standardSections)
                    {
                        if (sct >= result)
                        {
                            selectedSection = sct;
                            break;
                        }
                    }
                    return $"Требуемое сечение кабеля: S = {selectedSection} мм²\n" +
                           $"Расчетное сечение: {result:F1} мм²\n" +
                           $"Материал: {wireMaterial}\n" +
                           $"Ток нагрузки: {currentCable} А\n" +
                           $"Длина кабеля: {lengthCable} м\n" +
                           $"Потери напряжения: {2 * currentCable * lengthCable * 0.0175 * 100 / (selectedSection * 220):F2} %\n" +
                           $"Способ прокладки: {installationMethod}\n" +
                           $"Рекомендуемый автомат защиты: {Math.Ceiling(currentCable / 6) * 6} А";

                case "voltage_loss":
                    double currentLoss = GetValue(d, "current_loss");
                    double lengthLoss = GetValue(d, "length_loss");
                    double sectionLoss = GetValue(d, "section_loss");
                    double voltageLossVal = GetValue(d, "voltage_loss_val");
                    double cosPhiLoss = GetValue(d, "cos_phi_loss");
                    string phaseLoss = GetStringValue(s, "phase_loss");
                    if (cosPhiLoss == 0) cosPhiLoss = 0.95;
                    if (voltageLossVal == 0) voltageLossVal = 220;
                    if (sectionLoss == 0) sectionLoss = 2.5;
                    double resistivity = 0.0175;
                    double resistanceLine = 2 * lengthLoss * resistivity / sectionLoss;
                    double voltageLossPercent = currentLoss * resistanceLine * 100 / voltageLossVal;
                    result = voltageLossPercent;
                    return $"Потеря напряжения: ΔU = {result:F2} %\n" +
                           $"Допустимая потеря: 5%\n" +
                           $"Ток: {currentLoss} А\n" +
                           $"Длина линии: {lengthLoss} м\n" +
                           $"Сечение: {sectionLoss} мм²\n" +
                           $"Напряжение: {voltageLossVal} В\n" +
                           $"cos φ: {cosPhiLoss}\n" +
                           $"Сопротивление линии: {resistanceLine:F3} Ом\n" +
                           $"{(result <= 5 ? "✅ Потери в норме" : "❌ Требуется увеличение сечения")}";

                case "short_circuit":
                    double voltageSc = GetValue(d, "voltage_sc");
                    double cableLengthSc = GetValue(d, "cable_length_sc");
                    double cableSectionSc = GetValue(d, "cable_section_sc");
                    double transformerPower = GetValue(d, "transformer_power");
                    if (voltageSc == 0) voltageSc = 220;
                    if (cableSectionSc == 0) cableSectionSc = 10;
                    double cableResistance = 2 * cableLengthSc * 0.0175 / cableSectionSc;
                    double transformerResistance = 0.05;
                    double totalResistance = cableResistance + transformerResistance;
                    result = voltageSc / totalResistance;
                    double shortCircuitPower = result * voltageSc / 1000;
                    return $"Ток короткого замыкания: I_кз = {result:F0} А\n" +
                           $"Мощность КЗ: S_кз = {shortCircuitPower:F1} кВА\n" +
                           $"Напряжение: {voltageSc} В\n" +
                           $"Сопротивление линии: {cableResistance:F3} Ом\n" +
                           $"Сопротивление трансформатора: {transformerResistance} Ом\n" +
                           $"Рекомендуемый автомат: категория C, номинал не менее {Math.Ceiling(result / 10)} А";

                case "grounding_resistance":
                    double soilResistivityVal = GetValue(d, "soil_resistivity");
                    double electrodeLengthVal = GetValue(d, "electrode_length");
                    double electrodeDiameterVal = GetValue(d, "electrode_diameter") / 1000;
                    string soilType = GetStringValue(s, "soil_type");
                    if (soilResistivityVal == 0)
                    {
                        switch (soilType)
                        {
                            case "чернозем": soilResistivityVal = 50; break;
                            case "глина": soilResistivityVal = 60; break;
                            case "суглинок": soilResistivityVal = 100; break;
                            case "песок": soilResistivityVal = 400; break;
                            case "скальный": soilResistivityVal = 1000; break;
                            case "торф": soilResistivityVal = 30; break;
                            default: soilResistivityVal = 100; break;
                        }
                    }
                    if (electrodeLengthVal == 0) electrodeLengthVal = 2.5;
                    if (electrodeDiameterVal == 0) electrodeDiameterVal = 0.016;
                    result = (soilResistivityVal / (2 * Math.PI * electrodeLengthVal)) * (Math.Log(4 * electrodeLengthVal / electrodeDiameterVal));
                    return $"Сопротивление одиночного заземлителя: R = {result:F1} Ом\n" +
                           $"Тип грунта: {soilType} (ρ = {soilResistivityVal} Ом·м)\n" +
                           $"Длина электрода: {electrodeLengthVal} м\n" +
                           $"Диаметр электрода: {electrodeDiameterVal * 1000:F0} мм\n" +
                           $"Норма: 4 Ом\n" +
                           $"Требуется электродов: {Math.Ceiling(result / (4 * 0.7))} шт.";

                case "grounding_count":
                    double requiredResistance = GetValue(d, "required_resistance");
                    double singleResistanceVal = GetValue(d, "single_resistance");
                    double utilizationFactorG = GetValue(d, "utilization_factor_g");
                    if (requiredResistance == 0) requiredResistance = 4;
                    if (utilizationFactorG == 0) utilizationFactorG = 0.7;
                    result = Math.Ceiling(singleResistanceVal / (requiredResistance * utilizationFactorG));
                    return $"Требуемое количество заземлителей: n = {result} шт.\n" +
                           $"Требуемое сопротивление: {requiredResistance} Ом\n" +
                           $"Сопротивление одного электрода: {singleResistanceVal:F1} Ом\n" +
                           $"Коэффициент использования: {utilizationFactorG}\n" +
                           $"Рекомендуемое расстояние между электродами: 2.5-3 м";

                case "lightning_rod":
                    double rodHeight = GetValue(d, "rod_height");
                    double buildingHeightLight = GetValue(d, "building_height_light");
                    double protectionLevel = GetValue(d, "protection_level");
                    if (protectionLevel == 0) protectionLevel = 2;
                    double radiusCoeff = 1.2;
                    if (protectionLevel == 1) radiusCoeff = 1.5;
                    else if (protectionLevel == 2) radiusCoeff = 1.0;
                    else radiusCoeff = 0.8;
                    double effectiveHeight = Math.Max(rodHeight - buildingHeightLight, 0);
                    result = effectiveHeight * radiusCoeff;
                    return $"Зона защиты на высоте здания: R_з = {result:F1} м\n" +
                           $"Высота молниеотвода: {rodHeight} м\n" +
                           $"Высота здания: {buildingHeightLight} м\n" +
                           $"Эффективная высота: {effectiveHeight} м\n" +
                           $"Уровень защиты: {protectionLevel} (коэффициент {radiusCoeff})\n" +
                           $"При радиусе защиты {result:F1} м здание защищено";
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