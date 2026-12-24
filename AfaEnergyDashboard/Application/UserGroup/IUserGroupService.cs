using AfaEnergyDashboard.Application.User.ViewModels;
using AfaEnergyDashboard.Application.UserGroup.ViewModels;
using AfaEnergyDashboard.Application.Utilities;
using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace AfaEnergyDashboard.Application.UserGroup
{
    public interface IUserGroupService
    {
        Task<UserGroupCreateResponse> UserGroupCreate(UserGroupCreateCommand request, CancellationToken cancellationToken = default);
        Task<UserGroupDeleteResponse> UserGroupDelete(UserGroupDeleteCommand request, CancellationToken cancellationToken = default);
        Task<FindAllPagingUserGroupResponse> FindAllPagingUserGroup(FindAllPagingUserGroupQuery request, CancellationToken cancellationToken = default);
        Task<FindAllUserGroupResponse> FindAllUserGroup(FindAllUserGroupQuery request, CancellationToken cancellationToken = default);
        Task<FindByIdUserGroupResponse> FindByIdUserGroup(FindByIdUserGroupQuery request, CancellationToken cancellationToken = default);
        Task<FindUserGroupResponse> FindUserGroup(FindUserGroupQuery request, CancellationToken cancellationToken = default);
        Task<FindUserGroupViewListResponse> FindUserGroupViewList(FindUserGroupViewListQuery request, CancellationToken cancellationToken = default);
    }
}
