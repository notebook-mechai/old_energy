namespace AfaEnergyDashboard.Application.EnergyCarrierItems.ViewModels
{
    public class EnergyCarrierItemsCopyItemViewModel
    {
        public string Code { get; set; }
        public string Title { get; set; }
    }

    public class EnergyCarrierItemsCopyPreviewViewModel
    {
        public bool SourceHasItems { get; set; }
        public int SourceItemCount { get; set; }
        public bool TargetHasItems { get; set; }
        public int TargetItemCount { get; set; }
        public bool TargetHasBillValues { get; set; }
        public List<EnergyCarrierItemsCopyItemViewModel> KeptBecauseOfValues { get; set; } = new();
        public List<EnergyCarrierItemsCopyItemViewModel> FixedToFormula { get; set; } = new();
    }

    public class EnergyCarrierItemsCopyResultViewModel
    {
        public int UpdatedCount { get; set; }
        public int CreatedCount { get; set; }
        public int DeletedCount { get; set; }
        public List<EnergyCarrierItemsCopyItemViewModel> KeptItems { get; set; } = new();
    }
}
