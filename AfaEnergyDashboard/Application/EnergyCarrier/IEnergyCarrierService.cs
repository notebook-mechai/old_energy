using AfaEnergyDashboard.Application.EnergyCarrier.ViewModels;
using AfaEnergyDashboard.Application.Utilities;
using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace AfaEnergyDashboard.Application.EnergyCarrier
{
    public interface IEnergyCarrierService
    {
        Task<EnergyCarrierCreateResponse> EnergyCarrierCreate(EnergyCarrierCreateCommand request, CancellationToken cancellationToken = default);
        Task<EnergyCarrierDeleteResponse> EnergyCarrierDelete(EnergyCarrierDeleteCommand request, CancellationToken cancellationToken = default);
        Task<FindAllPagingEnergyCarrierResponse> FindAllPagingEnergyCarrier(FindAllPagingEnergyCarrierQuery request, CancellationToken cancellationToken = default);
        Task<FindAllEnergyCarrierResponse> FindAllEnergyCarrier(FindAllEnergyCarrierQuery request, CancellationToken cancellationToken = default);
        Task<FindByIdEnergyCarrierResponse> FindByIdEnergyCarrier(FindByIdEnergyCarrierQuery request, CancellationToken cancellationToken = default);
    }
}
