
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace AfaEnergyDashboard.Domain
{
    public class Ensheab
    {
        [Key]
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
        public DateTime ExpireDateTime { get; set; }//تاریخ انقضا پروانه

        [ForeignKey("EnergyCarrierId")]
        public virtual EnergyCarrier EnergyCarrier { get; set; }

        [ForeignKey("CompanyId")]
        public virtual Company Company { get; set; }

        [ForeignKey("ConsumptionTypeId")]
        public virtual ConsumptionType ConsumptionType { get; set; }

        public virtual ICollection<Bill> Bills { get; set; }    
        public virtual ICollection<EnergyCarrierItems> EnergyCarrierItems { get; set; }    
    }
}
