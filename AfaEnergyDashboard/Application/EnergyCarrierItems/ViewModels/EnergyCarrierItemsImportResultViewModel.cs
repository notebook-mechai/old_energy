namespace AfaEnergyDashboard.Application.EnergyCarrierItems.ViewModels
{
    public class EnergyCarrierItemsImportResultViewModel
    {
        public int SuccessCount { get; set; }
        public int FailedCount { get; set; }
        public string EnsheabTitle { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
    }
}
