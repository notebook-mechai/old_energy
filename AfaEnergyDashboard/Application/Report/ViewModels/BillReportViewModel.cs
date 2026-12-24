

namespace AfaEnergyDashboard.Application.Report.ViewModels
{
    public class BillReportViewModel
    {
        public long EnsheabId { get; set; }
        public string EnsheabTitle { get; set; }
        public List<string> SelectedItems { get; set; }
        public List<long> SelectedItemIds { get; set; } = new List<long>();
        public List<BillReportMonthRow> Months { get; set; } = new List<BillReportMonthRow>();
    }
}
