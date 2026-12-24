

namespace AfaEnergyDashboard.Application.EnergyCarrierItems.ViewModels
{
    public class EnergyCarrierItemsViewModel
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string Code { get; set; }
        public string Type { get; set; }
        public long? EnsheabId { get; set; }
        public string Ensheab { get; set; }
        public string Formula { get; set; }
        public DateTime? FormulaEffectiveDate { get; set; }
        public string PersianFormulaEffectiveDate { get; set; }
        public long? UnitId { get; set; }
        public string UnitTitle { get; set; }
        public int DisplayOrder { get; set; }
        public decimal Value { get; set; }
        public List<EnergyCarrierItemFormulaViewModel> FormulaHistory { get; set; } = new();

        public ICollection<Domain.Ensheab> Ensheabs { get; set; }
    }
}
