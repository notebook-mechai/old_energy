using AfaEnergyDashboard.Application.ResourceAccessRight.ViewModels;
using AfaEnergyDashboard.Application.Utilities;
using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;
using Microsoft.EntityFrameworkCore;

namespace AfaEnergyDashboard.Application.ResourceAccessRight
{
    public interface IResourceAccessRightService
    {
        Task<RemoveAllResourceResponse> RemoveAllResource(RemoveAllResourceCommand request, CancellationToken cancellationToken = default);
        Task<SaveByGroupResponse> SaveByGroup(SaveByGroupCommand request, CancellationToken cancellationToken = default);
        Task<SaveByUserResponse> SaveByUser(SaveByUserCommand request, CancellationToken cancellationToken = default);
        Task<SaveOveralSystemResourcesResponse> SaveOveralSystemResources(SaveOveralSystemResourcesCommand request, CancellationToken cancellationToken = default);
        Task<FindAllAccessByGroupIdResponse> FindAllAccessByGroupId(FindAllAccessByGroupIdQuery request, CancellationToken cancellationToken = default);
        Task<FindAllAccessByUserIdResponse> FindAllAccessByUserId(FindAllAccessByUserIdQuery request, CancellationToken cancellationToken = default);
        Task<FindTargetsByAccessResponse> FindTargetsByAccess(FindTargetsByAccessQuery request, CancellationToken cancellationToken = default);
        Task<FindUserAccessResponse> FindUserAccess(FindUserAccessQuery request, CancellationToken cancellationToken = default);
    }
}
