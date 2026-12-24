
using System.ComponentModel.DataAnnotations;


namespace AfaEnergyDashboard.Domain
{
    public class ConsumptionType
    {
        [Key]
        public long Id { get; set; }
        public string Title { get; set; }

        public virtual ICollection<Ensheab> Ensheabs { get; set; }
    }
}
