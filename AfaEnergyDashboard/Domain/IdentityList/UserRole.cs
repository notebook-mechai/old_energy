using Microsoft.AspNetCore.Identity;

namespace AfaEnergyDashboard.Domain.IdentityList
{
    public class UserRole : IdentityUserRole<string>
    {
        public virtual Role Role { get; set; }
        public virtual User User { get; set; }
    }
}
