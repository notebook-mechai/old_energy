

namespace AfaEnergyDashboard.Application.EnergyCarrier.ViewModels
{
    public class EnergyCarrierViewModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public ICollection<Domain.Ensheab> Ensheabs { get; set; }
        public ICollection<Domain.Bill> Bills { get; set; }
    }
}
