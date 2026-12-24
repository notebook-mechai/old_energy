using AfaEnergyDashboard.Application.CompanyAccess;
using AfaEnergyDashboard.Application.EnergyCarrierItems.ViewModels;
using AfaEnergyDashboard.Application.Utilities;
using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;
using ClosedXML.Excel;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AfaEnergyDashboard.Application.EnergyCarrierItems
{

public class EnergyCarrierItemsCopyCommand
{
        public long SourceEnsheabId { get; set; }
        public long TargetEnsheabId { get; set; }
        public long EnergyCarrierId { get; set; }
        public string UserId { get; set; }
    }

public class EnergyCarrierItemsCopyResponse
    {
        public Result<EnergyCarrierItemsCopyResultViewModel> Result { get; set; }
    }

public class EnergyCarrierItemsCopyPreviewQuery
{
        public long SourceEnsheabId { get; set; }
        public long TargetEnsheabId { get; set; }
        public long EnergyCarrierId { get; set; }
        public string UserId { get; set; }
    }

public class EnergyCarrierItemsCopyPreviewResponse
    {
        public Result<EnergyCarrierItemsCopyPreviewViewModel> Result { get; set; }
    }

public class EnergyCarrierItemsCreateCommand
{
        public EnergyCarrierItemsViewModel Model { get; set; }
        public string UserId { get; set; }
    }

public class EnergyCarrierItemsCreateResponse
    {
        public Result<EnergyCarrierItemsViewModel> Result { get; set; }
    }

public class EnergyCarrierItemsDeleteCommand
{
        public long Id { get; set; }
        public bool Preview { get; set; }
        public bool DeleteRelatedValues { get; set; }
        public string UserId { get; set; }
    }

public class EnergyCarrierItemsDeleteResponse
    {
        public Result<EnergyCarrierItemsViewModel> Result { get; set; }
    }

public class EnergyCarrierItemsImportFromExcelCommand
{
        public string Subscription { get; set; }
        public IFormFile File { get; set; }
        public string UserId { get; set; }
    }

public class EnergyCarrierItemsImportFromExcelResponse
    {
        public Result<EnergyCarrierItemsImportResultViewModel> Result { get; set; }
    }

public class EnergyCarrierItemsUpdateOrderCommand
{
        public long Id { get; set; }
        public int? DisplayOrder { get; set; }
        public string Move { get; set; }
        public string UserId { get; set; }
    }

public class EnergyCarrierItemsUpdateOrderResponse
    {
        public Result<bool> Result { get; set; }
    }

public class FindAllEnergyCarrierItemsQuery
{
        public string UserId { get; set; }
    }

public class FindAllEnergyCarrierItemsResponse
    {
        public Result<List<EnergyCarrierItemsViewModel>> EnergyCarrierItems { get; set; }
    }

public class FindAllByEnsheabIdEnergyCarrierItemsQuery
{
        public long? EnsheabId { get; set; }
        public long? energyCarrierId { get; set; }
        public long? billId { get; set; }
        public string UserId { get; set; }
    }

public class FindAllByEnsheabIdEnergyCarrierItemsResponse
    {
        public Result<List<EnergyCarrierItemsViewModel>> EnergyCarrierItems { get; set; }
    }

public class FindAllByEnsheabsQuery
{
        public long[] ensheabIds { get; set; }
        public long companyId { get; set; }
        public string UserId { get; set; }
    }

public class FindAllByEnsheabsResponse
    {
        public Result<List<EnergyCarrierItemsViewModel>> EnergyCarrierItems { get; set; }
    }

public class FindAllByTypeEnergyCarrierItemsQuery
{
        public string type { get; set; }
        public string UserId { get; set; }
    }

public class FindAllByTypeEnergyCarrierItemsResponse
    {
        public Result<List<EnergyCarrierItemsViewModel>> EnergyCarrierItems { get; set; }
    }

public class FindAllPagingEnergyCarrierItemsQuery
{
        public string search { get; set; }
        public string UserId { get; set; }
    }

public class FindAllPagingEnergyCarrierItemsResponse
    {
        public Result<List<EnergyCarrierItemsViewModel>> EnergyCarrierItems { get; set; }
        public int Total { get; set; }
    }

public class FindByIdEnergyCarrierItemsQuery
{
        public long Id { get; set; }
        public string UserId { get; set; }
    }

public class FindByIdEnergyCarrierItemsResponse
    {
        public EnergyCarrierItemsViewModel EnergyCarrierItemsResult { get; set; }
    }

    public class EnergyCarrierItemsService : IEnergyCarrierItemsService
    {
        private readonly AfaEnergyDashboardPostgreDbContext _db;

        public EnergyCarrierItemsService(AfaEnergyDashboardPostgreDbContext db)
        {
            _db = db;
        }

        public Task<EnergyCarrierItemsCopyResponse> EnergyCarrierItemsCopy(EnergyCarrierItemsCopyCommand request, CancellationToken cancellationToken = default)
            => new EnergyCarrierItemsCopyOperation(_db).Handle(request, cancellationToken);

        public Task<EnergyCarrierItemsCopyPreviewResponse> EnergyCarrierItemsCopyPreview(EnergyCarrierItemsCopyPreviewQuery request, CancellationToken cancellationToken = default)
            => new EnergyCarrierItemsCopyPreviewOperation(_db).Handle(request, cancellationToken);

        public Task<EnergyCarrierItemsCreateResponse> EnergyCarrierItemsCreate(EnergyCarrierItemsCreateCommand request, CancellationToken cancellationToken = default)
            => new EnergyCarrierItemsCreateOperation(_db).Handle(request, cancellationToken);

        public Task<EnergyCarrierItemsDeleteResponse> EnergyCarrierItemsDelete(EnergyCarrierItemsDeleteCommand request, CancellationToken cancellationToken = default)
            => new EnergyCarrierItemsDeleteOperation(_db).Handle(request, cancellationToken);

        public Task<EnergyCarrierItemsImportFromExcelResponse> EnergyCarrierItemsImportFromExcel(EnergyCarrierItemsImportFromExcelCommand request, CancellationToken cancellationToken = default)
            => new EnergyCarrierItemsImportFromExcelOperation(_db).Handle(request, cancellationToken);

        public Task<EnergyCarrierItemsUpdateOrderResponse> EnergyCarrierItemsUpdateOrder(EnergyCarrierItemsUpdateOrderCommand request, CancellationToken cancellationToken = default)
            => new EnergyCarrierItemsUpdateOrderOperation(_db).Handle(request, cancellationToken);

        public Task<FindAllByEnsheabIdEnergyCarrierItemsResponse> FindAllByEnsheabIdEnergyCarrierItems(FindAllByEnsheabIdEnergyCarrierItemsQuery request, CancellationToken cancellationToken = default)
            => new FindAllByEnsheabIdEnergyCarrierItemsOperation(_db).Handle(request, cancellationToken);

        public Task<FindAllByEnsheabsResponse> FindAllByEnsheabs(FindAllByEnsheabsQuery request, CancellationToken cancellationToken = default)
            => new FindAllByEnsheabsOperation(_db).Handle(request, cancellationToken);

        public Task<FindAllByTypeEnergyCarrierItemsResponse> FindAllByTypeEnergyCarrierItems(FindAllByTypeEnergyCarrierItemsQuery request, CancellationToken cancellationToken = default)
            => new FindAllByTypeEnergyCarrierItemsOperation(_db).Handle(request, cancellationToken);

        public Task<FindAllPagingEnergyCarrierItemsResponse> FindAllPagingEnergyCarrierItems(FindAllPagingEnergyCarrierItemsQuery request, CancellationToken cancellationToken = default)
            => new FindAllPagingEnergyCarrierItemsOperation(_db).Handle(request, cancellationToken);

        public Task<FindAllEnergyCarrierItemsResponse> FindAllEnergyCarrierItems(FindAllEnergyCarrierItemsQuery request, CancellationToken cancellationToken = default)
            => new FindAllEnergyCarrierItemsOperation(_db).Handle(request, cancellationToken);

        public Task<FindByIdEnergyCarrierItemsResponse> FindByIdEnergyCarrierItems(FindByIdEnergyCarrierItemsQuery request, CancellationToken cancellationToken = default)
            => new FindByIdEnergyCarrierItemsOperation(_db).Handle(request, cancellationToken);

        private sealed class EnergyCarrierItemsCopyOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;

                public EnergyCarrierItemsCopyOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<EnergyCarrierItemsCopyResponse> Handle(EnergyCarrierItemsCopyCommand request, CancellationToken cancellationToken)
                {
                    var result = new Result<EnergyCarrierItemsCopyResultViewModel>();
                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    if (!await CompanyAccessResolver.CanAccessEnsheabAsync(_db, access, request.SourceEnsheabId, cancellationToken)
                        || !await CompanyAccessResolver.CanAccessEnsheabAsync(_db, access, request.TargetEnsheabId, cancellationToken))
                    {
                        result.Code = "error";
                        result.Status = "error";
                        result.Message = CompanyAccessResolver.DeniedMessage;
                        return new EnergyCarrierItemsCopyResponse { Result = result };
                    }

                    EnergyCarrierItemsCopyPlan plan = null;
                    await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
                    try
                    {
                        var scope = await EnergyCarrierItemsCopyPlanner.LoadAsync(
                            _db,
                            request.SourceEnsheabId,
                            request.TargetEnsheabId,
                            request.EnergyCarrierId,
                            cancellationToken);

                        if (!string.IsNullOrEmpty(scope.Error))
                        {
                            result.Code = "error";
                            result.Status = "error";
                            result.Message = scope.Error;
                            await transaction.RollbackAsync(cancellationToken);
                            return new EnergyCarrierItemsCopyResponse { Result = result };
                        }

                        plan = EnergyCarrierItemsCopyPlanner.Build(scope);
                        var sourceIds = scope.SourceItems.Select(x => x.Id).ToList();
                        var sourceFormulas = await _db.EnergyCarrierItemFormulas
                            .AsNoTracking()
                            .Where(x => sourceIds.Contains(x.EnergyCarrierItemId))
                            .ToListAsync(cancellationToken);

                        var trackedTargetIds = plan.Updates.Select(x => x.Target.Id)
                            .Concat(plan.Deletes.Select(x => x.Id))
                            .Distinct()
                            .ToList();
                        var trackedTargets = trackedTargetIds.Count == 0
                            ? new Dictionary<long, Domain.EnergyCarrierItems>()
                            : await _db.EnergyCarrierItems
                                .Where(x => x.EnsheabId == request.TargetEnsheabId && trackedTargetIds.Contains(x.Id))
                                .ToDictionaryAsync(x => x.Id, cancellationToken);

                        if (trackedTargets.Count != trackedTargetIds.Count)
                        {
                            result.Code = "error";
                            result.Status = "error";
                            result.Message = "آیتم‌های انشعاب مقصد تغییر کرده‌اند. دوباره تلاش کنید";
                            await transaction.RollbackAsync(cancellationToken);
                            return new EnergyCarrierItemsCopyResponse { Result = result };
                        }

                        var updatedItemIds = plan.Updates.Select(x => x.Target.Id).ToList();
                        if (updatedItemIds.Count > 0)
                        {
                            var formulasToReplace = await _db.EnergyCarrierItemFormulas
                                .Where(x => updatedItemIds.Contains(x.EnergyCarrierItemId))
                                .ToListAsync(cancellationToken);
                            if (formulasToReplace.Count > 0)
                                _db.EnergyCarrierItemFormulas.RemoveRange(formulasToReplace);
                        }

                        foreach (var (source, target) in plan.Updates)
                        {
                            var tracked = trackedTargets[target.Id];
                            tracked.Title = source.Title;
                            tracked.Code = source.Code;
                            tracked.Type = source.Type;
                            tracked.Formula = EnergyCarrierItemsCopyPlanner.IsFormula(source.Type) ? source.Formula : null;
                            tracked.UnitId = source.UnitId;
                            tracked.DisplayOrder = source.DisplayOrder;
                        }

                        if (plan.Deletes.Count > 0)
                            _db.EnergyCarrierItems.RemoveRange(plan.Deletes.Select(x => trackedTargets[x.Id]));

                        var createdItems = new List<Domain.EnergyCarrierItems>();
                        foreach (var source in plan.Creates)
                        {
                            var created = new Domain.EnergyCarrierItems
                            {
                                EnsheabId = request.TargetEnsheabId,
                                Title = source.Title,
                                Code = source.Code,
                                Type = source.Type,
                                Formula = EnergyCarrierItemsCopyPlanner.IsFormula(source.Type) ? source.Formula : null,
                                UnitId = source.UnitId,
                                DisplayOrder = source.DisplayOrder
                            };
                            createdItems.Add(created);
                            _db.EnergyCarrierItems.Add(created);
                        }

                        await _db.SaveChangesAsync(cancellationToken);

                        var formulaCopies = new List<Domain.EnergyCarrierItemFormula>();
                        foreach (var (source, target) in plan.Updates)
                        {
                            if (!EnergyCarrierItemsCopyPlanner.IsFormula(source.Type))
                                continue;

                            formulaCopies.AddRange(CopyFormulas(source.Id, target.Id, sourceFormulas));
                        }

                        for (var i = 0; i < plan.Creates.Count; i++)
                        {
                            var source = plan.Creates[i];
                            if (!EnergyCarrierItemsCopyPlanner.IsFormula(source.Type))
                                continue;

                            formulaCopies.AddRange(CopyFormulas(source.Id, createdItems[i].Id, sourceFormulas));
                        }

                        if (formulaCopies.Count > 0)
                        {
                            await _db.EnergyCarrierItemFormulas.AddRangeAsync(formulaCopies, cancellationToken);
                            await _db.SaveChangesAsync(cancellationToken);
                        }

                        await FormulaCalculator.RecalculateBillsForEnsheabAsync(_db, request.TargetEnsheabId, cancellationToken);
                        await transaction.CommitAsync(cancellationToken);
                    }
                    catch
                    {
                        await transaction.RollbackAsync(cancellationToken);
                        throw;
                    }

                    var keptItems = plan.Kept.Select(EnergyCarrierItemsCopyPlanner.ToViewModel).ToList();
                    result.Code = "ok";
                    result.Status = "ok";
                    result.Message = BuildMessage(plan.Updates.Count, plan.Creates.Count, plan.Deletes.Count, keptItems);
                    result.Body = new EnergyCarrierItemsCopyResultViewModel
                    {
                        UpdatedCount = plan.Updates.Count,
                        CreatedCount = plan.Creates.Count,
                        DeletedCount = plan.Deletes.Count,
                        KeptItems = keptItems
                    };

                    return new EnergyCarrierItemsCopyResponse { Result = result };
                }

                private static IEnumerable<Domain.EnergyCarrierItemFormula> CopyFormulas(
                    long sourceItemId,
                    long targetItemId,
                    IEnumerable<Domain.EnergyCarrierItemFormula> sourceFormulas)
                {
                    return sourceFormulas
                        .Where(x => x.EnergyCarrierItemId == sourceItemId)
                        .Select(x => new Domain.EnergyCarrierItemFormula
                        {
                            EnergyCarrierItemId = targetItemId,
                            Formula = x.Formula,
                            EffectiveFromDate = x.EffectiveFromDate,
                            EffectiveToDate = x.EffectiveToDate,
                            RegisterDateTime = x.RegisterDateTime
                        });
                }

                private static string BuildMessage(
                    int updatedCount,
                    int createdCount,
                    int deletedCount,
                    IReadOnlyList<EnergyCarrierItemsCopyItemViewModel> keptItems)
                {
                    var message = $"کپی انجام شد. {updatedCount} آیتم به‌روز و {createdCount} آیتم جدید شد";
                    if (deletedCount > 0)
                        message += $" و {deletedCount} آیتم حذف شد";

                    if (keptItems.Count == 0)
                        return message;

                    var keptTitles = string.Join("، ", keptItems.Select(x => string.IsNullOrWhiteSpace(x.Title) ? x.Code : x.Title));
                    return message + ". این آیتم‌ها به‌خاطر مقدار ثبت‌شده باقی ماندند: " + keptTitles;
                }
            }

        private sealed class EnergyCarrierItemsCopyPreviewOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;

                public EnergyCarrierItemsCopyPreviewOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<EnergyCarrierItemsCopyPreviewResponse> Handle(EnergyCarrierItemsCopyPreviewQuery request, CancellationToken cancellationToken)
                {
                    var result = new Result<EnergyCarrierItemsCopyPreviewViewModel>();
                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    if (!await CompanyAccessResolver.CanAccessEnsheabAsync(_db, access, request.SourceEnsheabId, cancellationToken)
                        || !await CompanyAccessResolver.CanAccessEnsheabAsync(_db, access, request.TargetEnsheabId, cancellationToken))
                    {
                        result.Code = "error";
                        result.Status = "error";
                        result.Message = CompanyAccessResolver.DeniedMessage;
                        return new EnergyCarrierItemsCopyPreviewResponse { Result = result };
                    }

                    var scope = await EnergyCarrierItemsCopyPlanner.LoadAsync(
                        _db,
                        request.SourceEnsheabId,
                        request.TargetEnsheabId,
                        request.EnergyCarrierId,
                        cancellationToken);

                    if (!string.IsNullOrEmpty(scope.Error))
                    {
                        result.Code = "error";
                        result.Status = "error";
                        result.Message = scope.Error;
                        return new EnergyCarrierItemsCopyPreviewResponse { Result = result };
                    }

                    var plan = EnergyCarrierItemsCopyPlanner.Build(scope);
                    result.Code = "ok";
                    result.Status = "ok";
                    result.Body = new EnergyCarrierItemsCopyPreviewViewModel
                    {
                        SourceHasItems = true,
                        SourceItemCount = scope.SourceItems.Count,
                        TargetHasItems = scope.TargetItems.Count > 0,
                        TargetItemCount = scope.TargetItems.Count,
                        TargetHasBillValues = scope.TargetItemIdsWithValues.Count > 0,
                        KeptBecauseOfValues = plan.Kept.Select(EnergyCarrierItemsCopyPlanner.ToViewModel).ToList(),
                        FixedToFormula = plan.FixedToFormula
                    };

                    return new EnergyCarrierItemsCopyPreviewResponse { Result = result };
                }
            }

        private sealed class EnergyCarrierItemsCreateOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public EnergyCarrierItemsCreateOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<EnergyCarrierItemsCreateResponse> Handle(EnergyCarrierItemsCreateCommand request, CancellationToken cancellationToken)
                {
                    Result<EnergyCarrierItemsViewModel> resultModel = new Result<EnergyCarrierItemsViewModel>();
                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    if (!await CompanyAccessResolver.CanAccessEnsheabAsync(_db, access, request.Model.EnsheabId, cancellationToken)
                        || (request.Model.Id > 0 && !await CompanyAccessResolver.CanAccessItemAsync(_db, access, request.Model.Id, cancellationToken)))
                    {
                        resultModel.Status = "error";
                        resultModel.Code = "error";
                        resultModel.Message = CompanyAccessResolver.DeniedMessage;
                        return new EnergyCarrierItemsCreateResponse
                        {
                            Result = resultModel
                        };
                    }
                    if (request.Model.Id > 0)
                    {
                        var energyCarrierItemsModel = await (from i in _db.EnergyCarrierItems where i.Id == request.Model.Id select i).SingleOrDefaultAsync(cancellationToken);
                        if (energyCarrierItemsModel == null)
                        {
                            resultModel.Status = "error";
                            resultModel.Message = "آیتم مورد نظر یافت نشد";
                            return new EnergyCarrierItemsCreateResponse
                            {
                                Result = resultModel
                            };
                        }
                        var duplicateCodeOnEdit = await _db.EnergyCarrierItems.AnyAsync(
                            i => i.EnsheabId == request.Model.EnsheabId
                                 && i.Code == request.Model.Code
                                 && i.Id != request.Model.Id,
                            cancellationToken);
                        if (duplicateCodeOnEdit)
                        {
                            resultModel.Status = "duplicate";
                            resultModel.Message = "کد آیتم برای این تعرفه تکراری می باشد";
                            return new EnergyCarrierItemsCreateResponse
                            {
                                Result = resultModel
                            };
                        }

                        var isFormulaItem = request.Model.Type == "فرمول";
                        if (isFormulaItem && !string.IsNullOrWhiteSpace(request.Model.Formula))
                        {
                            var peerCodes = await GetEnsheabItemCodesAsync(
                                request.Model.EnsheabId,
                                cancellationToken);
                            var normalizedFormula = FormulaExpressionHelper.Normalize(request.Model.Formula);
                            if (!FormulaExpressionHelper.TryValidate(normalizedFormula, peerCodes, out var formulaError))
                            {
                                resultModel.Status = "error";
                                resultModel.Code = "error";
                                resultModel.Message = formulaError;
                                return new EnergyCarrierItemsCreateResponse
                                {
                                    Result = resultModel
                                };
                            }

                            request.Model.Formula = normalizedFormula;
                        }

                        energyCarrierItemsModel.Title = request.Model.Title;
                        energyCarrierItemsModel.EnsheabId = request.Model.EnsheabId;
                        energyCarrierItemsModel.Code = request.Model.Code;
                        energyCarrierItemsModel.Type = request.Model.Type;
                        energyCarrierItemsModel.Formula = request.Model.Formula;
                        energyCarrierItemsModel.UnitId = request.Model.UnitId;
                        if (request.Model.DisplayOrder > 0)
                            energyCarrierItemsModel.DisplayOrder = request.Model.DisplayOrder;

                        var shouldRecalculate = false;
                        if (isFormulaItem && !string.IsNullOrWhiteSpace(request.Model.Formula))
                        {
                            var effectiveDate = request.Model.FormulaEffectiveDate?.Date ?? DateTime.Today;
                            shouldRecalculate = await UpsertFormulaHistoryAsync(
                                energyCarrierItemsModel.Id,
                                request.Model.Formula,
                                effectiveDate,
                                cancellationToken);
                        }

                        _db.Entry(energyCarrierItemsModel).State = EntityState.Modified;
                        await _db.SaveChangesAsync(cancellationToken);

                        if (shouldRecalculate)
                        {
                            await FormulaCalculator.RecalculateBillsForEnsheabAsync(_db, energyCarrierItemsModel.EnsheabId, cancellationToken);
                        }

                        resultModel.Status = "edit";
                        resultModel.Code = "ok";
                        resultModel.Message = "اطلاعات با موفقیت ویرایش گردید";
                        return new EnergyCarrierItemsCreateResponse
                        {
                            Result = resultModel
                        };
                    }
                    else
                    {
                        var duplicateCode = await _db.EnergyCarrierItems.AnyAsync(
                            i => i.EnsheabId == request.Model.EnsheabId && i.Code == request.Model.Code,
                            cancellationToken);
                        if (duplicateCode)
                        {
                            resultModel.Status = "duplicate";
                            resultModel.Message = "کد آیتم برای این تعرفه تکراری می باشد";
                            return new EnergyCarrierItemsCreateResponse
                            {
                                Result = resultModel
                            };
                        }
                        var chkEnergyCarrierItems = (from i in _db.EnergyCarrierItems where i.Title == request.Model.Title && i.EnsheabId == request.Model.EnsheabId select i);
                        if (chkEnergyCarrierItems.Any())
                        {
                            resultModel.Status = "duplicate";
                            resultModel.Message = "اطلاعات تکراری می باشد";
                            return new EnergyCarrierItemsCreateResponse
                            {
                                Result = resultModel
                            };
                        }
                        var maxOrder = await _db.EnergyCarrierItems
                            .Where(i => i.EnsheabId == request.Model.EnsheabId)
                            .MaxAsync(i => (int?)i.DisplayOrder, cancellationToken) ?? 0;

                        if (request.Model.Type == "فرمول" && !string.IsNullOrWhiteSpace(request.Model.Formula))
                        {
                            var peerCodes = await GetEnsheabItemCodesAsync(
                                request.Model.EnsheabId,
                                cancellationToken);
                            var normalizedFormula = FormulaExpressionHelper.Normalize(request.Model.Formula);
                            if (!FormulaExpressionHelper.TryValidate(normalizedFormula, peerCodes, out var formulaError))
                            {
                                resultModel.Status = "error";
                                resultModel.Code = "error";
                                resultModel.Message = formulaError;
                                return new EnergyCarrierItemsCreateResponse
                                {
                                    Result = resultModel
                                };
                            }

                            request.Model.Formula = normalizedFormula;
                        }

                        var energyCarrierItems = request.Model.Adapt<Domain.EnergyCarrierItems>();
                        energyCarrierItems.DisplayOrder = request.Model.DisplayOrder > 0
                            ? request.Model.DisplayOrder
                            : maxOrder + 1;
                        _db.EnergyCarrierItems.Add(energyCarrierItems);
                        await _db.SaveChangesAsync(cancellationToken);

                        if (request.Model.Type == "فرمول" && !string.IsNullOrWhiteSpace(request.Model.Formula))
                        {
                            var effectiveDate = request.Model.FormulaEffectiveDate?.Date ?? DateTime.Today;
                            await UpsertFormulaHistoryAsync(energyCarrierItems.Id, request.Model.Formula, effectiveDate, cancellationToken);
                            await _db.SaveChangesAsync(cancellationToken);
                        }

                        resultModel.Body = request.Model;
                        resultModel.Status = "insert";
                        resultModel.Code = "ok";
                        resultModel.Message = "اطلاعات با موفقیت ثبت گردید";
                        return new EnergyCarrierItemsCreateResponse
                        {
                            Result = resultModel
                        };
                    }
                }

                private async Task<bool> UpsertFormulaHistoryAsync(
                    long itemId,
                    string formula,
                    DateTime effectiveFromDate,
                    CancellationToken cancellationToken)
                {
                    var history = await _db.EnergyCarrierItemFormulas
                        .Where(x => x.EnergyCarrierItemId == itemId)
                        .ToListAsync(cancellationToken);

                    var activeFormula = history
                        .Where(x => x.EffectiveToDate == null)
                        .OrderByDescending(x => x.EffectiveFromDate)
                        .ThenByDescending(x => x.Id)
                        .FirstOrDefault();

                    if (activeFormula == null)
                    {
                        await _db.EnergyCarrierItemFormulas.AddAsync(new Domain.EnergyCarrierItemFormula
                        {
                            EnergyCarrierItemId = itemId,
                            Formula = formula,
                            EffectiveFromDate = effectiveFromDate,
                            RegisterDateTime = DateTime.Now
                        }, cancellationToken);
                        return true;
                    }

                    var sameStart = activeFormula.EffectiveFromDate.Date == effectiveFromDate.Date;
                    var sameFormula = string.Equals(activeFormula.Formula, formula, StringComparison.Ordinal);
                    if (sameStart && sameFormula)
                        return SupersedeOverlappingFormulas(history, activeFormula, effectiveFromDate);

                    if (sameStart)
                    {
                        activeFormula.Formula = formula;
                        SupersedeOverlappingFormulas(history, activeFormula, effectiveFromDate);
                        return true;
                    }

                    SupersedeOverlappingFormulas(history, null, effectiveFromDate);
                    await _db.EnergyCarrierItemFormulas.AddAsync(new Domain.EnergyCarrierItemFormula
                    {
                        EnergyCarrierItemId = itemId,
                        Formula = formula,
                        EffectiveFromDate = effectiveFromDate,
                        RegisterDateTime = DateTime.Now
                    }, cancellationToken);

                    return true;
                }

                private bool SupersedeOverlappingFormulas(
                    List<Domain.EnergyCarrierItemFormula> history,
                    Domain.EnergyCarrierItemFormula keep,
                    DateTime effectiveFromDate)
                {
                    var changed = false;
                    foreach (var existing in history)
                    {
                        if (keep != null && existing.Id == keep.Id)
                            continue;

                        if (existing.EffectiveFromDate.Date >= effectiveFromDate.Date)
                        {
                            _db.EnergyCarrierItemFormulas.Remove(existing);
                            changed = true;
                            continue;
                        }

                        if (existing.EffectiveToDate == null || existing.EffectiveToDate.Value.Date >= effectiveFromDate.Date)
                        {
                            existing.EffectiveToDate = effectiveFromDate.AddDays(-1);
                            changed = true;
                        }
                    }

                    return changed;
                }

                private async Task<List<string>> GetEnsheabItemCodesAsync(
                    long? ensheabId,
                    CancellationToken cancellationToken)
                {
                    if (!ensheabId.HasValue)
                        return new List<string>();

                    return await _db.EnergyCarrierItems
                        .AsNoTracking()
                        .Where(i => i.EnsheabId == ensheabId)
                        .Select(i => i.Code)
                        .Where(c => c != null && c != string.Empty)
                        .ToListAsync(cancellationToken);
                }

            }

        private sealed class EnergyCarrierItemsDeleteOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public EnergyCarrierItemsDeleteOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<EnergyCarrierItemsDeleteResponse> Handle(EnergyCarrierItemsDeleteCommand request, CancellationToken cancellationToken)
                {
                    Result<EnergyCarrierItemsViewModel> resultModel = new Result<EnergyCarrierItemsViewModel>();
                    var item = await _db.EnergyCarrierItems.SingleOrDefaultAsync(i => i.Id == request.Id, cancellationToken);
                    if (item == null)
                    {
                        resultModel.Status = "error";
                        resultModel.Code = "error";
                        resultModel.Message = "آیتم مورد نظر یافت نشد";
                        return new EnergyCarrierItemsDeleteResponse
                        {
                            Result = resultModel
                        };
                    }

                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    if (!await CompanyAccessResolver.CanAccessItemAsync(_db, access, item.Id, cancellationToken))
                    {
                        resultModel.Status = "error";
                        resultModel.Code = "error";
                        resultModel.Message = CompanyAccessResolver.DeniedMessage;
                        return new EnergyCarrierItemsDeleteResponse
                        {
                            Result = resultModel
                        };
                    }

                    var values = await _db.BillEnergyCarrierItems
                        .Where(x => x.EnergyCarrierItemId == request.Id)
                        .ToListAsync(cancellationToken);

                    if (values.Count > 0 && (request.Preview || !request.DeleteRelatedValues))
                    {
                        resultModel.Status = "hasValues";
                        resultModel.Code = "hasValues";
                        resultModel.Message = values.Count == 1
                            ? "این آیتم دارای مقدار ثبت‌شده است. با تأیید، ابتدا مقدار از جدول مربوطه حذف می‌شود و سپس خود آیتم حذف می‌گردد."
                            : $"این آیتم دارای {values.Count} مقدار ثبت‌شده است. با تأیید، ابتدا مقادیر از جدول مربوطه حذف می‌شوند و سپس خود آیتم حذف می‌گردد.";
                        return new EnergyCarrierItemsDeleteResponse
                        {
                            Result = resultModel
                        };
                    }

                    if (request.Preview)
                    {
                        resultModel.Status = "ok";
                        resultModel.Code = "ok";
                        resultModel.Message = "آیتم قابل حذف است";
                        return new EnergyCarrierItemsDeleteResponse
                        {
                            Result = resultModel
                        };
                    }

                    await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
                    try
                    {
                        if (values.Count > 0)
                        {
                            _db.BillEnergyCarrierItems.RemoveRange(values);
                            await _db.SaveChangesAsync(cancellationToken);
                        }

                        _db.EnergyCarrierItems.Remove(item);
                        await _db.SaveChangesAsync(cancellationToken);
                        await transaction.CommitAsync(cancellationToken);
                    }
                    catch
                    {
                        await transaction.RollbackAsync(cancellationToken);
                        throw;
                    }

                    resultModel.Status = "ok";
                    resultModel.Code = "ok";
                    resultModel.Message = values.Count > 0
                        ? "مقدار ثبت‌شده و آیتم با موفقیت حذف شد"
                        : "اطلاعات با موفقیت حذف گردید";
                    return new EnergyCarrierItemsDeleteResponse
                    {
                        Result = resultModel
                    };
                }
            }

        private sealed class EnergyCarrierItemsImportFromExcelOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;

                public EnergyCarrierItemsImportFromExcelOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<EnergyCarrierItemsImportFromExcelResponse> Handle(EnergyCarrierItemsImportFromExcelCommand request, CancellationToken cancellationToken)
                {
                    var resultModel = new Result<EnergyCarrierItemsImportResultViewModel>
                    {
                        Body = new EnergyCarrierItemsImportResultViewModel()
                    };

                    if (string.IsNullOrWhiteSpace(request.Subscription))
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = "شماره اشتراک وارد نشده است";
                        return new EnergyCarrierItemsImportFromExcelResponse { Result = resultModel };
                    }

                    if (request.File == null || request.File.Length == 0)
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = "فایل اکسل انتخاب نشده است";
                        return new EnergyCarrierItemsImportFromExcelResponse { Result = resultModel };
                    }

                    var extension = Path.GetExtension(request.File.FileName)?.ToLowerInvariant();
                    if (extension != ".xlsx" && extension != ".xls")
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = "فرمت فایل معتبر نیست. فقط فایل‌های xlsx و xls مجاز هستند";
                        return new EnergyCarrierItemsImportFromExcelResponse { Result = resultModel };
                    }

                    var subscription = request.Subscription.Trim();
                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    var ensheab = await _db.Ensheabs
                        .AsNoTracking()
                        .WhereAllowed(access)
                        .FirstOrDefaultAsync(x => x.Subscription == subscription, cancellationToken);

                    if (ensheab == null)
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = $"انشعابی با شماره اشتراک «{subscription}» یافت نشد";
                        return new EnergyCarrierItemsImportFromExcelResponse { Result = resultModel };
                    }

                    var duplicateSubscriptionCount = await _db.Ensheabs
                        .WhereAllowed(access)
                        .CountAsync(x => x.Subscription == subscription, cancellationToken);
                    if (duplicateSubscriptionCount > 1)
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = $"بیش از یک انشعاب با شماره اشتراک «{subscription}» یافت شد";
                        return new EnergyCarrierItemsImportFromExcelResponse { Result = resultModel };
                    }

                    resultModel.Body.EnsheabTitle = ensheab.Title;

                    using var stream = new MemoryStream();
                    await request.File.CopyToAsync(stream, cancellationToken);
                    stream.Position = 0;

                    using var workbook = new XLWorkbook(stream);
                    var worksheet = workbook.Worksheets.FirstOrDefault();
                    if (worksheet == null)
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = "فایل اکسل خالی است";
                        return new EnergyCarrierItemsImportFromExcelResponse { Result = resultModel };
                    }

                    var usedRange = worksheet.RangeUsed();
                    if (usedRange == null || usedRange.RowCount() <= 1)
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = "هیچ ردیفی برای بارگذاری یافت نشد";
                        return new EnergyCarrierItemsImportFromExcelResponse { Result = resultModel };
                    }

                    var firstRow = usedRange.FirstRow().RowNumber();
                    var lastRow = usedRange.LastRow().RowNumber();
                    var parsedRows = new List<ParsedExcelRow>();

                    for (var rowNumber = firstRow + 1; rowNumber <= lastRow; rowNumber++)
                    {
                        var title = GetCellValue(worksheet, rowNumber, 1);
                        var typeOrFormula = GetCellValue(worksheet, rowNumber, 2);

                        if (IsEmptyRow(title, typeOrFormula))
                            continue;

                        if (string.IsNullOrWhiteSpace(title))
                        {
                            resultModel.Body.Errors.Add($"ردیف {rowNumber}: عنوان آیتم وارد نشده است");
                            resultModel.Body.FailedCount++;
                            continue;
                        }

                        parsedRows.Add(new ParsedExcelRow
                        {
                            RowNumber = rowNumber,
                            Title = title.Trim(),
                            TypeOrFormula = typeOrFormula?.Trim() ?? string.Empty
                        });
                    }

                    if (parsedRows.Count == 0)
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = "هیچ ردیف معتبری برای بارگذاری یافت نشد";
                        return new EnergyCarrierItemsImportFromExcelResponse { Result = resultModel };
                    }

                    var duplicateTitles = parsedRows
                        .GroupBy(x => x.Title, StringComparer.OrdinalIgnoreCase)
                        .Where(g => g.Count() > 1)
                        .Select(g => g.Key)
                        .ToList();

                    if (duplicateTitles.Any())
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = $"عنوان‌های تکراری در فایل اکسل یافت شد: {string.Join("، ", duplicateTitles)}";
                        return new EnergyCarrierItemsImportFromExcelResponse { Result = resultModel };
                    }

                    var titleToCode = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    for (var index = 0; index < parsedRows.Count; index++)
                    {
                        titleToCode[parsedRows[index].Title] = $"c{index + 1}";
                    }

                    var existingTitles = await _db.EnergyCarrierItems
                        .AsNoTracking()
                        .Where(x => x.EnsheabId == ensheab.Id)
                        .Select(x => x.Title)
                        .ToListAsync(cancellationToken);

                    var itemsToAdd = new List<Domain.EnergyCarrierItems>();
                    var formulasToAdd = new List<(Domain.EnergyCarrierItems Item, string Formula)>();

                    foreach (var row in parsedRows)
                    {
                        if (existingTitles.Any(x => string.Equals(x, row.Title, StringComparison.OrdinalIgnoreCase)))
                        {
                            resultModel.Body.Errors.Add($"ردیف {row.RowNumber}: آیتم «{row.Title}» قبلاً برای این انشعاب ثبت شده است");
                            resultModel.Body.FailedCount++;
                            continue;
                        }

                        var code = titleToCode[row.Title];
                        var isFixed = IsFixedType(row.TypeOrFormula);
                        string formulaCode = null;

                        if (!isFixed)
                        {
                            if (IsFormulaTypeKeywordOnly(row.TypeOrFormula))
                            {
                                resultModel.Body.Errors.Add($"ردیف {row.RowNumber}: فرمول آیتم «{row.Title}» وارد نشده است");
                                resultModel.Body.FailedCount++;
                                continue;
                            }

                            formulaCode = ConvertFormulaToCodes(row.TypeOrFormula, titleToCode, out var conversionError);
                            if (!string.IsNullOrWhiteSpace(conversionError))
                            {
                                resultModel.Body.Errors.Add($"ردیف {row.RowNumber}: {conversionError}");
                                resultModel.Body.FailedCount++;
                                continue;
                            }
                        }

                        var item = new Domain.EnergyCarrierItems
                        {
                            EnsheabId = ensheab.Id,
                            Title = row.Title,
                            Code = code,
                            Type = isFixed ? "ثابت" : "فرمول",
                            Formula = isFixed ? null : formulaCode
                        };

                        itemsToAdd.Add(item);
                        if (!isFixed)
                            formulasToAdd.Add((item, formulaCode));

                        resultModel.Body.SuccessCount++;
                    }

                    if (itemsToAdd.Count == 0)
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = resultModel.Body.FailedCount > 0
                            ? "هیچ آیتمی برای ثبت یافت نشد"
                            : "هیچ ردیف معتبری برای بارگذاری یافت نشد";
                        return new EnergyCarrierItemsImportFromExcelResponse { Result = resultModel };
                    }

                    await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
                    try
                    {
                        _db.EnergyCarrierItems.AddRange(itemsToAdd);
                        await _db.SaveChangesAsync(cancellationToken);

                        var effectiveDate = DateTime.Today;
                        foreach (var (item, formula) in formulasToAdd)
                        {
                            await _db.EnergyCarrierItemFormulas.AddAsync(new Domain.EnergyCarrierItemFormula
                            {
                                EnergyCarrierItemId = item.Id,
                                Formula = formula,
                                EffectiveFromDate = effectiveDate,
                                RegisterDateTime = DateTime.Now
                            }, cancellationToken);
                        }

                        await _db.SaveChangesAsync(cancellationToken);
                        await transaction.CommitAsync(cancellationToken);
                    }
                    catch
                    {
                        await transaction.RollbackAsync(cancellationToken);
                        throw;
                    }

                    resultModel.Code = resultModel.Body.FailedCount > 0 ? "warning" : "ok";
                    resultModel.Status = resultModel.Body.FailedCount > 0 ? "warning" : "insert";
                    resultModel.Message = resultModel.Body.FailedCount > 0
                        ? $"{resultModel.Body.SuccessCount} آیتم با موفقیت ثبت شد و {resultModel.Body.FailedCount} ردیف دارای خطا بود"
                        : $"{resultModel.Body.SuccessCount} آیتم برای انشعاب «{ensheab.Title}» با موفقیت بارگذاری شد";

                    return new EnergyCarrierItemsImportFromExcelResponse { Result = resultModel };
                }

                private static string GetCellValue(IXLWorksheet worksheet, int row, int column)
                {
                    return worksheet.Cell(row, column).GetFormattedString()?.Trim();
                }

                private static bool IsEmptyRow(params string[] values)
                {
                    return values.All(string.IsNullOrWhiteSpace);
                }

                private static bool IsFixedType(string value)
                {
                    if (string.IsNullOrWhiteSpace(value))
                        return true;

                    return value.Equals("ثابت", StringComparison.OrdinalIgnoreCase)
                           || value.Equals("fixed", StringComparison.OrdinalIgnoreCase)
                           || value.Equals("sabit", StringComparison.OrdinalIgnoreCase);
                }

                private static bool IsFormulaTypeKeywordOnly(string value)
                {
                    return value.Equals("فرمول", StringComparison.OrdinalIgnoreCase)
                           || value.Equals("formula", StringComparison.OrdinalIgnoreCase);
                }

                private static string ConvertFormulaToCodes(
                    string formula,
                    IReadOnlyDictionary<string, string> titleToCode,
                    out string error)
                {
                    error = null;
                    if (string.IsNullOrWhiteSpace(formula))
                    {
                        error = "فرمول خالی است";
                        return null;
                    }

                    var convertedFormula = formula.Trim();
                    var titles = titleToCode.Keys.OrderByDescending(x => x.Length).ToList();
                    var referencedTitles = new List<string>();

                    foreach (var title in titles)
                    {
                        if (!ContainsTitle(convertedFormula, title))
                            continue;

                        referencedTitles.Add(title);
                        convertedFormula = ReplaceTitle(convertedFormula, title, titleToCode[title]);
                    }

                    if (referencedTitles.Count == 0)
                    {
                        error = "هیچ عنوان معتبری در فرمول یافت نشد";
                        return null;
                    }

                    convertedFormula = FormulaExpressionHelper.Normalize(convertedFormula);
                    var itemCodes = titleToCode.Values.ToList();
                    if (!FormulaExpressionHelper.TryValidate(convertedFormula, itemCodes, out var validationError))
                    {
                        error = validationError ?? FormulaExpressionHelper.InvalidFormulaMessage;
                        return null;
                    }

                    return convertedFormula;
                }

                private static bool ContainsTitle(string formula, string title)
                {
                    return formula.IndexOf(title, StringComparison.OrdinalIgnoreCase) >= 0;
                }

                private static string ReplaceTitle(string formula, string title, string code)
                {
                    var result = formula;
                    var startIndex = 0;

                    while (startIndex < result.Length)
                    {
                        var index = result.IndexOf(title, startIndex, StringComparison.OrdinalIgnoreCase);
                        if (index < 0)
                            break;

                        result = result.Remove(index, title.Length).Insert(index, code);
                        startIndex = index + code.Length;
                    }

                    return result;
                }

                private sealed class ParsedExcelRow
                {
                    public int RowNumber { get; set; }
                    public string Title { get; set; }
                    public string TypeOrFormula { get; set; }
                }
            }

        private sealed class EnergyCarrierItemsUpdateOrderOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;

                public EnergyCarrierItemsUpdateOrderOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<EnergyCarrierItemsUpdateOrderResponse> Handle(EnergyCarrierItemsUpdateOrderCommand request, CancellationToken cancellationToken)
                {
                    var result = new Result<bool> { Body = true };

                    var item = await _db.EnergyCarrierItems
                        .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

                    if (item == null)
                    {
                        result.Code = "error";
                        result.Status = "error";
                        result.Message = "آیتم مورد نظر یافت نشد";
                        return new EnergyCarrierItemsUpdateOrderResponse { Result = result };
                    }

                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    if (!await CompanyAccessResolver.CanAccessItemAsync(_db, access, item.Id, cancellationToken))
                    {
                        result.Code = "error";
                        result.Status = "error";
                        result.Message = CompanyAccessResolver.DeniedMessage;
                        return new EnergyCarrierItemsUpdateOrderResponse { Result = result };
                    }

                    if (!string.IsNullOrWhiteSpace(request.Move))
                    {
                        var items = await _db.EnergyCarrierItems
                            .Where(x => x.EnsheabId == item.EnsheabId)
                            .OrderBy(x => x.DisplayOrder)
                            .ThenBy(x => x.Id)
                            .ToListAsync(cancellationToken);

                        var index = items.FindIndex(x => x.Id == request.Id);
                        if (index < 0)
                        {
                            result.Code = "error";
                            result.Status = "error";
                            result.Message = "آیتم در لیست یافت نشد";
                            return new EnergyCarrierItemsUpdateOrderResponse { Result = result };
                        }

                        var targetIndex = request.Move == "up" ? index - 1 : index + 1;
                        if (targetIndex < 0 || targetIndex >= items.Count)
                        {
                            result.Code = "ok";
                            result.Status = "ok";
                            result.Message = "ترتیب تغییر نکرد";
                            return new EnergyCarrierItemsUpdateOrderResponse { Result = result };
                        }

                        (items[index], items[targetIndex]) = (items[targetIndex], items[index]);
                        for (var i = 0; i < items.Count; i++)
                            items[i].DisplayOrder = i + 1;

                        await _db.SaveChangesAsync(cancellationToken);
                    }
                    else if (request.DisplayOrder.HasValue)
                    {
                        if (request.DisplayOrder.Value < 1)
                        {
                            result.Code = "error";
                            result.Status = "error";
                            result.Message = "ترتیب باید عددی بزرگ‌تر از صفر باشد";
                            return new EnergyCarrierItemsUpdateOrderResponse { Result = result };
                        }

                        item.DisplayOrder = request.DisplayOrder.Value;
                        await _db.SaveChangesAsync(cancellationToken);
                    }
                    else
                    {
                        result.Code = "error";
                        result.Status = "error";
                        result.Message = "اطلاعات ترتیب نامعتبر است";
                        return new EnergyCarrierItemsUpdateOrderResponse { Result = result };
                    }

                    result.Code = "ok";
                    result.Status = "ok";
                    result.Message = "ترتیب با موفقیت به‌روزرسانی شد";
                    return new EnergyCarrierItemsUpdateOrderResponse { Result = result };
                }
            }

        private sealed class FindAllByEnsheabIdEnergyCarrierItemsOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindAllByEnsheabIdEnergyCarrierItemsOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindAllByEnsheabIdEnergyCarrierItemsResponse> Handle(FindAllByEnsheabIdEnergyCarrierItemsQuery request, CancellationToken cancellationToken)
                {
                    var ensheabId = request.EnsheabId;
                    var billId = request.billId;
                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    if (!await CompanyAccessResolver.CanAccessEnsheabAsync(_db, access, ensheabId, cancellationToken))
                    {
                        return new FindAllByEnsheabIdEnergyCarrierItemsResponse
                        {
                            EnergyCarrierItems = new Result<List<EnergyCarrierItemsViewModel>>
                            {
                                Body = new List<EnergyCarrierItemsViewModel>()
                            }
                        };
                    }

                    var hasBill = billId.HasValue && billId.Value > 0;
                    var bill = hasBill
                        ? await _db.Bills.AsNoTracking()
                            .Where(x => x.Id == billId)
                            .Select(x => new { x.CurrentReadingDate })
                            .FirstOrDefaultAsync(cancellationToken)
                        : null;

                    var items = await _db.EnergyCarrierItems.AsNoTracking().Where(x => x.EnsheabId == ensheabId)
                                    .OrderBy(x => x.DisplayOrder).ThenBy(x => x.Title).ThenBy(x => x.Id)
                                    .Select(x => new EnergyCarrierItemsViewModel
                                    {
                                        Id = x.Id,
                                        Title = x.Title,
                                        EnsheabId = x.EnsheabId,
                                        Code = x.Code,
                                        Type = x.Type,
                                        Formula = x.Formula,
                                        UnitId = x.UnitId,
                                        UnitTitle = x.Unit != null ? x.Unit.Title : null,
                                        DisplayOrder = x.DisplayOrder
                                    }).ToListAsync(cancellationToken);

                    var itemIds = items.Select(x => x.Id).ToList();
                    var formulaHistory = await _db.EnergyCarrierItemFormulas.AsNoTracking()
                        .Where(x => itemIds.Contains(x.EnergyCarrierItemId))
                        .OrderByDescending(x => x.EffectiveFromDate)
                        .ToListAsync(cancellationToken);

                    var domainItems = await _db.EnergyCarrierItems.AsNoTracking()
                        .Where(x => itemIds.Contains(x.Id))
                        .ToListAsync(cancellationToken);

                    foreach (var item in items)
                    {
                        var domainItem = domainItems.First(x => x.Id == item.Id);
                        var itemHistory = formulaHistory.Where(x => x.EnergyCarrierItemId == item.Id).ToList();

                        if (item.Type == "فرمول")
                        {
                            Domain.EnergyCarrierItemFormula matchedFormula;
                            if (bill != null)
                            {
                                item.Formula = FormulaCalculator.ResolveFormula(domainItem, itemHistory, bill.CurrentReadingDate);
                                matchedFormula = itemHistory.FirstOrDefault(x =>
                                    x.EffectiveFromDate.Date <= bill.CurrentReadingDate.Date
                                    && (x.EffectiveToDate == null || x.EffectiveToDate.Value.Date >= bill.CurrentReadingDate.Date));
                            }
                            else
                            {
                                matchedFormula = itemHistory.FirstOrDefault(x => x.EffectiveToDate == null)
                                    ?? itemHistory.OrderByDescending(x => x.EffectiveFromDate).FirstOrDefault();
                                if (matchedFormula != null)
                                    item.Formula = matchedFormula.Formula;
                            }

                            if (matchedFormula != null)
                            {
                                item.FormulaEffectiveDate = matchedFormula.EffectiveFromDate;
                                item.PersianFormulaEffectiveDate = ((DateTime?)matchedFormula.EffectiveFromDate).ConvertMiladiToShamsi("yyyy/MM/dd");
                            }
                        }

                        item.FormulaHistory = itemHistory.Select(x => new EnergyCarrierItemFormulaViewModel
                        {
                            Id = x.Id,
                            EnergyCarrierItemId = x.EnergyCarrierItemId,
                            Formula = x.Formula,
                            EffectiveFromDate = x.EffectiveFromDate,
                            EffectiveToDate = x.EffectiveToDate,
                            PersianEffectiveFromDate = ((DateTime?)x.EffectiveFromDate).ConvertMiladiToShamsi("yyyy/MM/dd"),
                            PersianEffectiveToDate = x.EffectiveToDate.HasValue
                                ? ((DateTime?)x.EffectiveToDate.Value).ConvertMiladiToShamsi("yyyy/MM/dd")
                                : null
                        }).ToList();
                    }

                    var values = hasBill
                        ? await _db.BillEnergyCarrierItems.AsNoTracking().Where(x => x.BillId == billId)
                        .Select(x => new
                        {
                            x.EnergyCarrierItemId,
                            x.Value
                        }).ToDictionaryAsync(x => x.EnergyCarrierItemId, x => x.Value, cancellationToken)
                        : new Dictionary<long?, decimal>();

                    foreach (var item in items)
                    {
                        if (values.TryGetValue(item.Id, out var value))
                        {
                            item.Value = value;
                        }
                    }

                    return new FindAllByEnsheabIdEnergyCarrierItemsResponse
                    {
                        EnergyCarrierItems = new Result<List<EnergyCarrierItemsViewModel>>
                        {
                            Body = items
                        }
                    };
                }

            }

        private sealed class FindAllByEnsheabsOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindAllByEnsheabsOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindAllByEnsheabsResponse> Handle(FindAllByEnsheabsQuery request, CancellationToken cancellationToken)
                {
                    Result<List<EnergyCarrierItemsViewModel>> model = new Result<List<EnergyCarrierItemsViewModel>>();
                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    var allowedEnsheabIds = await CompanyAccessResolver.FilterEnsheabIdsAsync(_db, access, request.ensheabIds, cancellationToken);
                    var energyCarrierItemsList = await _db.EnergyCarrierItems
                                                .WhereAllowed(access)
                                                .Where(x => x.EnsheabId != null && allowedEnsheabIds.Contains(x.EnsheabId.Value))
                                                .OrderBy(x => x.DisplayOrder).ThenBy(x => x.Title).ThenBy(x => x.Id)
                                                .Select(x => new EnergyCarrierItemsViewModel
                                                {
                                                    Id = x.Id,
                                                    Title = x.Title,
                                                    EnsheabId = x.EnsheabId,
                                                    Code = x.Code,
                                                    Type = x.Type,
                                                    Formula = x.Formula,
                                                    DisplayOrder = x.DisplayOrder
                                                }).AsNoTracking().ToListAsync(cancellationToken);

                    model.Body = energyCarrierItemsList;

                    return new FindAllByEnsheabsResponse
                    {
                        EnergyCarrierItems = model
                    };
                }
            }

        private sealed class FindAllByTypeEnergyCarrierItemsOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindAllByTypeEnergyCarrierItemsOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindAllByTypeEnergyCarrierItemsResponse> Handle(FindAllByTypeEnergyCarrierItemsQuery request, CancellationToken cancellationToken)
                {
                    Result<List<EnergyCarrierItemsViewModel>> model = new Result<List<EnergyCarrierItemsViewModel>>();
                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    var energyCarrierItems = _db.EnergyCarrierItems.WhereAllowed(access).Where(x => x.Type == request.type).OrderBy(x => x.Title);
                    var energyCarrierItemsList = await energyCarrierItems
                                            .Select(x => new EnergyCarrierItemsViewModel
                                            {
                                                Id = x.Id,
                                                Title = x.Title,
                                                EnsheabId = x.EnsheabId,
                                                Code = x.Code,
                                                Type = x.Type,
                                                Formula = x.Formula
                                            }).AsNoTracking().ToListAsync(cancellationToken);

                    model.Body = energyCarrierItemsList;

                    return new FindAllByTypeEnergyCarrierItemsResponse
                    {
                        EnergyCarrierItems = model
                    };
                }
            }

        private sealed class FindAllPagingEnergyCarrierItemsOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindAllPagingEnergyCarrierItemsOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindAllPagingEnergyCarrierItemsResponse> Handle(FindAllPagingEnergyCarrierItemsQuery request, CancellationToken cancellationToken)
                {
                    Result<List<EnergyCarrierItemsViewModel>> model = new Result<List<EnergyCarrierItemsViewModel>>();
                    if (string.IsNullOrEmpty(request.search))
                        request.search = "";

                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    var energyCarrierItems = _db.EnergyCarrierItems.WhereAllowed(access).Where(x => x.Title.Contains(request.search)).OrderBy(x => x.Title);
                    var energyCarrierItemsList = await energyCarrierItems
                                            .Select(x => new EnergyCarrierItemsViewModel
                                            {
                                                Id = x.Id,
                                                Title = x.Title,
                                                EnsheabId = x.EnsheabId,
                                                Code = x.Code,
                                                Type = x.Type,
                                                Formula = x.Formula,
                                            }).AsNoTracking().ToListAsync(cancellationToken);

                    model.Body = energyCarrierItemsList;

                    return new FindAllPagingEnergyCarrierItemsResponse
                    {
                        EnergyCarrierItems = model,
                        Total = energyCarrierItems.Count()
                    };
                }
            }

        private sealed class FindAllEnergyCarrierItemsOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindAllEnergyCarrierItemsOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindAllEnergyCarrierItemsResponse> Handle(FindAllEnergyCarrierItemsQuery request, CancellationToken cancellationToken)
                {
                    Result<List<EnergyCarrierItemsViewModel>> model = new Result<List<EnergyCarrierItemsViewModel>>();
                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    var energyCarrierItems = _db.EnergyCarrierItems.WhereAllowed(access).OrderBy(x => x.Title);
                    var energyCarrierItemsList = await energyCarrierItems
                                            .Select(x => new EnergyCarrierItemsViewModel
                                            {
                                                Id = x.Id,
                                                Title = x.Title,
                                                EnsheabId = x.EnsheabId,
                                                Code = x.Code,
                                                Type = x.Type,
                                                Formula = x.Formula
                                            }).AsNoTracking().ToListAsync(cancellationToken);

                    model.Body = energyCarrierItemsList;

                    return new FindAllEnergyCarrierItemsResponse
                    {
                        EnergyCarrierItems = model
                    };
                }
            }

        private sealed class FindByIdEnergyCarrierItemsOperation{
                private readonly AfaEnergyDashboard.Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindByIdEnergyCarrierItemsOperation(AfaEnergyDashboard.Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindByIdEnergyCarrierItemsResponse> Handle(FindByIdEnergyCarrierItemsQuery request, CancellationToken cancellationToken)
                {
                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    var model = await _db.EnergyCarrierItems.WhereAllowed(access).FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
                    return new FindByIdEnergyCarrierItemsResponse
                    {
                        EnergyCarrierItemsResult = model.Adapt<EnergyCarrierItemsViewModel>()
                    };
                }
            }

    }
}
