using System.ComponentModel.DataAnnotations;

namespace AfaEnergyDashboard.Application.BusinessStructure.ViewModels
{
    public class BusinessStructureViewModel
    {
        public long Id { get; set; }

        [Display(Name = "نام واحد / سمت سازمانی")]
        [Required(ErrorMessage = "وارد نمودن {0} الزامی است.")]
        public string Name { get; set; }
        public bool IsRoot { get; set; }
        public bool IsEnable { get; set; }
        public bool IsDeleted { get; set; }
        public long? ParentId { get; set; }
        public string Parent { get; set; }
        public List<BusinessStructureViewModel> Children { get; set; } = new();
    }                 
}
