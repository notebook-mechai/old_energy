using AfaEnergyDashboard.Application.Group.ViewModels;
using AfaEnergyDashboard.Application.Utilities;
using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace AfaEnergyDashboard.Application.Group
{

public class GroupCreateCommand
{
        public GroupViewModel Model { get; set; }
    }

public class GroupCreateResponse
    {
        public Result<GroupViewModel> Result { get; set; }
    }

public class GroupDeleteCommand
{
        public long Id { get; set; }
    }

public class GroupDeleteResponse
    {
        public Result<GroupViewModel> Result { get; set; }
    }

public class FindAllGroupQuery
{
    }

public class FindAllGroupResponse
    {
        public Result<List<GroupViewModel>> Group { get; set; }
    }

public class FindAllPagingGroupQuery
{
        public string search { get; set; }
    }

public class FindAllPagingGroupResponse
    {
        public Result<List<GroupViewModel>> Group { get; set; }
        public int Total { get; set; }
    }

public class FindByIdGroupQuery
{
        public long Id { get; set; }
    }

public class FindByIdGroupResponse
    {
        public GroupViewModel GroupResult { get; set; }
    }

    public class GroupService : IGroupService
    {
        private readonly AfaEnergyDashboardPostgreDbContext _db;

        public GroupService(AfaEnergyDashboardPostgreDbContext db)
        {
            _db = db;
        }

        public Task<GroupCreateResponse> GroupCreate(GroupCreateCommand request, CancellationToken cancellationToken = default)
            => new GroupCreateOperation(_db).Handle(request, cancellationToken);

        public Task<GroupDeleteResponse> GroupDelete(GroupDeleteCommand request, CancellationToken cancellationToken = default)
            => new GroupDeleteOperation(_db).Handle(request, cancellationToken);

        public Task<FindAllPagingGroupResponse> FindAllPagingGroup(FindAllPagingGroupQuery request, CancellationToken cancellationToken = default)
            => new FindAllPagingGroupOperation(_db).Handle(request, cancellationToken);

        public Task<FindAllGroupResponse> FindAllGroup(FindAllGroupQuery request, CancellationToken cancellationToken = default)
            => new FindAllGroupOperation(_db).Handle(request, cancellationToken);

        public Task<FindByIdGroupResponse> FindByIdGroup(FindByIdGroupQuery request, CancellationToken cancellationToken = default)
            => new FindByIdGroupOperation(_db).Handle(request, cancellationToken);

        private sealed class GroupCreateOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public GroupCreateOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<GroupCreateResponse> Handle(GroupCreateCommand request, CancellationToken cancellationToken)
                {
                    Result<GroupViewModel> resultModel = new Result<GroupViewModel>();
                    if (request.Model.Id > 0)
                    {
                        var groupModel = await (from i in _db.Groups where i.Id == request.Model.Id select i).SingleOrDefaultAsync(cancellationToken);
                        groupModel.Title = request.Model.Title;
                        _db.Entry(groupModel).State = EntityState.Modified;
                        await _db.SaveChangesAsync();
                        resultModel.Status = "edit";
                        resultModel.Code = "ok";
                        resultModel.Message = "اطلاعات با موفقیت ویرایش گردید";
                        return new GroupCreateResponse
                        {
                            Result = resultModel
                        };
                    }
                    else
                    {
                        var chkGroup = (from i in _db.Groups where i.Title == request.Model.Title select i);
                        if (chkGroup.Any())
                        {
                            resultModel.Status = "duplicate";
                            resultModel.Message = "اطلاعات تکراری می باشد";
                            return new GroupCreateResponse
                            {
                                Result = resultModel
                            };
                        }
                        var group = request.Model.Adapt<Domain.Group>();
                        _db.Groups.Add(group);
                        await _db.SaveChangesAsync(cancellationToken);

                        resultModel.Body = request.Model;
                        resultModel.Status = "insert";
                        resultModel.Code = "ok";
                        resultModel.Message = "اطلاعات با موفقیت ثبت گردید";
                        return new GroupCreateResponse
                        {
                            Result = resultModel
                        };
                    }
                }

            }

        private sealed class GroupDeleteOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public GroupDeleteOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<GroupDeleteResponse> Handle(GroupDeleteCommand request, CancellationToken cancellationToken)
                {
                    Result<GroupViewModel> resultModel = new Result<GroupViewModel>();
                    var chkGroup = await (from i in _db.Groups where i.Id == request.Id select i).SingleOrDefaultAsync(cancellationToken);
                    _db.Groups.Remove(chkGroup);
                    await _db.SaveChangesAsync(cancellationToken);
                    resultModel.Status = "ok";
                    resultModel.Code = "ok";
                    resultModel.Message = "اطلاعات با موفقیت حذف  گردید";
                    return new GroupDeleteResponse
                    {
                        Result = resultModel
                    };
                }
            }

        private sealed class FindAllPagingGroupOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindAllPagingGroupOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindAllPagingGroupResponse> Handle(FindAllPagingGroupQuery request, CancellationToken cancellationToken)
                {
                    Result<List<GroupViewModel>> model = new Result<List<GroupViewModel>>();
                    if (string.IsNullOrEmpty(request.search))
                        request.search = "";

                    var groups = _db.Groups.Where(x => x.Title.Contains(request.search)).OrderBy(x => x.Title);
                    var groupsList = await groups
                                            .Select(x => new GroupViewModel
                                            {
                                                Id = x.Id,
                                                Title = x.Title,
                                            }).AsNoTracking().ToListAsync(cancellationToken);

                    model.Body = groupsList;

                    return new FindAllPagingGroupResponse
                    {
                        Group = model,
                        Total = groups.Count()
                    };
                }
            }

        private sealed class FindAllGroupOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindAllGroupOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindAllGroupResponse> Handle(FindAllGroupQuery request, CancellationToken cancellationToken)
                {
                    Result<List<GroupViewModel>> model = new Result<List<GroupViewModel>>();
                    var groups = _db.Groups.OrderBy(x => x.Title);
                    var groupsList = await groups
                                            .Select(x => new GroupViewModel
                                            {
                                                Id = x.Id,
                                                Title = x.Title,
                                            }).AsNoTracking().ToListAsync(cancellationToken);

                    model.Body = groupsList;

                    return new FindAllGroupResponse
                    {
                        Group = model
                    };
                }
            }

        private sealed class FindByIdGroupOperation{
                private readonly AfaEnergyDashboard.Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindByIdGroupOperation(AfaEnergyDashboard.Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindByIdGroupResponse> Handle(FindByIdGroupQuery request, CancellationToken cancellationToken)
                {
                    var model = await _db.Groups.FindAsync(request.Id);
                    return new FindByIdGroupResponse
                    {
                        GroupResult = model.Adapt<GroupViewModel>()
                    };
                }
            }

    }
}
