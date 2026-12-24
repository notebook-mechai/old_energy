using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AfaEnergyDashboard.Domain
{
    public class UserCompany
    {
        [Key]
        public long Id { get; set; }
        public string UserId { get; set; }
        public long CompanyId { get; set; }

        [ForeignKey("UserId")]
        public virtual IdentityList.User User { get; set; }

        [ForeignKey("CompanyId")]
        public virtual Company Company { get; set; }
    }
}
