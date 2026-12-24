

using System.ComponentModel.DataAnnotations;

namespace AfaEnergyDashboard.Domain
{
    public class Company
    {
        [Key]
        public long Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }//گلخانه-فولاد

        public virtual ICollection<Ensheab> Ensheabs { get; set; }
        public virtual ICollection<UserCompany> UserCompanies { get; set; }
    }
}
