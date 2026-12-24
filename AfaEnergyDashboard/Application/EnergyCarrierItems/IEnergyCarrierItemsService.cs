using AfaEnergyDashboard.Application.CompanyAccess;
using AfaEnergyDashboard.Application.EnergyCarrierItems.ViewModels;
using AfaEnergyDashboard.Application.Utilities;
using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;
using ClosedXML.Excel;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AfaEnergyDashboard.Application.EnergyCarrierItems
{
    public interface IEnergyCarrierItemsService
    {
        Task<EnergyCarrierItemsCopyResponse> EnergyCarrierItemsCopy(EnergyCarrierItemsCopyCommand request, CancellationToken cancellationToken = default);
        Task<EnergyCarrierItemsCopyPreviewResponse> EnergyCarrierItemsCopyPreview(EnergyCarrierItemsCopyPreviewQuery request, CancellationToken cancellationToken = default);
        Task<EnergyCarrierItemsCreateResponse> EnergyCarrierItemsCreate(EnergyCarrierItemsCreateCommand request, CancellationToken cancellationToken = default);
        Task<EnergyCarrierItemsDeleteResponse> EnergyCarrierItemsDelete(EnergyCarrierItemsDeleteCommand request, CancellationToken cancellationToken = default);
        Task<EnergyCarrierItemsImportFromExcelResponse> EnergyCarrierItemsImportFromExcel(EnergyCarrierItemsImportFromExcelCommand request, CancellationToken cancellationToken = default);
        Task<EnergyCarrierItemsUpdateOrderResponse> EnergyCarrierItemsUpdateOrder(EnergyCarrierItemsUpdateOrderCommand request, CancellationToken cancellationToken = default);
        Task<FindAllByEnsheabIdEnergyCarrierItemsResponse> FindAllByEnsheabIdEnergyCarrierItems(FindAllByEnsheabIdEnergyCarrierItemsQuery request, CancellationToken cancellationToken = default);
        Task<FindAllByEnsheabsResponse> FindAllByEnsheabs(FindAllByEnsheabsQuery request, CancellationToken cancellationToken = default);
        Task<FindAllByTypeEnergyCarrierItemsResponse> FindAllByTypeEnergyCarrierItems(FindAllByTypeEnergyCarrierItemsQuery request, CancellationToken cancellationToken = default);
        Task<FindAllPagingEnergyCarrierItemsResponse> FindAllPagingEnergyCarrierItems(FindAllPagingEnergyCarrierItemsQuery request, CancellationToken cancellationToken = default);
        Task<FindAllEnergyCarrierItemsResponse> FindAllEnergyCarrierItems(FindAllEnergyCarrierItemsQuery request, CancellationToken cancellationToken = default);
        Task<FindByIdEnergyCarrierItemsResponse> FindByIdEnergyCarrierItems(FindByIdEnergyCarrierItemsQuery request, CancellationToken cancellationToken = default);
    }
}
