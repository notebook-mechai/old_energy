
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace AfaEnergyDashboard.Domain
{
    public class BillEnergyCarrierItem
    {
        [Key]
        public long Id { get; set; }
        public long? BillId { get; set; }
        public long? EnergyCarrierItemId { get; set; }

        [Column(TypeName = "numeric(18,3)")]
        public decimal Value { get; set; }
        public DateTime RegisterDateTime { get; set; }

        [ForeignKey("BillId")]
        public virtual Bill Bill { get; set; }

        [ForeignKey("EnergyCarrierItemId")]
        public virtual Domain.EnergyCarrierItems EnergyCarrierItem { get; set; }
    }
}
