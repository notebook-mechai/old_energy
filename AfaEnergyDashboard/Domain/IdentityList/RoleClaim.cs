using Microsoft.AspNetCore.Identity;

namespace AfaEnergyDashboard.Domain.IdentityList
{
    public class RoleClaim : IdentityRoleClaim<string>
    {
        public virtual Role Role { get; set; }
    }
}
