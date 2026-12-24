using AfaEnergyDashboard.Application.BillEnergyCarrierItem.ViewModels;
using AfaEnergyDashboard.Application.CompanyAccess;
using AfaEnergyDashboard.Application.Utilities;
using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace AfaEnergyDashboard.Application.BillEnergyCarrierItem
{
    public interface IBillEnergyCarrierItemService
    {
        Task<BillEnergyCarrierItemCreateResponse> BillEnergyCarrierItemCreate(BillEnergyCarrierItemCreateCommand request, CancellationToken cancellationToken = default);
        Task<BillEnergyCarrierItemDeleteResponse> BillEnergyCarrierItemDelete(BillEnergyCarrierItemDeleteCommand request, CancellationToken cancellationToken = default);
        Task<FindAllPagingBillEnergyCarrierItemResponse> FindAllPagingBillEnergyCarrierItem(FindAllPagingBillEnergyCarrierItemQuery request, CancellationToken cancellationToken = default);
        Task<FindAllBillEnergyCarrierItemResponse> FindAllBillEnergyCarrierItem(FindAllBillEnergyCarrierItemQuery request, CancellationToken cancellationToken = default);
        Task<FindByIdBillEnergyCarrierItemResponse> FindByIdBillEnergyCarrierItem(FindByIdBillEnergyCarrierItemQuery request, CancellationToken cancellationToken = default);
    }
}
