using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AfaEnergyDashboard.Domain
{
    public class BillFile
    {
        [Key]
        public long Id { get; set; }
        public long BillId { get; set; }
        public string FileName { get; set; }
        public string OriginalFileName { get; set; }
        public string ContentType { get; set; }
        public DateTime RegisterDateTime { get; set; }
        public string UserId { get; set; }

        [ForeignKey("BillId")]
        public virtual Bill Bill { get; set; }
    }
}
