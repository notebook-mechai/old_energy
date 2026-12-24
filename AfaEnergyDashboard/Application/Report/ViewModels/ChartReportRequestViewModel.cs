

namespace AfaEnergyDashboard.Application.Report.ViewModels
{
    public class ChartReportRequestViewModel
    {
        public int Year { get; set; }
        public string Month { get; set; }
        public List<long> EnsheabIds { get; set; }
        public List<long> ItemIds { get; set; }
        public List<ChartConfigViewModel> ChartConfigs { get; set; }
        public List<StatSelectionViewModel> Stats { get; set; }
        public List<long> CompareItemIds { get; set; }
    }

    public class StatSelectionViewModel
    {
        public long ItemId { get; set; }
        public StatType Type { get; set; } // month, year, lastYear, 12, 24, 36
    }

    public enum StatType
    {
        Month,         // مصرف این ماه
        Year,          // مصرف از اول سال تا کنون
        LastYear,      // مصرف دوره مشابه سال قبل
        Last12Months,  // مصرف در 12 ماه گذشته
        Last24Months,  // مصرف در 24 ماه گذشته
        Last36Months   // مصرف در 36 ماه گذشته
    }
}
