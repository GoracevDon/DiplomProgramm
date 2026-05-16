using System;
using System.Collections.ObjectModel;

namespace CivilEngineersTools.Models
{
    /// <summary>
    /// Состояние расчётов проекта (хранится в памяти при открытом проекте)
    /// </summary>
    public class ProjectCalculationState
    {
        public ObservableCollection<WorkItem> WorkList { get; set; } = new ObservableCollection<WorkItem>();
        public ObservableCollection<ConsumptionRate> ConsumptionRates { get; set; } = new ObservableCollection<ConsumptionRate>();
        public ObservableCollection<ProcurementNeed> ProcurementNeeds { get; set; } = new ObservableCollection<ProcurementNeed>();

        // ID подключенного склада (если выбран)
        public int? ConnectedWarehouseId { get; set; }
    }

    /// <summary>
    /// Работа (позиция в ВОР)
    /// </summary>
    public class WorkItem
    {
        public int Id { get; set; }
        public string Name { get; set; }        // Наименование работы
        public string Unit { get; set; }        // Единица измерения
        public double Quantity { get; set; }    // Объём работ
    }

    /// <summary>
    /// Норма расхода материала на единицу работы
    /// </summary>
    public class ConsumptionRate
    {
        public int Id { get; set; }
        public string WorkName { get; set; }           // Наименование работы
        public string MaterialName { get; set; }       // Наименование материала
        public string MaterialUnit { get; set; }       // Единица измерения материала
        public double RatePerUnitWork { get; set; }    // Норма расхода на ед. работы
    }

    /// <summary>
    /// Потребность в материалах (с учётом склада)
    /// </summary>
    public class ProcurementNeed
    {
        public string MaterialName { get; set; }
        public string Unit { get; set; }
        public double Required { get; set; }      // Всего нужно по проекту
        public double InStock { get; set; }       // Есть на складе
        public double ToOrder { get; set; }       // Нужно заказать
        public double Price { get; set; }         // Цена за единицу
        public double Total { get; set; }         // Стоимость заказа
    }
}