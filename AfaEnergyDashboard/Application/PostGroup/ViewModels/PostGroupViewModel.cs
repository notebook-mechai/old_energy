

namespace AfaEnergyDashboard.Application.PostGroup.ViewModels
{
    public class PostGroupViewModel
    {
        public long Id { get; set; }
        public long? BusinessStructureId { get; set; }
        public long? GroupId { get; set; }
        public string BusinessStructure { get; set; }
        public string  Group { get; set; }
    }
}
