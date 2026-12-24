using Microsoft.AspNetCore.Identity;

namespace AfaEnergyDashboard.Domain.IdentityList
{
    public class Role : IdentityRole
    {
        public string Description { get; set; }
        public virtual ICollection<UserRole> Users { get; set; }
        public virtual ICollection<RoleClaim> Claims { get; set; }
    }
}
