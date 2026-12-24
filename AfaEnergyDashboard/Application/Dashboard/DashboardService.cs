using AfaEnergyDashboard.Application.CompanyAccess;
using AfaEnergyDashboard.Application.Dashboard.ViewModels;
using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;
using Microsoft.EntityFrameworkCore;

namespace AfaEnergyDashboard.Application.Dashboard
{

public class FindDashboardInfoQuery
{
        public string UserId { get; set; }
    }

public class FindDashboardInfoResponse
    {
        public DashboardCountsViewModel DashboardCountsResult { get; set; }
    }

    public class DashboardService : IDashboardService
    {
        private readonly AfaEnergyDashboardPostgreDbContext _db;

        public DashboardService(AfaEnergyDashboardPostgreDbContext db)
        {
            _db = db;
        }

        public Task<FindDashboardInfoResponse> FindDashboardInfo(FindDashboardInfoQuery request, CancellationToken cancellationToken = default)
            => new FindDashboardInfoOperation(_db).Handle(request, cancellationToken);

        private sealed class FindDashboardInfoOperation{
                private readonly AfaEnergyDashboard.Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindDashboardInfoOperation(AfaEnergyDashboard.Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindDashboardInfoResponse> Handle(FindDashboardInfoQuery request, CancellationToken cancellationToken)
                {
                    DashboardCountsViewModel model = new DashboardCountsViewModel();
                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    if (!access.IsUnrestricted)
                    {
                        model.CompanyCount = access.CompanyIds.Count;
                        model.EnsheabCount = await _db.Ensheabs.WhereAllowed(access).CountAsync(cancellationToken);
                        model.BillCount = await _db.Bills.WhereAllowed(access).CountAsync(cancellationToken);
                        model.EnergyCarrierCount = await _db.EnergyCarriers.CountAsync(cancellationToken);
                        return new FindDashboardInfoResponse
                        {
                            DashboardCountsResult = model,
                        };
                    }

                    var counts = await _db.Companies
                                .Select(c => new
                                {
                                    CompanyCount = _db.Companies.Count(),
                                    EnergyCarrierCount = _db.EnergyCarriers.Count(),
                                    EnsheabCount = _db.Ensheabs.Count(),
                                    BillCount = _db.Bills.Count()
                                }).FirstOrDefaultAsync(cancellationToken);

                    model.EnsheabCount = counts.EnsheabCount;
                    model.CompanyCount = counts.CompanyCount;
                    model.BillCount = counts.BillCount;
                    model.EnergyCarrierCount = counts.EnergyCarrierCount;

                    return new FindDashboardInfoResponse
                    {
                         DashboardCountsResult = model,
                    };
                }
            }

    }
}
