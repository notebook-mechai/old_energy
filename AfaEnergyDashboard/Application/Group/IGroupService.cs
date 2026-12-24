using AfaEnergyDashboard.Application.Group.ViewModels;
using AfaEnergyDashboard.Application.Utilities;
using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace AfaEnergyDashboard.Application.Group
{
    public interface IGroupService
    {
        Task<GroupCreateResponse> GroupCreate(GroupCreateCommand request, CancellationToken cancellationToken = default);
        Task<GroupDeleteResponse> GroupDelete(GroupDeleteCommand request, CancellationToken cancellationToken = default);
        Task<FindAllPagingGroupResponse> FindAllPagingGroup(FindAllPagingGroupQuery request, CancellationToken cancellationToken = default);
        Task<FindAllGroupResponse> FindAllGroup(FindAllGroupQuery request, CancellationToken cancellationToken = default);
        Task<FindByIdGroupResponse> FindByIdGroup(FindByIdGroupQuery request, CancellationToken cancellationToken = default);
    }
}
