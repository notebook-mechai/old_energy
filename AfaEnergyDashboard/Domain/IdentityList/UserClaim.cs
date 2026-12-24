using Microsoft.AspNetCore.Identity;

namespace AfaEnergyDashboard.Domain.IdentityList
{
    public class UserClaim : IdentityUserClaim<string>
    {
        public virtual User User { get; set; }
    }
}
