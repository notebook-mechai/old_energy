

namespace AfaEnergyDashboard.Application.Report.ViewModels
{
    public class BillReportMonthRow
    {
        public string MonthName { get; set; }
        public Dictionary<long, decimal?> Values { get; set; } = new();
    }
}
