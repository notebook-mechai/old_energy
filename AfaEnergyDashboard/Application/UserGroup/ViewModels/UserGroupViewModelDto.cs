

using AfaEnergyDashboard.Application.Group.ViewModels;
using AfaEnergyDashboard.Application.User.ViewModels;

namespace AfaEnergyDashboard.Application.UserGroup.ViewModels
{
    public class UserGroupViewModelDto
    {
        public List<GroupViewModel> Groups { get; set; }
        public List<UserViewModel> Users { get; set; }
        public List<UserGroupViewModel> AssignedUsers { get; set; }
    }
}
