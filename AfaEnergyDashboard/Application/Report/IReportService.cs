using AfaEnergyDashboard.Application.CompanyAccess;
using AfaEnergyDashboard.Application.Report.ViewModels;
using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace AfaEnergyDashboard.Application.Report
{
    public interface IReportService
    {
        Task<FindChartReportResponse> FindChartReport(FindChartReportQuery request, CancellationToken cancellationToken = default);
        Task<OverviewReportViewModel> FindOverviewReport(FindOverviewReportQuery request, CancellationToken cancellationToken = default);
        Task<FindTableReportResponse> FindTableReport(FindTableReportQuery request, CancellationToken cancellationToken = default);
    }
}
