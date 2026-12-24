
using System.ComponentModel.DataAnnotations;

namespace AfaEnergyDashboard.Domain
{
    public class Group
    {
        [Key]
        public long Id { get; set; }
        public string Title { get; set; }
        public virtual ICollection<UserGroup> UserGroups { get; set; }
        public virtual ICollection<Domain.ResourceAccessRight> ResourceAccessRights { get; set; }
    }
}
