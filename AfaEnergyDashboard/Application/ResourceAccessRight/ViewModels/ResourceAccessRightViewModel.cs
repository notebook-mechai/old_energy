

namespace AfaEnergyDashboard.Application.ResourceAccessRight.ViewModels
{
    public class ResourceAccessRightViewModel
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public long? GroupId { get; set; }
        public long? SystemResourceId { get; set; }
        public long? ParentSystemResourceId { get; set; }
        public string StackHolderType { get; set; }//شخص-گروه-
        public bool CanView { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public string User { get; set; }
        public string Group { get; set; }
        public string SystemResource { get; set; }
        public string PatrentSystemResource { get; set; }
    }
}
