using AfaEnergyDashboard.Application.ConsumtionType.ViewModels;
using AfaEnergyDashboard.Application.Utilities;
using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace AfaEnergyDashboard.Application.ConsumtionType
{

public class ConsumtionTypeCreateCommand
{
        public ConsumtionTypeViewModel Model { get; set; }
    }

public class ConsumtionTypeCreateResponse
    {
        public Result<ConsumtionTypeViewModel> Result { get; set; }
    }

public class ConsumtionTypeDeleteCommand
{
        public long Id { get; set; }
    }

public class ConsumtionTypeDeleteResponse
    {
        public Result<ConsumtionTypeViewModel> Result { get; set; }
    }

public class FindAllConsumtionTypeQuery
{
    }

public class FindAllConsumtionTypeResponse
    {
        public Result<List<ConsumtionTypeViewModel>> ConsumtionType { get; set; }
    }

public class FindAllPagingConsumtionTypeQuery
{
        public string search { get; set; }
    }

public class FindAllPagingConsumtionTypeResponse
    {
        public Result<List<ConsumtionTypeViewModel>> ConsumtionType { get; set; }
        public int Total { get; set; }
    }

public class FindByIdConsumtionTypeQuery
{
        public long Id { get; set; }
    }

public class FindByIdConsumtionTypeResponse
    {
        public ConsumtionTypeViewModel ConsumtionTypeResult { get; set; }
    }

    public class ConsumtionTypeService : IConsumtionTypeService
    {
        private readonly AfaEnergyDashboardPostgreDbContext _db;

        public ConsumtionTypeService(AfaEnergyDashboardPostgreDbContext db)
        {
            _db = db;
        }

        public Task<ConsumtionTypeCreateResponse> ConsumtionTypeCreate(ConsumtionTypeCreateCommand request, CancellationToken cancellationToken = default)
            => new ConsumtionTypeCreateOperation(_db).Handle(request, cancellationToken);

        public Task<ConsumtionTypeDeleteResponse> ConsumtionTypeDelete(ConsumtionTypeDeleteCommand request, CancellationToken cancellationToken = default)
            => new ConsumtionTypeDeleteOperation(_db).Handle(request, cancellationToken);

        public Task<FindAllPagingConsumtionTypeResponse> FindAllPagingConsumtionType(FindAllPagingConsumtionTypeQuery request, CancellationToken cancellationToken = default)
            => new FindAllPagingConsumtionTypeOperation(_db).Handle(request, cancellationToken);

        public Task<FindAllConsumtionTypeResponse> FindAllConsumtionType(FindAllConsumtionTypeQuery request, CancellationToken cancellationToken = default)
            => new FindAllConsumtionTypeOperation(_db).Handle(request, cancellationToken);

        public Task<FindByIdConsumtionTypeResponse> FindByIdConsumtionType(FindByIdConsumtionTypeQuery request, CancellationToken cancellationToken = default)
            => new FindByIdConsumtionTypeOperation(_db).Handle(request, cancellationToken);

        private sealed class ConsumtionTypeCreateOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public ConsumtionTypeCreateOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<ConsumtionTypeCreateResponse> Handle(ConsumtionTypeCreateCommand request, CancellationToken cancellationToken)
                {
                    Result<ConsumtionTypeViewModel> resultModel = new Result<ConsumtionTypeViewModel>();
                    if (request.Model.Id > 0)
                    {
                        var consumtionTypeModel = await (from i in _db.ConsumptionTypes where i.Id == request.Model.Id select i).SingleOrDefaultAsync(cancellationToken);
                        consumtionTypeModel.Title = request.Model.Title;
                        _db.Entry(consumtionTypeModel).State = EntityState.Modified;
                        await _db.SaveChangesAsync();
                        resultModel.Status = "edit";
                        resultModel.Code = "ok";
                        resultModel.Message = "اطلاعات با موفقیت ویرایش گردید";
                        return new ConsumtionTypeCreateResponse
                        {
                            Result = resultModel
                        };
                    }
                    else
                    {
                        var chkConsumtionTypes = (from i in _db.ConsumptionTypes where i.Title == request.Model.Title select i);
                        if (chkConsumtionTypes.Any())
                        {
                            resultModel.Status = "duplicate";
                            resultModel.Message = "اطلاعات تکراری می باشد";
                            return new ConsumtionTypeCreateResponse
                            {
                                Result = resultModel
                            };
                        }
                        var consumtionType = request.Model.Adapt<Domain.ConsumptionType>();
                        _db.ConsumptionTypes.Add(consumtionType);
                        await _db.SaveChangesAsync(cancellationToken);

                        resultModel.Body = request.Model;
                        resultModel.Status = "insert";
                        resultModel.Code = "ok";
                        resultModel.Message = "اطلاعات با موفقیت ثبت گردید";
                        return new ConsumtionTypeCreateResponse
                        {
                            Result = resultModel
                        };
                    }
                }

            }

        private sealed class ConsumtionTypeDeleteOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public ConsumtionTypeDeleteOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<ConsumtionTypeDeleteResponse> Handle(ConsumtionTypeDeleteCommand request, CancellationToken cancellationToken)
                {
                    Result<ConsumtionTypeViewModel> resultModel = new Result<ConsumtionTypeViewModel>();
                    var chkConsumtionType = await (from i in _db.ConsumptionTypes where i.Id == request.Id select i).SingleOrDefaultAsync(cancellationToken);
                    _db.ConsumptionTypes.Remove(chkConsumtionType);
                    await _db.SaveChangesAsync(cancellationToken);
                    resultModel.Status = "ok";
                    resultModel.Code = "ok";
                    resultModel.Message = "اطلاعات با موفقیت حذف  گردید";
                    return new ConsumtionTypeDeleteResponse
                    {
                        Result = resultModel
                    };
                }
            }

        private sealed class FindAllPagingConsumtionTypeOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindAllPagingConsumtionTypeOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindAllPagingConsumtionTypeResponse> Handle(FindAllPagingConsumtionTypeQuery request, CancellationToken cancellationToken)
                {
                    Result<List<ConsumtionTypeViewModel>> model = new Result<List<ConsumtionTypeViewModel>>();
                    if (string.IsNullOrEmpty(request.search))
                        request.search = "";

                    var consumtionType = _db.ConsumptionTypes.Where(x => x.Title.Contains(request.search)).OrderBy(x => x.Title);
                    var consumtionTypeList = await consumtionType
                                            .Select(x => new ConsumtionTypeViewModel
                                            {
                                                Id = x.Id,
                                                Title = x.Title,
                                            }).AsNoTracking().ToListAsync(cancellationToken);

                    model.Body = consumtionTypeList;

                    return new FindAllPagingConsumtionTypeResponse
                    {
                        ConsumtionType = model,
                        Total = consumtionType.Count()
                    };
                }
            }

        private sealed class FindAllConsumtionTypeOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindAllConsumtionTypeOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindAllConsumtionTypeResponse> Handle(FindAllConsumtionTypeQuery request, CancellationToken cancellationToken)
                {
                    Result<List<ConsumtionTypeViewModel>> model = new Result<List<ConsumtionTypeViewModel>>();
                    var consumtionTypes = _db.ConsumptionTypes.OrderBy(x => x.Title);
                    var consumtionTypesList = await consumtionTypes
                                            .Select(x => new ConsumtionTypeViewModel
                                            {
                                                Id = x.Id,
                                                Title = x.Title,
                                            }).AsNoTracking().ToListAsync(cancellationToken);

                    model.Body = consumtionTypesList;

                    return new FindAllConsumtionTypeResponse
                    {
                        ConsumtionType = model
                    };
                }
            }

        private sealed class FindByIdConsumtionTypeOperation{
                private readonly AfaEnergyDashboard.Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindByIdConsumtionTypeOperation(AfaEnergyDashboard.Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindByIdConsumtionTypeResponse> Handle(FindByIdConsumtionTypeQuery request, CancellationToken cancellationToken)
                {
                    var model = await _db.ConsumptionTypes.FindAsync(request.Id);
                    return new FindByIdConsumtionTypeResponse
                    {
                        ConsumtionTypeResult = model.Adapt<ConsumtionTypeViewModel>()
                    };
                }
            }

    }
}
