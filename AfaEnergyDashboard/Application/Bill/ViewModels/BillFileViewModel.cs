namespace AfaEnergyDashboard.Application.Bill.ViewModels
{
    public class BillFileViewModel
    {
        public long Id { get; set; }
        public string OriginalFileName { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
    }
}
