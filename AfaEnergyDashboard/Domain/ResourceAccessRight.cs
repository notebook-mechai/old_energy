
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace AfaEnergyDashboard.Domain
{
    public class ResourceAccessRight
    {
        [Key]
        public long Id { get; set; }
        public string UserId { get; set; }
        public long? GroupId { get; set; }
        public long? SystemResourceId { get; set; }
        public string StackHolderType { get; set; }//گروه
        public bool CanView { get; set; }

        [ForeignKey("UserId")]
        public virtual Domain.IdentityList.User User { get; set; }

        [ForeignKey("GroupId")]
        public virtual Group Group { get; set; }

        [ForeignKey("SystemResourceId")]
        public virtual SystemResource SystemResource { get; set; }
    }
}
