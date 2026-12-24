

namespace AfaEnergyDashboard.Application.BillEnergyCarrierItem.ViewModels
{
    public class BillEnergyCarrierItemViewModel
    {
        public long Id { get; set; }
        public long? BillId { get; set; }
        public long? EnergyCarrierItemId { get; set; }
        public decimal Value { get; set; }
        public string Bill { get; set; }
        public string EnergyCarrierItem { get; set; }
        public DateTime RegisterDateTime { get; set; }
    }
}
