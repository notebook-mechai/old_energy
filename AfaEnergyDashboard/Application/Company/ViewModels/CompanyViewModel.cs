

namespace AfaEnergyDashboard.Application.Company.ViewModels
{
    public class CompanyViewModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public ICollection<Domain.Ensheab> Ensheabs { get; set; }
    }
}
