using AfaEnergyDashboard.Application.SystemResource.ViewModels;
using AfaEnergyDashboard.Application.Utilities;
using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace AfaEnergyDashboard.Application.SystemResource
{
    public interface ISystemResourceService
    {
        Task<SystemResourceCreateResponse> SystemResourceCreate(SystemResourceCreateCommand request, CancellationToken cancellationToken = default);
        Task<SystemResourceDeleteResponse> SystemResourceDelete(SystemResourceDeleteCommand request, CancellationToken cancellationToken = default);
        Task<FindAllPagingSystemResourceResponse> FindAllPagingSystemResource(FindAllPagingSystemResourceQuery request, CancellationToken cancellationToken = default);
        Task<FindAllSystemResourceResponse> FindAllSystemResource(FindAllSystemResourceQuery request, CancellationToken cancellationToken = default);
        Task<FindByIdSystemResourceResponse> FindByIdSystemResource(FindByIdSystemResourceQuery request, CancellationToken cancellationToken = default);
        Task<FindSystemResourceTreeResponse> FindSystemResourceTree(FindSystemResourceTreeQuery request, CancellationToken cancellationToken = default);
    }
}
