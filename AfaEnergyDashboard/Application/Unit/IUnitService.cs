using AfaEnergyDashboard.Application.Unit.ViewModels;
using AfaEnergyDashboard.Application.Utilities;
using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace AfaEnergyDashboard.Application.Unit
{
    public interface IUnitService
    {
        Task<UnitCreateResponse> UnitCreate(UnitCreateCommand request, CancellationToken cancellationToken = default);
        Task<UnitDeleteResponse> UnitDelete(UnitDeleteCommand request, CancellationToken cancellationToken = default);
        Task<FindAllPagingUnitResponse> FindAllPagingUnit(FindAllPagingUnitQuery request, CancellationToken cancellationToken = default);
        Task<FindAllUnitResponse> FindAllUnit(FindAllUnitQuery request, CancellationToken cancellationToken = default);
        Task<FindByIdUnitResponse> FindByIdUnit(FindByIdUnitQuery request, CancellationToken cancellationToken = default);
    }
}
