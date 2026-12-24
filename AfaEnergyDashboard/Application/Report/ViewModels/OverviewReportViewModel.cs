namespace AfaEnergyDashboard.Application.Report.ViewModels
{
    public class OverviewReportViewModel
    {
        public string CarrierName { get; set; }
        public string CarrierKind { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public string MonthName { get; set; }
        public string Message { get; set; }
        public List<OverviewCompanyViewModel> Companies { get; set; } = new();
        public List<OverviewChartClientViewModel> Charts { get; set; } = new();
    }

    public class OverviewCompanyViewModel
    {
        public long CompanyId { get; set; }
        public string CompanyName { get; set; }
        public string CompanyType { get; set; }
        public List<OverviewBoardViewModel> Boards { get; set; } = new();
    }

    public class OverviewBoardViewModel
    {
        public long EnsheabId { get; set; }
        public string Layout { get; set; }
        public string CarrierKind { get; set; }
        public string CompanyName { get; set; }
        public List<OverviewStatViewModel> Highlights { get; set; } = new();
        public List<OverviewChartViewModel> MiniCharts { get; set; } = new();
        public List<OverviewStatViewModel> MiniTotals { get; set; } = new();
        public string HeaderCode { get; set; }
        public string SubscriptionTitle { get; set; }
        public string Note { get; set; }
        public bool ShowGauge { get; set; }
        public string GaugeId { get; set; }
        public decimal GaugeValue { get; set; }
        public decimal GaugeMax { get; set; }
        public decimal GaugePercent { get; set; }
        public string GaugeUnit { get; set; }
        public string ContractText { get; set; }
        public List<OverviewStatViewModel> ConsumptionStats { get; set; } = new();
        public List<OverviewStatViewModel> CostStats { get; set; } = new();
        public List<OverviewChartViewModel> Charts { get; set; } = new();
        public List<OverviewItemRowViewModel> ItemRows { get; set; } = new();
    }

    public class OverviewItemRowViewModel
    {
        public string Title { get; set; }
        public string Unit { get; set; }
        public decimal[] Months { get; set; } = new decimal[12];
    }

    public class OverviewStatViewModel
    {
        public string Label { get; set; }
        public string Unit { get; set; }
        public decimal Value { get; set; }
    }

    public class OverviewChartViewModel
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Size { get; set; }
    }

    public class OverviewChartClientViewModel
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string SeriesName { get; set; }
        public string Color { get; set; }
        public decimal[] Data { get; set; }
        public bool Gauge { get; set; }
        public decimal GaugeMax { get; set; }
        public string ChartType { get; set; }
        public bool DataLabels { get; set; }
        public bool UseMonthNames { get; set; }
        public List<OverviewSeriesClientViewModel> Series { get; set; }
    }

    public class OverviewSeriesClientViewModel
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public string Color { get; set; }
        public decimal[] Data { get; set; }
    }
}
