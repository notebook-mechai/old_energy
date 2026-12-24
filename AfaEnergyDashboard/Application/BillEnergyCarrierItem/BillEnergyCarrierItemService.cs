using AfaEnergyDashboard.Application.BillEnergyCarrierItem.ViewModels;
using AfaEnergyDashboard.Application.CompanyAccess;
using AfaEnergyDashboard.Application.Utilities;
using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace AfaEnergyDashboard.Application.BillEnergyCarrierItem
{

public class BillEnergyCarrierItemCreateCommand
{
        //public BillEnergyCarrierItemViewModel Model { get; set; }
        public List<BillEnergyCarrierItemInput> Items { get; set; }
        public string UserId { get; set; }
    }

public class BillEnergyCarrierItemCreateResponse
    {
        public Result<BillEnergyCarrierItemViewModel> Result { get; set; }
    }

public class BillEnergyCarrierItemDeleteCommand
{
        public long Id { get; set; }
    }

public class BillEnergyCarrierItemDeleteResponse
    {
        public Result<BillEnergyCarrierItemViewModel> Result { get; set; }
    }

public class FindAllBillEnergyCarrierItemQuery
{
    }

public class FindAllBillEnergyCarrierItemResponse
    {
        public Result<List<BillEnergyCarrierItemViewModel>> BillEnergyCarrierItem { get; set; }
    }

public class FindAllPagingBillEnergyCarrierItemQuery
{
        public string search { get; set; }
    }

public class FindAllPagingBillEnergyCarrierItemResponse
    {
        public Result<List<BillEnergyCarrierItemViewModel>> BillEnergyCarrierItem { get; set; }
        public int Total { get; set; }
    }

public class FindByIdBillEnergyCarrierItemQuery
{
        public long Id { get; set; }
    }

public class FindByIdBillEnergyCarrierItemResponse
    {
        public BillEnergyCarrierItemViewModel BillEnergyCarrierItemResult { get; set; }
    }

    public class BillEnergyCarrierItemService : IBillEnergyCarrierItemService
    {
        private readonly AfaEnergyDashboardPostgreDbContext _db;

        public BillEnergyCarrierItemService(AfaEnergyDashboardPostgreDbContext db)
        {
            _db = db;
        }

        public Task<BillEnergyCarrierItemCreateResponse> BillEnergyCarrierItemCreate(BillEnergyCarrierItemCreateCommand request, CancellationToken cancellationToken = default)
            => new BillEnergyCarrierItemCreateOperation(_db).Handle(request, cancellationToken);

        public Task<BillEnergyCarrierItemDeleteResponse> BillEnergyCarrierItemDelete(BillEnergyCarrierItemDeleteCommand request, CancellationToken cancellationToken = default)
            => new BillEnergyCarrierItemDeleteOperation(_db).Handle(request, cancellationToken);

        public Task<FindAllPagingBillEnergyCarrierItemResponse> FindAllPagingBillEnergyCarrierItem(FindAllPagingBillEnergyCarrierItemQuery request, CancellationToken cancellationToken = default)
            => new FindAllPagingBillEnergyCarrierItemOperation(_db).Handle(request, cancellationToken);

        public Task<FindAllBillEnergyCarrierItemResponse> FindAllBillEnergyCarrierItem(FindAllBillEnergyCarrierItemQuery request, CancellationToken cancellationToken = default)
            => new FindAllBillEnergyCarrierItemOperation(_db).Handle(request, cancellationToken);

        public Task<FindByIdBillEnergyCarrierItemResponse> FindByIdBillEnergyCarrierItem(FindByIdBillEnergyCarrierItemQuery request, CancellationToken cancellationToken = default)
            => new FindByIdBillEnergyCarrierItemOperation(_db).Handle(request, cancellationToken);

        private sealed class BillEnergyCarrierItemCreateOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public BillEnergyCarrierItemCreateOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<BillEnergyCarrierItemCreateResponse> Handle(BillEnergyCarrierItemCreateCommand request, CancellationToken cancellationToken)
                {
                    Result<BillEnergyCarrierItemViewModel> resultModel =
                        new Result<BillEnergyCarrierItemViewModel>();

                    if (request.Items == null || !request.Items.Any())
                    {
                        resultModel.Status = "error";
                        resultModel.Code = "error";
                        resultModel.Message = "مقداری برای ثبت وجود ندارد";

                        return new BillEnergyCarrierItemCreateResponse
                        {
                            Result = resultModel
                        };
                    }

                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    foreach (var billId in request.Items.Select(x => x.BillId).Distinct())
                    {
                        if (!await CompanyAccessResolver.CanAccessBillAsync(_db, access, billId, cancellationToken))
                        {
                            resultModel.Status = "error";
                            resultModel.Code = "error";
                            resultModel.Message = CompanyAccessResolver.DeniedMessage;
                            return new BillEnergyCarrierItemCreateResponse
                            {
                                Result = resultModel
                            };
                        }
                    }

                    foreach (var itemId in request.Items.Select(x => x.EnergyCarrierItemId).Distinct())
                    {
                        if (!await CompanyAccessResolver.CanAccessItemAsync(_db, access, itemId, cancellationToken))
                        {
                            resultModel.Status = "error";
                            resultModel.Code = "error";
                            resultModel.Message = CompanyAccessResolver.DeniedMessage;
                            return new BillEnergyCarrierItemCreateResponse
                            {
                                Result = resultModel
                            };
                        }
                    }

                    foreach (var item in request.Items)
                    {
                        var value = Math.Round(item.Value, 3, MidpointRounding.AwayFromZero);
                        var existing = await _db.BillEnergyCarrierItems.FirstOrDefaultAsync(x => x.BillId == item.BillId && x.EnergyCarrierItemId == item.EnergyCarrierItemId, cancellationToken);

                        if (existing != null)
                        {
                            existing.Value = value;
                            existing.RegisterDateTime = DateTime.Now;
                        }
                        else
                        {
                            var entity = new Domain.BillEnergyCarrierItem
                            {
                                BillId = item.BillId,
                                EnergyCarrierItemId = item.EnergyCarrierItemId,
                                Value = value,
                                RegisterDateTime = DateTime.Now
                            };

                            await _db.BillEnergyCarrierItems.AddAsync(entity, cancellationToken);
                        }
                    }

                    await _db.SaveChangesAsync(cancellationToken);

                    resultModel.Status = "ok";
                    resultModel.Code = "ok";
                    resultModel.Message = "اطلاعات با موفقیت ثبت / ویرایش گردید";

                    return new BillEnergyCarrierItemCreateResponse
                    {
                        Result = resultModel
                    };
                }

            }

        private sealed class BillEnergyCarrierItemDeleteOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public BillEnergyCarrierItemDeleteOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<BillEnergyCarrierItemDeleteResponse> Handle(BillEnergyCarrierItemDeleteCommand request, CancellationToken cancellationToken)
                {
                    Result<BillEnergyCarrierItemViewModel> resultModel = new Result<BillEnergyCarrierItemViewModel>();
                    var chkBillEnergyCarrierItem = await (from i in _db.BillEnergyCarrierItems where i.Id == request.Id select i).SingleOrDefaultAsync(cancellationToken);
                    _db.BillEnergyCarrierItems.Remove(chkBillEnergyCarrierItem);
                    await _db.SaveChangesAsync(cancellationToken);
                    resultModel.Status = "ok";
                    resultModel.Code = "ok";
                    resultModel.Message = "اطلاعات با موفقیت حذف  گردید";
                    return new BillEnergyCarrierItemDeleteResponse
                    {
                        Result = resultModel
                    };
                }
            }

        private sealed class FindAllPagingBillEnergyCarrierItemOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindAllPagingBillEnergyCarrierItemOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindAllPagingBillEnergyCarrierItemResponse> Handle(FindAllPagingBillEnergyCarrierItemQuery request, CancellationToken cancellationToken)
                {
                    Result<List<BillEnergyCarrierItemViewModel>> model = new Result<List<BillEnergyCarrierItemViewModel>>();
                    if (string.IsNullOrEmpty(request.search))
                        request.search = "";

                    var billEnergyCarrierItem = _db.BillEnergyCarrierItems.Where(x => x.EnergyCarrierItem.Title.Contains(request.search)).OrderByDescending(x => x.RegisterDateTime);
                    var billEnergyCarrierItemList = await billEnergyCarrierItem
                                            .Select(x => new BillEnergyCarrierItemViewModel
                                            {
                                                Id = x.Id,
                                                EnergyCarrierItemId = x.EnergyCarrierItemId,
                                                BillId = x.BillId, 
                                                 Value = x.Value,
                                            }).AsNoTracking().ToListAsync(cancellationToken);

                    model.Body = billEnergyCarrierItemList;

                    return new FindAllPagingBillEnergyCarrierItemResponse
                    {
                        BillEnergyCarrierItem = model,
                        Total = billEnergyCarrierItem.Count()
                    };
                }
            }

        private sealed class FindAllBillEnergyCarrierItemOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindAllBillEnergyCarrierItemOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindAllBillEnergyCarrierItemResponse> Handle(FindAllBillEnergyCarrierItemQuery request, CancellationToken cancellationToken)
                {
                    Result<List<BillEnergyCarrierItemViewModel>> model = new Result<List<BillEnergyCarrierItemViewModel>>();
                    var billEnergyCarrierItem = _db.BillEnergyCarrierItems.OrderByDescending(x => x.RegisterDateTime);
                    var billEnergyCarrierItemList = await billEnergyCarrierItem
                                            .Select(x => new BillEnergyCarrierItemViewModel
                                            {
                                                Id = x.Id,
                                                BillId = x.BillId,
                                                EnergyCarrierItemId = x.EnergyCarrierItemId,
                                                Value = x.Value,
                                            }).AsNoTracking().ToListAsync(cancellationToken);

                    model.Body = billEnergyCarrierItemList;

                    return new FindAllBillEnergyCarrierItemResponse
                    {
                        BillEnergyCarrierItem = model
                    };
                }
            }

        private sealed class FindByIdBillEnergyCarrierItemOperation{
                private readonly AfaEnergyDashboard.Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindByIdBillEnergyCarrierItemOperation(AfaEnergyDashboard.Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindByIdBillEnergyCarrierItemResponse> Handle(FindByIdBillEnergyCarrierItemQuery request, CancellationToken cancellationToken)
                {
                    var model = await _db.BillEnergyCarrierItems.FindAsync(request.Id);
                    return new FindByIdBillEnergyCarrierItemResponse
                    {
                        BillEnergyCarrierItemResult = model.Adapt<BillEnergyCarrierItemViewModel>()
                    };
                }
            }

    }
}
