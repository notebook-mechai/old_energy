using AfaEnergyDashboard.Application.Unit.ViewModels;
using AfaEnergyDashboard.Application.Utilities;
using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace AfaEnergyDashboard.Application.Unit
{

public class UnitCreateCommand
{
        public UnitViewModel Model { get; set; }
    }

public class UnitCreateResponse
    {
        public Result<UnitViewModel> Result { get; set; }
    }

public class UnitDeleteCommand
{
        public long Id { get; set; }
    }

public class UnitDeleteResponse
    {
        public Result<UnitViewModel> Result { get; set; }
    }

public class FindAllUnitQuery
{
    }

public class FindAllUnitResponse
    {
        public Result<List<UnitViewModel>> Unit { get; set; }
    }

public class FindAllPagingUnitQuery
{
        public string search { get; set; }
    }

public class FindAllPagingUnitResponse
    {
        public Result<List<UnitViewModel>> Unit { get; set; }
        public int Total { get; set; }
    }

public class FindByIdUnitQuery
{
        public long Id { get; set; }
    }

public class FindByIdUnitResponse
    {
        public UnitViewModel UnitResult { get; set; }
    }

    public class UnitService : IUnitService
    {
        private readonly AfaEnergyDashboardPostgreDbContext _db;

        public UnitService(AfaEnergyDashboardPostgreDbContext db)
        {
            _db = db;
        }

        public Task<UnitCreateResponse> UnitCreate(UnitCreateCommand request, CancellationToken cancellationToken = default)
            => new UnitCreateOperation(_db).Handle(request, cancellationToken);

        public Task<UnitDeleteResponse> UnitDelete(UnitDeleteCommand request, CancellationToken cancellationToken = default)
            => new UnitDeleteOperation(_db).Handle(request, cancellationToken);

        public Task<FindAllPagingUnitResponse> FindAllPagingUnit(FindAllPagingUnitQuery request, CancellationToken cancellationToken = default)
            => new FindAllPagingUnitOperation(_db).Handle(request, cancellationToken);

        public Task<FindAllUnitResponse> FindAllUnit(FindAllUnitQuery request, CancellationToken cancellationToken = default)
            => new FindAllUnitOperation(_db).Handle(request, cancellationToken);

        public Task<FindByIdUnitResponse> FindByIdUnit(FindByIdUnitQuery request, CancellationToken cancellationToken = default)
            => new FindByIdUnitOperation(_db).Handle(request, cancellationToken);

        private sealed class UnitCreateOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public UnitCreateOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<UnitCreateResponse> Handle(UnitCreateCommand request, CancellationToken cancellationToken)
                {
                    Result<UnitViewModel> resultModel = new Result<UnitViewModel>();
                    if (request.Model.Id > 0)
                    {
                        var unitModel = await (from i in _db.Units where i.Id == request.Model.Id select i).SingleOrDefaultAsync(cancellationToken);
                        unitModel.Title = request.Model.Title;
                        _db.Entry(unitModel).State = EntityState.Modified;
                        await _db.SaveChangesAsync();
                        resultModel.Status = "edit";
                        resultModel.Code = "ok";
                        resultModel.Message = "اطلاعات با موفقیت ویرایش گردید";
                        return new UnitCreateResponse
                        {
                            Result = resultModel
                        };
                    }
                    else
                    {
                        var chkUnits = (from i in _db.Units where i.Title == request.Model.Title select i);
                        if (chkUnits.Any())
                        {
                            resultModel.Status = "duplicate";
                            resultModel.Message = "اطلاعات تکراری می باشد";
                            return new UnitCreateResponse
                            {
                                Result = resultModel
                            };
                        }
                        var unit = request.Model.Adapt<Domain.Unit>();
                        _db.Units.Add(unit);
                        await _db.SaveChangesAsync(cancellationToken);

                        resultModel.Body = request.Model;
                        resultModel.Status = "insert";
                        resultModel.Code = "ok";
                        resultModel.Message = "اطلاعات با موفقیت ثبت گردید";
                        return new UnitCreateResponse
                        {
                            Result = resultModel
                        };
                    }
                }

            }

        private sealed class UnitDeleteOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public UnitDeleteOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<UnitDeleteResponse> Handle(UnitDeleteCommand request, CancellationToken cancellationToken)
                {
                    Result<UnitViewModel> resultModel = new Result<UnitViewModel>();
                    var chkUnit = await (from i in _db.Units where i.Id == request.Id select i).SingleOrDefaultAsync(cancellationToken);
                    _db.Units.Remove(chkUnit);
                    await _db.SaveChangesAsync(cancellationToken);
                    resultModel.Status = "ok";
                    resultModel.Code = "ok";
                    resultModel.Message = "اطلاعات با موفقیت حذف  گردید";
                    return new UnitDeleteResponse
                    {
                        Result = resultModel
                    };
                }
            }

        private sealed class FindAllPagingUnitOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindAllPagingUnitOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindAllPagingUnitResponse> Handle(FindAllPagingUnitQuery request, CancellationToken cancellationToken)
                {
                    Result<List<UnitViewModel>> model = new Result<List<UnitViewModel>>();
                    if (string.IsNullOrEmpty(request.search))
                        request.search = "";

                    var units = _db.Units.Where(x => x.Title.Contains(request.search)).OrderBy(x => x.Title);
                    var unitsList = await units
                                            .Select(x => new UnitViewModel
                                            {
                                                Id = x.Id,
                                                Title = x.Title,
                                            }).AsNoTracking().ToListAsync(cancellationToken);

                    model.Body = unitsList;

                    return new FindAllPagingUnitResponse
                    {
                        Unit = model,
                        Total = units.Count()
                    };
                }
            }

        private sealed class FindAllUnitOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindAllUnitOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindAllUnitResponse> Handle(FindAllUnitQuery request, CancellationToken cancellationToken)
                {
                    Result<List<UnitViewModel>> model = new Result<List<UnitViewModel>>();
                    var units = _db.Units.OrderBy(x => x.Title);
                    var unitsList = await units
                                            .Select(x => new UnitViewModel
                                            {
                                                Id = x.Id,
                                                Title = x.Title,
                                            }).AsNoTracking().ToListAsync(cancellationToken);

                    model.Body = unitsList;

                    return new FindAllUnitResponse
                    {
                        Unit = model
                    };
                }
            }

        private sealed class FindByIdUnitOperation{
                private readonly AfaEnergyDashboard.Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindByIdUnitOperation(AfaEnergyDashboard.Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindByIdUnitResponse> Handle(FindByIdUnitQuery request, CancellationToken cancellationToken)
                {
                    var model = await _db.Units.FindAsync(request.Id);
                    return new FindByIdUnitResponse
                    {
                        UnitResult = model.Adapt<UnitViewModel>()
                    };
                }
            }

    }
}
