using AfaEnergyDashboard.Application.ConsumtionType.ViewModels;
using AfaEnergyDashboard.Application.Utilities;
using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace AfaEnergyDashboard.Application.ConsumtionType
{
    public interface IConsumtionTypeService
    {
        Task<ConsumtionTypeCreateResponse> ConsumtionTypeCreate(ConsumtionTypeCreateCommand request, CancellationToken cancellationToken = default);
        Task<ConsumtionTypeDeleteResponse> ConsumtionTypeDelete(ConsumtionTypeDeleteCommand request, CancellationToken cancellationToken = default);
        Task<FindAllPagingConsumtionTypeResponse> FindAllPagingConsumtionType(FindAllPagingConsumtionTypeQuery request, CancellationToken cancellationToken = default);
        Task<FindAllConsumtionTypeResponse> FindAllConsumtionType(FindAllConsumtionTypeQuery request, CancellationToken cancellationToken = default);
        Task<FindByIdConsumtionTypeResponse> FindByIdConsumtionType(FindByIdConsumtionTypeQuery request, CancellationToken cancellationToken = default);
    }
}
