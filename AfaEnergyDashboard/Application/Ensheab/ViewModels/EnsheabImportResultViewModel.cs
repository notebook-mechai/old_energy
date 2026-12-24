namespace AfaEnergyDashboard.Application.Ensheab.ViewModels
{
    public class EnsheabImportResultViewModel
    {
        public int SuccessCount { get; set; }
        public int FailedCount { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
    }
}
