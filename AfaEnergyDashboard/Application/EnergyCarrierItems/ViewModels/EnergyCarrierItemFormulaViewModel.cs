
namespace AfaEnergyDashboard.Application.EnergyCarrierItems.ViewModels
{
    public class EnergyCarrierItemFormulaViewModel
    {
        public long Id { get; set; }
        public long EnergyCarrierItemId { get; set; }
        public string Formula { get; set; }
        public DateTime EffectiveFromDate { get; set; }
        public DateTime? EffectiveToDate { get; set; }
        public string PersianEffectiveFromDate { get; set; }
        public string PersianEffectiveToDate { get; set; }
    }
}
