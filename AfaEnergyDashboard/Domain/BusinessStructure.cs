using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace AfaEnergyDashboard.Domain
{
    public class BusinessStructure
    {
        [Key]
        public long Id { get; set; }
        public string Name { get; set; }
        public bool IsRoot { get; set; }
        public bool IsEnable { get; set; }
        public bool IsDeleted { get; set; }
        public long? ParentId { get; set; }

        [ForeignKey("ParentId")]
        public virtual BusinessStructure Parent { get; set; }
        public virtual ICollection<BusinessStructure> Childes { get; set; }
    }
}
