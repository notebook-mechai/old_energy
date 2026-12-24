using System.ComponentModel.DataAnnotations;


namespace AfaEnergyDashboard.Application.Group.ViewModels
{
    public class GroupViewModel
    {
        public long Id { get; set; }

        [Display(Name = "عنوان")]
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        public string Title { get; set; }
        public ICollection<Domain.UserGroup> UserGroups { get; set; }
        public ICollection<Domain.ResourceAccessRight> ResourceAccessRights { get; set; }
    }
}
