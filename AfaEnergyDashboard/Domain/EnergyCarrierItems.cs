
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace AfaEnergyDashboard.Domain
{
    public class EnergyCarrierItems
    {
        [Key]
        public long Id { get; set; }
        public long? EnsheabId { get; set; }
        public string Title { get; set; }
        public string Code { get; set; }
        public string Type { get; set; }//ثابت-فرمول
        public string Formula { get; set; }
        public long? UnitId { get; set; }
        public int DisplayOrder { get; set; }

        [ForeignKey("EnsheabId")]
        public virtual Ensheab Ensheab { get; set; }

        [ForeignKey("UnitId")]
        public virtual Unit Unit { get; set; }
    }
}
