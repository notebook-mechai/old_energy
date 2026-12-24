using AfaEnergyDashboard.Application.ResourceAccessRight.ViewModels;
using AfaEnergyDashboard.Application.Utilities;
using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;
using Microsoft.EntityFrameworkCore;

namespace AfaEnergyDashboard.Application.ResourceAccessRight
{

public class RemoveAllResourceCommand
{
        public List<string> ids { get; set; }
        public string type { get; set; }
    }

public class RemoveAllResourceResponse
    {
        public Result<bool> result { get; set; }
    }

public class SaveByGroupCommand
{
        public long GroupId { get; set; }
        public List<ResourceAccessRightViewModel> ResourceAccesses { get; set; }
}

public class SaveByGroupResponse
    {
        public Result<bool> result { get; set; }
    }

public class SaveByUserCommand
{
        public string UserId { get; set; }
        public List<ResourceAccessRightViewModel> ResourceAccesses { get; set; }
    }

public class SaveByUserResponse
    {
        public Result<bool> result { get; set; }
    }

public class SaveOveralSystemResourcesCommand
{
        public string type { get; set; }
        public List<string> Ids { get; set; }
        public List<string> resources { get; set; }
    }

public class SaveOveralSystemResourcesResponse
    {
        public Result<bool> result { get; set; }
    }

public class FindAllAccessByGroupIdQuery
{
        public long GroupId { get; set; }
    }

public class FindAllAccessByGroupIdResponse
    {
        public List<ResourceAccessRightViewModel> ResourceAccesses { get; set; }
    }

public class FindAllAccessByUserIdQuery
{
        public string UserId { get; set; }
    }

public class FindAllAccessByUserIdResponse
    {
        public List<ResourceAccessRightViewModel> ResourceAccesses { get; set; }
    }

public class FindTargetsByAccessQuery
{
        public long accessId { get; set; }
    }

public class FindTargetsByAccessResponse
    {
        public Result<AccessTargetsViewModel> AccessResult { get; set; }
    }

public class FindUserAccessQuery
{
        public string userId { get; set; }
        public string resource { get; set; }
    }

public class FindUserAccessResponse
    {
        public bool result { get; set; }
    }

    public class ResourceAccessRightService : IResourceAccessRightService
    {
        private readonly AfaEnergyDashboardPostgreDbContext _db;

        public ResourceAccessRightService(AfaEnergyDashboardPostgreDbContext db)
        {
            _db = db;
        }

        public Task<RemoveAllResourceResponse> RemoveAllResource(RemoveAllResourceCommand request, CancellationToken cancellationToken = default)
            => new RemoveAllResourceOperation(_db).Handle(request, cancellationToken);

        public Task<SaveByGroupResponse> SaveByGroup(SaveByGroupCommand request, CancellationToken cancellationToken = default)
            => new SaveByGroupOperation(_db).Handle(request, cancellationToken);

        public Task<SaveByUserResponse> SaveByUser(SaveByUserCommand request, CancellationToken cancellationToken = default)
            => new SaveByUserOperation(_db).Handle(request, cancellationToken);

        public Task<SaveOveralSystemResourcesResponse> SaveOveralSystemResources(SaveOveralSystemResourcesCommand request, CancellationToken cancellationToken = default)
            => new SaveOveralSystemResourcesOperation(_db).Handle(request, cancellationToken);

        public Task<FindAllAccessByGroupIdResponse> FindAllAccessByGroupId(FindAllAccessByGroupIdQuery request, CancellationToken cancellationToken = default)
            => new FindAllAccessByGroupIdOperation(_db).Handle(request, cancellationToken);

        public Task<FindAllAccessByUserIdResponse> FindAllAccessByUserId(FindAllAccessByUserIdQuery request, CancellationToken cancellationToken = default)
            => new FindAllAccessByUserIdOperation(_db).Handle(request, cancellationToken);

        public Task<FindTargetsByAccessResponse> FindTargetsByAccess(FindTargetsByAccessQuery request, CancellationToken cancellationToken = default)
            => new FindTargetsByAccessOperation(_db).Handle(request, cancellationToken);

        public Task<FindUserAccessResponse> FindUserAccess(FindUserAccessQuery request, CancellationToken cancellationToken = default)
            => new FindUserAccessOperation(_db).Handle(request, cancellationToken);

        private sealed class RemoveAllResourceOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public RemoveAllResourceOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<RemoveAllResourceResponse> Handle(RemoveAllResourceCommand request, CancellationToken cancellationToken)
                {
                    Result<bool> resultModel = new Result<bool>();

                    IQueryable<Domain.ResourceAccessRight> query = Enumerable.Empty<Domain.ResourceAccessRight>().AsQueryable();
                    string type = "";
                    if (request.type == "User")
                        type = "شخص";
                    if (request.type == "Group")
                        type = "گروه";
                    switch (type.ToLower())
                    {
                        case "شخص":
                            query = _db.ResourceAccessRights.Where(r => request.ids.Contains(r.UserId));
                            break;

                        case "گروه":
                            query = _db.ResourceAccessRights.Where(r => request.ids.Contains(r.GroupId.ToString()));
                            break;

                        default:
                            resultModel.Body = false;
                            resultModel.Status = "error";
                            resultModel.Code = "invalid_type";
                            return new RemoveAllResourceResponse { result = resultModel };
                    }

                    _db.ResourceAccessRights.RemoveRange(query);
                    await _db.SaveChangesAsync(cancellationToken);

                    resultModel.Body = true;
                    resultModel.Status = "delete";
                    resultModel.Code = "ok";

                    return new RemoveAllResourceResponse
                    {
                        result = resultModel
                    };
                }
            }

        private sealed class SaveByGroupOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public SaveByGroupOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<SaveByGroupResponse> Handle(SaveByGroupCommand request, CancellationToken cancellationToken)
                {
                    Result<bool> resultModel = new Result<bool>();
                    var existing = _db.ResourceAccessRights.Where(x => x.GroupId == request.GroupId);
                    _db.ResourceAccessRights.RemoveRange(existing);

                    foreach (var item in request.ResourceAccesses)
                    {
                        _db.ResourceAccessRights.Add(new Domain.ResourceAccessRight
                        {
                            GroupId = request.GroupId,
                            SystemResourceId = item.SystemResourceId,
                            CanView = item.CanView,
                            StackHolderType = "گروه"
                        });
                    }

                    await _db.SaveChangesAsync(cancellationToken);

                    resultModel.Body = true;
                    resultModel.Status = "insert";
                    resultModel.Code = "ok";
                    return new SaveByGroupResponse
                    {
                        result = resultModel
                    };
                }
            }

        private sealed class SaveByUserOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public SaveByUserOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<SaveByUserResponse> Handle(SaveByUserCommand request, CancellationToken cancellationToken)
                {
                    Result<bool> resultModel = new Result<bool>();
                    var existing = _db.ResourceAccessRights.Where(x => x.UserId == request.UserId);
                    _db.ResourceAccessRights.RemoveRange(existing);

                    foreach (var item in request.ResourceAccesses)
                    {
                        _db.ResourceAccessRights.Add(new Domain.ResourceAccessRight
                        {
                            UserId = request.UserId,
                            SystemResourceId = item.SystemResourceId,
                            CanView = item.CanView,
                            StackHolderType = "شخص"
                        });
                    }

                    await _db.SaveChangesAsync(cancellationToken);

                    resultModel.Body = true;
                    resultModel.Status = "insert";
                    resultModel.Code = "ok";
                    return new SaveByUserResponse
                    {
                        result = resultModel
                    };
                }
            }

        private sealed class SaveOveralSystemResourcesOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public SaveOveralSystemResourcesOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<SaveOveralSystemResourcesResponse> Handle(SaveOveralSystemResourcesCommand request, CancellationToken cancellationToken)
                {
                    Result<bool> resultModel = new Result<bool>();
                    foreach (var id in request.Ids)
                    {
                        string type = "";
                        if (request.type == "User")
                            type = "شخص";
                        if (request.type == "Group")
                            type = "گروه";
                        IQueryable<Domain.ResourceAccessRight> existing = null;
                        if (request.type == "User")
                            existing = _db.ResourceAccessRights.Where(x => x.UserId == id);
                        else if (request.type == "Group")
                            existing = _db.ResourceAccessRights.Where(x => x.GroupId == Convert.ToInt64(id));

                        if (existing != null)
                            _db.ResourceAccessRights.RemoveRange(existing);

                        foreach (var res in request.resources)
                        {
                            var access = new Domain.ResourceAccessRight
                            {
                                StackHolderType = type,
                                CanView = true,
                                SystemResourceId = Convert.ToInt64(res)
                            };

                            if (request.type == "User")
                                access.UserId = id;
                            else if (request.type == "Group")
                                access.GroupId = Convert.ToInt64(id);

                            _db.ResourceAccessRights.Add(access);
                        }
                    }

                    await _db.SaveChangesAsync(cancellationToken);

                    resultModel.Body = true;
                    resultModel.Status = "insert";
                    resultModel.Code = "ok";
                    return new SaveOveralSystemResourcesResponse
                    {
                        result = resultModel
                    };
                }
            }

        private sealed class FindAllAccessByGroupIdOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindAllAccessByGroupIdOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindAllAccessByGroupIdResponse> Handle(FindAllAccessByGroupIdQuery request, CancellationToken cancellationToken)
                {
                    var resources = await _db.SystemResources
                                     .Include(x => x.Parent)
                                     .ToListAsync(cancellationToken);

                    var accessRights = await _db.ResourceAccessRights
                                                .Where(x => x.GroupId == request.GroupId)
                                                .ToListAsync(cancellationToken);

                    List<ResourceAccessRightViewModel> BuildTree(long? parentId, int level)
                    {
                        return resources
                            .Where(r => r.ParentId == parentId)
                            .OrderBy(r => r.Title)
                            .Select(r => new ResourceAccessRightViewModel
                            {
                                ParentSystemResourceId = r.ParentId,
                                PatrentSystemResource = r.ParentId != null && r.ParentId > 0 ? r.Parent?.Title : "",
                                SystemResourceId = r.Id,
                                SystemResource = r.Title,
                                CanView = accessRights.FirstOrDefault(a => a.SystemResourceId == r.Id)?.CanView ?? false,
                            })
                            .SelectMany(r => new[] { r }.Concat(BuildTree(r.SystemResourceId, level + 1)))
                            .ToList();
                    }

                    var result = BuildTree(0, 0);

                    return new FindAllAccessByGroupIdResponse
                    {
                        ResourceAccesses = result
                    };
                }
            }

        private sealed class FindAllAccessByUserIdOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindAllAccessByUserIdOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindAllAccessByUserIdResponse> Handle(FindAllAccessByUserIdQuery request, CancellationToken cancellationToken)
                {
                    var resources = await _db.SystemResources
                                     .Include(x => x.Parent)
                                     .ToListAsync(cancellationToken);

                    var accessRights = await _db.ResourceAccessRights
                                                .Where(x => x.UserId == request.UserId)
                                                .ToListAsync(cancellationToken);

                    List<ResourceAccessRightViewModel> BuildTree(long? parentId, int level)
                    {
                        return resources
                            .Where(r => r.ParentId == parentId)
                            .OrderBy(r => r.Title)
                            .Select(r => new ResourceAccessRightViewModel
                            {
                                ParentSystemResourceId = r.ParentId,
                                PatrentSystemResource = r.ParentId != null && r.ParentId > 0 ? r.Parent?.Title : "",
                                SystemResourceId = r.Id,
                                SystemResource = r.Title,
                                CanView = accessRights.FirstOrDefault(a => a.SystemResourceId == r.Id)?.CanView ?? false,
                            })
                            .SelectMany(r => new[] { r }.Concat(BuildTree(r.SystemResourceId, level + 1)))
                            .ToList();
                    }

                    var result = BuildTree(null, 0);

                    return new FindAllAccessByUserIdResponse
                    {
                        ResourceAccesses = result
                    };
                }
            }

        private sealed class FindTargetsByAccessOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindTargetsByAccessOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindTargetsByAccessResponse> Handle(FindTargetsByAccessQuery request, CancellationToken cancellationToken)
                {
                    Result<AccessTargetsViewModel> model = new Result<AccessTargetsViewModel>();

                    var results = _db.ResourceAccessRights.Where(x => x.SystemResourceId == request.accessId)
                                .Select(x => new { x.StackHolderType, x.UserId, x.GroupId }).ToList();

                    var dto = new AccessTargetsViewModel
                    {
                        Users = results
                            .Where(x => x.StackHolderType == "User" && x.UserId != null)
                            .Select(x => x.UserId)
                            .ToList(),

                        Groups = results
                            .Where(x => x.StackHolderType == "Group" && x.GroupId != null)
                            .Select(x => x.GroupId)
                            .ToList(),
                    };

                    model.Body = dto;

                    return new FindTargetsByAccessResponse
                    {
                         AccessResult = model
                    };
                }
            }

        private sealed class FindUserAccessOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindUserAccessOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindUserAccessResponse> Handle(FindUserAccessQuery request, CancellationToken cancellationToken)
                {

                    bool result =  await _db.ResourceAccessRights.Include(x => x.SystemResource).AnyAsync(x =>
                        x.SystemResource.Title == request.resource &&
                        x.CanView &&
                        (
                            // دسترسی کاربر
                            x.UserId == request.userId ||

                            // دسترسی گروه‌ها
                            (x.GroupId != null && x.Group.UserGroups.Any(u => u.UserId == request.userId))

                        ),cancellationToken);

                    return new FindUserAccessResponse
                    {
                        result = result
                    };
                }
            }

    }
}
