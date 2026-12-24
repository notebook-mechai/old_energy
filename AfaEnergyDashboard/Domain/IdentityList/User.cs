using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace AfaEnergyDashboard.Domain.IdentityList
{
    public class User : IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Mobile { get; set; }
        public string Address { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsEnable { get; set; }
        public bool IsSignPermission { get; set; }
        public string Image { get; set; }
        public string NationalCode { get; set; }
        public string PostalCode { get; set; }
        public string FatherName { get; set; }
        public DateTime? BirthDate { get; set; }
        public DateTime? RegisterDate { get; set; }
        public string ImageUrl { get; set; }
        public string Gender { get; set; }
        public DateTime CreatedDateTime { get; set; }
        public string PermissionType { get; set; }
        public DateTime? LastChangePassword { get; set; }
        public int NumberofUnsuccessfulLogin { get; set; }
        public int NumberofUnsuccessfulUserCaptcha { get; set; }
        public string WhatsappNumber { get; set; }
        public long? BusinessStructureId { get; set; }


        [ForeignKey("BusinessStructureId")]
        public virtual BusinessStructure BusinessStructure { get; set; }
        public virtual ICollection<Domain.UserGroup> UserGroups { get; set; }
        public virtual ICollection<Domain.UserCompany> UserCompanies { get; set; }
        public virtual ICollection<Domain.ResourceAccessRight> ResourceAccessRights { get; set; }
        public virtual ICollection<UserRole> Roles { get; set; }
        public virtual ICollection<UserClaim> Claims { get; set; }
    }
}
