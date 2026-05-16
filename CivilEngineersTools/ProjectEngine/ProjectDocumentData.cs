using System;
using System.Collections.Generic;

namespace CivilEngineersTools.Models
{
    // Данные для Перечня работ (хранится в файле)
    public class WorkListData
    {
        public List<WorkItem> Works { get; set; } = new List<WorkItem>();
        public DateTime LastModified { get; set; }
    }

    // Данные для ВОР
    public class WORData
    {
        public List<WORItem> Items { get; set; } = new List<WORItem>();
        public DateTime LastModified { get; set; }
    }

    public class WORItem
    {
        public string WorkName { get; set; }
        public string Unit { get; set; }
        public double Quantity { get; set; }
    }

    // Данные для Норм расхода
    public class NormsData
    {
        public List<NormItem> Items { get; set; } = new List<NormItem>();
        public DateTime LastModified { get; set; }
    }

    public class NormItem
    {
        public string WorkName { get; set; }      // Из ВОР
        public string MaterialName { get; set; }   // Из справочника
        public string MaterialUnit { get; set; }   // Ед. изм. материала
        public double Rate { get; set; }           // Норма на ед. работы
    }

    // Данные для Потребности
    public class NeedData
    {
        public List<NeedItem> Items { get; set; } = new List<NeedItem>();
        public DateTime LastModified { get; set; }
    }

    public class NeedItem
    {
        public string MaterialName { get; set; }
        public string Unit { get; set; }
        public string MaterialUnit { get; set; }  
        public double Required { get; set; }
        public double InStock { get; set; }
        public double ToOrder { get; set; }
        public double Price { get; set; }
        public double Total { get; set; }
    }

    // Данные для Графика работ
    public class ScheduleData
    {
        public List<ScheduleItem> Items { get; set; } = new List<ScheduleItem>();
        public DateTime LastModified { get; set; }
    }

    public class ScheduleItem
    {
        public string WorkName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }

    // Данные для Плана закупки
    public class PurchasePlanData
    {
        public List<PurchaseItem> Items { get; set; } = new List<PurchaseItem>();
        public DateTime LastModified { get; set; }
    }

    public class PurchaseItem
    {
        public string MaterialName { get; set; }
        public double Quantity { get; set; }
        public string Unit { get; set; }
        public DateTime PurchaseDate { get; set; }
        public double Price { get; set; }
        public double Total { get; set; }
    }
}