using System;
using System.Collections.Generic;
using System.Linq;
using CivilEngineersTools.Models;
using CivilEngineersTools.Model; // Ваша EF модель

namespace CivilEngineersTools.Services
{
    public static class ProjectCalculator
    {
        /// <summary>
        /// Рассчитать нормы расхода на основе ВОР
        /// </summary>
        public static void CalculateConsumptionRates(ProjectCalculationState state)
        {
            state.ConsumptionRates.Clear();

            foreach (var work in state.WorkList)
            {
                var defaultRates = GetDefaultRatesForWork(work.Name);

                foreach (var rate in defaultRates)
                {
                    state.ConsumptionRates.Add(new ConsumptionRate
                    {
                        WorkName = work.Name,
                        MaterialName = rate.MaterialName,
                        MaterialUnit = rate.MaterialUnit,
                        RatePerUnitWork = rate.RatePerUnitWork
                    });
                }
            }
        }

        /// <summary>
        /// Рассчитать потребность в материалах с учётом остатков на складе
        /// </summary>
        public static void CalculateProcurementNeeds(ProjectCalculationState state)
        {
            var needs = new Dictionary<string, ProcurementNeed>();

            // 1. Суммируем требуемое количество по каждому материалу
            foreach (var rate in state.ConsumptionRates)
            {
                var work = state.WorkList.FirstOrDefault(w => w.Name == rate.WorkName);
                if (work == null) continue;

                double required = work.Quantity * rate.RatePerUnitWork;

                if (!needs.ContainsKey(rate.MaterialName))
                {
                    needs[rate.MaterialName] = new ProcurementNeed
                    {
                        MaterialName = rate.MaterialName,
                        Unit = rate.MaterialUnit,
                        Required = required,
                        InStock = 0,
                        ToOrder = required,
                        Price = GetMaterialPrice(rate.MaterialName)
                    };
                }
                else
                {
                    needs[rate.MaterialName].Required += required;
                    needs[rate.MaterialName].ToOrder += required;
                }
            }

            // 2. Если подключён склад — вычитаем остатки
            if (state.ConnectedWarehouseId.HasValue)
            {
                var stock = GetStockFromWarehouse(state.ConnectedWarehouseId.Value);
                foreach (var need in needs.Values)
                {
                    if (stock.ContainsKey(need.MaterialName))
                    {
                        need.InStock = stock[need.MaterialName];
                        need.ToOrder = need.Required - need.InStock;
                        if (need.ToOrder < 0) need.ToOrder = 0;
                    }
                }
            }

            // 3. Пересчитываем суммы
            foreach (var need in needs.Values)
            {
                need.Total = need.ToOrder * need.Price;
            }

            state.ProcurementNeeds.Clear();
            foreach (var need in needs.Values)
            {
                state.ProcurementNeeds.Add(need);
            }
        }

        /// <summary>
        /// Сформировать План-график закупок
        /// </summary>
        public static string GenerateProcurementPlan(ProjectCalculationState state, string projectName, List<ScheduleItem> schedule)
        {
            if (!schedule.Any()) return "Календарный план не сформирован";

            var startDate = schedule.Min(s => s.StartDate);
            var endDate = schedule.Max(s => s.EndDate);
            int totalDays = (int)(endDate - startDate).TotalDays + 1;

            var result = "╔══════════════════════════════════════════════════════════════════════════════════════════╗\n";
            result += $"║                         ПЛАН-ГРАФИК ПОСТАВКИ МАТЕРИАЛОВ                                 ║\n";
            result += $"║                         Проект: {projectName,-50}║\n";
            result += $"║                         Период: {startDate:dd.MM.yyyy} — {endDate:dd.MM.yyyy}                              ║\n";
            result += "╠══════════════════════════════════════════════════════════════════════════════════════════╣\n";

            // Заголовки недель (упрощённо)
            result += "║ Материал                    │ Ед. │ 1 нед │ 2 нед │ 3 нед │ 4 нед │ 5 нед │ 6 нед │ 7 нед │\n";
            result += "╠══════════════════════════════╪═════╪═══════╪═══════╪═══════╪═══════╪═══════╪═══════╪═══════╣\n";

            foreach (var need in state.ProcurementNeeds.Where(n => n.ToOrder > 0))
            {
                var weeklyNeeds = DistributeByWeeks(need.ToOrder, totalDays);
                result += $"║ {need.MaterialName,-28} │ {need.Unit,-3} │";
                foreach (var weekly in weeklyNeeds.Take(7))
                {
                    result += $" {weekly,5:F1} │";
                }
                result += "\n";
            }

            result += "╚══════════════════════════════╧═════╧═══════╧═══════╧═══════╧═══════╧═══════╧═══════╧═══════╝\n";
            return result;
        }

        /// <summary>
        /// Сформировать локальную смету (форма №4)
        /// </summary>
        public static string GenerateEstimate(ProjectCalculationState state, string projectName)
        {
            double totalByMaterials = state.ProcurementNeeds.Sum(n => n.Total);
            double overheads = totalByMaterials * 0.12;      // Накладные расходы 12%
            double plannedSavings = totalByMaterials * 0.08; // Плановые накопления 8%
            double totalWithOverheads = totalByMaterials + overheads + plannedSavings;
            double vat = totalWithOverheads * 0.20;          // НДС 20%
            double grandTotal = totalWithOverheads + vat;

            var result = "╔══════════════════════════════════════════════════════════════════════════════════════╗\n";
            result += $"║                         ЛОКАЛЬНАЯ СМЕТА № 1                                            ║\n";
            result += $"║                         Проект: {projectName,-50}║\n";
            result += $"║                         Составлена в текущих ценах                                    ║\n";
            result += "╠══════════════════════════════════════════════════════════════════════════════════════╣\n";
            result += "║  №  │ Наименование работ и затрат           │ Ед.изм.│ Кол-во │ Стоимость, руб.     ║\n";
            result += "╠══════════════════════════════════════════════════════════════════════════════════════╣\n";

            int i = 1;
            foreach (var need in state.ProcurementNeeds.Where(n => n.ToOrder > 0))
            {
                result += $"║ {i,-3} │ {need.MaterialName,-35} │ {need.Unit,-6} │ {need.ToOrder,-6:F2} │ {need.Total,-12:F2}      ║\n";
                i++;
            }

            result += "╠══════════════════════════════════════════════════════════════════════════════════════╣\n";
            result += $"║     │ ИТОГО прямые затраты                                      │ {totalByMaterials,-12:F2}      ║\n";
            result += $"║     │ Накладные расходы (12%)                                   │ {overheads,-12:F2}      ║\n";
            result += $"║     │ Плановые накопления (8%)                                  │ {plannedSavings,-12:F2}      ║\n";
            result += $"║     │ Всего с накладными и накоплениями                         │ {totalWithOverheads,-12:F2}      ║\n";
            result += $"║     │ НДС (20%)                                                │ {vat,-12:F2}      ║\n";
            result += "╠══════════════════════════════════════════════════════════════════════════════════════╣\n";
            result += $"║     │ ВСЕГО по смете                                            │ {grandTotal,-12:F2}      ║\n";
            result += "╚══════════════════════════════════════════════════════════════════════════════════════╝\n";

            return result;
        }

        /// <summary>
        /// Сформировать ведомость объёмов работ
        /// </summary>
        public static string GenerateWOR(ProjectCalculationState state, string projectName)
        {
            var result = "╔══════════════════════════════════════════════════════════════════════╗\n";
            result += $"║              ВЕДОМОСТЬ ОБЪЕМОВ РАБОТ (ВОР)                            ║\n";
            result += $"║              Проект: {projectName,-50}║\n";
            result += $"║              Дата: {DateTime.Now:dd.MM.yyyy}                                         ║\n";
            result += "╠══════════════════════════════════════════════════════════════════════╣\n";
            result += "║  №  │ Наименование работ                               │ Ед. │ Кол-во  ║\n";
            result += "╠══════════════════════════════════════════════════════════════════════╣\n";

            int i = 1;
            foreach (var work in state.WorkList)
            {
                result += $"║ {i,-3} │ {work.Name,-45} │ {work.Unit,-3} │ {work.Quantity,-6:F2}  ║\n";
                i++;
            }

            result += "╚══════════════════════════════════════════════════════════════════════╝\n";
            return result;
        }

        /// <summary>
        /// Сформировать нормы расхода материалов
        /// </summary>
        public static string GenerateConsumptionRatesReport(ProjectCalculationState state, string projectName)
        {
            var result = "╔════════════════════════════════════════════════════════════════════════════════╗\n";
            result += $"║                         НОРМЫ РАСХОДА МАТЕРИАЛОВ                                 ║\n";
            result += $"║                         Проект: {projectName,-50}║\n";
            result += "╠════════════════════════════════════════════════════════════════════════════════╣\n";
            result += "║ Наименование работы                    │ Материал              │ Норма │ Ед.   ║\n";
            result += "╠════════════════════════════════════════════════════════════════════════════════╣\n";

            foreach (var rate in state.ConsumptionRates)
            {
                result += $"║ {rate.WorkName,-35} │ {rate.MaterialName,-20} │ {rate.RatePerUnitWork,-5:F2} │ {rate.MaterialUnit,-3}   ║\n";
            }

            result += "╚════════════════════════════════════════════════════════════════════════════════╝\n";
            return result;
        }

        /// <summary>
        /// Сформировать потребность в материалах
        /// </summary>
        public static string GenerateProcurementNeedReport(ProjectCalculationState state, string projectName)
        {
            var result = "╔═════════════════════════════════════════════════════════════════════════════════════════╗\n";
            result += $"║                         ПОТРЕБНОСТЬ В МАТЕРИАЛАХ                                         ║\n";
            result += $"║                         Проект: {projectName,-50}║\n";
            result += "╠═════════════════════════════════════════════════════════════════════════════════════════╣\n";
            result += "║ Материал                    │ Ед. │ Требуется │ На складе │ К заказу │ Цена    │ Сумма    ║\n";
            result += "╠═════════════════════════════════════════════════════════════════════════════════════════╣\n";

            foreach (var need in state.ProcurementNeeds)
            {
                result += $"║ {need.MaterialName,-28} │ {need.Unit,-3} │ {need.Required,-8:F2} │ {need.InStock,-8:F2} │ " +
                         $"{need.ToOrder,-8:F2} │ {need.Price,-7:F2} │ {need.Total,-9:F2} ║\n";
            }

            result += "╚═════════════════════════════════════════════════════════════════════════════════════════╝\n";
            return result;
        }

        // ========== ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ ==========

        private static List<ConsumptionRate> GetDefaultRatesForWork(string workName)
        {
            var rates = new List<ConsumptionRate>();

            if (workName.Contains("Земляные") || workName.ToLower().Contains("котлован"))
            {
                rates.Add(new ConsumptionRate { MaterialName = "Песок", MaterialUnit = "м³", RatePerUnitWork = 1.2 });
                rates.Add(new ConsumptionRate { MaterialName = "Щебень фр.20-40", MaterialUnit = "м³", RatePerUnitWork = 0.8 });
            }
            else if (workName.Contains("Бетонные") || workName.Contains("фундамент"))
            {
                rates.Add(new ConsumptionRate { MaterialName = "Бетон М200", MaterialUnit = "м³", RatePerUnitWork = 1.05 });
                rates.Add(new ConsumptionRate { MaterialName = "Арматура d12", MaterialUnit = "т", RatePerUnitWork = 0.08 });
                rates.Add(new ConsumptionRate { MaterialName = "Доска опалубки", MaterialUnit = "м³", RatePerUnitWork = 0.025 });
            }
            else if (workName.Contains("Кирпичная") || workName.Contains("кладка"))
            {
                rates.Add(new ConsumptionRate { MaterialName = "Кирпич керамический", MaterialUnit = "тыс.шт", RatePerUnitWork = 0.4 });
                rates.Add(new ConsumptionRate { MaterialName = "Раствор кладочный", MaterialUnit = "м³", RatePerUnitWork = 0.25 });
                rates.Add(new ConsumptionRate { MaterialName = "Сетка кладочная", MaterialUnit = "м²", RatePerUnitWork = 2.5 });
            }
            else if (workName.Contains("Кровля"))
            {
                rates.Add(new ConsumptionRate { MaterialName = "Металлочерепица", MaterialUnit = "м²", RatePerUnitWork = 1.1 });
                rates.Add(new ConsumptionRate { MaterialName = "Утеплитель 150мм", MaterialUnit = "м³", RatePerUnitWork = 0.15 });
                rates.Add(new ConsumptionRate { MaterialName = "Пароизоляция", MaterialUnit = "м²", RatePerUnitWork = 1.2 });
            }
            else if (workName.Contains("Штукатурка"))
            {
                rates.Add(new ConsumptionRate { MaterialName = "Штукатурка цементная", MaterialUnit = "кг", RatePerUnitWork = 15 });
                rates.Add(new ConsumptionRate { MaterialName = "Грунтовка", MaterialUnit = "л", RatePerUnitWork = 0.3 });
            }
            else
            {
                rates.Add(new ConsumptionRate { MaterialName = "Прочие материалы", MaterialUnit = "шт", RatePerUnitWork = 1.0 });
            }

            return rates;
        }

        private static Dictionary<string, double> GetStockFromWarehouse(int warehouseId)
        {
            var stock = new Dictionary<string, double>();
            try
            {
                var context = DatabaseContext.GetContext();
                var contents = context.СодержимоеСклада
                    .Include("Товар")
                    .Where(c => c.Код_склада == warehouseId)
                    .ToList();

                foreach (var content in contents)
                {
                    if (content.Товар != null && content.Количество.HasValue)
                    {
                        stock[content.Товар.Название] = content.Количество.Value;
                    }
                }
            }
            catch { }
            return stock;
        }

        private static double GetMaterialPrice(string materialName)
        {
            try
            {
                var context = DatabaseContext.GetContext();
                var product = context.Товар.FirstOrDefault(p => p.Название.Contains(materialName));
                if (product != null) return (double)product.Цена;
            }
            catch { }

            // Значения по умолчанию
            if (materialName.Contains("Бетон")) return 4800;
            if (materialName.Contains("Кирпич")) return 16;
            if (materialName.Contains("Песок")) return 850;
            if (materialName.Contains("Щебень")) return 1300;
            if (materialName.Contains("Металлочерепица")) return 550;
            if (materialName.Contains("Арматура")) return 65;
            if (materialName.Contains("Утеплитель")) return 2200;
            return 100;
        }

        private static List<double> DistributeByWeeks(double total, int totalDays)
        {
            var weeks = (int)Math.Ceiling(totalDays / 7.0);
            var distribution = new List<double>();
            double perWeek = total / weeks;

            for (int i = 0; i < weeks && i < 8; i++)
            {
                distribution.Add(perWeek);
            }

            return distribution;
        }
    }
}