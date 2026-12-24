using System.ComponentModel.DataAnnotations;


namespace AfaEnergyDashboard.Application.SystemResource.ViewModels
{
    public class SystemResourceViewModel
    {
        public long Id { get; set; }

        [Display(Name = "عنوان")]
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        public string Title { get; set; }
        public long? ParentId { get; set; }
        public string Parent { get; set; }

        public virtual ICollection<Domain.ResourceAccessRight> ResourceAccessRights { get; set; }
    }
}
