

namespace AfaEnergyDashboard.Application.Report.ViewModels
{
    public class BillReportChartViewModel
    {
        public long EnsheabId { get; set; }
        public string EnsheabTitle { get; set; }
        public List<ItemReportDto> Items { get; set; } = new();      
        public List<ItemReportDto> ChartItems { get; set; } = new();
    }

    public class ItemReportDto
    {
        public long ItemId { get; set; }
        public string ItemTitle { get; set; }
        public decimal TotalValue { get; set; }
        public Dictionary<int, decimal> MonthlyValues { get; set; } = new();
        public string ChartType { get; set; }
        public decimal? AllowedValue { get; set; }
        public bool HasAllowedValue { get; set; }
        public decimal Percent { get; set; }
        public decimal MonthValue { get; set; }
        public decimal FromFirstMonthUntilCurrentValue { get; set; }//از اول سال تا کنون
        public decimal SameLastYearMonthValue { get; set; }//دوره مشابه سال
        public decimal LastYearValue { get; set; }        // مصرف سال قبل
        public decimal Last12MonthsValue { get; set; }    // مصرف 12 ماه گذشته
        public decimal Last24MonthsValue { get; set; }    // مصرف 24 ماه گذشته
        public decimal Last36MonthsValue { get; set; }    // مصرف 36 ماه گذشته

    }

    public class SelectedCheckboxesViewModel
    {
        public bool ConsumptionThisMonth { get; set; }
        public bool ConsumptionYearToDate { get; set; }
        public bool ConsumptionLastYear { get; set; }
        public bool ConsumptionLast12Months { get; set; }
        public bool ConsumptionLast24Months { get; set; }
        public bool ConsumptionLast36Months { get; set; }
    }

}
