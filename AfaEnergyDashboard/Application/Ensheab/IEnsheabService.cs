using AfaEnergyDashboard.Application.CompanyAccess;
using AfaEnergyDashboard.Application.Ensheab.ViewModels;
using AfaEnergyDashboard.Application.Utilities;
using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;
using ClosedXML.Excel;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AfaEnergyDashboard.Application.Ensheab
{
    public interface IEnsheabService
    {
        Task<EnsheabCreateResponse> EnsheabCreate(EnsheabCreateCommand request, CancellationToken cancellationToken = default);
        Task<EnsheabDeleteResponse> EnsheabDelete(EnsheabDeleteCommand request, CancellationToken cancellationToken = default);
        Task<EnsheabImportFromExcelResponse> EnsheabImportFromExcel(EnsheabImportFromExcelCommand request, CancellationToken cancellationToken = default);
        Task<FindAllByEnergyCarrierCompanyEnsheabResponse> FindAllByEnergyCarrierCompanyEnsheab(FindAllByEnergyCarrierCompanyEnsheabQuery request, CancellationToken cancellationToken = default);
        Task<FindAllByEnergyCarrierEnsheabResponse> FindAllByEnergyCarrierEnsheab(FindAllByEnergyCarrierEnsheabQuery request, CancellationToken cancellationToken = default);
        Task<FindAllPagingEnsheabResponse> FindAllPagingEnsheab(FindAllPagingEnsheabQuery request, CancellationToken cancellationToken = default);
        Task<FindAllEnsheabResponse> FindAllEnsheab(FindAllEnsheabQuery request, CancellationToken cancellationToken = default);
        Task<FindByIdEnsheabResponse> FindByIdEnsheab(FindByIdEnsheabQuery request, CancellationToken cancellationToken = default);
    }
}
