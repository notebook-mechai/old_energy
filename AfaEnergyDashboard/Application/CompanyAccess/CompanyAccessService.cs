using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;

namespace AfaEnergyDashboard.Application.CompanyAccess
{

public class GetCompanyAccessQuery
{
        public string UserId { get; set; }
    }

public class GetCompanyAccessResponse
    {
        public CompanyAccessScope Access { get; set; }
    }

    public class CompanyAccessService : ICompanyAccessService
    {
        private readonly AfaEnergyDashboardPostgreDbContext _db;

        public CompanyAccessService(AfaEnergyDashboardPostgreDbContext db)
        {
            _db = db;
        }

        public Task<GetCompanyAccessResponse> GetCompanyAccess(GetCompanyAccessQuery request, CancellationToken cancellationToken = default)
            => new GetCompanyAccessOperation(_db).Handle(request, cancellationToken);

        private sealed class GetCompanyAccessOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;

                public GetCompanyAccessOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<GetCompanyAccessResponse> Handle(GetCompanyAccessQuery request, CancellationToken cancellationToken)
                {
                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    return new GetCompanyAccessResponse
                    {
                        Access = access
                    };
                }
            }

    }
}
