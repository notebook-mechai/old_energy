
namespace AfaEnergyDashboard.Application.ConsumtionType.ViewModels
{
    public class ConsumtionTypeViewModel
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public ICollection<Domain.Ensheab> Ensheabs { get; set; }
    }
}
