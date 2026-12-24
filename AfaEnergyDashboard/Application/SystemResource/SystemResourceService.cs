using AfaEnergyDashboard.Application.SystemResource.ViewModels;
using AfaEnergyDashboard.Application.Utilities;
using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace AfaEnergyDashboard.Application.SystemResource
{

public class SystemResourceCreateCommand
{
        public SystemResourceViewModel Model { get; set; }
    }

public class SystemResourceCreateResponse
    {
        public Result<SystemResourceViewModel> Result { get; set; }
    }

public class SystemResourceDeleteCommand
{
        public long Id { get; set; }
    }

public class SystemResourceDeleteResponse
    {
        public Result<SystemResourceViewModel> Result { get; set; }
    }

public class FindAllSystemResourceQuery
{
    }

public class FindAllSystemResourceResponse
    {
        public Result<List<SystemResourceViewModel>> SystemResource { get; set; }
    }

public class FindAllPagingSystemResourceQuery
{
        public string search { get; set; }
    }

public class FindAllPagingSystemResourceResponse
    {
        public Result<List<SystemResourceViewModel>> SystemResource { get; set; }
        public int Total { get; set; }
    }

public class FindByIdSystemResourceQuery
{
        public string Id { get; set; }
    }

public class FindByIdSystemResourceResponse
    {
        public SystemResourceViewModel SystemResourceResult { get; set; }
    }

public class FindSystemResourceTreeQuery
{
    }

public class FindSystemResourceTreeResponse
    {
        public List<dynamic> result { get; set; }
    }

    public class SystemResourceService : ISystemResourceService
    {
        private readonly AfaEnergyDashboardPostgreDbContext _db;

        public SystemResourceService(AfaEnergyDashboardPostgreDbContext db)
        {
            _db = db;
        }

        public Task<SystemResourceCreateResponse> SystemResourceCreate(SystemResourceCreateCommand request, CancellationToken cancellationToken = default)
            => new SystemResourceCreateOperation(_db).Handle(request, cancellationToken);

        public Task<SystemResourceDeleteResponse> SystemResourceDelete(SystemResourceDeleteCommand request, CancellationToken cancellationToken = default)
            => new SystemResourceDeleteOperation(_db).Handle(request, cancellationToken);

        public Task<FindAllPagingSystemResourceResponse> FindAllPagingSystemResource(FindAllPagingSystemResourceQuery request, CancellationToken cancellationToken = default)
            => new FindAllPagingSystemResourceOperation(_db).Handle(request, cancellationToken);

        public Task<FindAllSystemResourceResponse> FindAllSystemResource(FindAllSystemResourceQuery request, CancellationToken cancellationToken = default)
            => new FindAllSystemResourceOperation(_db).Handle(request, cancellationToken);

        public Task<FindByIdSystemResourceResponse> FindByIdSystemResource(FindByIdSystemResourceQuery request, CancellationToken cancellationToken = default)
            => new FindByIdSystemResourceOperation(_db).Handle(request, cancellationToken);

        public Task<FindSystemResourceTreeResponse> FindSystemResourceTree(FindSystemResourceTreeQuery request, CancellationToken cancellationToken = default)
            => new FindSystemResourceTreeOperation(_db).Handle(request, cancellationToken);

        private sealed class SystemResourceCreateOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public SystemResourceCreateOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<SystemResourceCreateResponse> Handle(SystemResourceCreateCommand request, CancellationToken cancellationToken)
                {
                    Result<SystemResourceViewModel> resultModel = new Result<SystemResourceViewModel>();
                    if (request.Model.Id > 0)
                    {
                        var SystemResourceModel = await (from i in _db.SystemResources where i.Id == request.Model.Id select i).SingleOrDefaultAsync(cancellationToken);
                        SystemResourceModel.Title = request.Model.Title;
                        SystemResourceModel.ParentId = request.Model.ParentId;
                        _db.Entry(SystemResourceModel).State = EntityState.Modified;
                        await _db.SaveChangesAsync();
                        resultModel.Status = "edit";
                        resultModel.Code = "ok";
                        resultModel.Message = "اطلاعات با موفقیت ویرایش گردید";
                        return new SystemResourceCreateResponse
                        {
                            Result = resultModel
                        };
                    }
                    else
                    {
                        var chkSystemResources = (from i in _db.SystemResources where i.Title == request.Model.Title select i);
                        if (chkSystemResources.Any())
                        {
                            resultModel.Status = "duplicate";
                            resultModel.Message = "اطلاعات تکراری می باشد";
                            return new SystemResourceCreateResponse
                            {
                                Result = resultModel
                            };
                        }
                        var SystemResource = request.Model.Adapt<Domain.SystemResource>();
                        _db.SystemResources.Add(SystemResource);
                        await _db.SaveChangesAsync(cancellationToken);

                        resultModel.Body = request.Model;
                        resultModel.Status = "insert";
                        resultModel.Code = "ok";
                        resultModel.Message = "اطلاعات با موفقیت ثبت گردید";
                        return new SystemResourceCreateResponse
                        {
                            Result = resultModel
                        };
                    }
                }

            }

        private sealed class SystemResourceDeleteOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public SystemResourceDeleteOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<SystemResourceDeleteResponse> Handle(SystemResourceDeleteCommand request, CancellationToken cancellationToken)
                {
                    Result<SystemResourceViewModel> resultModel = new Result<SystemResourceViewModel>();
                    var chkSystemResource = await (from i in _db.SystemResources where i.Id == request.Id select i).SingleOrDefaultAsync(cancellationToken);
                    _db.SystemResources.Remove(chkSystemResource);
                    await _db.SaveChangesAsync(cancellationToken);
                    resultModel.Status = "ok";
                    resultModel.Code = "ok";
                    resultModel.Message = "اطلاعات با موفقیت حذف  گردید";
                    return new SystemResourceDeleteResponse
                    {
                        Result = resultModel
                    };
                }
            }

        private sealed class FindAllPagingSystemResourceOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindAllPagingSystemResourceOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindAllPagingSystemResourceResponse> Handle(FindAllPagingSystemResourceQuery request, CancellationToken cancellationToken)
                {
                    Result<List<SystemResourceViewModel>> model = new Result<List<SystemResourceViewModel>>();
                    if (string.IsNullOrEmpty(request.search))
                        request.search = "";

                    var SystemResources = _db.SystemResources.Include(x => x.Parent).Where(x => x.Title.Contains(request.search)).OrderBy(x => x.Title);
                    var SystemResourceList = await SystemResources
                                            .Select(x => new SystemResourceViewModel
                                            {
                                                Id = x.Id,
                                                Title = x.Title,
                                                ParentId = x.ParentId,
                                                Parent = x.ParentId != null && x.ParentId > 0 ? x.Parent.Title : "",
                                            }).AsNoTracking().ToListAsync(cancellationToken);

                    model.Body = SystemResourceList;

                    return new FindAllPagingSystemResourceResponse
                    {
                        SystemResource = model,
                        Total = SystemResources.Count()
                    };
                }
            }

        private sealed class FindAllSystemResourceOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindAllSystemResourceOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindAllSystemResourceResponse> Handle(FindAllSystemResourceQuery request, CancellationToken cancellationToken)
                {
                    Result<List<SystemResourceViewModel>> model = new Result<List<SystemResourceViewModel>>();
                    var SystemResources = _db.SystemResources.Include(x => x.Parent).OrderBy(x => x.Title);
                    var SystemResourceList = await SystemResources
                                            .Select(x => new SystemResourceViewModel
                                            {
                                                Id = x.Id,
                                                Title = x.Title,
                                                ParentId = x.ParentId,
                                                Parent = x.ParentId != null && x.ParentId > 0 ? x.Parent.Title : "",
                                            }).AsNoTracking().ToListAsync(cancellationToken);

                    model.Body = SystemResourceList;

                    return new FindAllSystemResourceResponse
                    {
                        SystemResource = model
                    };
                }
            }

        private sealed class FindByIdSystemResourceOperation{
                private readonly AfaEnergyDashboard.Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindByIdSystemResourceOperation(AfaEnergyDashboard.Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindByIdSystemResourceResponse> Handle(FindByIdSystemResourceQuery request, CancellationToken cancellationToken)
                {
                    var model = await _db.SystemResources.FindAsync(request.Id);
                    return new FindByIdSystemResourceResponse
                    {
                        SystemResourceResult = model.Adapt<SystemResourceViewModel>()
                    };
                }
            }

        private sealed class FindSystemResourceTreeOperation{
                private readonly AfaEnergyDashboard.Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindSystemResourceTreeOperation(AfaEnergyDashboard.Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindSystemResourceTreeResponse> Handle(FindSystemResourceTreeQuery request, CancellationToken cancellationToken)
                {
                    var checkedResources = _db.ResourceAccessRights.Select(r => r.SystemResourceId).Distinct().ToList();
                    var nodes = _db.SystemResources
                        .Select(x => new {
                            id = x.Id,
                            parent = x.ParentId == null || x.ParentId == 0 ? 0 : x.ParentId,
                            text = x.Title,
                            state = new
                            {
                                opened = true,
                                selected = checkedResources.Contains(x.Id)  
                            }
                        }).ToList<dynamic>();

                    return new FindSystemResourceTreeResponse
                    {
                        result = nodes
                    };
                }
            }

    }
}
