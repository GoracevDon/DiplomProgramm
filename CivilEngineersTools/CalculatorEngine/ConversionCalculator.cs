using System;
using System.Collections.Generic;
using System.Windows.Controls;

namespace CivilEngineersTools.CalculatorEngine
{
    public class ConversionCalculator : BaseCalculator
    {
        private string _calculationId;

        public ConversionCalculator(string calculationId)
        {
            _calculationId = calculationId;
            SetTitle();
        }

        private void SetTitle()
        {
            switch (_calculationId)
            {
                case "units_converter": Title = "Конвертер единиц измерения"; break;
                case "density_converter": Title = "Конвертер плотностей (объем → вес)"; break;
                case "currency_converter": Title = "Конвертер валют"; break;
                case "linear_to_square": Title = "Перевод погонных метров в квадратные"; break;
                case "linear_to_cubic": Title = "Перевод погонных метров в кубические"; break;
                case "mass_to_volume": Title = "Расчет объема по массе и плотности"; break;
                default: Title = "Конвертационный расчет"; break;
            }
        }

        public override void LoadInputs(StackPanel panel, Dictionary<string, TextBox> inputs, Dictionary<string, ComboBox> comboBoxes)
        {
            switch (_calculationId)
            {
                case "units_converter":
                    AddInput(panel, inputs, "value", "Значение:");
                    AddComboBox(panel, comboBoxes, "from_unit", "Из:", new[] {
                        "м", "мм", "см", "км",
                        "м²", "см²", "мм²", "га",
                        "м³", "см³", "л",
                        "кг", "т", "г",
                        "Па", "кПа", "МПа", "бар", "атм",
                        "°C", "°F", "K" });
                    AddComboBox(panel, comboBoxes, "to_unit", "В:", new[] {
                        "м", "мм", "см", "км",
                        "м²", "см²", "мм²", "га",
                        "м³", "см³", "л",
                        "кг", "т", "г",
                        "Па", "кПа", "МПа", "бар", "атм",
                        "°C", "°F", "K" });
                    break;

                case "density_converter":
                    AddInput(panel, inputs, "volume", "Объем (м³):");
                    AddComboBox(panel, comboBoxes, "material_density", "Материал:", new[] {
                        "Вода", "Бетон тяжелый", "Бетон легкий", "Кирпич керамический",
                        "Песок сухой", "Песок влажный", "Щебень гранитный", "Щебень известняковый",
                        "Грунт сухой", "Грунт влажный", "Снег рыхлый", "Лед",
                        "Сталь", "Древесина сосна", "Древесина дуб", "Пенобетон",
                        "Керамзит", "Гравий", "Цемент" });
                    AddInput(panel, inputs, "custom_density", "Или введите плотность (кг/м³):");
                    break;

                case "currency_converter":
                    AddInput(panel, inputs, "amount", "Сумма:");
                    AddComboBox(panel, comboBoxes, "from_currency", "Из валюты:", new[] {
                        "RUB", "USD", "EUR", "CNY", "GBP", "KZT", "BYN" });
                    AddComboBox(panel, comboBoxes, "to_currency", "В валюту:", new[] {
                        "RUB", "USD", "EUR", "CNY", "GBP", "KZT", "BYN" });
                    AddInput(panel, inputs, "custom_rate", "Или введите курс (опционально):");
                    break;

                case "linear_to_square":
                    AddInput(panel, inputs, "linear_meters", "Погонные метры (м):");
                    AddInput(panel, inputs, "width_mm", "Ширина (мм):");
                    AddComboBox(panel, comboBoxes, "material_type_sq", "Тип материала:", new[] {
                        "Доска обрезная", "Линолеум", "Плинтус", "Профиль", "Труба", "Обои" });
                    break;

                case "linear_to_cubic":
                    AddInput(panel, inputs, "linear_meters_cub", "Погонные метры (м):");
                    AddInput(panel, inputs, "width_mm_cub", "Ширина (мм):");
                    AddInput(panel, inputs, "height_mm_cub", "Высота/толщина (мм):");
                    AddComboBox(panel, comboBoxes, "material_type_cub", "Тип материала:", new[] {
                        "Брус", "Доска", "Бревно", "Труба", "Швеллер", "Двутавр" });
                    break;

                case "mass_to_volume":
                    AddInput(panel, inputs, "mass", "Масса (кг):");
                    AddInput(panel, inputs, "density_mass", "Плотность (кг/м³):");
                    AddComboBox(panel, comboBoxes, "material_mass", "Материал:", new[] {
                        "Вода", "Бетон", "Песок", "Щебень", "Грунт", "Сталь", "Древесина" });
                    break;
            }
        }

        public override string Calculate(Dictionary<string, double> d, Dictionary<string, string> s)
        {
            double result = 0;

            switch (_calculationId)
            {
                case "units_converter":
                    double value = GetValue(d, "value");
                    string fromUnit = GetStringValue(s, "from_unit");
                    string toUnit = GetStringValue(s, "to_unit");

                    result = ConvertUnits(value, fromUnit, toUnit);

                    return $"РЕЗУЛЬТАТ КОНВЕРТАЦИИ:\n\n" +
                           $"{value:F6} {fromUnit} = {result:F8} {toUnit}\n\n" +
                           $"Формула: {value} × {GetConversionFactor(fromUnit, toUnit):F8} = {result:F8}";

                case "density_converter":
                    double volume = GetValue(d, "volume");
                    string material = GetStringValue(s, "material_density");
                    double customDensity = GetValue(d, "custom_density");

                    double density = 0;
                    string materialName = "";

                    if (customDensity > 0)
                    {
                        density = customDensity;
                        materialName = "Пользовательский материал";
                    }
                    else
                    {
                        switch (material)
                        {
                            case "вода": density = 1000; materialName = "Вода"; break;
                            case "бетон тяжелый": density = 2400; materialName = "Бетон тяжелый"; break;
                            case "бетон легкий": density = 1600; materialName = "Бетон легкий"; break;
                            case "кирпич керамический": density = 1700; materialName = "Кирпич керамический"; break;
                            case "песок сухой": density = 1440; materialName = "Песок сухой"; break;
                            case "песок влажный": density = 1600; materialName = "Песок влажный"; break;
                            case "щебень гранитный": density = 1400; materialName = "Щебень гранитный"; break;
                            case "щебень известняковый": density = 1300; materialName = "Щебень известняковый"; break;
                            case "грунт сухой": density = 1400; materialName = "Грунт сухой"; break;
                            case "грунт влажный": density = 1800; materialName = "Грунт влажный"; break;
                            case "снег рыхлый": density = 150; materialName = "Снег рыхлый"; break;
                            case "лед": density = 917; materialName = "Лед"; break;
                            case "сталь": density = 7850; materialName = "Сталь"; break;
                            case "древесина сосна": density = 520; materialName = "Древесина (сосна)"; break;
                            case "древесина дуб": density = 750; materialName = "Древесина (дуб)"; break;
                            case "пенобетон": density = 600; materialName = "Пенобетон"; break;
                            case "керамзит": density = 400; materialName = "Керамзит"; break;
                            case "гравий": density = 1500; materialName = "Гравий"; break;
                            case "цемент": density = 1200; materialName = "Цемент"; break;
                            default: density = 1000; materialName = "Вода (по умолчанию)"; break;
                        }
                    }

                    result = volume * density;
                    double weightInTons = result / 1000;

                    return $"ВЕС МАТЕРИАЛА:\n\n" +
                           $"Результат: {result:F2} кг ({weightInTons:F3} т)\n\n" +
                           $"Исходные данные:\n" +
                           $"Материал: {materialName}\n" +
                           $"Объем: {volume:F3} м³\n" +
                           $"Плотность: {density} кг/м³\n\n" +
                           $"Формула: Вес = Объем × Плотность\n" +
                           $"{volume} м³ × {density} кг/м³ = {result:F2} кг\n\n" +
                           $"Дополнительно:\n" +
                           $"Масса в тоннах: {weightInTons:F3} т\n" +
                           $"Масса в граммах: {result * 1000:F0} г";

                case "currency_converter":
                    double amount = GetValue(d, "amount");
                    string fromCurrency = GetStringValue(s, "from_currency");
                    string toCurrency = GetStringValue(s, "to_currency");
                    double customRate = GetValue(d, "custom_rate");

                    if (amount == 0) amount = 1;

                    double rate = 1;
                    string rateSource = "";

                    if (customRate > 0)
                    {
                        rate = customRate;
                        rateSource = "пользовательский";
                    }
                    else
                    {
                        var rates = new Dictionary<string, double>();
                        rates["RUB_USD"] = 0.011;
                        rates["RUB_EUR"] = 0.0095;
                        rates["RUB_CNY"] = 0.075;
                        rates["RUB_GBP"] = 0.0082;
                        rates["RUB_KZT"] = 4.8;
                        rates["RUB_BYN"] = 0.034;
                        rates["USD_RUB"] = 90;
                        rates["USD_EUR"] = 0.92;
                        rates["USD_CNY"] = 7.2;
                        rates["USD_GBP"] = 0.79;
                        rates["EUR_RUB"] = 98;
                        rates["EUR_USD"] = 1.09;
                        rates["EUR_CNY"] = 7.8;
                        rates["CNY_RUB"] = 13.2;
                        rates["CNY_USD"] = 0.14;
                        rates["CNY_EUR"] = 0.13;

                        string key = $"{fromCurrency}_{toCurrency}";
                        if (rates.ContainsKey(key))
                            rate = rates[key];
                        else if (rates.ContainsKey($"{toCurrency}_{fromCurrency}"))
                            rate = 1 / rates[$"{toCurrency}_{fromCurrency}"];
                        else
                            rate = 90;
                        rateSource = "ориентировочный";
                    }

                    result = amount * rate;

                    string currencySymbol = toCurrency == "RUB" ? "₽" : (toCurrency == "USD" ? "$" : (toCurrency == "EUR" ? "€" : ""));

                    return $"КОНВЕРТАЦИЯ ВАЛЮТ:\n\n" +
                           $"{amount:F2} {fromCurrency} = {result:F2} {toCurrency} {currencySymbol}\n\n" +
                           $"Курс ({rateSource}): 1 {fromCurrency} = {rate:F4} {toCurrency}\n\n" +
                           $"ПРИМЕЧАНИЕ: Курсы являются ориентировочными.\n" +
                           $"Для точного расчета используйте актуальные курсы банков.";

                case "linear_to_square":
                    double linearMeters = GetValue(d, "linear_meters");
                    double widthMm = GetValue(d, "width_mm");
                    string materialTypeSq = GetStringValue(s, "material_type_sq");

                    double widthM = widthMm / 1000;
                    result = linearMeters * widthM;

                    double squareMeters = result;
                    double priceEstimate = 0;
                    string priceNote = "";

                    if (materialTypeSq == "доска обрезная")
                    {
                        priceEstimate = result * 800;
                        priceNote = "Средняя цена доски ~800 руб/м²";
                    }
                    else if (materialTypeSq == "линолеум")
                    {
                        priceEstimate = result * 500;
                        priceNote = "Средняя цена линолеума ~500 руб/м²";
                    }
                    else if (materialTypeSq == "плинтус")
                    {
                        priceEstimate = linearMeters * 50;
                        priceNote = "Средняя цена плинтуса ~50 руб/п.м";
                    }
                    else if (materialTypeSq == "обои")
                    {
                        priceEstimate = result * 200;
                        priceNote = "Средняя цена обоев ~200 руб/м²";
                    }

                    return $"ПЕРЕВОД ПОГОННЫХ МЕТРОВ В КВАДРАТНЫЕ:\n\n" +
                           $"Результат: {squareMeters:F3} м²\n\n" +
                           $"Исходные данные:\n" +
                           $"Погонные метры: {linearMeters:F2} м\n" +
                           $"Ширина: {widthMm:F0} мм ({widthM:F3} м)\n" +
                           $"Тип материала: {materialTypeSq}\n\n" +
                           $"Формула:\n" +
                           $"Площадь (м²) = Погонные метры (м) × Ширина (м)\n" +
                           $"{linearMeters:F2} × {widthM:F4} = {squareMeters:F3} м²\n\n" +
                           $"Обратный пересчет:\n" +
                           $"{squareMeters:F3} м² ÷ {widthM:F4} м = {linearMeters:F2} п.м\n\n" +
                           $"ОРИЕНТИРОВОЧНАЯ СТОИМОСТЬ:\n" +
                           $"{priceNote}\n" +
                           $"Примерная стоимость: {priceEstimate:F0} руб.";

                case "linear_to_cubic":
                    double linearMetersCub = GetValue(d, "linear_meters_cub");
                    double widthMmCub = GetValue(d, "width_mm_cub");
                    double heightMmCub = GetValue(d, "height_mm_cub");
                    string materialTypeCub = GetStringValue(s, "material_type_cub");

                    double widthMCub = widthMmCub / 1000;
                    double heightMCub = heightMmCub / 1000;
                    result = linearMetersCub * widthMCub * heightMCub;

                    double cubicMeters = result;
                    double priceEstimateCub = 0;
                    string priceNoteCub = "";

                    if (materialTypeCub == "брус")
                    {
                        priceEstimateCub = result * 12000;
                        priceNoteCub = "Средняя цена бруса ~12000 руб/м³";
                    }
                    else if (materialTypeCub == "доска")
                    {
                        priceEstimateCub = result * 10000;
                        priceNoteCub = "Средняя цена доски ~10000 руб/м³";
                    }
                    else if (materialTypeCub == "бревно")
                    {
                        priceEstimateCub = result * 8000;
                        priceNoteCub = "Средняя цена бревна ~8000 руб/м³";
                    }

                    return $"ПЕРЕВОД ПОГОННЫХ МЕТРОВ В КУБИЧЕСКИЕ:\n\n" +
                           $"Результат: {cubicMeters:F3} м³\n\n" +
                           $"Исходные данные:\n" +
                           $"Погонные метры: {linearMetersCub:F2} м\n" +
                           $"Ширина: {widthMmCub:F0} мм ({widthMCub:F3} м)\n" +
                           $"Высота/толщина: {heightMmCub:F0} мм ({heightMCub:F3} м)\n" +
                           $"Тип материала: {materialTypeCub}\n\n" +
                           $"Формула:\n" +
                           $"Объем (м³) = Погонные метры × Ширина × Высота\n" +
                           $"{linearMetersCub:F2} × {widthMCub:F3} × {heightMCub:F3} = {cubicMeters:F3} м³\n\n" +
                           $"Обратный пересчет:\n" +
                           $"{cubicMeters:F3} м³ ÷ ({widthMCub:F3} × {heightMCub:F3}) = {linearMetersCub:F2} п.м\n\n" +
                           $"ОРИЕНТИРОВОЧНАЯ СТОИМОСТЬ:\n" +
                           $"{priceNoteCub}\n" +
                           $"Примерная стоимость: {priceEstimateCub:F0} руб.";

                case "mass_to_volume":
                    double mass = GetValue(d, "mass");
                    double densityMass = GetValue(d, "density_mass");
                    string materialMass = GetStringValue(s, "material_mass");

                    if (densityMass == 0)
                    {
                        switch (materialMass)
                        {
                            case "вода": densityMass = 1000; break;
                            case "бетон": densityMass = 2400; break;
                            case "песок": densityMass = 1440; break;
                            case "щебень": densityMass = 1400; break;
                            case "грунт": densityMass = 1600; break;
                            case "сталь": densityMass = 7850; break;
                            case "древесина": densityMass = 550; break;
                            default: densityMass = 1000; break;
                        }
                    }

                    result = mass / densityMass;
                    double liters = result * 1000;

                    return $"РАСЧЕТ ОБЪЕМА ПО МАССЕ И ПЛОТНОСТИ:\n\n" +
                           $"Результат: {result:F3} м³ ({liters:F0} л)\n\n" +
                           $"Исходные данные:\n" +
                           $"Масса: {mass} кг\n" +
                           $"Материал: {materialMass}\n" +
                           $"Плотность: {densityMass} кг/м³\n\n" +
                           $"Формула:\n" +
                           $"Объем (м³) = Масса (кг) ÷ Плотность (кг/м³)\n" +
                           $"{mass} ÷ {densityMass} = {result:F3} м³";
            }

            return "Расчет не найден";
        }

        private double ConvertUnits(double value, string fromUnit, string toUnit)
        {
            if (fromUnit == toUnit) return value;

            // Длина
            double meters = 0;
            if (fromUnit == "м") meters = value;
            else if (fromUnit == "мм") meters = value / 1000;
            else if (fromUnit == "см") meters = value / 100;
            else if (fromUnit == "км") meters = value * 1000;

            if (toUnit == "м") return meters;
            if (toUnit == "мм") return meters * 1000;
            if (toUnit == "см") return meters * 100;
            if (toUnit == "км") return meters / 1000;

            // Площадь
            double squareMeters = 0;
            if (fromUnit == "м²") squareMeters = value;
            else if (fromUnit == "см²") squareMeters = value / 10000;
            else if (fromUnit == "мм²") squareMeters = value / 1000000;
            else if (fromUnit == "га") squareMeters = value * 10000;

            if (toUnit == "м²") return squareMeters;
            if (toUnit == "см²") return squareMeters * 10000;
            if (toUnit == "мм²") return squareMeters * 1000000;
            if (toUnit == "га") return squareMeters / 10000;

            // Объем
            double cubicMeters = 0;
            if (fromUnit == "м³") cubicMeters = value;
            else if (fromUnit == "см³") cubicMeters = value / 1000000;
            else if (fromUnit == "л") cubicMeters = value / 1000;

            if (toUnit == "м³") return cubicMeters;
            if (toUnit == "см³") return cubicMeters * 1000000;
            if (toUnit == "л") return cubicMeters * 1000;

            // Масса
            double kilograms = 0;
            if (fromUnit == "кг") kilograms = value;
            else if (fromUnit == "т") kilograms = value * 1000;
            else if (fromUnit == "г") kilograms = value / 1000;

            if (toUnit == "кг") return kilograms;
            if (toUnit == "т") return kilograms / 1000;
            if (toUnit == "г") return kilograms * 1000;

            // Давление
            double pascals = 0;
            if (fromUnit == "па") pascals = value;
            else if (fromUnit == "кпа") pascals = value * 1000;
            else if (fromUnit == "мпа") pascals = value * 1000000;
            else if (fromUnit == "бар") pascals = value * 100000;
            else if (fromUnit == "атм") pascals = value * 101325;

            if (toUnit == "па") return pascals;
            if (toUnit == "кпа") return pascals / 1000;
            if (toUnit == "мпа") return pascals / 1000000;
            if (toUnit == "бар") return pascals / 100000;
            if (toUnit == "атм") return pascals / 101325;

            // Температура
            if (fromUnit == "°c" && toUnit == "°f") return value * 9 / 5 + 32;
            if (fromUnit == "°c" && toUnit == "k") return value + 273.15;
            if (fromUnit == "°f" && toUnit == "°c") return (value - 32) * 5 / 9;
            if (fromUnit == "°f" && toUnit == "k") return (value - 32) * 5 / 9 + 273.15;
            if (fromUnit == "k" && toUnit == "°c") return value - 273.15;
            if (fromUnit == "k" && toUnit == "°f") return (value - 273.15) * 9 / 5 + 32;

            return value;
        }

        private double GetConversionFactor(string fromUnit, string toUnit)
        {
            if (fromUnit == toUnit) return 1;

            double testValue = 1;
            double result = ConvertUnits(testValue, fromUnit, toUnit);
            return result;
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