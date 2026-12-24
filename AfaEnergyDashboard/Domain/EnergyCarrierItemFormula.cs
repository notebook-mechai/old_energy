
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AfaEnergyDashboard.Domain
{
    public class EnergyCarrierItemFormula
    {
        [Key]
        public long Id { get; set; }
        public long EnergyCarrierItemId { get; set; }
        public string Formula { get; set; }
        public DateTime EffectiveFromDate { get; set; }
        public DateTime? EffectiveToDate { get; set; }
        public DateTime RegisterDateTime { get; set; }

        [ForeignKey("EnergyCarrierItemId")]
        public virtual EnergyCarrierItems EnergyCarrierItem { get; set; }
    }
}
