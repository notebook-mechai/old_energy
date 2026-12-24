

namespace AfaEnergyDashboard.Application.UserGroup.ViewModels
{
    public class GroupWithUsersViewModel
    {
        public long? GroupId { get; set; }
        public string GroupName { get; set; }
        public List<UserInfoDto> Users { get; set; } = new();
    }

    public class UserInfoDto
    {
        public string UserId { get; set; }
        public string FullName { get; set; }
    }
}
