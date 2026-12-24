
using Microsoft.AspNetCore.Http;

namespace AfaEnergyDashboard.Application.Bill.ViewModels
{
    public class BillViewModel
    {
        public long Id { get; set; }
        public long? EnergyCarrierId { get; set; }
        public long? EnsheabId { get; set; }
        public DateTime CurrentReadingDate { get; set; }
        public string PersianCurrentReadingDate { get; set; }
        public DateTime PreviousReadingDate { get; set; }
        public string PersianPreviousReadingDate { get; set; }
        public int Duration { get; set; }
        public string EnergyCarrier { get; set; }
        public string Ensheab { get; set; }
        public string UserId { get; set; }
        public long? ConsumptionTypeId { get; set; }
        public string ConsumptionType { get; set; }
        public string Subscription { get; set; }
        public string Company { get; set; }
        public DateTime RegisterDateTime { get; set; }
        public ICollection<Domain.BillEnergyCarrierItem> BillEnergyCarrierItems { get; set; }
        public List<BillFileViewModel> Files { get; set; } = new List<BillFileViewModel>();
        public string FilesSummary { get; set; }
        public List<IFormFile> AttachmentFiles { get; set; }
    }
}
