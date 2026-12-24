using AfaEnergyDashboard.Application.BusinessStructure.ViewModels;
using AfaEnergyDashboard.Application.PostGroup.ViewModels;
using AfaEnergyDashboard.Application.Utilities;
using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace AfaEnergyDashboard.Application.PostGroup
{

public class PostGroupCreateCommand
{
        public long groupId { get; set; }
        public List<long> businessStructureIds { get; set; }
    }

public class PostGroupCreateResponse
    {
        public Result<List<PostGroupViewModel>> Result { get; set; }
    }

public class PostGroupDeleteCommand
{
        public long businessStructureId { get; set; }
        public long groupId { get; set; }
    }

public class PostGroupDeleteResponse
    {
        public Result<PostGroupViewModel> Result { get; set; }
    }

public class FindAllPostGroupQuery
{
    }

public class FindAllPostGroupResponse
    {
        public Result<List<PostGroupViewModel>> PostGroup { get; set; }
    }

public class FindByIdPostGroupQuery
{
        public long Id { get; set; }
    }

public class FindByIdPostGroupResponse
    {
        public PostGroupViewModel PostGroupResult { get; set; }
    }

public class FindPostGroupQuery
{
    }

public class FindPostGroupResponse
    {
        public Result<List<GroupWithPostsViewModel>> GroupWithPosts { get; set; }
    }

public class FindPostGroupViewListQuery
{
        public long groupId { get; set; }
    }

public class FindPostGroupViewListResponse
    {
        public PostGroupViewModelDto PostGroupViewModelDtoResult { get; set; }
    }

    public class PostGroupService : IPostGroupService
    {
        private readonly AfaEnergyDashboardPostgreDbContext _db;

        public PostGroupService(AfaEnergyDashboardPostgreDbContext db)
        {
            _db = db;
        }

        public Task<PostGroupCreateResponse> PostGroupCreate(PostGroupCreateCommand request, CancellationToken cancellationToken = default)
            => new PostGroupCreateOperation(_db).Handle(request, cancellationToken);

        public Task<PostGroupDeleteResponse> PostGroupDelete(PostGroupDeleteCommand request, CancellationToken cancellationToken = default)
            => new PostGroupDeleteOperation(_db).Handle(request, cancellationToken);

        public Task<FindAllPostGroupResponse> FindAllPostGroup(FindAllPostGroupQuery request, CancellationToken cancellationToken = default)
            => new FindAllPostGroupOperation(_db).Handle(request, cancellationToken);

        public Task<FindByIdPostGroupResponse> FindByIdPostGroup(FindByIdPostGroupQuery request, CancellationToken cancellationToken = default)
            => new FindByIdPostGroupOperation(_db).Handle(request, cancellationToken);

        public Task<FindPostGroupResponse> FindPostGroup(FindPostGroupQuery request, CancellationToken cancellationToken = default)
            => new FindPostGroupOperation(_db).Handle(request, cancellationToken);

        public Task<FindPostGroupViewListResponse> FindPostGroupViewList(FindPostGroupViewListQuery request, CancellationToken cancellationToken = default)
            => new FindPostGroupViewListOperation(_db).Handle(request, cancellationToken);

        private sealed class PostGroupCreateOperation{
                private readonly AfaEnergyDashboardPostgreDbContext _db;
                public PostGroupCreateOperation(AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<PostGroupCreateResponse> Handle(PostGroupCreateCommand request, CancellationToken cancellationToken)
                {
                    Result<List<PostGroupViewModel>> resultModel = new Result<List<PostGroupViewModel>>();
                    List<PostGroupViewModel> list = new List<PostGroupViewModel>();
                    foreach (var businessId in request.businessStructureIds)
                    {
                        var exists = await _db.PostGroups.AnyAsync(x => x.BusinessStructureId == businessId && x.GroupId == request.groupId);

                        if (!exists)
                        {
                            var entity = new Domain.PostGroup

                            {
                                BusinessStructureId = businessId,
                                GroupId = request.groupId
                            };
                            _db.PostGroups.Add(entity);

                            var business = await _db.BusinessStructures.FindAsync(businessId);
                            var group = await _db.Groups.FindAsync(request.groupId);
                            list.Add(new PostGroupViewModel
                            {
                                Id = entity.Id,
                                BusinessStructureId = businessId,
                                BusinessStructure = business.Name,
                                GroupId = request.groupId,
                                Group = group.Title
                            });

                        }

                    }
                    await _db.SaveChangesAsync(cancellationToken);

                    resultModel.Body = list;
                    resultModel.Status = "insert";
                    resultModel.Code = "ok";
                    resultModel.Message = "اطلاعات با موفقیت ثبت گردید";
                    return new PostGroupCreateResponse
                    {
                        Result = resultModel
                    };
                }

            }

        private sealed class PostGroupDeleteOperation{
                private readonly AfaEnergyDashboardPostgreDbContext _db;
                public PostGroupDeleteOperation(AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<PostGroupDeleteResponse> Handle(PostGroupDeleteCommand request, CancellationToken cancellationToken)
                {
                    Result<PostGroupViewModel> resultModel = new Result<PostGroupViewModel>();
                    var chkPostGroup = await (from i in _db.PostGroups where i.BusinessStructureId == request.businessStructureId && i.GroupId == request.groupId select i).SingleOrDefaultAsync(cancellationToken);
                    _db.PostGroups.Remove(chkPostGroup);
                    await _db.SaveChangesAsync(cancellationToken);
                    resultModel.Status = "ok";
                    resultModel.Code = "ok";
                    resultModel.Message = "اطلاعات با موفقیت حذف  گردید";
                    return new PostGroupDeleteResponse
                    {
                        Result = resultModel
                    };
                }
            }

        private sealed class FindAllPostGroupOperation{
                private readonly AfaEnergyDashboardPostgreDbContext _db;
                public FindAllPostGroupOperation(AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindAllPostGroupResponse> Handle(FindAllPostGroupQuery request, CancellationToken cancellationToken)
                {
                    Result<List<PostGroupViewModel>> model = new Result<List<PostGroupViewModel>>();
                    var PostGroup = _db.PostGroups.Include(x => x.BusinessStructure).Include(x => x.Group).OrderBy(x => x.Group.Title);
                    var PostGroupList = await PostGroup
                                            .Select(x => new PostGroupViewModel
                                            {
                                                Id = x.Id,
                                                GroupId = x.GroupId,
                                                Group = x.GroupId != null && x.GroupId > 0 ? x.Group.Title : "",
                                                BusinessStructureId = x.BusinessStructureId,
                                                BusinessStructure = x.BusinessStructureId != null && x.BusinessStructureId > 0 ? x.BusinessStructure.Name : ""
                                            }).AsNoTracking().ToListAsync(cancellationToken);

                    model.Body = PostGroupList;

                    return new FindAllPostGroupResponse
                    {
                        PostGroup = model
                    };
                }
            }

        private sealed class FindByIdPostGroupOperation{
                private readonly AfaEnergyDashboardPostgreDbContext _db;
                public FindByIdPostGroupOperation(AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindByIdPostGroupResponse> Handle(FindByIdPostGroupQuery request, CancellationToken cancellationToken)
                {
                    var model = await _db.PostGroups.FindAsync(request.Id);
                    return new FindByIdPostGroupResponse
                    {
                        PostGroupResult = model.Adapt<PostGroupViewModel>()
                    };
                }
            }

        private sealed class FindPostGroupOperation{
                private readonly AfaEnergyDashboardPostgreDbContext _db;
                public FindPostGroupOperation(AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindPostGroupResponse> Handle(FindPostGroupQuery request, CancellationToken cancellationToken)
                {
                    Result<List<GroupWithPostsViewModel>> model = new Result<List<GroupWithPostsViewModel>>();
                    var list = await _db.PostGroups.Include(x => x.Group).Include(x => x.BusinessStructure).GroupBy(x => x.GroupId)
                                .Select(g => new GroupWithPostsViewModel
                                {
                                    GroupId = Convert.ToInt64(g.Key),
                                    GroupName = g.First().Group.Title,
                                    Posts = g.Select(u => new PostInfoDto
                                    {
                                        PostId = u.BusinessStructureId,
                                        PostName = u.BusinessStructure.Name,
                                    }).ToList()
                                }).AsNoTracking().ToListAsync(cancellationToken);

                    model.Body = list;

                    return new FindPostGroupResponse
                    {
                        GroupWithPosts = model
                    };
                }
            }

        private sealed class FindPostGroupViewListOperation{
                private readonly AfaEnergyDashboardPostgreDbContext _db;
                public FindPostGroupViewListOperation(AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindPostGroupViewListResponse> Handle(FindPostGroupViewListQuery request, CancellationToken cancellationToken)
                {
                    Result<PostGroupViewModelDto> model = new Result<PostGroupViewModelDto>();

                    var businessStructure = await _db.BusinessStructures.Where(x => x.IsDeleted == false).Include(x => x.Parent)
                        .Select(u => new BusinessStructureViewModel { Id = u.Id, Name = u.Name}).ToListAsync(cancellationToken);

                    var PostGroup = await _db.PostGroups.Include(x => x.BusinessStructure).Include(x => x.Group).Where(x => x.GroupId == request.groupId)
                        .Select(ug => new PostGroupViewModel
                        {
                            BusinessStructureId = ug.BusinessStructureId,
                            BusinessStructure = ug.BusinessStructure.Name,
                            GroupId = ug.GroupId,
                            Group = ug.Group.Title
                        }).ToListAsync(cancellationToken);

                    var vm = new PostGroupViewModelDto
                    {
                        BusinessStructure = businessStructure,
                        AssignedPost = PostGroup
                    };

                    return new FindPostGroupViewListResponse
                    {
                        PostGroupViewModelDtoResult = vm
                    };
                }
            }

    }
}
