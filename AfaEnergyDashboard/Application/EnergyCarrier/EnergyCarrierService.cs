using AfaEnergyDashboard.Application.EnergyCarrier.ViewModels;
using AfaEnergyDashboard.Application.Utilities;
using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace AfaEnergyDashboard.Application.EnergyCarrier
{

public class EnergyCarrierCreateCommand
{
        public EnergyCarrierViewModel Model { get; set; }
    }

public class EnergyCarrierCreateResponse
    {
        public Result<EnergyCarrierViewModel> Result { get; set; }
    }

public class EnergyCarrierDeleteCommand
{
        public long Id { get; set; }
    }

public class EnergyCarrierDeleteResponse
    {
        public Result<EnergyCarrierViewModel> Result { get; set; }
    }

public class FindAllEnergyCarrierQuery
{
    }

public class FindAllEnergyCarrierResponse
    {
        public Result<List<EnergyCarrierViewModel>> EnergyCarrier { get; set; }
    }

public class FindAllPagingEnergyCarrierQuery
{
        public string search { get; set; }
    }

public class FindAllPagingEnergyCarrierResponse
    {
        public Result<List<EnergyCarrierViewModel>> EnergyCarrier { get; set; }
        public int Total { get; set; }
    }

public class FindByIdEnergyCarrierQuery
{
        public long Id { get; set; }
    }

public class FindByIdEnergyCarrierResponse
    {
        public EnergyCarrierViewModel EnergyCarrierResult { get; set; }
    }

    public class EnergyCarrierService : IEnergyCarrierService
    {
        private readonly AfaEnergyDashboardPostgreDbContext _db;

        public EnergyCarrierService(AfaEnergyDashboardPostgreDbContext db)
        {
            _db = db;
        }

        public Task<EnergyCarrierCreateResponse> EnergyCarrierCreate(EnergyCarrierCreateCommand request, CancellationToken cancellationToken = default)
            => new EnergyCarrierCreateOperation(_db).Handle(request, cancellationToken);

        public Task<EnergyCarrierDeleteResponse> EnergyCarrierDelete(EnergyCarrierDeleteCommand request, CancellationToken cancellationToken = default)
            => new EnergyCarrierDeleteOperation(_db).Handle(request, cancellationToken);

        public Task<FindAllPagingEnergyCarrierResponse> FindAllPagingEnergyCarrier(FindAllPagingEnergyCarrierQuery request, CancellationToken cancellationToken = default)
            => new FindAllPagingEnergyCarrierOperation(_db).Handle(request, cancellationToken);

        public Task<FindAllEnergyCarrierResponse> FindAllEnergyCarrier(FindAllEnergyCarrierQuery request, CancellationToken cancellationToken = default)
            => new FindAllEnergyCarrierOperation(_db).Handle(request, cancellationToken);

        public Task<FindByIdEnergyCarrierResponse> FindByIdEnergyCarrier(FindByIdEnergyCarrierQuery request, CancellationToken cancellationToken = default)
            => new FindByIdEnergyCarrierOperation(_db).Handle(request, cancellationToken);

        private sealed class EnergyCarrierCreateOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public EnergyCarrierCreateOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<EnergyCarrierCreateResponse> Handle(EnergyCarrierCreateCommand request, CancellationToken cancellationToken)
                {
                    Result<EnergyCarrierViewModel> resultModel = new Result<EnergyCarrierViewModel>();
                    if (request.Model.Id > 0)
                    {
                        var energyCarrierModel = await (from i in _db.EnergyCarriers where i.Id == request.Model.Id select i).SingleOrDefaultAsync(cancellationToken);
                        energyCarrierModel.Name = request.Model.Name;
                        _db.Entry(energyCarrierModel).State = EntityState.Modified;
                        await _db.SaveChangesAsync();
                        resultModel.Status = "edit";
                        resultModel.Code = "ok";
                        resultModel.Message = "اطلاعات با موفقیت ویرایش گردید";
                        return new EnergyCarrierCreateResponse
                        {
                            Result = resultModel
                        };
                    }
                    else
                    {
                        var chkEnergyCarrier = (from i in _db.EnergyCarriers where i.Name == request.Model.Name select i);
                        if (chkEnergyCarrier.Any())
                        {
                            resultModel.Status = "duplicate";
                            resultModel.Message = "اطلاعات تکراری می باشد";
                            return new EnergyCarrierCreateResponse
                            {
                                Result = resultModel
                            };
                        }
                        var energyCarrier = request.Model.Adapt<Domain.EnergyCarrier>();
                        _db.EnergyCarriers.Add(energyCarrier);
                        await _db.SaveChangesAsync(cancellationToken);

                        resultModel.Body = request.Model;
                        resultModel.Status = "insert";
                        resultModel.Code = "ok";
                        resultModel.Message = "اطلاعات با موفقیت ثبت گردید";
                        return new EnergyCarrierCreateResponse
                        {
                            Result = resultModel
                        };
                    }
                }

            }

        private sealed class EnergyCarrierDeleteOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public EnergyCarrierDeleteOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<EnergyCarrierDeleteResponse> Handle(EnergyCarrierDeleteCommand request, CancellationToken cancellationToken)
                {
                    Result<EnergyCarrierViewModel> resultModel = new Result<EnergyCarrierViewModel>();
                    var chkEnergyCarrier = await (from i in _db.EnergyCarriers where i.Id == request.Id select i).SingleOrDefaultAsync(cancellationToken);
                    _db.EnergyCarriers.Remove(chkEnergyCarrier);
                    await _db.SaveChangesAsync(cancellationToken);
                    resultModel.Status = "ok";
                    resultModel.Code = "ok";
                    resultModel.Message = "اطلاعات با موفقیت حذف  گردید";
                    return new EnergyCarrierDeleteResponse
                    {
                        Result = resultModel
                    };
                }
            }

        private sealed class FindAllPagingEnergyCarrierOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindAllPagingEnergyCarrierOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindAllPagingEnergyCarrierResponse> Handle(FindAllPagingEnergyCarrierQuery request, CancellationToken cancellationToken)
                {
                    Result<List<EnergyCarrierViewModel>> model = new Result<List<EnergyCarrierViewModel>>();
                    if (string.IsNullOrEmpty(request.search))
                        request.search = "";

                    var energyCarrier = _db.EnergyCarriers.Where(x => x.Name.Contains(request.search)).OrderBy(x => x.Name);
                    var energyCarrierList = await energyCarrier
                                            .Select(x => new EnergyCarrierViewModel
                                            {
                                                Id = x.Id,
                                                Name = x.Name,
                                            }).AsNoTracking().ToListAsync(cancellationToken);

                    model.Body = energyCarrierList;

                    return new FindAllPagingEnergyCarrierResponse
                    {
                        EnergyCarrier = model,
                        Total = energyCarrier.Count()
                    };
                }
            }

        private sealed class FindAllEnergyCarrierOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindAllEnergyCarrierOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindAllEnergyCarrierResponse> Handle(FindAllEnergyCarrierQuery request, CancellationToken cancellationToken)
                {
                    Result<List<EnergyCarrierViewModel>> model = new Result<List<EnergyCarrierViewModel>>();
                    var energyCarrier = _db.EnergyCarriers.OrderBy(x => x.Name);
                    var energyCarrierList = await energyCarrier
                                            .Select(x => new EnergyCarrierViewModel
                                            {
                                                Id = x.Id,
                                                Name = x.Name,
                                            }).AsNoTracking().ToListAsync(cancellationToken);

                    model.Body = energyCarrierList;

                    return new FindAllEnergyCarrierResponse
                    {
                        EnergyCarrier = model
                    };
                }
            }

        private sealed class FindByIdEnergyCarrierOperation{
                private readonly AfaEnergyDashboard.Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindByIdEnergyCarrierOperation(AfaEnergyDashboard.Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindByIdEnergyCarrierResponse> Handle(FindByIdEnergyCarrierQuery request, CancellationToken cancellationToken)
                {
                    var model = await _db.EnergyCarriers.FindAsync(request.Id);
                    return new FindByIdEnergyCarrierResponse
                    {
                        EnergyCarrierResult = model.Adapt<EnergyCarrierViewModel>()
                    };
                }
            }

    }
}
