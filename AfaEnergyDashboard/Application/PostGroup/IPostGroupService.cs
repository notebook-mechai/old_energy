using AfaEnergyDashboard.Application.BusinessStructure.ViewModels;
using AfaEnergyDashboard.Application.PostGroup.ViewModels;
using AfaEnergyDashboard.Application.Utilities;
using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace AfaEnergyDashboard.Application.PostGroup
{
    public interface IPostGroupService
    {
        Task<PostGroupCreateResponse> PostGroupCreate(PostGroupCreateCommand request, CancellationToken cancellationToken = default);
        Task<PostGroupDeleteResponse> PostGroupDelete(PostGroupDeleteCommand request, CancellationToken cancellationToken = default);
        Task<FindAllPostGroupResponse> FindAllPostGroup(FindAllPostGroupQuery request, CancellationToken cancellationToken = default);
        Task<FindByIdPostGroupResponse> FindByIdPostGroup(FindByIdPostGroupQuery request, CancellationToken cancellationToken = default);
        Task<FindPostGroupResponse> FindPostGroup(FindPostGroupQuery request, CancellationToken cancellationToken = default);
        Task<FindPostGroupViewListResponse> FindPostGroupViewList(FindPostGroupViewListQuery request, CancellationToken cancellationToken = default);
    }
}
