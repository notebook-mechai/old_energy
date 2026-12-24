
using System.ComponentModel.DataAnnotations;


namespace AfaEnergyDashboard.Domain
{
    public class Unit
    {
        [Key]
        public long Id { get; set; }
        public string Title { get; set; }
    }
}
