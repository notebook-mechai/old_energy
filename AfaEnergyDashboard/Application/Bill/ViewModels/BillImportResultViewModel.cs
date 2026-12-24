namespace AfaEnergyDashboard.Application.Bill.ViewModels
{
    public class BillImportResultViewModel
    {
        public int SuccessCount { get; set; }
        public int FailedCount { get; set; }
        public int SkippedCount { get; set; }
        public string EnsheabTitle { get; set; }
        public List<string> MatchedColumns { get; set; } = new List<string>();
        public List<string> UnmatchedColumns { get; set; } = new List<string>();
        public List<string> Errors { get; set; } = new List<string>();
    }
}
