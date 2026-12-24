
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace AfaEnergyDashboard.Domain
{
    public class PostGroup
    {
        [Key]
        public long Id { get; set; }
        public long? BusinessStructureId { get; set; }
        public long? GroupId { get; set; }

        [ForeignKey("BusinessStructureId")]
        public virtual Domain.BusinessStructure BusinessStructure { get; set; }

        [ForeignKey("GroupId")]
        public virtual Domain.Group Group { get; set; }
    }
}
