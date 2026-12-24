
using Microsoft.AspNetCore.Http;

namespace AfaEnergyDashboard.Application.Ensheab.ViewModels
{
    public class EnsheabViewModel
    {
        public long Id { get; set; }
        public long? EnergyCarrierId { get; set; }
        public long? CompanyId { get; set; }
        public long? ConsumptionTypeId { get; set; }
        public string Title { get; set; }
        public string Code { get; set; }
        public string Number { get; set; }
        public string Subscription { get; set; }
        public long DemandAmountContract { get; set; }
        public long DemandAmountUsage { get; set; }
        public string Description { get; set; }
        public string AttachmentFileName { get; set; }
        public string AttachmentOriginalFileName { get; set; }
        public IFormFile AttachmentFile { get; set; }
        public string EnergyCarrier { get; set; }
        public string ConsumptionType { get; set; }
        public string Company { get; set; }
        public DateTime ExpireDateTime { get; set; }
        public string PersianExpireDateTime { get; set; }
        public string FullInfo
        {
            get
            {
                var prefix = string.IsNullOrWhiteSpace(EnergyCarrier) ? string.Empty : EnergyCarrier + "-";
                return prefix + Company + "-" + ConsumptionType + "-" + Title + "-اشتراک : " + Subscription + "-کد :" + Code;
            }
        }
        public virtual ICollection<Domain.Bill> Bills { get; set; }
    }
}
