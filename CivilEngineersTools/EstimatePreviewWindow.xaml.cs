using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace CivilEngineersTools
{
    public partial class EstimatePreviewWindow : Window
    {
        public EstimatePreviewWindow(List<EstimateItem> items, double directCosts, double overheads,
            double profit, double totalWithOverheads, double vat, double grandTotal)
        {
            InitializeComponent();

            var sb = new StringBuilder();
            sb.AppendLine("╔══════════════════════════════════════════════════════════════════════════════════════╗");
            sb.AppendLine("║                         ЛОКАЛЬНАЯ СМЕТА № 1                                         ║");
            sb.AppendLine($"║                         Дата: {DateTime.Now:dd.MM.yyyy}                                            ║");
            sb.AppendLine("╠══════════════════════════════════════════════════════════════════════════════════════╣");
            sb.AppendLine("║  №  │ Наименование материалов и затрат                │ Ед. │ Кол-во │ Цена   │ Сумма     ║");
            sb.AppendLine("╠══════════════════════════════════════════════════════════════════════════════════════╣");

            int i = 1;
            foreach (var item in items)
            {
                sb.AppendLine($"║ {i,-3} │ {item.MaterialName,-45} │ {item.Unit,-3} │ {item.Quantity,-6:F2} │ {item.Price,-6:F2} │ {item.Total,-9:F2} ║");
                i++;
            }

            sb.AppendLine("╠══════════════════════════════════════════════════════════════════════════════════════╣");
            sb.AppendLine($"║     │ Прямые затраты                                                      │ {directCosts,-12:F2}      ║");
            sb.AppendLine($"║     │ Накладные расходы (12%)                                            │ {overheads,-12:F2}      ║");
            sb.AppendLine($"║     │ Плановые накопления (8%)                                           │ {profit,-12:F2}      ║");
            sb.AppendLine($"║     │ Итого с НР и ПН                                                   │ {totalWithOverheads,-12:F2}      ║");
            sb.AppendLine($"║     │ НДС (20%)                                                         │ {vat,-12:F2}      ║");
            sb.AppendLine("╠══════════════════════════════════════════════════════════════════════════════════════╣");
            sb.AppendLine($"║     │ ВСЕГО ПО СМЕТЕ                                                      │ {grandTotal,-12:F2}      ║");
            sb.AppendLine("╚══════════════════════════════════════════════════════════════════════════════════════╝");

            txtPreview.Text = sb.ToString();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}