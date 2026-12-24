using AfaEnergyDashboard.Application.CompanyAccess;
using AfaEnergyDashboard.Application.Dashboard.ViewModels;
using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;
using Microsoft.EntityFrameworkCore;

namespace AfaEnergyDashboard.Application.Dashboard
{
    public interface IDashboardService
    {
        Task<FindDashboardInfoResponse> FindDashboardInfo(FindDashboardInfoQuery request, CancellationToken cancellationToken = default);
    }
}
