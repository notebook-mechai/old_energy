
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace AfaEnergyDashboard.Domain
{
    public class SystemResource
    {
        [Key]
        public long Id { get; set; }
        public string Title { get; set; }
        public long? ParentId { get; set; }

        [ForeignKey("ParentId")]
        public virtual SystemResource Parent { get; set; }

        public virtual ICollection<ResourceAccessRight> ResourceAccessRights { get; set; }
    }
}
