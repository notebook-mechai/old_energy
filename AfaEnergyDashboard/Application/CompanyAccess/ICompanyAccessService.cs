using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;

namespace AfaEnergyDashboard.Application.CompanyAccess
{
    public interface ICompanyAccessService
    {
        Task<GetCompanyAccessResponse> GetCompanyAccess(GetCompanyAccessQuery request, CancellationToken cancellationToken = default);
    }
}
