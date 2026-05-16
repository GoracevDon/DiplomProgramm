using System;
using System.Collections.Generic;
using System.Windows.Controls;

namespace CivilEngineersTools.CalculatorEngine
{
    public class GasCalculator : BaseCalculator
    {
        private string _calculationId;

        public GasCalculator(string calculationId)
        {
            _calculationId = calculationId;
            SetTitle();
        }

        private void SetTitle()
        {
            switch (_calculationId)
            {
                case "gas_flow": Title = "Часовой расход газа"; break;
                case "gas_pipe_diameter": Title = "Диаметр газопровода"; break;
                case "gas_pressure_loss": Title = "Потеря давления в газопроводе"; break;
                case "gas_equivalent_length": Title = "Эквивалентная длина газопровода"; break;
                default: Title = "Газовый расчет"; break;
            }
        }

        public override void LoadInputs(StackPanel panel, Dictionary<string, TextBox> inputs, Dictionary<string, ComboBox> comboBoxes)
        {
            switch (_calculationId)
            {
                case "gas_flow":
                    AddInput(panel, inputs, "power", "Тепловая мощность (кВт):");
                    AddInput(panel, inputs, "efficiency", "КПД оборудования (%):");
                    AddComboBox(panel, comboBoxes, "gas_type", "Тип газа:", new[] {
                        "Природный", "Сжиженный пропан", "Сжиженный бутан" });
                    AddComboBox(panel, comboBoxes, "equipment_type", "Тип оборудования:", new[] {
                        "Котел отопления", "Газовая плита", "Колонка", "Конвектор" });
                    AddInput(panel, inputs, "heating_area", "Отапливаемая площадь (м²):");
                    AddInput(panel, inputs, "cooking_burners", "Количество конфорок (для плиты):");
                    AddInput(panel, inputs, "water_flow_rate", "Расход воды (л/мин для колонки):");
                    break;

                case "gas_pipe_diameter":
                    AddInput(panel, inputs, "gas_flow_diam", "Расход газа (м³/ч для природного, кг/ч для сжиженного):");
                    AddInput(panel, inputs, "pipe_length_diam", "Длина газопровода (м):");
                    AddInput(panel, inputs, "pressure_drop_allowed", "Допустимая потеря давления (Па):");
                    AddComboBox(panel, comboBoxes, "gas_type_diam", "Тип газа:", new[] {
                        "Природный", "Сжиженный пропан", "Сжиженный бутан" });
                    break;

                case "gas_pressure_loss":
                    AddInput(panel, inputs, "gas_flow_loss", "Расход газа (м³/ч):");
                    AddInput(panel, inputs, "pipe_diameter_loss", "Диаметр трубы (мм):");
                    AddInput(panel, inputs, "pipe_length_loss", "Длина трубы (м):");
                    AddInput(panel, inputs, "gas_density", "Плотность газа (кг/м³):");
                    AddComboBox(panel, comboBoxes, "pipe_material_loss", "Материал трубы:", new[] {
                        "Сталь", "Полиэтилен", "Медь" });
                    break;

                case "gas_equivalent_length":
                    AddInput(panel, inputs, "pipe_diameter_eq", "Диаметр трубы (мм):");
                    AddInput(panel, inputs, "fittings_count_eq", "Количество фитингов:");
                    AddComboBox(panel, comboBoxes, "fitting_type_eq", "Тип фитинга:", new[] {
                        "Поворот 90°", "Тройник", "Ответвление", "Задвижка", "Сужение" });
                    break;
            }
        }

        public override string Calculate(Dictionary<string, double> d, Dictionary<string, string> s)
        {
            double result = 0;

            switch (_calculationId)
            {
                case "gas_flow":
                    double power = GetValue(d, "power");
                    double efficiency = GetValue(d, "efficiency");
                    string gasType = GetStringValue(s, "gas_type");
                    string equipmentType = GetStringValue(s, "equipment_type");
                    double heatingArea = GetValue(d, "heating_area");
                    double cookingBurners = GetValue(d, "cooking_burners");
                    double waterFlowRate = GetValue(d, "water_flow_rate");

                    if (efficiency == 0) efficiency = 92;

                    double calorificValue = 0;
                    string gasUnit = "";

                    if (gasType == "природный")
                    {
                        calorificValue = 9.3;
                        gasUnit = "м³";
                    }
                    else if (gasType == "сжиженный пропан")
                    {
                        calorificValue = 13.3;
                        gasUnit = "кг";
                    }
                    else
                    {
                        calorificValue = 12.8;
                        gasUnit = "кг";
                    }

                    double boilerPower = 0;
                    if (power == 0 && heatingArea > 0)
                    {
                        boilerPower = heatingArea * 0.1;
                        power = boilerPower;
                    }
                    else if (power == 0 && equipmentType == "газовая плита")
                    {
                        if (cookingBurners > 0) power = cookingBurners * 1.5;
                        else power = 6;
                    }
                    else if (power == 0 && equipmentType == "колонка")
                    {
                        if (waterFlowRate > 0) power = waterFlowRate * 25 / 10;
                        else power = 20;
                    }
                    else if (power == 0)
                    {
                        power = 24;
                    }

                    result = power / (calorificValue * (efficiency / 100));

                    string equipmentInfo = "";
                    string consumptionInfo = "";

                    if (equipmentType == "котел отопления")
                    {
                        equipmentInfo = $"Отапливаемая площадь: {heatingArea} м²\nРекомендуемая мощность котла: {heatingArea * 0.1:F1} кВт";
                        double monthlyConsumption = result * 24 * 30;
                        double seasonalConsumption = monthlyConsumption * 7;
                        double yearlyCost = 0;
                        if (gasType == "природный")
                        {
                            double gasPrice = 7.5;
                            yearlyCost = seasonalConsumption * gasPrice;
                            consumptionInfo = $"\n\nОРИЕНТИРОВОЧНЫЙ РАСХОД:\n" +
                                             $"В сутки: {result * 24:F2} {gasUnit}\n" +
                                             $"В месяц: {monthlyConsumption:F1} {gasUnit}\n" +
                                             $"За отопительный сезон (7 мес): {seasonalConsumption:F0} {gasUnit}\n" +
                                             $"Затраты на газ за сезон: ~{yearlyCost:F0} руб.";
                        }
                        else
                        {
                            double gasPrice = 38;
                            double kgPerYear = seasonalConsumption;
                            double litersPerYear = kgPerYear / 0.54;
                            yearlyCost = kgPerYear * gasPrice;
                            consumptionInfo = $"\n\nОРИЕНТИРОВОЧНЫЙ РАСХОД:\n" +
                                             $"В сутки: {result * 24:F2} {gasUnit}\n" +
                                             $"В месяц: {monthlyConsumption:F1} {gasUnit}\n" +
                                             $"За отопительный сезон (7 мес): {seasonalConsumption:F0} {gasUnit}\n" +
                                             $"В литрах за сезон: {litersPerYear:F0} л\n" +
                                             $"Затраты на газ за сезон: ~{yearlyCost:F0} руб.";
                        }
                    }
                    else if (equipmentType == "газовая плита")
                    {
                        equipmentInfo = "Расчет для 4-конфорочной плиты";
                        double dailyCooking = result * 1.5;
                        double monthlyCooking = dailyCooking * 30;
                        consumptionInfo = $"\n\nОРИЕНТИРОВОЧНЫЙ РАСХОД:\n" +
                                         $"В день (1.5 часа готовки): {dailyCooking:F2} {gasUnit}\n" +
                                         $"В месяц: {monthlyCooking:F1} {gasUnit}";
                    }
                    else if (equipmentType == "колонка")
                    {
                        equipmentInfo = "Расчет для проточного водонагревателя";
                        double dailyHotWater = result * 2;
                        double monthlyHotWater = dailyHotWater * 30;
                        consumptionInfo = $"\n\nОРИЕНТИРОВОЧНЫЙ РАСХОД:\n" +
                                         $"В день (2 часа работы): {dailyHotWater:F2} {gasUnit}\n" +
                                         $"В месяц: {monthlyHotWater:F1} {gasUnit}";
                    }
                    else
                    {
                        equipmentInfo = "Расчет для газового конвектора";
                    }

                    return $"ЧАСОВОЙ РАСХОД ГАЗА: V = {result:F3} {gasUnit}/ч\n" +
                           $"Тепловая мощность: {power:F1} кВт\n" +
                           $"Тип газа: {gasType}\n" +
                           $"Теплотворная способность: {calorificValue} кВт·ч/{gasUnit}\n" +
                           $"КПД оборудования: {efficiency}%\n" +
                           $"Тип оборудования: {equipmentType}\n" +
                           $"{equipmentInfo}\n" +
                           $"{consumptionInfo}\n\n" +
                           $"ПРИМЕЧАНИЕ: Расчет приблизительный. Для точного расчета необходимы данные от газовой службы.";

                case "gas_pipe_diameter":
                    double gasFlowDiam = GetValue(d, "gas_flow_diam");
                    double pipeLengthDiam = GetValue(d, "pipe_length_diam");
                    double pressureDropAllowed = GetValue(d, "pressure_drop_allowed");
                    string gasTypeDiam = GetStringValue(s, "gas_type_diam");

                    if (pressureDropAllowed == 0) pressureDropAllowed = 200;
                    if (pipeLengthDiam == 0) pipeLengthDiam = 20;

                    double densityGas = 0.73;
                    if (gasTypeDiam == "сжиженный пропан") densityGas = 2.0;
                    else if (gasTypeDiam == "сжиженный бутан") densityGas = 2.5;

                    double velocityGas = 5;
                    double gasFlowM3S = 0;
                    if (gasTypeDiam == "природный")
                    {
                        gasFlowM3S = gasFlowDiam / 3600;
                    }
                    else
                    {
                        gasFlowM3S = gasFlowDiam / (densityGas * 3600);
                    }

                    double requiredArea = gasFlowM3S / velocityGas;
                    result = Math.Sqrt(4 * requiredArea / Math.PI) * 1000;

                    double[] standardPipeDiams = { 15, 20, 25, 32, 40, 50, 65, 80, 100 };
                    double selectedDiam = 20;
                    foreach (var diam in standardPipeDiams)
                    {
                        if (diam >= result)
                        {
                            selectedDiam = diam;
                            break;
                        }
                    }

                    double actualVelocity = gasFlowM3S / (Math.PI * Math.Pow(selectedDiam / 1000, 2) / 4);
                    double pressureLossCheck = 0.02 * (pipeLengthDiam / (selectedDiam / 1000)) * (actualVelocity * actualVelocity * densityGas / 2);

                    return $"РЕКОМЕНДУЕМЫЙ ДИАМЕТР ГАЗОПРОВОДА: DN{selectedDiam} мм\n" +
                           $"Расчетный диаметр: {result:F1} мм\n" +
                           $"Расход газа: {gasFlowDiam} {(gasTypeDiam == "природный" ? "м³/ч" : "кг/ч")}\n" +
                           $"Длина газопровода: {pipeLengthDiam} м\n" +
                           $"Потеря давления: {pressureLossCheck:F0} Па (допустимо {pressureDropAllowed} Па)\n" +
                           $"Скорость газа: {actualVelocity:F2} м/с\n" +
                           $"Тип газа: {gasTypeDiam}\n" +
                           $"{(pressureLossCheck <= pressureDropAllowed ? "✅ Потери давления в норме" : "❌ Требуется увеличение диаметра")}";

                case "gas_pressure_loss":
                    double gasFlowLoss = GetValue(d, "gas_flow_loss");
                    double pipeDiameterLoss = GetValue(d, "pipe_diameter_loss");
                    double pipeLengthLoss = GetValue(d, "pipe_length_loss");
                    double gasDensity = GetValue(d, "gas_density");
                    string pipeMaterialLoss = GetStringValue(s, "pipe_material_loss");

                    if (pipeDiameterLoss == 0) pipeDiameterLoss = 25;
                    if (gasDensity == 0) gasDensity = 0.73;

                    double velocityLoss = gasFlowLoss / 3600 / (Math.PI * Math.Pow(pipeDiameterLoss / 1000, 2) / 4);
                    double lambdaLoss = 0.02;
                    if (pipeMaterialLoss == "полиэтилен") lambdaLoss = 0.015;
                    else if (pipeMaterialLoss == "медь") lambdaLoss = 0.018;

                    double reynoldsLoss = velocityLoss * (pipeDiameterLoss / 1000) / 1.5e-5;
                    if (reynoldsLoss < 2000) lambdaLoss = 64 / reynoldsLoss;

                    result = lambdaLoss * (pipeLengthLoss / (pipeDiameterLoss / 1000)) * (velocityLoss * velocityLoss * gasDensity / 2);

                    return $"Потеря давления в газопроводе: ΔP = {result:F1} Па\n" +
                           $"Расход газа: {gasFlowLoss} м³/ч\n" +
                           $"Диаметр трубы: {pipeDiameterLoss} мм\n" +
                           $"Длина трубы: {pipeLengthLoss} м\n" +
                           $"Скорость газа: {velocityLoss:F2} м/с\n" +
                           $"Материал трубы: {pipeMaterialLoss}\n" +
                           $"Число Рейнольдса: {reynoldsLoss:F0}\n" +
                           $"Коэффициент гидравлического трения: λ = {lambdaLoss:F4}";

                case "gas_equivalent_length":
                    double pipeDiameterEq = GetValue(d, "pipe_diameter_eq");
                    int fittingsCount = (int)GetValue(d, "fittings_count_eq");
                    string fittingTypeEq = GetStringValue(s, "fitting_type_eq");

                    double equivalentLength = 0;
                    if (fittingTypeEq == "поворот 90°") equivalentLength = 1.5;
                    else if (fittingTypeEq == "тройник") equivalentLength = 2.0;
                    else if (fittingTypeEq == "ответвление") equivalentLength = 1.0;
                    else if (fittingTypeEq == "задвижка") equivalentLength = 0.5;
                    else if (fittingTypeEq == "сужение") equivalentLength = 0.8;

                    result = equivalentLength * fittingsCount * pipeDiameterEq / 25;

                    return $"Эквивалентная длина местных сопротивлений: L_экв = {result:F1} м\n" +
                           $"Тип фитинга: {fittingTypeEq} (ξ_экв = {equivalentLength} м)\n" +
                           $"Количество фитингов: {fittingsCount}\n" +
                           $"Диаметр трубы: {pipeDiameterEq} мм\n" +
                           $"Используется для расчета общих потерь в газопроводе\n" +
                           $"Общая расчетная длина: L_расч = L_геом + L_экв";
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