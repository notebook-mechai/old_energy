using AfaEnergyDashboard.Application.EnergyCarrierItems.ViewModels;

namespace AfaEnergyDashboard.Application.Bill.ViewModels
{
    public class CompleteBillViewModel
    {
        public BillViewModel Bill { get; set; }
        public List<EnergyCarrierItemsViewModel> Items { get; set; }
    }
}
