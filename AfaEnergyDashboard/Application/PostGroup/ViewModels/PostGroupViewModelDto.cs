

using AfaEnergyDashboard.Application.BusinessStructure.ViewModels;
using AfaEnergyDashboard.Application.Group.ViewModels;

namespace AfaEnergyDashboard.Application.PostGroup.ViewModels
{
    public class PostGroupViewModelDto
    {
        public List<GroupViewModel> Groups { get; set; }
        public List<BusinessStructureViewModel> BusinessStructure { get; set; }
        public List<PostGroupViewModel> AssignedPost { get; set; }
    }
}
