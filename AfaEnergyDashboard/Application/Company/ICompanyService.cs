using AfaEnergyDashboard.Application.Company.ViewModels;
using AfaEnergyDashboard.Application.CompanyAccess;
using AfaEnergyDashboard.Application.Utilities;
using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace AfaEnergyDashboard.Application.Company
{
    public interface ICompanyService
    {
        Task<CompanyCreateResponse> CompanyCreate(CompanyCreateCommand request, CancellationToken cancellationToken = default);
        Task<CompanyDeleteResponse> CompanyDelete(CompanyDeleteCommand request, CancellationToken cancellationToken = default);
        Task<FindAllPagingCompanyResponse> FindAllPagingCompany(FindAllPagingCompanyQuery request, CancellationToken cancellationToken = default);
        Task<FindAllCompanyResponse> FindAllCompany(FindAllCompanyQuery request, CancellationToken cancellationToken = default);
        Task<FindByIdCompanyResponse> FindByIdCompany(FindByIdCompanyQuery request, CancellationToken cancellationToken = default);
    }
}
