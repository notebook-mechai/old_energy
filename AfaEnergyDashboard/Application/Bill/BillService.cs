using AfaEnergyDashboard.Application.Bill.ViewModels;
using AfaEnergyDashboard.Application.Bill;
using AfaEnergyDashboard.Application.CompanyAccess;
using AfaEnergyDashboard.Application.Utilities;
using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;
using ClosedXML.Excel;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text.RegularExpressions;

namespace AfaEnergyDashboard.Application.Bill
{

public class BillCreateCommand
{
        public BillViewModel Model { get; set; }
    }

public class BillCreateResponse
    {
        public Result<BillViewModel> Result { get; set; }
    }

public class BillDeleteCommand
{
        public long Id { get; set; }
        public string UserId { get; set; }
    }

public class BillDeleteResponse
    {
        public Result<BillViewModel> Result { get; set; }
    }

public class BillFileDeleteCommand
{
        public long Id { get; set; }
        public string UserId { get; set; }
    }

public class BillFileDeleteResponse
    {
        public Result<BillFileViewModel> Result { get; set; }
    }

public class BillDatesImportFromExcelCommand
{
        public long EnsheabId { get; set; }
        public string UserId { get; set; }
        public IFormFile File { get; set; }
    }

public class BillDatesImportFromExcelResponse
    {
        public Result<BillImportResultViewModel> Result { get; set; }
    }

public class BillImportFromExcelCommand
{
        public long EnsheabId { get; set; }
        public string Subscription { get; set; }
        public string UserId { get; set; }
        public IFormFile File { get; set; }
    }

public class BillImportFromExcelResponse
    {
        public Result<BillImportResultViewModel> Result { get; set; }
    }

public class BillValuesImportFromExcelCommand
{
        public string Subscription { get; set; }
        public IFormFile File { get; set; }
        public string UserId { get; set; }
    }

public class BillValuesImportFromExcelResponse
    {
        public Result<BillImportResultViewModel> Result { get; set; }
    }

public class FindAllBillQuery
{
        public string UserId { get; set; }
    }

public class FindAllBillResponse
    {
        public Result<List<BillViewModel>> Bill { get; set; }
    }

public class FindAllPagingBillQuery
{
        public string search { get; set; }
        public string UserId { get; set; }
    }

public class FindAllPagingBillResponse
    {
        public Result<List<BillViewModel>> Bill { get; set; }
        public int Total { get; set; }
    }

public class FindBillInfoResponse
    {
        public BillViewModel BillResult { get; set; }
    }

public class FindBillInfoQuery
{
        public long Id { get; set; }
        public string UserId { get; set; }
    }

public class FindByIdBillQuery
{
        public long Id { get; set; }
        public string UserId { get; set; }
    }

public class FindByIdBillResponse
    {
        public BillViewModel BillResult { get; set; }
    }

public class FindBillDependenciesQuery
{
        public long Id { get; set; }
        public string UserId { get; set; }
    }

public class FindBillDependenciesResponse
    {
        public Result<BillDependenciesViewModel> Result { get; set; }
    }

public class FindBillFileQuery
{
        public long Id { get; set; }
        public string UserId { get; set; }
    }

public class FindBillFileResponse
    {
        public long BillId { get; set; }
        public BillFileViewModel File { get; set; }
    }

    public class BillService : IBillService
    {
        private readonly AfaEnergyDashboardPostgreDbContext _db;

        public BillService(AfaEnergyDashboardPostgreDbContext db)
        {
            _db = db;
        }

        public Task<BillCreateResponse> BillCreate(BillCreateCommand request, CancellationToken cancellationToken = default)
            => new BillCreateOperation(_db).Handle(request, cancellationToken);

        public Task<BillFileDeleteResponse> BillFileDelete(BillFileDeleteCommand request, CancellationToken cancellationToken = default)
            => new BillFileDeleteOperation(_db).Handle(request, cancellationToken);

        public Task<BillDeleteResponse> BillDelete(BillDeleteCommand request, CancellationToken cancellationToken = default)
            => new BillDeleteOperation(_db).Handle(request, cancellationToken);

        public Task<BillDatesImportFromExcelResponse> BillDatesImportFromExcel(BillDatesImportFromExcelCommand request, CancellationToken cancellationToken = default)
            => new BillDatesImportFromExcelOperation(_db).Handle(request, cancellationToken);

        public Task<BillImportFromExcelResponse> BillImportFromExcel(BillImportFromExcelCommand request, CancellationToken cancellationToken = default)
            => new BillImportFromExcelOperation(_db).Handle(request, cancellationToken);

        public Task<BillValuesImportFromExcelResponse> BillValuesImportFromExcel(BillValuesImportFromExcelCommand request, CancellationToken cancellationToken = default)
            => new BillValuesImportFromExcelOperation(_db).Handle(request, cancellationToken);

        public Task<FindAllPagingBillResponse> FindAllPagingBill(FindAllPagingBillQuery request, CancellationToken cancellationToken = default)
            => new FindAllPagingBillOperation(_db).Handle(request, cancellationToken);

        public Task<FindAllBillResponse> FindAllBill(FindAllBillQuery request, CancellationToken cancellationToken = default)
            => new FindAllBillOperation(_db).Handle(request, cancellationToken);

        public Task<FindBillInfoResponse> FindBillInfo(FindBillInfoQuery request, CancellationToken cancellationToken = default)
            => new FindBillInfoOperation(_db).Handle(request, cancellationToken);

        public Task<FindByIdBillResponse> FindByIdBill(FindByIdBillQuery request, CancellationToken cancellationToken = default)
            => new FindByIdBillOperation(_db).Handle(request, cancellationToken);

        public Task<FindBillDependenciesResponse> FindBillDependencies(FindBillDependenciesQuery request, CancellationToken cancellationToken = default)
            => new FindBillDependenciesOperation(_db).Handle(request, cancellationToken);

        public Task<FindBillFileResponse> FindBillFile(FindBillFileQuery request, CancellationToken cancellationToken = default)
            => new FindBillFileOperation(_db).Handle(request, cancellationToken);

        private sealed class BillCreateOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public BillCreateOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<BillCreateResponse> Handle(BillCreateCommand request, CancellationToken cancellationToken)
                {
                    Result<BillViewModel> resultModel = new Result<BillViewModel>();
                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.Model.UserId, cancellationToken);
                    if (!await CompanyAccessResolver.CanAccessEnsheabAsync(_db, access, request.Model.EnsheabId, cancellationToken)
                        || (request.Model.Id > 0 && !await CompanyAccessResolver.CanAccessBillAsync(_db, access, request.Model.Id, cancellationToken)))
                    {
                        resultModel.Status = "error";
                        resultModel.Code = "error";
                        resultModel.Message = CompanyAccessResolver.DeniedMessage;
                        return new BillCreateResponse
                        {
                            Result = resultModel
                        };
                    }
                    if (request.Model.Id > 0)
                    {
                        var billModel = await (from i in _db.Bills where i.Id == request.Model.Id select i).SingleOrDefaultAsync(cancellationToken);
                        billModel.EnsheabId = request.Model.EnsheabId;
                        billModel.CurrentReadingDate = AfaEnergyDashboard.Application.Utilities.DateTimeExtensions.ConvertShamsiToMiladi(request.Model.PersianCurrentReadingDate);
                        billModel.PreviousReadingDate = AfaEnergyDashboard.Application.Utilities.DateTimeExtensions.ConvertShamsiToMiladi(request.Model.PersianPreviousReadingDate);
                        billModel.Duration = billModel.CurrentReadingDate.Subtract(billModel.PreviousReadingDate).Days;
                        _db.Entry(billModel).State = EntityState.Modified;
                        await _db.SaveChangesAsync(cancellationToken);
                        await SaveAttachmentsAsync(billModel, request.Model, cancellationToken);
                        resultModel.Status = "edit";
                        resultModel.Code = "ok";
                        resultModel.Message = "اطلاعات با موفقیت ویرایش گردید";
                        return new BillCreateResponse
                        {
                            Result = resultModel
                        };
                    }
                    else
                    {
                        var bill = request.Model.Adapt<Domain.Bill>();
                        bill.CurrentReadingDate = AfaEnergyDashboard.Application.Utilities.DateTimeExtensions.ConvertShamsiToMiladi(request.Model.PersianCurrentReadingDate);
                        bill.PreviousReadingDate = AfaEnergyDashboard.Application.Utilities.DateTimeExtensions.ConvertShamsiToMiladi(request.Model.PersianPreviousReadingDate);
                        bill.Duration = bill.CurrentReadingDate.Subtract(bill.PreviousReadingDate).Days;
                        bill.RegisterDateTime = DateTime.Now;
                        _db.Bills.Add(bill);
                        await _db.SaveChangesAsync(cancellationToken);
                        await SaveAttachmentsAsync(bill, request.Model, cancellationToken);

                        resultModel.Body = request.Model;
                        resultModel.Status = "insert";
                        resultModel.Code = "ok";
                        resultModel.Message = "اطلاعات با موفقیت ثبت گردید";
                        return new BillCreateResponse
                        {
                            Result = resultModel
                        };
                    }
                }

                private async Task SaveAttachmentsAsync(Domain.Bill bill, BillViewModel model, CancellationToken cancellationToken)
                {
                    if (bill == null || model?.AttachmentFiles == null || model.AttachmentFiles.Count == 0)
                        return;

                    var directory = BillFileStorage.DirectoryFor(bill.Id);
                    if (!Directory.Exists(directory))
                        Directory.CreateDirectory(directory);

                    var added = false;
                    foreach (var file in model.AttachmentFiles)
                    {
                        if (file == null || file.Length == 0)
                            continue;

                        var storedName = $"{Guid.NewGuid():N}{BillFileStorage.SafeExtension(file.FileName)}";
                        await file.UploadAllFormatFileAsync(Path.Combine(directory, storedName));
                        _db.BillFiles.Add(new Domain.BillFile
                        {
                            BillId = bill.Id,
                            FileName = storedName,
                            OriginalFileName = Path.GetFileName(file.FileName),
                            ContentType = string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType,
                            RegisterDateTime = DateTime.Now,
                            UserId = model.UserId
                        });
                        added = true;
                    }

                    if (added)
                        await _db.SaveChangesAsync(cancellationToken);
                }

            }

        private sealed class BillFileDeleteOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;

                public BillFileDeleteOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<BillFileDeleteResponse> Handle(BillFileDeleteCommand request, CancellationToken cancellationToken)
                {
                    var resultModel = new Result<BillFileViewModel>();
                    var file = await _db.BillFiles.SingleOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
                    if (file == null)
                    {
                        resultModel.Status = "error";
                        resultModel.Code = "error";
                        resultModel.Message = "فایل مورد نظر یافت نشد";
                        return new BillFileDeleteResponse { Result = resultModel };
                    }

                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    if (!await CompanyAccessResolver.CanAccessBillAsync(_db, access, file.BillId, cancellationToken))
                    {
                        resultModel.Status = "error";
                        resultModel.Code = "error";
                        resultModel.Message = CompanyAccessResolver.DeniedMessage;
                        return new BillFileDeleteResponse { Result = resultModel };
                    }

                    BillFileStorage.DeleteStoredFile(file.BillId, file.FileName);
                    _db.BillFiles.Remove(file);
                    await _db.SaveChangesAsync(cancellationToken);

                    resultModel.Status = "ok";
                    resultModel.Code = "ok";
                    resultModel.Message = "فایل با موفقیت حذف گردید";
                    return new BillFileDeleteResponse { Result = resultModel };
                }
            }

        private sealed class BillDeleteOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public BillDeleteOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<BillDeleteResponse> Handle(BillDeleteCommand request, CancellationToken cancellationToken)
                {
                    Result<BillViewModel> resultModel = new Result<BillViewModel>();
                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    if (!await CompanyAccessResolver.CanAccessBillAsync(_db, access, request.Id, cancellationToken))
                    {
                        resultModel.Status = "error";
                        resultModel.Code = "error";
                        resultModel.Message = CompanyAccessResolver.DeniedMessage;
                        return new BillDeleteResponse
                        {
                            Result = resultModel
                        };
                    }
                    var chkBill = await (from i in _db.Bills where i.Id == request.Id select i).SingleOrDefaultAsync(cancellationToken);
                    if (chkBill == null)
                    {
                        resultModel.Status = "error";
                        resultModel.Code = "error";
                        resultModel.Message = "قبض مورد نظر یافت نشد";
                        return new BillDeleteResponse
                        {
                            Result = resultModel
                        };
                    }

                    var dependencies = await _db.BillEnergyCarrierItems
                        .Where(x => x.BillId == request.Id)
                        .ToListAsync(cancellationToken);
                    if (dependencies.Count > 0)
                        _db.BillEnergyCarrierItems.RemoveRange(dependencies);

                    var files = await _db.BillFiles
                        .Where(x => x.BillId == request.Id)
                        .ToListAsync(cancellationToken);
                    foreach (var file in files)
                        BillFileStorage.DeleteStoredFile(file.BillId, file.FileName);
                    if (files.Count > 0)
                        _db.BillFiles.RemoveRange(files);

                    _db.Bills.Remove(chkBill);
                    await _db.SaveChangesAsync(cancellationToken);
                    resultModel.Status = "ok";
                    resultModel.Code = "ok";
                    resultModel.Message = dependencies.Count > 0
                        ? "قبض و تمام وابستگی‌های آن با موفقیت حذف گردید"
                        : "اطلاعات با موفقیت حذف  گردید";
                    return new BillDeleteResponse
                    {
                        Result = resultModel
                    };
                }
            }

        private sealed class BillDatesImportFromExcelOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;

                public BillDatesImportFromExcelOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<BillDatesImportFromExcelResponse> Handle(BillDatesImportFromExcelCommand request, CancellationToken cancellationToken)
                {
                    var resultModel = new Result<BillImportResultViewModel>
                    {
                        Body = new BillImportResultViewModel()
                    };

                    if (request.EnsheabId <= 0)
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = "انشعاب انتخاب نشده است";
                        return new BillDatesImportFromExcelResponse { Result = resultModel };
                    }

                    if (request.File == null || request.File.Length == 0)
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = "فایل اکسل انتخاب نشده است";
                        return new BillDatesImportFromExcelResponse { Result = resultModel };
                    }

                    var extension = Path.GetExtension(request.File.FileName)?.ToLowerInvariant();
                    if (extension != ".xlsx" && extension != ".xls")
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = "فرمت فایل معتبر نیست. فقط فایل‌های xlsx و xls مجاز هستند";
                        return new BillDatesImportFromExcelResponse { Result = resultModel };
                    }

                    var ensheab = await _db.Ensheabs
                        .AsNoTracking()
                        .FirstOrDefaultAsync(x => x.Id == request.EnsheabId, cancellationToken);

                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    if (ensheab == null || !access.AllowsCompany(ensheab.CompanyId))
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = ensheab == null ? "انشعاب انتخاب‌شده یافت نشد" : CompanyAccessResolver.DeniedMessage;
                        return new BillDatesImportFromExcelResponse { Result = resultModel };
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
                        return new BillDatesImportFromExcelResponse { Result = resultModel };
                    }

                    var usedRange = worksheet.RangeUsed();
                    if (usedRange == null || usedRange.RowCount() < 1)
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = "هیچ ردیفی برای بارگذاری یافت نشد";
                        return new BillDatesImportFromExcelResponse { Result = resultModel };
                    }

                    var firstRow = usedRange.FirstRow().RowNumber();
                    var lastRow = usedRange.LastRow().RowNumber();
                    var fromDateColumn = usedRange.FirstColumn().ColumnNumber();
                    var toDateColumn = fromDateColumn + 1;

                    var dataStartRow = firstRow;
                    if (IsHeaderRow(worksheet, firstRow, fromDateColumn, toDateColumn))
                        dataStartRow = firstRow + 1;

                    if (dataStartRow > lastRow)
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = "هیچ ردیف داده‌ای برای بارگذاری یافت نشد";
                        return new BillDatesImportFromExcelResponse { Result = resultModel };
                    }

                    var existingBills = await _db.Bills
                        .Where(x => x.EnsheabId == ensheab.Id)
                        .ToListAsync(cancellationToken);

                    var billsToAdd = new List<Domain.Bill>();

                    for (var rowNumber = dataStartRow; rowNumber <= lastRow; rowNumber++)
                    {
                        var fromDateValue = GetCellValue(worksheet, rowNumber, fromDateColumn);
                        var toDateValue = GetCellValue(worksheet, rowNumber, toDateColumn);

                        if (string.IsNullOrWhiteSpace(fromDateValue) && string.IsNullOrWhiteSpace(toDateValue))
                            continue;

                        if (!TryParseDate(fromDateValue, out var previousDate))
                        {
                            resultModel.Body.Errors.Add($"ردیف {rowNumber}: تاریخ شروع «{fromDateValue}» معتبر نیست");
                            resultModel.Body.FailedCount++;
                            continue;
                        }

                        if (!TryParseDate(toDateValue, out var currentDate))
                        {
                            resultModel.Body.Errors.Add($"ردیف {rowNumber}: تاریخ پایان «{toDateValue}» معتبر نیست");
                            resultModel.Body.FailedCount++;
                            continue;
                        }

                        if (currentDate < previousDate)
                        {
                            resultModel.Body.Errors.Add($"ردیف {rowNumber}: تاریخ پایان نمی‌تواند قبل از تاریخ شروع باشد");
                            resultModel.Body.FailedCount++;
                            continue;
                        }

                        var existingBill = existingBills.FirstOrDefault(x =>
                            x.PreviousReadingDate.Date == previousDate.Date &&
                            x.CurrentReadingDate.Date == currentDate.Date);

                        if (existingBill != null)
                        {
                            resultModel.Body.SkippedCount++;
                            continue;
                        }

                        var bill = new Domain.Bill
                        {
                            EnsheabId = ensheab.Id,
                            PreviousReadingDate = previousDate,
                            CurrentReadingDate = currentDate,
                            Duration = currentDate.Date.Subtract(previousDate.Date).Days,
                            UserId = request.UserId,
                            RegisterDateTime = DateTime.Now
                        };

                        billsToAdd.Add(bill);
                        existingBills.Add(bill);
                        resultModel.Body.SuccessCount++;
                    }

                    if (resultModel.Body.SuccessCount == 0)
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = resultModel.Body.FailedCount > 0 || resultModel.Body.SkippedCount > 0
                            ? "هیچ قبضی برای ثبت یافت نشد"
                            : "هیچ ردیف معتبری برای بارگذاری یافت نشد";
                        return new BillDatesImportFromExcelResponse { Result = resultModel };
                    }

                    if (billsToAdd.Count > 0)
                    {
                        _db.Bills.AddRange(billsToAdd);
                        await _db.SaveChangesAsync(cancellationToken);
                    }

                    resultModel.Code = resultModel.Body.FailedCount > 0 || resultModel.Body.SkippedCount > 0 ? "warning" : "ok";
                    resultModel.Status = resultModel.Body.FailedCount > 0 || resultModel.Body.SkippedCount > 0 ? "warning" : "insert";
                    resultModel.Message = $"{resultModel.Body.SuccessCount} قبض برای انشعاب «{ensheab.Title}» با موفقیت بارگذاری شد";

                    if (resultModel.Body.FailedCount > 0 || resultModel.Body.SkippedCount > 0)
                    {
                        resultModel.Message += $" ({resultModel.Body.FailedCount} خطا، {resultModel.Body.SkippedCount} تکراری)";
                    }

                    return new BillDatesImportFromExcelResponse { Result = resultModel };
                }

                private static bool IsHeaderRow(IXLWorksheet worksheet, int row, int fromDateColumn, int toDateColumn)
                {
                    var fromHeader = GetCellValue(worksheet, row, fromDateColumn);
                    var toHeader = GetCellValue(worksheet, row, toDateColumn);

                    if (string.IsNullOrWhiteSpace(fromHeader) || string.IsNullOrWhiteSpace(toHeader))
                        return false;

                    if (TryParseDate(fromHeader, out _) && TryParseDate(toHeader, out _))
                        return false;

                    var normalizedFrom = ExcelTitleMatcher.NormalizeTitle(fromHeader);
                    var normalizedTo = ExcelTitleMatcher.NormalizeTitle(toHeader);

                    return normalizedFrom.Contains("تاریخ", StringComparison.OrdinalIgnoreCase) ||
                           normalizedTo.Contains("تاریخ", StringComparison.OrdinalIgnoreCase) ||
                           normalizedFrom.Contains("از", StringComparison.OrdinalIgnoreCase) ||
                           normalizedTo.Contains("تا", StringComparison.OrdinalIgnoreCase);
                }

                private static bool TryParseDate(string value, out DateTime date)
                {
                    date = default;
                    if (string.IsNullOrWhiteSpace(value))
                        return false;

                    var shamsiResult = value.CheckShamsiDateTime();
                    if (shamsiResult.IsShamsi)
                    {
                        date = shamsiResult.MiladiDate!.Value.Date;
                        return true;
                    }

                    if (DateTime.TryParse(DateTimeExtensions.PersianToEnglish(value.Trim()), CultureInfo.InvariantCulture, DateTimeStyles.None, out var miladiDate))
                    {
                        date = miladiDate.Date;
                        return true;
                    }

                    return false;
                }

                private static string GetCellValue(IXLWorksheet worksheet, int row, int column)
                {
                    var cell = worksheet.Cell(row, column);
                    if (cell.DataType == XLDataType.DateTime)
                        return cell.GetDateTime().ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);

                    return cell.GetFormattedString()?.Trim();
                }
            }

        private sealed class BillImportFromExcelOperation{
                private static readonly (string Pattern, int Score)[] BillDateColumnPatterns =
                {
                    ("از تاریخ به تاریخ", 100),
                    ("از تاریخ تا تاریخ", 100),
                    ("تاریخ به تاریخ", 95),
                    ("بازه زمانی", 90),
                    ("تاریخ قرائت پیشین", 85),
                    ("تاریخ قرائت فعلی", 85),
                    ("از تاریخ", 80),
                    ("تا تاریخ", 80)
                };

                private static bool IsBillDateColumnHeader(string header, out int score)
                {
                    score = 0;
                    if (string.IsNullOrWhiteSpace(header))
                        return false;

                    var normalizedHeader = ExcelTitleMatcher.NormalizeTitle(header);
                    foreach (var (pattern, patternScore) in BillDateColumnPatterns)
                    {
                        if (!normalizedHeader.Contains(pattern, StringComparison.OrdinalIgnoreCase))
                            continue;

                        score = Math.Max(score, patternScore);
                    }

                    return score > 0;
                }

                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;

                public BillImportFromExcelOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<BillImportFromExcelResponse> Handle(BillImportFromExcelCommand request, CancellationToken cancellationToken)
                {
                    var resultModel = new Result<BillImportResultViewModel>
                    {
                        Body = new BillImportResultViewModel()
                    };

                    if (request.EnsheabId <= 0)
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = "انشعاب انتخاب نشده است";
                        return new BillImportFromExcelResponse { Result = resultModel };
                    }

                    if (string.IsNullOrWhiteSpace(request.Subscription))
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = "شماره اشتراک وارد نشده است";
                        return new BillImportFromExcelResponse { Result = resultModel };
                    }

                    if (request.File == null || request.File.Length == 0)
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = "فایل اکسل انتخاب نشده است";
                        return new BillImportFromExcelResponse { Result = resultModel };
                    }

                    var extension = Path.GetExtension(request.File.FileName)?.ToLowerInvariant();
                    if (extension != ".xlsx" && extension != ".xls")
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = "فرمت فایل معتبر نیست. فقط فایل‌های xlsx و xls مجاز هستند";
                        return new BillImportFromExcelResponse { Result = resultModel };
                    }

                    var subscription = request.Subscription.Trim();
                    var ensheab = await _db.Ensheabs
                        .AsNoTracking()
                        .FirstOrDefaultAsync(x => x.Id == request.EnsheabId, cancellationToken);

                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    if (ensheab == null || !access.AllowsCompany(ensheab.CompanyId))
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = ensheab == null ? "انشعاب انتخاب‌شده یافت نشد" : CompanyAccessResolver.DeniedMessage;
                        return new BillImportFromExcelResponse { Result = resultModel };
                    }

                    if (!string.Equals(ensheab.Subscription?.Trim(), subscription, StringComparison.OrdinalIgnoreCase))
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = $"شماره اشتراک «{subscription}» با انشعاب انتخاب‌شده «{ensheab.Title}» مطابقت ندارد";
                        return new BillImportFromExcelResponse { Result = resultModel };
                    }

                    var ensheabBySubscription = await _db.Ensheabs
                        .AsNoTracking()
                        .Where(x => x.Subscription == subscription)
                        .ToListAsync(cancellationToken);

                    if (ensheabBySubscription.Count == 0)
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = $"انشعابی با شماره اشتراک «{subscription}» یافت نشد";
                        return new BillImportFromExcelResponse { Result = resultModel };
                    }

                    if (ensheabBySubscription.Count > 1)
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = $"بیش از یک انشعاب با شماره اشتراک «{subscription}» یافت شد";
                        return new BillImportFromExcelResponse { Result = resultModel };
                    }

                    resultModel.Body.EnsheabTitle = ensheab.Title;

                    var energyCarrierItems = await _db.EnergyCarrierItems
                        .AsNoTracking()
                        .Where(x => x.EnsheabId == ensheab.Id)
                        .ToListAsync(cancellationToken);

                    if (energyCarrierItems.Count == 0)
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = "هیچ آیتمی برای این انشعاب در سیستم ثبت نشده است";
                        return new BillImportFromExcelResponse { Result = resultModel };
                    }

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
                        return new BillImportFromExcelResponse { Result = resultModel };
                    }

                    var usedRange = worksheet.RangeUsed();
                    if (usedRange == null || usedRange.RowCount() <= 1)
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = "هیچ ردیفی برای بارگذاری یافت نشد";
                        return new BillImportFromExcelResponse { Result = resultModel };
                    }

                    var firstRow = usedRange.FirstRow().RowNumber();
                    var lastRow = usedRange.LastRow().RowNumber();
                    var firstColumn = usedRange.FirstColumn().ColumnNumber();
                    var lastColumn = usedRange.LastColumn().ColumnNumber();

                    var dateColumn = FindDateColumn(worksheet, firstRow, firstColumn, lastColumn);
                    if (dateColumn <= 0)
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = "ستون «از تاریخ به تاریخ» در فایل اکسل یافت نشد";
                        return new BillImportFromExcelResponse { Result = resultModel };
                    }

                    var columnMappings = BuildColumnMappings(
                        worksheet,
                        firstRow,
                        firstColumn,
                        lastColumn,
                        dateColumn,
                        energyCarrierItems,
                        resultModel.Body);

                    if (columnMappings.Count == 0)
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = "هیچ ستون معتبری برای آیتم‌های انشعاب در فایل اکسل یافت نشد";
                        return new BillImportFromExcelResponse { Result = resultModel };
                    }

                    var parsedRows = ParseExcelRows(
                        worksheet,
                        firstRow,
                        lastRow,
                        dateColumn,
                        columnMappings,
                        resultModel.Body);

                    if (parsedRows.Count == 0)
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = resultModel.Body.FailedCount > 0
                            ? "هیچ قبضی برای ثبت یافت نشد"
                            : "هیچ ردیف معتبری برای بارگذاری یافت نشد";
                        return new BillImportFromExcelResponse { Result = resultModel };
                    }

                    var existingBills = await _db.Bills
                        .Where(x => x.EnsheabId == ensheab.Id)
                        .ToListAsync(cancellationToken);

                    var billsToAdd = new List<Domain.Bill>();
                    var rowBills = new List<(ParsedBillRow Row, Domain.Bill Bill)>();

                    foreach (var parsedRow in parsedRows)
                    {
                        var bill = existingBills.FirstOrDefault(x =>
                            x.PreviousReadingDate.Date == parsedRow.PreviousReadingDate.Date &&
                            x.CurrentReadingDate.Date == parsedRow.CurrentReadingDate.Date);

                        if (bill == null)
                        {
                            bill = new Domain.Bill
                            {
                                EnsheabId = ensheab.Id,
                                PreviousReadingDate = parsedRow.PreviousReadingDate,
                                CurrentReadingDate = parsedRow.CurrentReadingDate,
                                Duration = parsedRow.CurrentReadingDate.Date.Subtract(parsedRow.PreviousReadingDate.Date).Days,
                                UserId = request.UserId,
                                RegisterDateTime = DateTime.Now
                            };
                            billsToAdd.Add(bill);
                            existingBills.Add(bill);
                        }

                        rowBills.Add((parsedRow, bill));
                    }

                    var existingBillIds = existingBills
                        .Where(x => x.Id > 0)
                        .Select(x => x.Id)
                        .ToList();

                    var existingBillItems = existingBillIds.Count == 0
                        ? new List<Domain.BillEnergyCarrierItem>()
                        : await _db.BillEnergyCarrierItems
                            .Where(x => x.BillId != null && existingBillIds.Contains(x.BillId.Value))
                            .ToListAsync(cancellationToken);

                    var billItemLookup = existingBillItems
                        .Where(x => x.BillId.HasValue && x.EnergyCarrierItemId.HasValue)
                        .ToDictionary(x => (x.BillId!.Value, x.EnergyCarrierItemId!.Value));

                    var billItemsToAdd = new List<Domain.BillEnergyCarrierItem>();
                    var billItemsToUpdate = new List<Domain.BillEnergyCarrierItem>();

                    await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
                    try
                    {
                        if (billsToAdd.Count > 0)
                            _db.Bills.AddRange(billsToAdd);

                        await _db.SaveChangesAsync(cancellationToken);

                        foreach (var (parsedRow, bill) in rowBills)
                        {
                            if (parsedRow.ItemValues.Count == 0)
                            {
                                resultModel.Body.Errors.Add($"ردیف {parsedRow.RowNumber}: هیچ مقدار عددی برای آیتم‌ها یافت نشد");
                                resultModel.Body.SkippedCount++;
                                continue;
                            }

                            foreach (var (energyCarrierItemId, value) in parsedRow.ItemValues)
                            {
                                if (bill.Id > 0 && billItemLookup.TryGetValue((bill.Id, energyCarrierItemId), out var existingItem))
                                {
                                    existingItem.Value = value;
                                    existingItem.RegisterDateTime = DateTime.Now;
                                    billItemsToUpdate.Add(existingItem);
                                    continue;
                                }

                                billItemsToAdd.Add(new Domain.BillEnergyCarrierItem
                                {
                                    BillId = bill.Id,
                                    EnergyCarrierItemId = energyCarrierItemId,
                                    Value = value,
                                    RegisterDateTime = DateTime.Now
                                });
                            }

                            resultModel.Body.SuccessCount++;
                        }

                        if (billItemsToAdd.Count > 0)
                            _db.BillEnergyCarrierItems.AddRange(billItemsToAdd);

                        if (billItemsToUpdate.Count > 0)
                            _db.BillEnergyCarrierItems.UpdateRange(billItemsToUpdate);

                        await _db.SaveChangesAsync(cancellationToken);
                        await transaction.CommitAsync(cancellationToken);
                    }
                    catch
                    {
                        await transaction.RollbackAsync(cancellationToken);
                        throw;
                    }

                    if (resultModel.Body.SuccessCount == 0)
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = resultModel.Body.FailedCount > 0 || resultModel.Body.SkippedCount > 0
                            ? "هیچ قبضی برای ثبت یافت نشد"
                            : "هیچ ردیف معتبری برای بارگذاری یافت نشد";
                        return new BillImportFromExcelResponse { Result = resultModel };
                    }

                    resultModel.Code = resultModel.Body.FailedCount > 0 || resultModel.Body.SkippedCount > 0 ? "warning" : "ok";
                    resultModel.Status = resultModel.Body.FailedCount > 0 || resultModel.Body.SkippedCount > 0 ? "warning" : "insert";
                    resultModel.Message = $"{resultModel.Body.SuccessCount} قبض برای انشعاب «{ensheab.Title}» با موفقیت بارگذاری شد";

                    if (resultModel.Body.FailedCount > 0 || resultModel.Body.SkippedCount > 0)
                    {
                        resultModel.Message += $" ({resultModel.Body.FailedCount} خطا، {resultModel.Body.SkippedCount} رد شده)";
                    }

                    return new BillImportFromExcelResponse { Result = resultModel };
                }

                private static int FindDateColumn(IXLWorksheet worksheet, int headerRow, int firstColumn, int lastColumn)
                {
                    var bestColumn = -1;
                    var bestScore = -1;

                    for (var column = firstColumn; column <= lastColumn; column++)
                    {
                        var header = GetCellValue(worksheet, headerRow, column);
                        if (!IsBillDateColumnHeader(header, out var score))
                            continue;

                        if (score > bestScore)
                        {
                            bestScore = score;
                            bestColumn = column;
                        }
                    }

                    return bestColumn;
                }

                private static List<ColumnMapping> BuildColumnMappings(
                    IXLWorksheet worksheet,
                    int headerRow,
                    int firstColumn,
                    int lastColumn,
                    int dateColumn,
                    List<Domain.EnergyCarrierItems> energyCarrierItems,
                    BillImportResultViewModel resultBody)
                {
                    var mappings = new List<ColumnMapping>();
                    var usedItemIds = new HashSet<long>();

                    for (var column = firstColumn; column <= lastColumn; column++)
                    {
                        if (column == dateColumn)
                            continue;

                        var header = GetCellValue(worksheet, headerRow, column);
                        if (string.IsNullOrWhiteSpace(header))
                            continue;

                        if (IsBillDateColumnHeader(header, out _))
                            continue;

                        var matchedItem = ExcelTitleMatcher.FindBestMatch(header, energyCarrierItems, x => x.Title);
                        if (matchedItem == null || IsBillDateColumnHeader(matchedItem.Title, out _))
                        {
                            if (matchedItem == null)
                                resultBody.UnmatchedColumns.Add(header);
                            continue;
                        }

                        if (!usedItemIds.Add(matchedItem.Id))
                        {
                            resultBody.Errors.Add($"ستون «{header}» به آیتم «{matchedItem.Title}» نگاشت شد، اما این آیتم قبلاً به ستون دیگری اختصاص یافته است");
                            continue;
                        }

                        mappings.Add(new ColumnMapping
                        {
                            ExcelColumn = column,
                            ExcelHeader = header,
                            Item = matchedItem
                        });
                        resultBody.MatchedColumns.Add($"{header} → {matchedItem.Title}");
                    }

                    return mappings;
                }

                private static List<ParsedBillRow> ParseExcelRows(
                    IXLWorksheet worksheet,
                    int firstRow,
                    int lastRow,
                    int dateColumn,
                    IReadOnlyList<ColumnMapping> columnMappings,
                    BillImportResultViewModel resultBody)
                {
                    var parsedRows = new List<ParsedBillRow>();

                    for (var rowNumber = firstRow + 1; rowNumber <= lastRow; rowNumber++)
                    {
                        var dateRangeValue = GetCellValue(worksheet, rowNumber, dateColumn);
                        if (string.IsNullOrWhiteSpace(dateRangeValue))
                            continue;

                        if (!TryParseDateRange(dateRangeValue, out var previousDate, out var currentDate, out var dateError))
                        {
                            resultBody.Errors.Add($"ردیف {rowNumber}: {dateError}");
                            resultBody.FailedCount++;
                            continue;
                        }

                        var itemValues = new Dictionary<long, long>();
                        foreach (var mapping in columnMappings)
                        {
                            var cellValue = GetCellValue(worksheet, rowNumber, mapping.ExcelColumn);
                            if (!TryParseItemValue(cellValue, out var value))
                                continue;

                            itemValues[mapping.Item.Id] = value;
                        }

                        parsedRows.Add(new ParsedBillRow
                        {
                            RowNumber = rowNumber,
                            PreviousReadingDate = previousDate,
                            CurrentReadingDate = currentDate,
                            ItemValues = itemValues
                        });
                    }

                    return parsedRows;
                }

                private static bool TryParseItemValue(string cellValue, out long value)
                {
                    if (string.IsNullOrWhiteSpace(cellValue))
                    {
                        value = 0;
                        return false;
                    }

                    if (TryParseDateRange(cellValue, out _, out _, out _))
                    {
                        value = 0;
                        return false;
                    }

                    var normalized = DateTimeExtensions.PersianToEnglish(cellValue.Trim());
                    if (normalized.CheckShamsiDateTime().IsShamsi)
                    {
                        value = 0;
                        return false;
                    }

                    return TryParseLongValue(cellValue, out value);
                }

                private static bool TryParseDateRange(
                    string value,
                    out DateTime previousDate,
                    out DateTime currentDate,
                    out string error)
                {
                    previousDate = default;
                    currentDate = default;
                    error = null;

                    if (string.IsNullOrWhiteSpace(value))
                    {
                        error = "بازه تاریخ خالی است";
                        return false;
                    }

                    var normalized = DateTimeExtensions.PersianToEnglish(value.Trim());
                    normalized = Regex.Replace(normalized, @"\s+", " ");
                    normalized = normalized
                        .Replace("از ", string.Empty, StringComparison.OrdinalIgnoreCase)
                        .Replace("–", "-")
                        .Replace("—", "-");

                    string[] parts = null;
                    foreach (var separator in new[] { " - ", " تا ", " | ", "-", "|" })
                    {
                        if (!normalized.Contains(separator, StringComparison.Ordinal))
                            continue;

                        parts = normalized.Split(separator, 2, StringSplitOptions.TrimEntries);
                        if (parts.Length == 2)
                            break;
                    }

                    if (parts == null || parts.Length < 2)
                    {
                        error = $"فرمت بازه تاریخ «{value}» معتبر نیست";
                        return false;
                    }

                    if (!TryParseDate(parts[0], out previousDate))
                    {
                        error = $"تاریخ شروع «{parts[0]}» معتبر نیست";
                        return false;
                    }

                    if (!TryParseDate(parts[1], out currentDate))
                    {
                        error = $"تاریخ پایان «{parts[1]}» معتبر نیست";
                        return false;
                    }

                    if (currentDate < previousDate)
                    {
                        error = "تاریخ پایان نمی‌تواند قبل از تاریخ شروع باشد";
                        return false;
                    }

                    return true;
                }

                private static bool TryParseDate(string value, out DateTime date)
                {
                    date = default;
                    if (string.IsNullOrWhiteSpace(value))
                        return false;

                    var shamsiResult = value.CheckShamsiDateTime();
                    if (shamsiResult.IsShamsi)
                    {
                        date = shamsiResult.MiladiDate!.Value.Date;
                        return true;
                    }

                    if (DateTime.TryParse(DateTimeExtensions.PersianToEnglish(value.Trim()), CultureInfo.InvariantCulture, DateTimeStyles.None, out var miladiDate))
                    {
                        date = miladiDate.Date;
                        return true;
                    }

                    return false;
                }

                private static bool TryParseLongValue(string cellValue, out long value)
                {
                    value = 0;
                    if (string.IsNullOrWhiteSpace(cellValue))
                        return false;

                    var normalized = DateTimeExtensions.PersianToEnglish(cellValue.Trim())
                        .Replace(",", string.Empty)
                        .Replace("،", string.Empty);

                    if (long.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
                        return true;

                    if (decimal.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out var decimalValue))
                    {
                        value = (long)Math.Round(decimalValue, MidpointRounding.AwayFromZero);
                        return true;
                    }

                    return false;
                }

                private static string GetCellValue(IXLWorksheet worksheet, int row, int column)
                {
                    var cell = worksheet.Cell(row, column);
                    if (cell.DataType == XLDataType.DateTime)
                        return cell.GetDateTime().ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);

                    return cell.GetFormattedString()?.Trim();
                }

                private sealed class ColumnMapping
                {
                    public int ExcelColumn { get; set; }
                    public string ExcelHeader { get; set; }
                    public Domain.EnergyCarrierItems Item { get; set; }
                }

                private sealed class ParsedBillRow
                {
                    public int RowNumber { get; set; }
                    public DateTime PreviousReadingDate { get; set; }
                    public DateTime CurrentReadingDate { get; set; }
                    public Dictionary<long, long> ItemValues { get; set; } = new Dictionary<long, long>();
                }
            }

        private sealed class BillValuesImportFromExcelOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;

                public BillValuesImportFromExcelOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<BillValuesImportFromExcelResponse> Handle(BillValuesImportFromExcelCommand request, CancellationToken cancellationToken)
                {
                    var resultModel = new Result<BillImportResultViewModel>
                    {
                        Body = new BillImportResultViewModel()
                    };

                    if (string.IsNullOrWhiteSpace(request.Subscription))
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = "شماره اشتراک وارد نشده است";
                        return new BillValuesImportFromExcelResponse { Result = resultModel };
                    }

                    if (request.File == null || request.File.Length == 0)
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = "فایل اکسل انتخاب نشده است";
                        return new BillValuesImportFromExcelResponse { Result = resultModel };
                    }

                    var extension = Path.GetExtension(request.File.FileName)?.ToLowerInvariant();
                    if (extension != ".xlsx" && extension != ".xls")
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = "فرمت فایل معتبر نیست. فقط فایل‌های xlsx و xls مجاز هستند";
                        return new BillValuesImportFromExcelResponse { Result = resultModel };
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
                        return new BillValuesImportFromExcelResponse { Result = resultModel };
                    }

                    var duplicateSubscriptionCount = await _db.Ensheabs
                        .WhereAllowed(access)
                        .CountAsync(x => x.Subscription == subscription, cancellationToken);

                    if (duplicateSubscriptionCount > 1)
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = $"بیش از یک انشعاب با شماره اشتراک «{subscription}» یافت شد";
                        return new BillValuesImportFromExcelResponse { Result = resultModel };
                    }

                    resultModel.Body.EnsheabTitle = ensheab.Title;

                    var energyCarrierItems = await _db.EnergyCarrierItems
                        .AsNoTracking()
                        .Where(x => x.EnsheabId == ensheab.Id)
                        .ToListAsync(cancellationToken);

                    if (energyCarrierItems.Count == 0)
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = "هیچ آیتمی برای این انشعاب در سیستم ثبت نشده است";
                        return new BillValuesImportFromExcelResponse { Result = resultModel };
                    }

                    var bills = await _db.Bills
                        .Where(x => x.EnsheabId == ensheab.Id)
                        .OrderBy(x => x.CurrentReadingDate)
                        .ThenBy(x => x.PreviousReadingDate)
                        .ThenBy(x => x.Id)
                        .ToListAsync(cancellationToken);

                    if (bills.Count == 0)
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = "هیچ قبضی برای این انشعاب در سیستم ثبت نشده است";
                        return new BillValuesImportFromExcelResponse { Result = resultModel };
                    }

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
                        return new BillValuesImportFromExcelResponse { Result = resultModel };
                    }

                    var usedRange = worksheet.RangeUsed();
                    if (usedRange == null || usedRange.RowCount() <= 1)
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = "هیچ ردیفی برای بارگذاری یافت نشد";
                        return new BillValuesImportFromExcelResponse { Result = resultModel };
                    }

                    var headerRow = usedRange.FirstRow().RowNumber();
                    var lastRow = usedRange.LastRow().RowNumber();
                    var firstColumn = usedRange.FirstColumn().ColumnNumber();
                    var lastColumn = usedRange.LastColumn().ColumnNumber();

                    var columnMappings = BuildColumnMappings(
                        worksheet,
                        headerRow,
                        firstColumn,
                        lastColumn,
                        energyCarrierItems,
                        resultModel.Body);

                    if (columnMappings.Count == 0)
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = "هیچ ستون معتبری برای آیتم‌های انشعاب در فایل اکسل یافت نشد";
                        return new BillValuesImportFromExcelResponse { Result = resultModel };
                    }

                    var dataRows = ParseDataRows(
                        worksheet,
                        headerRow,
                        lastRow,
                        firstColumn,
                        lastColumn,
                        columnMappings,
                        resultModel.Body);

                    if (dataRows.Count == 0)
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = resultModel.Body.FailedCount > 0
                            ? "هیچ قبضی برای ثبت یافت نشد"
                            : "هیچ ردیف معتبری برای بارگذاری یافت نشد";
                        return new BillValuesImportFromExcelResponse { Result = resultModel };
                    }

                    if (dataRows.Count > bills.Count)
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = $"تعداد ردیف‌های اکسل ({dataRows.Count}) بیشتر از تعداد قبوض موجود ({bills.Count}) است";
                        return new BillValuesImportFromExcelResponse { Result = resultModel };
                    }

                    var hasFewerRowsThanBills = dataRows.Count < bills.Count;
                    if (hasFewerRowsThanBills)
                    {
                        resultModel.Body.Errors.Add(
                            $"تعداد ردیف‌های اکسل ({dataRows.Count}) کمتر از تعداد قبوض موجود ({bills.Count}) است؛ فقط {dataRows.Count} قبض اول به‌روزرسانی می‌شود");
                    }

                    var billIds = bills.Select(x => x.Id).ToList();
                    var existingBillItems = await _db.BillEnergyCarrierItems
                        .Where(x => x.BillId != null && billIds.Contains(x.BillId.Value))
                        .ToListAsync(cancellationToken);

                    var billItemLookup = existingBillItems
                        .Where(x => x.BillId.HasValue && x.EnergyCarrierItemId.HasValue)
                        .ToDictionary(x => (x.BillId!.Value, x.EnergyCarrierItemId!.Value));

                    var billItemsToAdd = new List<Domain.BillEnergyCarrierItem>();
                    var billItemsToUpdate = new List<Domain.BillEnergyCarrierItem>();

                    await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
                    try
                    {
                        for (var i = 0; i < dataRows.Count; i++)
                        {
                            var dataRow = dataRows[i];
                            var bill = bills[i];

                            if (dataRow.ItemValues.Count == 0)
                            {
                                resultModel.Body.Errors.Add($"ردیف {dataRow.RowNumber}: هیچ مقدار عددی برای آیتم‌ها یافت نشد");
                                resultModel.Body.SkippedCount++;
                                continue;
                            }

                            foreach (var (energyCarrierItemId, value) in dataRow.ItemValues)
                            {
                                if (billItemLookup.TryGetValue((bill.Id, energyCarrierItemId), out var existingItem))
                                {
                                    existingItem.Value = value;
                                    existingItem.RegisterDateTime = DateTime.Now;
                                    billItemsToUpdate.Add(existingItem);
                                    continue;
                                }

                                var newItem = new Domain.BillEnergyCarrierItem
                                {
                                    BillId = bill.Id,
                                    EnergyCarrierItemId = energyCarrierItemId,
                                    Value = value,
                                    RegisterDateTime = DateTime.Now
                                };
                                billItemsToAdd.Add(newItem);
                                billItemLookup[(bill.Id, energyCarrierItemId)] = newItem;
                            }

                            resultModel.Body.SuccessCount++;
                        }

                        if (billItemsToAdd.Count > 0)
                            _db.BillEnergyCarrierItems.AddRange(billItemsToAdd);

                        if (billItemsToUpdate.Count > 0)
                            _db.BillEnergyCarrierItems.UpdateRange(billItemsToUpdate);

                        await _db.SaveChangesAsync(cancellationToken);
                        await transaction.CommitAsync(cancellationToken);
                    }
                    catch
                    {
                        await transaction.RollbackAsync(cancellationToken);
                        throw;
                    }

                    if (resultModel.Body.SuccessCount == 0)
                    {
                        resultModel.Code = "error";
                        resultModel.Status = "error";
                        resultModel.Message = resultModel.Body.FailedCount > 0 || resultModel.Body.SkippedCount > 0
                            ? "هیچ قبضی برای ثبت یافت نشد"
                            : "هیچ ردیف معتبری برای بارگذاری یافت نشد";
                        return new BillValuesImportFromExcelResponse { Result = resultModel };
                    }

                    var hasWarnings = resultModel.Body.FailedCount > 0
                        || resultModel.Body.SkippedCount > 0
                        || hasFewerRowsThanBills
                        || resultModel.Body.UnmatchedColumns.Count > 0;

                    resultModel.Code = hasWarnings ? "warning" : "ok";
                    resultModel.Status = hasWarnings ? "warning" : "insert";
                    resultModel.Message = $"{resultModel.Body.SuccessCount} قبض برای انشعاب «{ensheab.Title}» با موفقیت بارگذاری شد";

                    if (resultModel.Body.FailedCount > 0 || resultModel.Body.SkippedCount > 0)
                    {
                        resultModel.Message += $" ({resultModel.Body.FailedCount} خطا، {resultModel.Body.SkippedCount} رد شده)";
                    }

                    return new BillValuesImportFromExcelResponse { Result = resultModel };
                }

                private static List<ColumnMapping> BuildColumnMappings(
                    IXLWorksheet worksheet,
                    int headerRow,
                    int firstColumn,
                    int lastColumn,
                    List<Domain.EnergyCarrierItems> energyCarrierItems,
                    BillImportResultViewModel resultBody)
                {
                    var mappings = new List<ColumnMapping>();
                    var usedItemIds = new HashSet<long>();

                    for (var column = firstColumn; column <= lastColumn; column++)
                    {
                        var header = GetCellValue(worksheet, headerRow, column);
                        if (string.IsNullOrWhiteSpace(header))
                            continue;

                        var matchedItem = ExcelTitleMatcher.FindBestMatchWithThreshold(header, energyCarrierItems, x => x.Title);
                        if (matchedItem == null)
                        {
                            resultBody.UnmatchedColumns.Add(header);
                            continue;
                        }

                        if (!usedItemIds.Add(matchedItem.Id))
                        {
                            resultBody.Errors.Add($"ستون «{header}» به آیتم «{matchedItem.Title}» نگاشت شد، اما این آیتم قبلاً به ستون دیگری اختصاص یافته است");
                            continue;
                        }

                        mappings.Add(new ColumnMapping
                        {
                            ExcelColumn = column,
                            ExcelHeader = header,
                            Item = matchedItem
                        });
                        resultBody.MatchedColumns.Add($"{header} → {matchedItem.Title}");
                    }

                    return mappings;
                }

                private static List<ParsedDataRow> ParseDataRows(
                    IXLWorksheet worksheet,
                    int headerRow,
                    int lastRow,
                    int firstColumn,
                    int lastColumn,
                    IReadOnlyList<ColumnMapping> columnMappings,
                    BillImportResultViewModel resultBody)
                {
                    var parsedRows = new List<ParsedDataRow>();

                    for (var rowNumber = headerRow + 1; rowNumber <= lastRow; rowNumber++)
                    {
                        if (IsEmptyRow(worksheet, rowNumber, firstColumn, lastColumn))
                            continue;

                        var itemValues = new Dictionary<long, long>();
                        foreach (var mapping in columnMappings)
                        {
                            var cellValue = GetCellValue(worksheet, rowNumber, mapping.ExcelColumn);
                            if (!TryParseLongValue(cellValue, out var value))
                                continue;

                            itemValues[mapping.Item.Id] = value;
                        }

                        parsedRows.Add(new ParsedDataRow
                        {
                            RowNumber = rowNumber,
                            ItemValues = itemValues
                        });
                    }

                    return parsedRows;
                }

                private static bool IsEmptyRow(IXLWorksheet worksheet, int rowNumber, int firstColumn, int lastColumn)
                {
                    for (var column = firstColumn; column <= lastColumn; column++)
                    {
                        if (!string.IsNullOrWhiteSpace(GetCellValue(worksheet, rowNumber, column)))
                            return false;
                    }

                    return true;
                }

                private static bool TryParseLongValue(string cellValue, out long value)
                {
                    value = 0;
                    if (string.IsNullOrWhiteSpace(cellValue))
                        return false;

                    var normalized = DateTimeExtensions.PersianToEnglish(cellValue.Trim())
                        .Replace(",", string.Empty)
                        .Replace("،", string.Empty);

                    if (long.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
                        return true;

                    if (decimal.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out var decimalValue))
                    {
                        value = (long)Math.Round(decimalValue, MidpointRounding.AwayFromZero);
                        return true;
                    }

                    return false;
                }

                private static string GetCellValue(IXLWorksheet worksheet, int row, int column)
                {
                    var cell = worksheet.Cell(row, column);
                    if (cell.DataType == XLDataType.DateTime)
                        return cell.GetDateTime().ToString("yyyy/MM/dd", CultureInfo.InvariantCulture);

                    return cell.GetFormattedString()?.Trim();
                }

                private sealed class ColumnMapping
                {
                    public int ExcelColumn { get; set; }
                    public string ExcelHeader { get; set; }
                    public Domain.EnergyCarrierItems Item { get; set; }
                }

                private sealed class ParsedDataRow
                {
                    public int RowNumber { get; set; }
                    public Dictionary<long, long> ItemValues { get; set; } = new Dictionary<long, long>();
                }
            }

        private sealed class FindAllPagingBillOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindAllPagingBillOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindAllPagingBillResponse> Handle(FindAllPagingBillQuery request, CancellationToken cancellationToken)
                {
                    Result<List<BillViewModel>> model = new Result<List<BillViewModel>>();
                    if (string.IsNullOrEmpty(request.search))
                        request.search = "";

                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    var bills = _db.Bills.Include(x => x.Ensheab).Include(x => x.Ensheab.Company).Include(x => x.Ensheab.EnergyCarrier).WhereAllowed(access).Where(x => x.Ensheab.EnergyCarrier.Name.Contains(request.search) || x.Ensheab.Title.Contains(request.search)).OrderByDescending(x => x.RegisterDateTime);
                    var billList = await bills
                                            .Select(x => new BillViewModel
                                            {
                                                Id = x.Id,
                                                PreviousReadingDate = x.PreviousReadingDate,
                                                CurrentReadingDate = x.CurrentReadingDate,
                                                Duration = x.Duration,
                                                EnergyCarrierId = x.Ensheab.EnergyCarrierId,
                                                EnergyCarrier = x.Ensheab.EnergyCarrierId > 0 ? x.Ensheab.EnergyCarrier.Name : "",
                                                Company = x.Ensheab.CompanyId > 0 ? x.Ensheab.Company.Name : "",
                                                ConsumptionTypeId = x.Ensheab.ConsumptionTypeId,
                                                ConsumptionType = x.Ensheab.ConsumptionTypeId > 0 ? x.Ensheab.ConsumptionType.Title : "",
                                                EnsheabId = x.EnsheabId,
                                                Ensheab = x.EnsheabId > 0 ? x.Ensheab.Title : "",
                                                RegisterDateTime = x.RegisterDateTime,
                                                UserId = x.UserId,
                                                Subscription = x.EnsheabId > 0 ? x.Ensheab.Subscription: ""
                                            }).AsNoTracking().ToListAsync(cancellationToken);

                    var billIds = billList.Select(x => x.Id).ToList();
                    if (billIds.Count > 0)
                    {
                        var grouped = await _db.BillFiles.AsNoTracking()
                            .Where(x => billIds.Contains(x.BillId))
                            .OrderBy(x => x.Id)
                            .Select(x => new { x.BillId, x.Id, x.OriginalFileName, x.FileName })
                            .ToListAsync(cancellationToken);

                        foreach (var bill in billList)
                        {
                            bill.Files = grouped
                                .Where(x => x.BillId == bill.Id)
                                .Select(x => new BillFileViewModel
                                {
                                    Id = x.Id,
                                    OriginalFileName = x.OriginalFileName,
                                    FileName = x.FileName
                                })
                                .ToList();
                            bill.FilesSummary = BillFileStorage.BuildSummary(bill.Files);
                        }
                    }

                    model.Body = billList;

                    return new FindAllPagingBillResponse
                    {
                        Bill = model,
                        Total = bills.Count()
                    };
                }
            }

        private sealed class FindAllBillOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindAllBillOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindAllBillResponse> Handle(FindAllBillQuery request, CancellationToken cancellationToken)
                {
                    Result<List<BillViewModel>> model = new Result<List<BillViewModel>>();
                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    var bills = _db.Bills.Include(x => x.Ensheab).Include(x => x.Ensheab.EnergyCarrier).WhereAllowed(access).OrderByDescending(x => x.RegisterDateTime);
                    var billsList = await bills
                                            .Select(x => new BillViewModel
                                            {
                                                Id = x.Id,
                                                CurrentReadingDate = x.CurrentReadingDate,
                                                Duration = x.Duration,
                                                EnergyCarrierId = x.Ensheab.EnergyCarrierId,
                                                EnsheabId = x.EnsheabId,
                                                Ensheab = x.EnsheabId > 0 ? x.Ensheab.Title : "",
                                                RegisterDateTime = x.RegisterDateTime,
                                                UserId = x.UserId,
                                            }).AsNoTracking().ToListAsync(cancellationToken);

                    model.Body = billsList;

                    return new FindAllBillResponse
                    {
                        Bill = model
                    };
                }
            }

        private sealed class FindBillInfoOperation{
                private readonly AfaEnergyDashboard.Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindBillInfoOperation(AfaEnergyDashboard.Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindBillInfoResponse> Handle(FindBillInfoQuery request, CancellationToken cancellationToken)
                {
                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    var model = await _db.Bills.Include(x => x.Ensheab).Include(x => x.Ensheab.EnergyCarrier).Include(x => x.Ensheab.ConsumptionType).WhereAllowed(access).SingleOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
                    if (model == null)
                    {
                        return new FindBillInfoResponse();
                    }
                    return new FindBillInfoResponse
                    {
                        BillResult = new BillViewModel
                        {
                            Id = model.Id,
                            EnsheabId = model.EnsheabId > 0 ? model.Ensheab.Id : 0,
                            ConsumptionTypeId = model.EnsheabId > 0 ? model.Ensheab.ConsumptionTypeId : 0,
                            Duration = model.Duration,
                            Subscription = model.EnsheabId > 0 ? model.Ensheab.Subscription : "",
                            EnergyCarrierId = model.EnsheabId > 0 ? model.Ensheab.EnergyCarrierId : 0,
                            ConsumptionType = model.EnsheabId > 0 ? (model.Ensheab.ConsumptionTypeId > 0 ? model.Ensheab.ConsumptionType.Title : "") : "",
                            CurrentReadingDate = model.CurrentReadingDate,
                            PreviousReadingDate = model.PreviousReadingDate,
                            EnergyCarrier = model.EnsheabId > 0 ? (model.Ensheab.EnergyCarrierId > 0 ? model.Ensheab.EnergyCarrier.Name : "") : "",
                        }
                    };
                }
            }

        private sealed class FindByIdBillOperation{
                private readonly AfaEnergyDashboard.Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindByIdBillOperation(AfaEnergyDashboard.Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindByIdBillResponse> Handle(FindByIdBillQuery request, CancellationToken cancellationToken)
                {
                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    var model = await _db.Bills.Include(x => x.Ensheab).Include(x => x.Ensheab.EnergyCarrier).WhereAllowed(access).SingleOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
                    if (model == null)
                    {
                        return new FindByIdBillResponse();
                    }

                    var viewModel = model.Adapt<BillViewModel>();
                    viewModel.Files = await _db.BillFiles.AsNoTracking()
                        .Where(x => x.BillId == model.Id)
                        .OrderBy(x => x.Id)
                        .Select(x => new BillFileViewModel
                        {
                            Id = x.Id,
                            OriginalFileName = x.OriginalFileName,
                            FileName = x.FileName,
                            ContentType = x.ContentType
                        })
                        .ToListAsync(cancellationToken);

                    return new FindByIdBillResponse
                    {
                        BillResult = viewModel
                    };
                }
            }

        private sealed class FindBillDependenciesOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;

                public FindBillDependenciesOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindBillDependenciesResponse> Handle(FindBillDependenciesQuery request, CancellationToken cancellationToken)
                {
                    var resultModel = new Result<BillDependenciesViewModel>();
                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    if (!await CompanyAccessResolver.CanAccessBillAsync(_db, access, request.Id, cancellationToken))
                    {
                        resultModel.Status = "error";
                        resultModel.Code = "error";
                        resultModel.Message = CompanyAccessResolver.DeniedMessage;
                        return new FindBillDependenciesResponse { Result = resultModel };
                    }

                    var exists = await _db.Bills.AsNoTracking().AnyAsync(x => x.Id == request.Id, cancellationToken);
                    if (!exists)
                    {
                        resultModel.Status = "error";
                        resultModel.Code = "error";
                        resultModel.Message = "قبض مورد نظر یافت نشد";
                        return new FindBillDependenciesResponse { Result = resultModel };
                    }

                    var fileCount = await _db.BillFiles.AsNoTracking()
                        .CountAsync(x => x.BillId == request.Id, cancellationToken);

                    var titles = await _db.BillEnergyCarrierItems.AsNoTracking()
                        .Where(x => x.BillId == request.Id)
                        .OrderBy(x => x.EnergyCarrierItem.DisplayOrder)
                        .Select(x => x.EnergyCarrierItem.Title)
                        .ToListAsync(cancellationToken);

                    resultModel.Status = "ok";
                    resultModel.Code = "ok";
                    resultModel.Body = new BillDependenciesViewModel
                    {
                        Count = titles.Count,
                        FileCount = fileCount,
                        Titles = titles
                    };
                    return new FindBillDependenciesResponse { Result = resultModel };
                }
            }

        private sealed class FindBillFileOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;

                public FindBillFileOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindBillFileResponse> Handle(FindBillFileQuery request, CancellationToken cancellationToken)
                {
                    var file = await _db.BillFiles.AsNoTracking()
                        .SingleOrDefaultAsync(x => x.Id == request.Id, cancellationToken);
                    if (file == null)
                        return new FindBillFileResponse();

                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    if (!await CompanyAccessResolver.CanAccessBillAsync(_db, access, file.BillId, cancellationToken))
                        return new FindBillFileResponse();

                    return new FindBillFileResponse
                    {
                        BillId = file.BillId,
                        File = new BillFileViewModel
                        {
                            Id = file.Id,
                            FileName = file.FileName,
                            OriginalFileName = file.OriginalFileName,
                            ContentType = file.ContentType
                        }
                    };
                }
            }

    }
}
