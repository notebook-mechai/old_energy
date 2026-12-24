using AfaEnergyDashboard.Application.CompanyAccess;
using AfaEnergyDashboard.Application.Ensheab.ViewModels;
using AfaEnergyDashboard.Application.Utilities;
using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;
using ClosedXML.Excel;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AfaEnergyDashboard.Application.Ensheab
{

public class EnsheabCreateCommand
{
        public EnsheabViewModel Model { get; set; }
        public string UserId { get; set; }
    }

public class EnsheabCreateResponse
    {
        public Result<EnsheabViewModel> Result { get; set; }
    }

public class EnsheabDeleteCommand
{
        public long Id { get; set; }
        public string UserId { get; set; }
    }

public class EnsheabDeleteResponse
    {
        public Result<EnsheabViewModel> Result { get; set; }
    }

public class EnsheabImportFromExcelCommand
{
        public IFormFile File { get; set; }
        public string UserId { get; set; }
    }

public class EnsheabImportFromExcelResponse
    {
        public Result<EnsheabImportResultViewModel> Result { get; set; }
    }

public class FindAllEnsheabQuery
{
        public string UserId { get; set; }
    }

public class FindAllEnsheabResponse
    {
        public Result<List<EnsheabViewModel>> Ensheab { get; set; }
    }

public class FindAllByEnergyCarrierEnsheabQuery
{
        public long energycarrierId { get; set; }
        public string UserId { get; set; }
    }

public class FindAllByEnergyCarrierEnsheabResponse
    {
        public Result<List<EnsheabViewModel>> Ensheab { get; set; }
    }

public class FindAllByEnergyCarrierCompanyEnsheabQuery
{
        public long energycarrierId { get; set; }
        public long comapnyId { get; set; }
        public string UserId { get; set; }
    }

public class FindAllByEnergyCarrierCompanyEnsheabResponse
    {
        public Result<List<EnsheabViewModel>> Ensheab { get; set; }
    }

public class FindAllPagingEnsheabQuery
{
        public string search { get; set; }
        public string UserId { get; set; }
    }

public class FindAllPagingEnsheabResponse
    {
        public Result<List<EnsheabViewModel>> Ensheab { get; set; }
        public int Total { get; set; }
    }

public class FindByIdEnsheabQuery
{
        public long Id { get; set; }
        public string UserId { get; set; }
    }

public class FindByIdEnsheabResponse
    {
        public EnsheabViewModel EnsheabResult { get; set; }
    }

    public class EnsheabService : IEnsheabService
    {
        private readonly AfaEnergyDashboardPostgreDbContext _db;

        public EnsheabService(AfaEnergyDashboardPostgreDbContext db)
        {
            _db = db;
        }

        public Task<EnsheabCreateResponse> EnsheabCreate(EnsheabCreateCommand request, CancellationToken cancellationToken = default)
            => new EnsheabCreateOperation(_db).Handle(request, cancellationToken);

        public Task<EnsheabDeleteResponse> EnsheabDelete(EnsheabDeleteCommand request, CancellationToken cancellationToken = default)
            => new EnsheabDeleteOperation(_db).Handle(request, cancellationToken);

        public Task<EnsheabImportFromExcelResponse> EnsheabImportFromExcel(EnsheabImportFromExcelCommand request, CancellationToken cancellationToken = default)
            => new EnsheabImportFromExcelOperation(_db).Handle(request, cancellationToken);

        public Task<FindAllByEnergyCarrierCompanyEnsheabResponse> FindAllByEnergyCarrierCompanyEnsheab(FindAllByEnergyCarrierCompanyEnsheabQuery request, CancellationToken cancellationToken = default)
            => new FindAllByEnergyCarrierCompanyEnsheabOperation(_db).Handle(request, cancellationToken);

        public Task<FindAllByEnergyCarrierEnsheabResponse> FindAllByEnergyCarrierEnsheab(FindAllByEnergyCarrierEnsheabQuery request, CancellationToken cancellationToken = default)
            => new FindAllByEnergyCarrierEnsheabOperation(_db).Handle(request, cancellationToken);

        public Task<FindAllPagingEnsheabResponse> FindAllPagingEnsheab(FindAllPagingEnsheabQuery request, CancellationToken cancellationToken = default)
            => new FindAllPagingEnsheabOperation(_db).Handle(request, cancellationToken);

        public Task<FindAllEnsheabResponse> FindAllEnsheab(FindAllEnsheabQuery request, CancellationToken cancellationToken = default)
            => new FindAllEnsheabOperation(_db).Handle(request, cancellationToken);

        public Task<FindByIdEnsheabResponse> FindByIdEnsheab(FindByIdEnsheabQuery request, CancellationToken cancellationToken = default)
            => new FindByIdEnsheabOperation(_db).Handle(request, cancellationToken);

        private sealed class EnsheabCreateOperation{
                private const string AttachmentUploadPath = "wwwroot/upload/ensheab";
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public EnsheabCreateOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<EnsheabCreateResponse> Handle(EnsheabCreateCommand request, CancellationToken cancellationToken)
                {
                    Result<EnsheabViewModel> resultModel = new Result<EnsheabViewModel>();
                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    if (!access.AllowsCompany(request.Model.CompanyId))
                    {
                        resultModel.Status = "error";
                        resultModel.Code = "error";
                        resultModel.Message = CompanyAccessResolver.DeniedMessage;
                        return new EnsheabCreateResponse
                        {
                            Result = resultModel
                        };
                    }
                    if(string.IsNullOrEmpty(request.Model.PersianExpireDateTime))
                    {
                        resultModel.Status = "error";
                        resultModel.Code = "error";
                        resultModel.Message = "تاریخ انقضا را وارد نمایید";
                        return new EnsheabCreateResponse
                        {
                            Result = resultModel
                        };
                    }
                    if (request.Model.Id > 0)
                    {
                        var groupModel = await (from i in _db.Ensheabs where i.Id == request.Model.Id select i).SingleOrDefaultAsync(cancellationToken);
                        if (groupModel == null || !access.AllowsCompany(groupModel.CompanyId))
                        {
                            resultModel.Status = "error";
                            resultModel.Code = "error";
                            resultModel.Message = CompanyAccessResolver.DeniedMessage;
                            return new EnsheabCreateResponse
                            {
                                Result = resultModel
                            };
                        }
                        groupModel.Title = request.Model.Title;
                        groupModel.Code = request.Model.Code;
                        groupModel.Number = request.Model.Number;
                        groupModel.Subscription = request.Model.Subscription;
                        groupModel.DemandAmountContract = request.Model.DemandAmountContract;
                        groupModel.DemandAmountUsage = request.Model.DemandAmountUsage;
                        groupModel.Description = request.Model.Description;
                        groupModel.CompanyId = request.Model.CompanyId;
                        groupModel.EnergyCarrierId = request.Model.EnergyCarrierId;
                        groupModel.ConsumptionTypeId = request.Model.ConsumptionTypeId;
                        groupModel.ExpireDateTime = Utilities.DateTimeExtensions.ConvertShamsiToMiladi(request.Model.PersianExpireDateTime);
                        await SaveAttachmentAsync(request.Model, groupModel);
                        _db.Entry(groupModel).State = EntityState.Modified;
                        await _db.SaveChangesAsync();
                        resultModel.Status = "edit";
                        resultModel.Code = "ok";
                        resultModel.Message = "اطلاعات با موفقیت ویرایش گردید";
                        return new EnsheabCreateResponse
                        {
                            Result = resultModel
                        };
                    }
                    else
                    {
                        var ensheab = request.Model.Adapt<Domain.Ensheab>();
                        ensheab.ExpireDateTime = Utilities.DateTimeExtensions.ConvertShamsiToMiladi(request.Model.PersianExpireDateTime);
                        await SaveAttachmentAsync(request.Model, ensheab);
                        _db.Ensheabs.Add(ensheab);
                        await _db.SaveChangesAsync(cancellationToken);

                        resultModel.Body = request.Model;
                        resultModel.Status = "insert";
                        resultModel.Code = "ok";
                        resultModel.Message = "اطلاعات با موفقیت ثبت گردید";
                        return new EnsheabCreateResponse
                        {
                            Result = resultModel
                        };
                    }
                }

                private async Task SaveAttachmentAsync(EnsheabViewModel model, Domain.Ensheab ensheab)
                {
                    if (model.AttachmentFile == null || model.AttachmentFile.Length == 0)
                        return;

                    if (!Directory.Exists(AttachmentUploadPath))
                        Directory.CreateDirectory(AttachmentUploadPath);

                    if (!string.IsNullOrEmpty(ensheab.AttachmentFileName))
                        FileExtensions.DeleteFile($"{AttachmentUploadPath}/{ensheab.AttachmentFileName}");

                    string fileExtension = Path.GetExtension(model.AttachmentFile.FileName);
                    string newFileName = string.Concat(Guid.NewGuid().ToString("N"), fileExtension);
                    await model.AttachmentFile.UploadAllFormatFileAsync($"{AttachmentUploadPath}/{newFileName}");
                    ensheab.AttachmentFileName = newFileName;
                    ensheab.AttachmentOriginalFileName = model.AttachmentFile.FileName;
                }

            }

        private sealed class EnsheabDeleteOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public EnsheabDeleteOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<EnsheabDeleteResponse> Handle(EnsheabDeleteCommand request, CancellationToken cancellationToken)
                {
                    Result<EnsheabViewModel> resultModel = new Result<EnsheabViewModel>();
                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    var chkEnsheab = await (from i in _db.Ensheabs where i.Id == request.Id select i).SingleOrDefaultAsync(cancellationToken);
                    if (chkEnsheab == null || !access.AllowsCompany(chkEnsheab.CompanyId))
                    {
                        resultModel.Status = "error";
                        resultModel.Code = "error";
                        resultModel.Message = CompanyAccessResolver.DeniedMessage;
                        return new EnsheabDeleteResponse
                        {
                            Result = resultModel
                        };
                    }
                    if (!string.IsNullOrEmpty(chkEnsheab?.AttachmentFileName))
                        FileExtensions.DeleteFile($"wwwroot/upload/ensheab/{chkEnsheab.AttachmentFileName}");
                    _db.Ensheabs.Remove(chkEnsheab);
                    await _db.SaveChangesAsync(cancellationToken);
                    resultModel.Status = "ok";
                    resultModel.Code = "ok";
                    resultModel.Message = "اطلاعات با موفقیت حذف  گردید";
                    return new EnsheabDeleteResponse
                    {
                        Result = resultModel
                    };
                }
            }

        private sealed class EnsheabImportFromExcelOperation{
                private const string DefaultConsumptionTypeTitle = "سایر مصارف";
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;

                public EnsheabImportFromExcelOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<EnsheabImportFromExcelResponse> Handle(EnsheabImportFromExcelCommand request, CancellationToken cancellationToken)
                {
                    var resultModel = new Result<EnsheabImportResultViewModel>
                    {
                        Body = new EnsheabImportResultViewModel()
                    };

                    if (request.File == null || request.File.Length == 0)
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = "فایل اکسل انتخاب نشده است";
                        return new EnsheabImportFromExcelResponse { Result = resultModel };
                    }

                    var extension = Path.GetExtension(request.File.FileName)?.ToLowerInvariant();
                    if (extension != ".xlsx" && extension != ".xls")
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = "فرمت فایل معتبر نیست. فقط فایل‌های xlsx و xls مجاز هستند";
                        return new EnsheabImportFromExcelResponse { Result = resultModel };
                    }

                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    var energyCarriers = await _db.EnergyCarriers.AsNoTracking().ToListAsync(cancellationToken);
                    var companies = await _db.Companies.AsNoTracking().WhereAllowed(access).ToListAsync(cancellationToken);
                    var consumptionTypes = await _db.ConsumptionTypes.AsNoTracking().ToListAsync(cancellationToken);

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
                        return new EnsheabImportFromExcelResponse { Result = resultModel };
                    }

                    var usedRange = worksheet.RangeUsed();
                    if (usedRange == null || usedRange.RowCount() <= 1)
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = "هیچ ردیفی برای بارگذاری یافت نشد";
                        return new EnsheabImportFromExcelResponse { Result = resultModel };
                    }

                    var ensheabsToAdd = new List<Domain.Ensheab>();
                    var firstRow = usedRange.FirstRow().RowNumber();
                    var lastRow = usedRange.LastRow().RowNumber();

                    for (var rowNumber = firstRow + 1; rowNumber <= lastRow; rowNumber++)
                    {
                        var energyCarrierName = GetCellValue(worksheet, rowNumber, 1);
                        var companyName = GetCellValue(worksheet, rowNumber, 2);
                        var consumptionTypeName = GetCellValue(worksheet, rowNumber, 3);
                        var title = GetCellValue(worksheet, rowNumber, 4);
                        var code = GetCellValue(worksheet, rowNumber, 5);
                        var number = GetCellValue(worksheet, rowNumber, 6);
                        var subscription = GetCellValue(worksheet, rowNumber, 7);
                        var demandAmountContractText = GetCellValue(worksheet, rowNumber, 8);
                        var demandAmountUsageText = GetCellValue(worksheet, rowNumber, 9);
                        var persianExpireDate = GetCellValue(worksheet, rowNumber, 10);
                        var description = GetCellValue(worksheet, rowNumber, 11);

                        if (IsEmptyRow(energyCarrierName, companyName, consumptionTypeName, title, code, number, subscription, demandAmountContractText, demandAmountUsageText, persianExpireDate, description))
                            continue;

                        if (string.IsNullOrWhiteSpace(energyCarrierName))
                        {
                            resultModel.Body.Errors.Add($"ردیف {rowNumber}: حامل انرژی وارد نشده است");
                            resultModel.Body.FailedCount++;
                            continue;
                        }

                        if (string.IsNullOrWhiteSpace(companyName))
                        {
                            resultModel.Body.Errors.Add($"ردیف {rowNumber}: شرکت وارد نشده است");
                            resultModel.Body.FailedCount++;
                            continue;
                        }

                        if (string.IsNullOrWhiteSpace(consumptionTypeName))
                            consumptionTypeName = DefaultConsumptionTypeTitle;

                        var energyCarrier = FindByName(energyCarriers, energyCarrierName, x => x.Name);
                        if (energyCarrier == null)
                        {
                            resultModel.Body.Errors.Add($"ردیف {rowNumber}: حامل انرژی «{energyCarrierName}» یافت نشد");
                            resultModel.Body.FailedCount++;
                            continue;
                        }

                        var company = FindByName(companies, companyName, x => x.Name);
                        if (company == null || !access.AllowsCompany(company.Id))
                        {
                            resultModel.Body.Errors.Add($"ردیف {rowNumber}: شرکت «{companyName}» یافت نشد یا به آن دسترسی ندارید");
                            resultModel.Body.FailedCount++;
                            continue;
                        }

                        var consumptionType = FindByName(consumptionTypes, consumptionTypeName, x => x.Title);
                        if (consumptionType == null)
                        {
                            resultModel.Body.Errors.Add($"ردیف {rowNumber}: نوع مصرف «{consumptionTypeName}» یافت نشد");
                            resultModel.Body.FailedCount++;
                            continue;
                        }

                        DateTime expireDateTime;
                        if (string.IsNullOrWhiteSpace(persianExpireDate))
                        {
                            expireDateTime = DateTime.Now.Date;
                        }
                        else
                        {
                            try
                            {
                                expireDateTime = persianExpireDate.ConvertShamsiToMiladi();
                            }
                            catch
                            {
                                resultModel.Body.Errors.Add($"ردیف {rowNumber}: تاریخ انقضا «{persianExpireDate}» معتبر نیست");
                                resultModel.Body.FailedCount++;
                                continue;
                            }
                        }

                        ensheabsToAdd.Add(new Domain.Ensheab
                        {
                            EnergyCarrierId = energyCarrier.Id,
                            CompanyId = company.Id,
                            ConsumptionTypeId = consumptionType.Id,
                            Title = title ?? string.Empty,
                            Code = code ?? string.Empty,
                            Number = number ?? string.Empty,
                            Subscription = subscription ?? string.Empty,
                            DemandAmountContract = ParseDemandAmount(demandAmountContractText),
                            DemandAmountUsage = ParseDemandAmount(demandAmountUsageText),
                            Description = description ?? string.Empty,
                            ExpireDateTime = expireDateTime
                        });

                        resultModel.Body.SuccessCount++;
                    }

                    if (ensheabsToAdd.Count > 0)
                    {
                        _db.Ensheabs.AddRange(ensheabsToAdd);
                        await _db.SaveChangesAsync(cancellationToken);
                    }

                    if (resultModel.Body.SuccessCount == 0 && resultModel.Body.FailedCount == 0)
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = "هیچ ردیف معتبری برای بارگذاری یافت نشد";
                        return new EnsheabImportFromExcelResponse { Result = resultModel };
                    }

                    resultModel.Code = resultModel.Body.FailedCount > 0 ? "warning" : "ok";
                    resultModel.Status = resultModel.Body.FailedCount > 0 ? "warning" : "insert";
                    resultModel.Message = resultModel.Body.FailedCount > 0
                        ? $"{resultModel.Body.SuccessCount} ردیف با موفقیت ثبت شد و {resultModel.Body.FailedCount} ردیف دارای خطا بود"
                        : $"{resultModel.Body.SuccessCount} انشعاب با موفقیت بارگذاری شد";

                    return new EnsheabImportFromExcelResponse { Result = resultModel };
                }

                private static string GetCellValue(IXLWorksheet worksheet, int row, int column)
                {
                    return worksheet.Cell(row, column).GetFormattedString()?.Trim();
                }

                private static bool IsEmptyRow(params string[] values)
                {
                    return values.All(string.IsNullOrWhiteSpace);
                }

                private static T FindByName<T>(IEnumerable<T> items, string name, Func<T, string> selector)
                {
                    return items.FirstOrDefault(x => string.Equals(selector(x)?.Trim(), name?.Trim(), StringComparison.OrdinalIgnoreCase));
                }

                private static long ParseDemandAmount(string value)
                {
                    if (string.IsNullOrWhiteSpace(value))
                        return 0;

                    value = value.Trim().Replace("،", string.Empty).Replace(",", string.Empty);

                    if (long.TryParse(value, out var directResult))
                        return directResult;

                    if (value.Contains('/'))
                    {
                        var parts = value.Split('/');
                        if (parts.Length == 2
                            && long.TryParse(parts[0].Trim(), out var numerator)
                            && long.TryParse(parts[1].Trim(), out var denominator)
                            && denominator != 0)
                        {
                            return (long)Math.Round((double)numerator / denominator);
                        }

                        if (long.TryParse(parts[0].Trim(), out var firstPart))
                            return firstPart;
                    }

                    var digits = new string(value.Where(char.IsDigit).ToArray());
                    return long.TryParse(digits, out var digitsResult) ? digitsResult : 0;
                }
            }

        private sealed class FindAllByEnergyCarrierCompanyEnsheabOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindAllByEnergyCarrierCompanyEnsheabOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindAllByEnergyCarrierCompanyEnsheabResponse> Handle(FindAllByEnergyCarrierCompanyEnsheabQuery request, CancellationToken cancellationToken)
                {
                    Result<List<EnsheabViewModel>> model = new Result<List<EnsheabViewModel>>();
                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    var ensheab = _db.Ensheabs.WhereAllowed(access).Where(x => x.EnergyCarrierId == request.energycarrierId && x.CompanyId == request.comapnyId).OrderBy(x => x.Title);
                    var ensheabList = await ensheab
                                            .Select(x => new EnsheabViewModel
                                            {
                                                Id = x.Id,
                                                Title = x.Title,
                                                Code = x.Code,
                                                CompanyId = x.CompanyId,
                                                ConsumptionTypeId = x.ConsumptionTypeId,
                                                ConsumptionType = x.ConsumptionTypeId > 0 ? x.ConsumptionType.Title : "",
                                                DemandAmountContract = x.DemandAmountContract,
                                                DemandAmountUsage = x.DemandAmountUsage,
                                                Description = x.Description,
                                                EnergyCarrierId = x.EnergyCarrierId,
                                                Number = x.Number,
                                                Subscription = x.Subscription,
                                                ExpireDateTime = x.ExpireDateTime,
                                            }).AsNoTracking().ToListAsync(cancellationToken);

                    foreach (var item in ensheabList)
                    {
                        if (item.ExpireDateTime != default)
                            item.PersianExpireDateTime = ((DateTime?)item.ExpireDateTime).ConvertMiladiToShamsi("yyyy/MM/dd");
                    }

                    model.Body = ensheabList;

                    return new FindAllByEnergyCarrierCompanyEnsheabResponse
                    {
                        Ensheab = model
                    };
                }
            }

        private sealed class FindAllByEnergyCarrierEnsheabOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindAllByEnergyCarrierEnsheabOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindAllByEnergyCarrierEnsheabResponse> Handle(FindAllByEnergyCarrierEnsheabQuery request, CancellationToken cancellationToken)
                {
                    Result<List<EnsheabViewModel>> model = new Result<List<EnsheabViewModel>>();
                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    var ensheab = _db.Ensheabs.WhereAllowed(access).Where(x => x.EnergyCarrierId == request.energycarrierId).OrderBy(x => x.Title);
                    var ensheabList = await ensheab
                                            .Select(x => new EnsheabViewModel
                                            {
                                                Id = x.Id,
                                                Title = x.Title,
                                                Code = x.Code,
                                                CompanyId = x.CompanyId,
                                                ConsumptionTypeId = x.ConsumptionTypeId,
                                                Company = x.CompanyId > 0 ? x.Company.Name : "",
                                                ConsumptionType = x.ConsumptionTypeId > 0 ? x.ConsumptionType.Title : "",
                                                DemandAmountContract = x.DemandAmountContract,
                                                DemandAmountUsage = x.DemandAmountUsage,
                                                Description = x.Description,
                                                EnergyCarrierId = x.EnergyCarrierId,
                                                Number = x.Number,
                                                Subscription = x.Subscription,
                                                ExpireDateTime = x.ExpireDateTime,
                                            }).AsNoTracking().ToListAsync(cancellationToken);

                    foreach (var item in ensheabList)
                    {
                        if (item.ExpireDateTime != default)
                            item.PersianExpireDateTime = ((DateTime?)item.ExpireDateTime).ConvertMiladiToShamsi("yyyy/MM/dd");
                    }

                    model.Body = ensheabList;

                    return new FindAllByEnergyCarrierEnsheabResponse
                    {
                        Ensheab = model
                    };
                }
            }

        private sealed class FindAllPagingEnsheabOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindAllPagingEnsheabOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindAllPagingEnsheabResponse> Handle(FindAllPagingEnsheabQuery request, CancellationToken cancellationToken)
                {
                    Result<List<EnsheabViewModel>> model = new Result<List<EnsheabViewModel>>();
                    if (string.IsNullOrEmpty(request.search))
                        request.search = "";

                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    var ensheabs = _db.Ensheabs.Include(x => x.EnergyCarrier).Include(x => x.Company).Include(x => x.ConsumptionType).WhereAllowed(access).Where(x => x.Title.Contains(request.search)).OrderBy(x => x.Title);
                    var ensheabsList = await ensheabs
                                            .Select(x => new EnsheabViewModel
                                            {
                                                Id = x.Id,
                                                Title = x.Title,
                                                Code = x.Code,
                                                CompanyId = x.CompanyId,
                                                Company = x.CompanyId > 0 ?  x.Company.Name : "",
                                                ConsumptionTypeId = x.ConsumptionTypeId,
                                                ConsumptionType = x.ConsumptionTypeId > 0 ? x.ConsumptionType.Title : "",
                                                Subscription = x.Subscription,
                                                DemandAmountContract = x.DemandAmountContract,
                                                DemandAmountUsage = x.DemandAmountUsage,
                                                Description = x.Description,
                                                EnergyCarrierId = x.EnergyCarrierId,
                                                EnergyCarrier = x.EnergyCarrierId > 0 ? x.EnergyCarrier.Name : "",
                                                Number = x.Number,
                                                ExpireDateTime = x.ExpireDateTime,
                                                AttachmentFileName = x.AttachmentFileName,
                                                AttachmentOriginalFileName = x.AttachmentOriginalFileName,
                                            }).AsNoTracking().ToListAsync(cancellationToken);

                    foreach (var item in ensheabsList)
                    {
                        if (item.ExpireDateTime != default)
                            item.PersianExpireDateTime = ((DateTime?)item.ExpireDateTime).ConvertMiladiToShamsi("yyyy/MM/dd");
                    }

                    model.Body = ensheabsList;

                    return new FindAllPagingEnsheabResponse
                    {
                        Ensheab = model,
                        Total = ensheabs.Count()
                    };
                }
            }

        private sealed class FindAllEnsheabOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindAllEnsheabOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindAllEnsheabResponse> Handle(FindAllEnsheabQuery request, CancellationToken cancellationToken)
                {
                    Result<List<EnsheabViewModel>> model = new Result<List<EnsheabViewModel>>();
                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    var ensheab = _db.Ensheabs.WhereAllowed(access).OrderBy(x => x.Title);
                    var ensheabList = await ensheab
                                            .Select(x => new EnsheabViewModel
                                            {
                                                Id = x.Id,
                                                Title = x.Title,
                                                Code = x.Code,
                                                CompanyId = x.CompanyId,
                                                Company = x.CompanyId > 0 ? x.Company.Name : "",
                                                ConsumptionTypeId = x.ConsumptionTypeId,
                                                ConsumptionType = x.ConsumptionTypeId > 0 ? x.ConsumptionType.Title : "",
                                                DemandAmountContract = x.DemandAmountContract,
                                                DemandAmountUsage = x.DemandAmountUsage,
                                                Description = x.Description,
                                                EnergyCarrierId = x.EnergyCarrierId,
                                                EnergyCarrier = x.EnergyCarrierId > 0 ? x.EnergyCarrier.Name : "",
                                                Number = x.Number,
                                                Subscription = x.Subscription,
                                                ExpireDateTime = x.ExpireDateTime,
                                            }).AsNoTracking().ToListAsync(cancellationToken);

                    foreach (var item in ensheabList)
                    {
                        if (item.ExpireDateTime != default)
                            item.PersianExpireDateTime = ((DateTime?)item.ExpireDateTime).ConvertMiladiToShamsi("yyyy/MM/dd");
                    }

                    model.Body = ensheabList;

                    return new FindAllEnsheabResponse
                    {
                        Ensheab = model
                    };
                }
            }

        private sealed class FindByIdEnsheabOperation{
                private readonly AfaEnergyDashboard.Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindByIdEnsheabOperation(AfaEnergyDashboard.Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindByIdEnsheabResponse> Handle(FindByIdEnsheabQuery request, CancellationToken cancellationToken)
                {
                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    var model = await _db.Ensheabs.WhereAllowed(access).FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
                    var viewModel = model?.Adapt<EnsheabViewModel>();
                    if (viewModel != null && viewModel.ExpireDateTime != default)
                        viewModel.PersianExpireDateTime = ((DateTime?)viewModel.ExpireDateTime).ConvertMiladiToShamsi("yyyy/MM/dd");

                    return new FindByIdEnsheabResponse
                    {
                        EnsheabResult = viewModel
                    };
                }
            }

    }
}
