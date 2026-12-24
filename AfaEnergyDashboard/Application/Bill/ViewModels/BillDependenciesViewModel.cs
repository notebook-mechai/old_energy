namespace AfaEnergyDashboard.Application.Bill.ViewModels
{
    public class BillDependenciesViewModel
    {
        public int Count { get; set; }
        public int FileCount { get; set; }
        public List<string> Titles { get; set; } = new List<string>();
    }
}
