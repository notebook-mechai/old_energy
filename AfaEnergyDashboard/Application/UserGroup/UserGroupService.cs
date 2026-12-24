using AfaEnergyDashboard.Application.User.ViewModels;
using AfaEnergyDashboard.Application.UserGroup.ViewModels;
using AfaEnergyDashboard.Application.Utilities;
using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace AfaEnergyDashboard.Application.UserGroup
{

public class UserGroupCreateCommand
{
        public long? groupId { get; set; }
        public List<string> userIds { get; set; }
    }

public class UserGroupCreateResponse
    {
        public Result<List<UserGroupViewModel>> Result { get; set; }
    }

public class UserGroupDeleteCommand
{
        public string userId { get; set; }
        public long? groupId { get; set; }
    }

public class UserGroupDeleteResponse
    {
        public Result<UserGroupViewModel> Result { get; set; }
    }

public class FindAllUserGroupQuery
{
    }

public class FindAllUserGroupResponse
    {
        public Result<List<UserGroupViewModel>> UserGroup { get; set; }
    }

public class FindAllPagingUserGroupQuery
{
        public string search { get; set; }
    }

public class FindAllPagingUserGroupResponse
    {
        public Result<List<UserGroupViewModel>> UserGroup { get; set; }
        public int Total { get; set; }
    }

public class FindByIdUserGroupQuery
{
        public long Id { get; set; }
    }

public class FindByIdUserGroupResponse
    {
        public UserGroupViewModel UserGroupResult { get; set; }
    }

public class FindUserGroupQuery
{
    }

public class FindUserGroupResponse
    {
        public Result<List<GroupWithUsersViewModel>> GroupWithUsers { get; set; }
    }

public class FindUserGroupViewListQuery
{
        public long? groupId { get; set; }
    }

public class FindUserGroupViewListResponse
    {
        public UserGroupViewModelDto UserGroupViewModelDtoResult { get; set; }
    }

    public class UserGroupService : IUserGroupService
    {
        private readonly AfaEnergyDashboardPostgreDbContext _db;

        public UserGroupService(AfaEnergyDashboardPostgreDbContext db)
        {
            _db = db;
        }

        public Task<UserGroupCreateResponse> UserGroupCreate(UserGroupCreateCommand request, CancellationToken cancellationToken = default)
            => new UserGroupCreateOperation(_db).Handle(request, cancellationToken);

        public Task<UserGroupDeleteResponse> UserGroupDelete(UserGroupDeleteCommand request, CancellationToken cancellationToken = default)
            => new UserGroupDeleteOperation(_db).Handle(request, cancellationToken);

        public Task<FindAllPagingUserGroupResponse> FindAllPagingUserGroup(FindAllPagingUserGroupQuery request, CancellationToken cancellationToken = default)
            => new FindAllPagingUserGroupOperation(_db).Handle(request, cancellationToken);

        public Task<FindAllUserGroupResponse> FindAllUserGroup(FindAllUserGroupQuery request, CancellationToken cancellationToken = default)
            => new FindAllUserGroupOperation(_db).Handle(request, cancellationToken);

        public Task<FindByIdUserGroupResponse> FindByIdUserGroup(FindByIdUserGroupQuery request, CancellationToken cancellationToken = default)
            => new FindByIdUserGroupOperation(_db).Handle(request, cancellationToken);

        public Task<FindUserGroupResponse> FindUserGroup(FindUserGroupQuery request, CancellationToken cancellationToken = default)
            => new FindUserGroupOperation(_db).Handle(request, cancellationToken);

        public Task<FindUserGroupViewListResponse> FindUserGroupViewList(FindUserGroupViewListQuery request, CancellationToken cancellationToken = default)
            => new FindUserGroupViewListOperation(_db).Handle(request, cancellationToken);

        private sealed class UserGroupCreateOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public UserGroupCreateOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<UserGroupCreateResponse> Handle(UserGroupCreateCommand request, CancellationToken cancellationToken)
                {
                    Result<List<UserGroupViewModel>> resultModel = new Result<List<UserGroupViewModel>>();
                    List<UserGroupViewModel> list = new List<UserGroupViewModel>();
                    foreach (var userId in request.userIds)
                    {
                        var exists = await _db.UserGroups.AnyAsync(x => x.UserId == userId && x.GroupId == request.groupId);

                        if (!exists)
                        {
                            var entity = new Domain.UserGroup
                            {
                                UserId = userId,
                                GroupId = request.groupId
                            };
                            _db.UserGroups.Add(entity);

                            var user = await _db.Users.FindAsync(userId);
                            var group = await _db.Groups.FindAsync(request.groupId);
                            list.Add(new UserGroupViewModel
                            {
                                Id = entity.Id,
                                UserId = userId,
                                User = user.FirstName + " " + user.LastName,
                                GroupId = request.groupId,
                                Group = group.Title
                            });

                        }

                    }
                    await _db.SaveChangesAsync();

                    resultModel.Body = list;
                    resultModel.Status = "insert";
                    resultModel.Code = "ok";
                    resultModel.Message = "اطلاعات با موفقیت ثبت گردید";
                    return new UserGroupCreateResponse
                    {
                        Result = resultModel
                    };
                }

            }

        private sealed class UserGroupDeleteOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public UserGroupDeleteOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<UserGroupDeleteResponse> Handle(UserGroupDeleteCommand request, CancellationToken cancellationToken)
                {
                    Result<UserGroupViewModel> resultModel = new Result<UserGroupViewModel>();
                    var chkUserGroup = await (from i in _db.UserGroups where i.UserId == request.userId && i.GroupId == request.groupId select i).SingleOrDefaultAsync(cancellationToken);
                    _db.UserGroups.Remove(chkUserGroup);
                    await _db.SaveChangesAsync(cancellationToken);
                    resultModel.Status = "ok";
                    resultModel.Code = "ok";
                    resultModel.Message = "اطلاعات با موفقیت حذف  گردید";
                    return new UserGroupDeleteResponse
                    {
                        Result = resultModel
                    };
                }
            }

        private sealed class FindAllPagingUserGroupOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindAllPagingUserGroupOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindAllPagingUserGroupResponse> Handle(FindAllPagingUserGroupQuery request, CancellationToken cancellationToken)
                {
                    Result<List<UserGroupViewModel>> model = new Result<List<UserGroupViewModel>>();
                    if (string.IsNullOrEmpty(request.search))
                        request.search = "";

                    var UserGroups = _db.UserGroups.Include(x => x.User).Include(x => x.Group).Where(x => x.Group.Title.Contains(request.search) || x.User.LastName.Contains(request.search) || x.User.FirstName.Contains(request.search)).OrderBy(x => x.Group.Title);
                    var UserGroupList = await UserGroups
                                            .Select(x => new UserGroupViewModel
                                            {
                                                Id = x.Id,
                                                GroupId = x.GroupId,
                                                Group = x.GroupId != null && x.GroupId > 0 ? x.Group.Title : "",
                                                UserId = x.UserId,
                                                User = !string.IsNullOrEmpty(x.UserId) ? x.User.FirstName + " " + x.User.LastName : ""
                                            }).AsNoTracking().ToListAsync(cancellationToken);

                    model.Body = UserGroupList;

                    return new FindAllPagingUserGroupResponse
                    {
                        UserGroup = model,
                        Total = UserGroups.Count()
                    };
                }
            }

        private sealed class FindAllUserGroupOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindAllUserGroupOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindAllUserGroupResponse> Handle(FindAllUserGroupQuery request, CancellationToken cancellationToken)
                {
                    Result<List<UserGroupViewModel>> model = new Result<List<UserGroupViewModel>>();
                    var UserGroups = _db.UserGroups.Include(x => x.User).Include(x => x.Group).OrderBy(x => x.Group.Title);
                    var UserGroupList = await UserGroups
                                            .Select(x => new UserGroupViewModel
                                            {
                                                Id = x.Id,
                                                GroupId = x.GroupId,
                                                Group = x.GroupId != null && x.GroupId > 0 ? x.Group.Title: "",
                                                UserId = x.UserId,
                                                User = !string.IsNullOrEmpty(x.UserId) ? x.User.FirstName + " " + x.User.LastName : "",
                                            }).AsNoTracking().ToListAsync(cancellationToken);

                    model.Body = UserGroupList;

                    return new FindAllUserGroupResponse
                    {
                        UserGroup = model
                    };
                }
            }

        private sealed class FindByIdUserGroupOperation{
                private readonly AfaEnergyDashboardPostgreDbContext _db;
                public FindByIdUserGroupOperation(AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindByIdUserGroupResponse> Handle(FindByIdUserGroupQuery request, CancellationToken cancellationToken)
                {
                    var model = await _db.UserGroups.FindAsync(request.Id);
                    return new FindByIdUserGroupResponse
                    {
                        UserGroupResult = model.Adapt<UserGroupViewModel>()
                    };
                }
            }

        private sealed class FindUserGroupOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindUserGroupOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindUserGroupResponse> Handle(FindUserGroupQuery request, CancellationToken cancellationToken)
                {
                    Result<List<GroupWithUsersViewModel>> model = new Result<List<GroupWithUsersViewModel>>();
                    var list = await _db.UserGroups.Include(x => x.Group).Include(x => x.User).GroupBy(x => x.GroupId)
                                .Select(g => new GroupWithUsersViewModel
                                {
                                    GroupId = g.Key,
                                    GroupName = g.First().Group.Title,
                                    Users = g.Select(u => new UserInfoDto
                                    {
                                        UserId = u.UserId,
                                        FullName = u.User.FirstName + " " + u.User.LastName,
                                    }).ToList()
                                }).AsNoTracking().ToListAsync(cancellationToken);

                    model.Body = list;

                    return new FindUserGroupResponse
                    {
                        GroupWithUsers = model
                    };
                }
            }

        private sealed class FindUserGroupViewListOperation{
                private readonly AfaEnergyDashboardPostgreDbContext _db;
                public FindUserGroupViewListOperation(AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindUserGroupViewListResponse> Handle(FindUserGroupViewListQuery request, CancellationToken cancellationToken)
                {
                    Result<UserGroupViewModelDto> model = new Result<UserGroupViewModelDto>();

                    var users = await _db.Users
                        .Select(u => new UserViewModel { Id = u.Id, FirstName = u.FirstName, LastName = u.LastName })
                        .ToListAsync();

                    var UserGroup = await _db.UserGroups.Include(x => x.Group).Include(x => x.User).Where(x => x.GroupId == request.groupId)
                        .Select(ug => new UserGroupViewModel
                        {
                            UserId = ug.UserId,
                            User = ug.User.FirstName + " " + ug.User.LastName,
                            GroupId = ug.GroupId,
                            Group = ug.Group.Title
                        }).ToListAsync(cancellationToken);

                    var vm = new UserGroupViewModelDto
                    {
                        Users = users,
                        AssignedUsers = UserGroup
                    };

                    return new FindUserGroupViewListResponse
                    {
                        UserGroupViewModelDtoResult = vm
                    };
                }
            }

    }
}
