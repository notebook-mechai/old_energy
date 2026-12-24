
namespace AfaEnergyDashboard.Application.Bill.ViewModels
{
    public class CalculateFormulasRequest
    {
        public long BillId { get; set; }
        public Dictionary<string, decimal> Values { get; set; } = new();
    }
}
