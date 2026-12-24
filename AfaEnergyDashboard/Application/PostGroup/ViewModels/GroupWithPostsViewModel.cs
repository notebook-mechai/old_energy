

namespace AfaEnergyDashboard.Application.PostGroup.ViewModels
{
    public class GroupWithPostsViewModel
    {
        public long GroupId { get; set; }
        public string GroupName { get; set; }
        public List<PostInfoDto> Posts { get; set; } = new();
    }

    public class PostInfoDto
    {
        public long? PostId { get; set; }
        public string PostName { get; set; }
    }
}
