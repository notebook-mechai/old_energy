
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace AfaEnergyDashboard.Domain
{
    public class UserGroup
    {
        [Key]
        public long Id { get; set; }
        public string UserId { get; set; }
        public long? GroupId { get; set; }

        [ForeignKey("UserId")]
        public virtual Domain.IdentityList.User User { get; set; }

        [ForeignKey("GroupId")]
        public virtual Domain.Group Group { get; set; }
    }
}
