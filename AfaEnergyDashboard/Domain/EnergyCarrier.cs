

using System.ComponentModel.DataAnnotations;

namespace AfaEnergyDashboard.Domain
{
    public class EnergyCarrier
    {
        [Key]
        public long Id { get; set; }
        public string Name { get; set; }

        public virtual ICollection<Ensheab> Ensheabs { get; set; }
        public virtual ICollection<Bill> Bills { get; set; }
        public virtual ICollection<EnergyCarrierItems> EnergyCarrierItems { get; set; }
    }
}
