
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace AfaEnergyDashboard.Domain
{
    public class Bill
    {
        [Key]
        public long Id { get; set; }
        public long? EnsheabId { get; set; }
        public DateTime CurrentReadingDate { get; set; }
        public DateTime PreviousReadingDate { get; set; }
        public int Duration { get; set; }
        public string UserId { get; set; }
        public DateTime RegisterDateTime { get; set; }

        [ForeignKey("EnsheabId")]
        public virtual Ensheab Ensheab { get; set; }

        [ForeignKey("UserId")]
        public virtual Domain.IdentityList.User User { get; set; }

        public virtual ICollection<BillEnergyCarrierItem> BillEnergyCarrierItems { get; set; }
        public virtual ICollection<BillFile> BillFiles { get; set; }

    }
}
