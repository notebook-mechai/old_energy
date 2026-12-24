using AfaEnergyDashboard.Application.CompanyAccess;
using AfaEnergyDashboard.Application.Report.ViewModels;
using AfaEnergyDashboard.Infrastructure.PostgreSqlContext;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace AfaEnergyDashboard.Application.Report
{

public class FindChartReportQuery
{
        public long[] ensheabIds { get; set; }
        public long[] itemIds { get; set; }
        public long[] itemChartIds { get; set; }
        public int year { get; set; }
        public string month { get; set; }
        public List<ChartConfigViewModel> chartConfigs { get; set; }
        public List<StatSelectionViewModel> stats { get; set; }
        public List<long> CompareItemIds { get; set; }
        public string UserId { get; set; }
    }

public class FindChartReportResponse
    {
        public List<BillReportChartViewModel> CompareChart { get; set; } = new();
        public List<BillReportChartViewModel> ChartBillReports { get; set; } = new();
        public BillReportChartViewModel BillReports { get; set; } = new();
    }

public class FindOverviewReportQuery
{
        public long EnergyCarrierId { get; set; }
        public int Year { get; set; }
        public string UserId { get; set; }
    }

public class FindTableReportQuery
{
        public long[] ensheabIds { get; set; }
        public long[] itemIds { get; set; }
        public int year { get; set; }
        public string UserId { get; set; }
    }

public class FindTableReportResponse
    {
        public List<BillReportViewModel> BillReports { get; set; }
    }

    public class ReportService : IReportService
    {
        private readonly AfaEnergyDashboardPostgreDbContext _db;

        public ReportService(AfaEnergyDashboardPostgreDbContext db)
        {
            _db = db;
        }

        public Task<FindChartReportResponse> FindChartReport(FindChartReportQuery request, CancellationToken cancellationToken = default)
            => new FindChartReportOperation(_db).Handle(request, cancellationToken);

        public Task<OverviewReportViewModel> FindOverviewReport(FindOverviewReportQuery request, CancellationToken cancellationToken = default)
            => new FindOverviewReportOperation(_db).Handle(request, cancellationToken);

        public Task<FindTableReportResponse> FindTableReport(FindTableReportQuery request, CancellationToken cancellationToken = default)
            => new FindTableReportOperation(_db).Handle(request, cancellationToken);

        private sealed class FindChartReportOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindChartReportOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindChartReportResponse> Handle(FindChartReportQuery request, CancellationToken cancellationToken)
                {
                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    request.ensheabIds = await CompanyAccessResolver.FilterEnsheabIdsAsync(_db, access, request.ensheabIds, cancellationToken);
                    request.itemIds = await CompanyAccessResolver.FilterItemIdsAsync(_db, access, request.itemIds, cancellationToken);
                    request.itemChartIds = await CompanyAccessResolver.FilterItemIdsAsync(_db, access, request.itemChartIds, cancellationToken);
                    request.CompareItemIds = request.CompareItemIds == null
                        ? new List<long>()
                        : (await CompanyAccessResolver.FilterItemIdsAsync(_db, access, request.CompareItemIds, cancellationToken)).ToList();
                    request.chartConfigs ??= new List<ChartConfigViewModel>();
                    request.stats ??= new List<StatSelectionViewModel>();

                    var orderedItemIds = request.CompareItemIds
                        .Concat(request.chartConfigs.Select(x => x.ItemId))
                        .Concat(request.stats.Select(x => x.ItemId))
                        .Distinct()
                        .ToList();
                    var itemOrders = await _db.EnergyCarrierItems
                        .Where(x => orderedItemIds.Contains(x.Id))
                        .Select(x => new { x.Id, x.DisplayOrder, x.Title })
                        .ToDictionaryAsync(x => x.Id, cancellationToken);

                    int ItemSortKey(long itemId) =>
                        itemOrders.TryGetValue(itemId, out var item) ? item.DisplayOrder : int.MaxValue;
                    string ItemSortTitle(long itemId) =>
                        itemOrders.TryGetValue(itemId, out var item) ? item.Title ?? string.Empty : string.Empty;

                    request.CompareItemIds = request.CompareItemIds
                        .OrderBy(ItemSortKey)
                        .ThenBy(ItemSortTitle)
                        .ThenBy(id => id)
                        .ToList();
                    request.chartConfigs = request.chartConfigs
                        .OrderBy(x => ItemSortKey(x.ItemId))
                        .ThenBy(x => ItemSortTitle(x.ItemId))
                        .ThenBy(x => x.ItemId)
                        .ToList();
                    request.stats = request.stats
                        .Select((stat, index) => new { stat, index })
                        .OrderBy(x => ItemSortKey(x.stat.ItemId))
                        .ThenBy(x => ItemSortTitle(x.stat.ItemId))
                        .ThenBy(x => x.stat.ItemId)
                        .ThenBy(x => x.index)
                        .Select(x => x.stat)
                        .ToList();

                    if (string.IsNullOrWhiteSpace(request.month))
                    {
                        var calendar = new PersianCalendar();
                        var now = DateTime.Now;
                        var monthNumber = request.year == calendar.GetYear(now) ? calendar.GetMonth(now) : 12;
                        request.month = Utilities.DateTimeExtensions.GetPersianMonth(monthNumber.ToString("00"));
                    }

                    BillReportChartViewModel listmodel = new BillReportChartViewModel();
                    List<ItemReportDto> itemreports = new List<ItemReportDto>();
                    var pc = new PersianCalendar();
                    var compareCharts = new List<BillReportChartViewModel>();
                    foreach (var ensheab in request.ensheabIds)
                    {
                        var chartModel = new BillReportChartViewModel
                        {
                            EnsheabId = ensheab,
                            ChartItems = new List<ItemReportDto>()
                        };

                        var itemTitles = await _db.EnergyCarrierItems
                            .Where(x => request.CompareItemIds.Contains(x.Id))
                            .ToDictionaryAsync(x => x.Id, x => x.Title, cancellationToken);

                        foreach (var itemId in request.CompareItemIds)
                        {
                            var chartItem = new ItemReportDto
                            {
                                ItemId = itemId,
                                ItemTitle = itemTitles[itemId],
                                ChartType = "compare-line"
                            };

                            for (int month = 1; month <= 12; month++)
                            {
                                var startDate = pc.ToDateTime(request.year, month, 1, 0, 0, 0, 0);
                                int daysInMonth = pc.GetDaysInMonth(request.year, month);
                                var endDate = pc.ToDateTime(request.year, month, daysInMonth, 23, 59, 59, 999);

                                var value = await _db.Bills
                                    .Where(b => b.EnsheabId == ensheab &&
                                                b.PreviousReadingDate <= endDate &&
                                                b.CurrentReadingDate >= startDate)
                                    .SelectMany(b => b.BillEnergyCarrierItems)
                                    .Where(x => x.EnergyCarrierItemId == itemId)
                                    .SumAsync(x => (decimal?)x.Value, cancellationToken) ?? 0;

                                chartItem.MonthlyValues[month] = value;
                            }

                            chartModel.ChartItems.Add(chartItem);
                        }

                        compareCharts.Add(chartModel);
                    }

                    foreach (var item in request.stats)
                    {
                        ItemReportDto itemreport = new ItemReportDto();
                        var itemtitle = await _db.EnergyCarrierItems.Where(x => x.Id == item.ItemId).SingleOrDefaultAsync(cancellationToken);
                        if (item.Type == StatType.Month)
                        {
                            var pcMoth = new PersianCalendar();
                            var startDate = pcMoth.ToDateTime(request.year, Utilities.DateTimeExtensions.GetMonthNumber(request.month), 1, 0, 0, 0, 0);
                            int daysInMonth = pcMoth.GetDaysInMonth(request.year, Utilities.DateTimeExtensions.GetMonthNumber(request.month));
                            var endDate = pcMoth.ToDateTime(request.year, Utilities.DateTimeExtensions.GetMonthNumber(request.month), daysInMonth, 23, 59, 59, 999);
                            itemreport.MonthValue = await _db.Bills.Where(b => b.EnsheabId != null && request.ensheabIds.Contains(b.EnsheabId.Value) &&
                            b.PreviousReadingDate <= endDate && b.CurrentReadingDate >= startDate).SelectMany(b => b.BillEnergyCarrierItems).Where(x => x.EnergyCarrierItemId == item.ItemId)
                            .SumAsync(x => (decimal?)x.Value, cancellationToken) ?? 0;
                            itemreport.ItemTitle = itemtitle.Title + "-" + "مصرف این ماه";
                            itemreport.ChartType = "Month";
                            itemreports.Add(itemreport);
                        }
                        if (item.Type == StatType.Year)
                        {
                            var pcYear = new PersianCalendar();
                            int year = request.year;
                            int month = Utilities.DateTimeExtensions.GetMonthNumber(request.month);
                            var startDate = pcYear.ToDateTime(year, 1, 1, 0, 0, 0, 0);
                            int days = pcYear.GetDaysInMonth(year, month);
                            var endDate = pcYear.ToDateTime(year, month, days, 23, 59, 59, 999);
                            itemreport.FromFirstMonthUntilCurrentValue = await _db.Bills.Where(b => b.EnsheabId != null && request.ensheabIds.Contains(b.EnsheabId.Value) &&
                            b.PreviousReadingDate <= endDate && b.CurrentReadingDate >= startDate).SelectMany(b => b.BillEnergyCarrierItems).Where(x => x.EnergyCarrierItemId == item.ItemId)
                            .SumAsync(x => (decimal?)x.Value, cancellationToken) ?? 0;
                            itemreport.ItemTitle = itemtitle.Title + "-" + "از ابتدای سال تا کنون";
                            itemreport.ChartType = "Year";
                            itemreports.Add(itemreport);
                        }
                        if (item.Type == StatType.LastYear)
                        {
                            int year = request.year;
                            int month = Utilities.DateTimeExtensions.GetMonthNumber(request.month);
                            int previousYear = year - 1;
                            var pcLastYear = new PersianCalendar();
                            var startDate = pcLastYear.ToDateTime(previousYear, Utilities.DateTimeExtensions.GetMonthNumber(request.month), 1, 0, 0, 0, 0);
                            int days = pcLastYear.GetDaysInMonth(previousYear, Utilities.DateTimeExtensions.GetMonthNumber(request.month));
                            var endDate = pcLastYear.ToDateTime(previousYear, Utilities.DateTimeExtensions.GetMonthNumber(request.month), days, 23, 59, 59, 999);
                            itemreport.LastYearValue = await _db.Bills.AsNoTracking().Where(b => b.EnsheabId != null && request.ensheabIds.Contains(b.EnsheabId.Value) &&
                            b.PreviousReadingDate <= endDate && b.CurrentReadingDate >= startDate).SelectMany(b => b.BillEnergyCarrierItems).Where(x => x.EnergyCarrierItemId == item.ItemId)
                            .SumAsync(x => (decimal?)x.Value, cancellationToken) ?? 0;
                            itemreport.ItemTitle = itemtitle.Title + "-" + "دوره مشابه سال قبل";
                            itemreport.ChartType = "LastYear";
                            itemreports.Add(itemreport);
                        }
                        if (item.Type == StatType.Last12Months)
                        {
                            var pcLast12 = new PersianCalendar();
                            int year = request.year;
                            int month = Utilities.DateTimeExtensions.GetMonthNumber(request.month);
                            var startDate = pcLast12.ToDateTime(year - 1, month, 1, 0, 0, 0, 0);
                            int days = pcLast12.GetDaysInMonth(year, month);
                            var endDate = pcLast12.ToDateTime(year, month, days, 23, 59, 59, 999);
                            itemreport.Last12MonthsValue = await _db.Bills.AsNoTracking().Where(b => b.EnsheabId != null && request.ensheabIds.Contains(b.EnsheabId.Value) &&
                            b.PreviousReadingDate <= endDate && b.CurrentReadingDate >= startDate).SelectMany(b => b.BillEnergyCarrierItems).Where(x => x.EnergyCarrierItemId == item.ItemId)
                            .SumAsync(x => (decimal?)x.Value, cancellationToken) ?? 0;
                            itemreport.ItemTitle = itemtitle.Title + "-" + "12 ماه گذشته";
                            itemreport.ChartType = "Last12Months";
                            itemreports.Add(itemreport);
                        }
                        if (item.Type == StatType.Last24Months)
                        {
                            var pcLast24 = new PersianCalendar();
                            int year = request.year;
                            int month = Utilities.DateTimeExtensions.GetMonthNumber(request.month);
                            var startDate = pcLast24.ToDateTime(year - 2, month, 1, 0, 0, 0, 0);
                            int days = pcLast24.GetDaysInMonth(year, month);
                            var endDate = pcLast24.ToDateTime(year, month, days, 23, 59, 59, 999);
                            itemreport.Last24MonthsValue = await _db.Bills.AsNoTracking().Where(b => b.EnsheabId != null && request.ensheabIds.Contains(b.EnsheabId.Value) &&
                            b.PreviousReadingDate <= endDate && b.CurrentReadingDate >= startDate).SelectMany(b => b.BillEnergyCarrierItems).Where(x => x.EnergyCarrierItemId == item.ItemId)
                            .SumAsync(x => (decimal?)x.Value, cancellationToken) ?? 0;
                            itemreport.ItemTitle = itemtitle.Title + "-" + "24 ماه گذشته";
                            itemreport.ChartType = "Last24Months";
                            itemreports.Add(itemreport);
                        }
                        if (item.Type == StatType.Last36Months)
                        {
                            var pcLast36 = new PersianCalendar();
                            int year = request.year;
                            int month = Utilities.DateTimeExtensions.GetMonthNumber(request.month);
                            var startDate = pcLast36.ToDateTime(year - 3, month, 1, 0, 0, 0, 0);
                            int days = pcLast36.GetDaysInMonth(year, month);
                            var endDate = pcLast36.ToDateTime(year, month, days, 23, 59, 59, 999);
                            itemreport.Last36MonthsValue = await _db.Bills.AsNoTracking().Where(b => b.EnsheabId != null && request.ensheabIds.Contains(b.EnsheabId.Value) &&
                            b.PreviousReadingDate <= endDate && b.CurrentReadingDate >= startDate).SelectMany(b => b.BillEnergyCarrierItems).Where(x => x.EnergyCarrierItemId == item.ItemId)
                            .SumAsync(x => (decimal?)x.Value, cancellationToken) ?? 0;
                            itemreport.ItemTitle = itemtitle.Title + "-" + "36 ماه گذشته";
                            itemreport.ChartType = "Last36Months";
                            itemreports.Add(itemreport);
                        }

                    }

                    listmodel.Items = itemreports;

                    var pc1 = new PersianCalendar();
                    var billCharts = new List<BillReportChartViewModel>();

                    foreach (var ensheab in request.ensheabIds)
                    {
                        var chartModel = new BillReportChartViewModel
                        {
                            EnsheabId = ensheab,
                        };

                        foreach (var item in request.chartConfigs)
                        {
                            var chartItem = new ItemReportDto
                            {
                                ItemId = item.ItemId,
                                ChartType = item.ChartType,
                                AllowedValue = item.AllowedValue,
                                HasAllowedValue = item.ChartType == "barline" ? true : false
                            };

                            var itemIds = request.chartConfigs.Select(x => x.ItemId).Distinct().ToList();
                            var itemTitles = await _db.EnergyCarrierItems
                                .Where(x => itemIds.Contains(x.Id))
                                .ToDictionaryAsync(x => x.Id, x => x.Title, cancellationToken);

                            chartItem.ItemTitle = itemTitles[item.ItemId];

                            if (item.ChartType == "pie")
                            {
                                int selectedMonth = Utilities.DateTimeExtensions.GetMonthNumber(request.month);
                                var startDate = pc1.ToDateTime(request.year, selectedMonth, 1, 0, 0, 0, 0);
                                int daysInMonth = pc1.GetDaysInMonth(request.year, selectedMonth);
                                var endDate = pc1.ToDateTime(request.year, selectedMonth, daysInMonth, 23, 59, 59, 999);
                                var value = await _db.Bills
                                    .Where(b => b.EnsheabId == ensheab &&
                                                b.PreviousReadingDate <= endDate &&
                                                b.CurrentReadingDate >= startDate)
                                    .SelectMany(b => b.BillEnergyCarrierItems)
                                    .Where(x => x.EnergyCarrierItemId == item.ItemId)
                                    .SumAsync(x => (decimal?)x.Value) ?? 0;

                                chartItem.MonthValue = value;

                                if (item.AllowedValue.HasValue && item.AllowedValue.Value > 0)
                                {
                                    chartItem.Percent = (decimal)value / item.AllowedValue.Value * 100;
                                    chartItem.HasAllowedValue = true;
                                }
                            }
                            else
                            {
                                for (int month = 1; month <= 12; month++)
                                {
                                    var startDate = pc1.ToDateTime(request.year, month, 1, 0, 0, 0, 0);
                                    int daysInMonth = pc1.GetDaysInMonth(request.year, month);
                                    var endDate = pc1.ToDateTime(request.year, month, daysInMonth, 23, 59, 59, 999);

                                    var monthValue = await _db.Bills
                                        .Where(b => b.EnsheabId == ensheab &&
                                                    b.PreviousReadingDate <= endDate &&
                                                    b.CurrentReadingDate >= startDate)
                                        .SelectMany(b => b.BillEnergyCarrierItems)
                                        .Where(x => x.EnergyCarrierItemId == item.ItemId)
                                        .SumAsync(x => (decimal?)x.Value) ?? 0;

                                    chartItem.MonthlyValues[month] = monthValue;
                                }
                            }

                            chartModel.ChartItems.Add(chartItem);
                        }

                        billCharts.Add(chartModel);
                    }

                    return new FindChartReportResponse
                    {
                        BillReports = listmodel,
                        ChartBillReports = billCharts,
                        CompareChart = compareCharts
                    };
                }

            }

        private sealed class FindOverviewReportOperation{
                private static readonly string[] MonthNames =
                {
                    "فروردین", "اردیبهشت", "خرداد", "تیر", "مرداد", "شهریور",
                    "مهر", "آبان", "آذر", "دی", "بهمن", "اسفند"
                };

                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;

                public FindOverviewReportOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<OverviewReportViewModel> Handle(FindOverviewReportQuery request, CancellationToken cancellationToken)
                {
                    var model = new OverviewReportViewModel { Year = request.Year };
                    if (request.EnergyCarrierId <= 0 || request.Year < 1300)
                    {
                        model.Message = "حامل و سال را انتخاب کنید.";
                        return model;
                    }

                    var carrier = await _db.EnergyCarriers.AsNoTracking()
                        .FirstOrDefaultAsync(x => x.Id == request.EnergyCarrierId, cancellationToken);
                    if (carrier == null)
                    {
                        model.Message = "حامل انرژی پیدا نشد.";
                        return model;
                    }

                    model.CarrierName = carrier.Name;
                    model.CarrierKind = DetectKind(carrier.Name);
                    if (model.CarrierKind == "other")
                    {
                        model.Message = "این نما برای حامل‌های آب، برق و گاز است.";
                        return model;
                    }

                    var pc = new PersianCalendar();
                    var now = DateTime.Now;
                    var currentYear = pc.GetYear(now);
                    model.Month = request.Year == currentYear ? pc.GetMonth(now) : 12;
                    model.MonthName = MonthNames[model.Month - 1];

                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    var ensheabs = await _db.Ensheabs.AsNoTracking()
                        .Include(x => x.Company)
                        .Where(x => x.EnergyCarrierId == request.EnergyCarrierId)
                        .WhereAllowed(access)
                        .ToListAsync(cancellationToken);

                    if (ensheabs.Count == 0)
                    {
                        model.Message = "برای این حامل، شرکتی در دسترسی شما یافت نشد.";
                        return model;
                    }

                    var ensheabIds = ensheabs.Select(x => x.Id).ToList();
                    var items = await _db.EnergyCarrierItems.AsNoTracking()
                        .Include(x => x.Unit)
                        .Where(x => x.EnsheabId != null && ensheabIds.Contains(x.EnsheabId.Value))
                        .ToListAsync(cancellationToken);

                    var rangeStart = pc.ToDateTime(request.Year - 3, model.Month, 1, 0, 0, 0, 0);
                    var rangeEnd = EndOfMonth(pc, request.Year, model.Month);
                    var bills = await _db.Bills.AsNoTracking()
                        .Where(b => b.EnsheabId != null && ensheabIds.Contains(b.EnsheabId.Value))
                        .Where(b => b.CurrentReadingDate >= rangeStart && b.CurrentReadingDate <= rangeEnd)
                        .Select(b => new
                        {
                            b.EnsheabId,
                            b.CurrentReadingDate,
                            Lines = b.BillEnergyCarrierItems.Select(i => new { i.EnergyCarrierItemId, i.Value })
                        })
                        .ToListAsync(cancellationToken);

                    var values = new Dictionary<(long EnsheabId, long ItemId, int Year, int Month), decimal>();
                    foreach (var bill in bills)
                    {
                        if (!bill.EnsheabId.HasValue)
                            continue;

                        var year = pc.GetYear(bill.CurrentReadingDate);
                        var month = pc.GetMonth(bill.CurrentReadingDate);
                        foreach (var line in bill.Lines)
                        {
                            if (!line.EnergyCarrierItemId.HasValue)
                                continue;

                            var key = (bill.EnsheabId.Value, line.EnergyCarrierItemId.Value, year, month);
                            values[key] = values.GetValueOrDefault(key) + line.Value;
                        }
                    }

                    var companies = ensheabs
                        .GroupBy(x => x.CompanyId ?? 0)
                        .Select(group =>
                        {
                            var companyName = group.First().Company?.Name;
                            if (string.IsNullOrWhiteSpace(companyName))
                                companyName = "بدون شرکت";

                            var companyType = group.First().Company?.Type;
                            var isSteel = Normalize(companyType) == "فولاد";
                            var company = new OverviewCompanyViewModel
                            {
                                CompanyId = group.Key,
                                CompanyName = companyName,
                                CompanyType = isSteel ? "فولاد" : "گلخانه"
                            };

                            foreach (var ensheab in group.OrderBy(x => x.Subscription).ThenBy(x => x.Title))
                            {
                                var ownItems = items.Where(i => i.EnsheabId == ensheab.Id).ToList();
                                OverviewBoardViewModel board;
                                if (!isSteel)
                                    board = BuildBoard(model, ensheab, companyName, ownItems, values);
                                else if (model.CarrierKind == "water")
                                    board = BuildSteelWater(model, ensheab, companyName, ownItems, values);
                                else
                                    board = BuildSteelCompany(model, new List<Domain.Ensheab> { ensheab }, companyName, items, values);

                                board.CompanyName = companyName;
                                board.SubscriptionTitle = ensheab.Title;
                                board.HeaderCode = HeaderCode(model.CarrierName, ensheab);
                                board.ItemRows = BuildItemRows(model, ensheab.Id, ownItems, values);
                                company.Boards.Add(board);
                            }

                            return company;
                        })
                        .OrderBy(x => x.CompanyName, StringComparer.Create(new CultureInfo("fa-IR"), false))
                        .ToList();

                    model.Companies = companies;
                    return model;
                }

                private OverviewBoardViewModel BuildBoard(
                    OverviewReportViewModel report,
                    Domain.Ensheab ensheab,
                    string companyName,
                    List<Domain.EnergyCarrierItems> items,
                    Dictionary<(long EnsheabId, long ItemId, int Year, int Month), decimal> values)
                {
                    var kind = report.CarrierKind;
                    var consumption = PickConsumption(items, kind);
                    var cost = Pick(items, title => Contains(title, "هزینه") && !Contains(title, "تعرفه"));
                    var board = new OverviewBoardViewModel
                    {
                        EnsheabId = ensheab.Id,
                        Layout = "greenhouse",
                        CarrierKind = kind,
                        CompanyName = companyName,
                        SubscriptionTitle = ensheab.Title,
                        HeaderCode = HeaderCode(report.CarrierName, ensheab)
                    };

                    var consumptionUnit = kind == "power" ? "کیلووات‌ساعت" : "مترمکعب";
                    var costUnit = "ریال";
                    board.ConsumptionStats = BuildStats(report, ensheab.Id, consumption?.Id, values, consumptionUnit, "مصرف");
                    board.CostStats = BuildStats(report, ensheab.Id, cost?.Id, values, costUnit, "هزینه پرداختی");

                    var monthlyConsumption = Monthly(report, ensheab.Id, consumption?.Id, values, report.Year);
                    var monthlyCost = Monthly(report, ensheab.Id, cost?.Id, values, report.Year);
                    var peakIndex = PeakIndex(monthlyConsumption, report.Month);
                    var peakValue = peakIndex >= 0 ? monthlyConsumption[peakIndex] : 0;
                    if (kind == "power")
                    {
                        var through = Sum(values, ensheab.Id, consumption?.Id, report.Year, 1, report.Year, report.Month);
                        board.Note = $"حداکثر مصرف در سال جاری تا {report.MonthName} {through:N0} کیلووات‌ساعت معادل {(through / 1000m):N0} مگاوات‌ساعت";
                        board.ShowGauge = true;
                        board.GaugeId = $"gauge_{ensheab.Id}";
                        board.GaugeUnit = "MW";
                        var contractMw = ToMegawatt(ensheab.DemandAmountContract);
                        var usageMw = ToMegawatt(ensheab.DemandAmountUsage);
                        board.GaugeValue = usageMw;
                        board.GaugeMax = Math.Max(contractMw, Math.Max(usageMw, 1));
                        board.GaugePercent = contractMw > 0 ? Math.Round(usageMw / contractMw * 100m, 0) : 0;
                        board.ContractText = contractMw > 0 ? $"{contractMw:N0} مگاوات" : string.Empty;
                        report.Charts.Add(new OverviewChartClientViewModel
                        {
                            Id = board.GaugeId,
                            Gauge = true,
                            SeriesName = "دیماند مصرفی",
                            Color = "#2f6fbe",
                            Data = new[] { usageMw },
                            GaugeMax = board.GaugeMax
                        });
                    }
                    else
                    {
                        var peakMonth = peakIndex >= 0 ? MonthNames[peakIndex] : report.MonthName;
                        board.Note = $"حداکثر میزان مصرف در سال جاری مربوط به ماه {peakMonth} معادل {peakValue:N0} مترمکعب";
                    }

                    if (kind == "power")
                    {
                        AddChart(report, board, $"energy_{ensheab.Id}", "انرژی مصرفی (مگاوات ساعت)", "انرژی مصرفی (مگاوات ساعت)", "#3d7ec9", Scale(monthlyConsumption, 1000m));
                        var powerRate = Pick(items, title => Contains(title, "نرخ") && Contains(title, "قدرت"));
                        AddChart(report, board, $"rate_{ensheab.Id}", "نرخ قدرت (ریال بر کیلووات)", "نرخ قدرت (ریال بر کیلووات)", "#d45d8c", Monthly(report, ensheab.Id, powerRate?.Id, values, report.Year));
                        var mid = Pick(items, title => Contains(title, "میان") && (Contains(title, "تعرفه") || Contains(title, "نرخ") || Contains(title, "بها")));
                        AddChart(report, board, $"mid_{ensheab.Id}", "تعرفه انرژی در ساعات میان باری (ریال بر کیلووات ساعت)", "تعرفه میان‌باری", "#8d8d8d", Monthly(report, ensheab.Id, mid?.Id, values, report.Year));
                        AddChart(report, board, $"cost_{ensheab.Id}", "هزینه پرداختی (میلیارد ریال)", "هزینه پرداختی (میلیارد ریال)", "#e07a3d", Scale(monthlyCost, 1000000000m));
                    }
                    else
                    {
                        var tariffItem = Pick(items, title => Contains(title, "تعرفه") && !Contains(title, "میان") && !Contains(title, "اوج"));
                        var tariff = tariffItem != null
                            ? Monthly(report, ensheab.Id, tariffItem.Id, values, report.Year)
                            : Divide(monthlyCost, monthlyConsumption);
                        var consumptionTitle = kind == "water"
                            ? "میزان مصرف استاندارد (هزار متر مکعب)"
                            : "میزان مصرف (هزار متر مکعب)";
                        AddChart(report, board, $"use_{ensheab.Id}", consumptionTitle, consumptionTitle, "#4f86c6", Scale(monthlyConsumption, 1000m));
                        AddChart(report, board, $"cost_{ensheab.Id}", "هزینه پرداختی (میلیون ریال)", "هزینه پرداختی (میلیون ریال)", "#6aaa45", Scale(monthlyCost, 1000000m));
                        AddChart(report, board, $"tariff_{ensheab.Id}", "تعرفه هر متر مکعب (ریال)", "تعرفه هر متر مکعب (ریال)", "#7a68b0", tariff);
                    }

                    board.Charts = board.Charts
                        .OrderBy(chart => ChartOrder(kind, chart.Id))
                        .ToList();
                    return board;
                }

                private OverviewBoardViewModel BuildSteelWater(
                    OverviewReportViewModel report,
                    Domain.Ensheab ensheab,
                    string companyName,
                    List<Domain.EnergyCarrierItems> items,
                    Dictionary<(long EnsheabId, long ItemId, int Year, int Month), decimal> values)
                {
                    var consumption = PickConsumption(items, "water");
                    var cost = Pick(items, title => Contains(title, "هزینه") && !Contains(title, "تعرفه"));
                    var production = Pick(items, title => (Contains(title, "تولید") || Contains(title, "تن")) && !Contains(title, "هزینه") && !Contains(title, "تعرفه"));
                    var board = new OverviewBoardViewModel
                    {
                        EnsheabId = ensheab.Id,
                        Layout = "steel",
                        CarrierKind = "water",
                        CompanyName = companyName,
                        SubscriptionTitle = ensheab.Title,
                        HeaderCode = string.IsNullOrWhiteSpace(ensheab.Subscription) ? ensheab.Title : $"{ensheab.Title} — {ensheab.Subscription}"
                    };
                    board.ConsumptionStats = BuildStats(report, ensheab.Id, consumption?.Id, values, "مترمکعب", "مصرف").Take(4).ToList();
                    board.CostStats = BuildStats(report, ensheab.Id, cost?.Id, values, "ریال", "هزینه پرداختی").Take(4).ToList();

                    var current = Monthly(report, ensheab.Id, consumption?.Id, values, report.Year);
                    var previous = Monthly(report, ensheab.Id, consumption?.Id, values, report.Year - 1);
                    AddRichChart(report, board, $"use_{ensheab.Id}", "میزان مصرف (متر مکعب)", "spline", true, true, null,
                        Series("مصرف سال جاری", "spline", "#e0a100", current));

                    var produced = Monthly(report, ensheab.Id, production?.Id, values, report.Year);
                    var producedLast = Monthly(report, ensheab.Id, production?.Id, values, report.Year - 1);
                    if (produced.Any(value => value > 0))
                    {
                        AddRichChart(report, board, $"ton_{ensheab.Id}", "متر مکعب بر تن", "combo", true, true, null,
                            Series("سال جاری", "column", "#8fbf73", Divide(current, produced)),
                            Series("سال قبل", "spline", "#d45d8c", Divide(previous, producedLast)));
                    }
                    else
                    {
                        AddRichChart(report, board, $"ton_{ensheab.Id}", "مقایسه مصرف", "combo", true, true, null,
                            Series("سال جاری", "column", "#8fbf73", current),
                            Series("سال قبل", "spline", "#d45d8c", previous));
                    }

                    return board;
                }

                private OverviewBoardViewModel BuildSteelCompany(
                    OverviewReportViewModel report,
                    List<Domain.Ensheab> ensheabs,
                    string companyName,
                    List<Domain.EnergyCarrierItems> allItems,
                    Dictionary<(long EnsheabId, long ItemId, int Year, int Month), decimal> values)
                {
                    var kind = report.CarrierKind;
                    var board = new OverviewBoardViewModel
                    {
                        EnsheabId = ensheabs.First().Id,
                        Layout = "steel",
                        CarrierKind = kind,
                        CompanyName = companyName,
                        HeaderCode = report.CarrierName
                    };

                    var picked = ensheabs.Select(ensheab =>
                    {
                        var ownItems = allItems.Where(item => item.EnsheabId == ensheab.Id).ToList();
                        return new
                        {
                            Ensheab = ensheab,
                            Items = ownItems,
                            Consumption = PickConsumption(ownItems, kind),
                            Cost = Pick(ownItems, title => Contains(title, "هزینه") && !Contains(title, "تعرفه")),
                            Tariff = Pick(ownItems, title => Contains(title, "تعرفه") && !Contains(title, "میان") && !Contains(title, "اوج")),
                            PowerRate = Pick(ownItems, title => Contains(title, "نرخ") && Contains(title, "قدرت")),
                            Mid = Pick(ownItems, title => Contains(title, "میان") && (Contains(title, "تعرفه") || Contains(title, "نرخ") || Contains(title, "بها"))),
                            Production = Pick(ownItems, title => (Contains(title, "تولید") || Contains(title, "تن")) && !Contains(title, "هزینه") && !Contains(title, "تعرفه"))
                        };
                    }).ToList();

                    string unit = kind == "power" ? "کیلووات‌ساعت" : "مترمکعب";
                    board.ConsumptionStats = BuildAggregateStats(report, picked.Select(x => (x.Ensheab.Id, x.Consumption?.Id)), values, unit, "مصرف");
                    board.CostStats = BuildAggregateStats(report, picked.Select(x => (x.Ensheab.Id, x.Cost?.Id)), values, "ریال", "هزینه پرداختی");

                    var currentUse = SumMonthly(report, picked.Select(x => (x.Ensheab.Id, x.Consumption?.Id)), values, report.Year);
                    var previousUse = SumMonthly(report, picked.Select(x => (x.Ensheab.Id, x.Consumption?.Id)), values, report.Year - 1);
                    var currentCost = SumMonthly(report, picked.Select(x => (x.Ensheab.Id, x.Cost?.Id)), values, report.Year);
                    var previousCost = SumMonthly(report, picked.Select(x => (x.Ensheab.Id, x.Cost?.Id)), values, report.Year - 1);
                    board.Highlights = BuildShares(picked.Select(x => (Name: x.Ensheab.Title, Value: Sum(values, x.Ensheab.Id, x.Consumption?.Id, report.Year, 1, report.Year, report.Month))).ToList());

                    if (kind == "power")
                    {
                        var contractMw = ensheabs.Sum(ensheab => ToMegawatt(ensheab.DemandAmountContract));
                        var usageMw = ensheabs.Sum(ensheab => ToMegawatt(ensheab.DemandAmountUsage));
                        board.ShowGauge = true;
                        board.GaugeId = $"gauge_{board.EnsheabId}";
                        board.GaugeUnit = "MW";
                        board.GaugeValue = usageMw;
                        board.GaugeMax = Math.Max(contractMw, Math.Max(usageMw, 1));
                        board.GaugePercent = contractMw > 0 ? Math.Round(usageMw / contractMw * 100m, 0) : 0;
                        board.ContractText = contractMw > 0 ? $"{contractMw:N0} مگاوات" : string.Empty;
                        report.Charts.Add(new OverviewChartClientViewModel
                        {
                            Id = board.GaugeId,
                            Gauge = true,
                            Color = "#2f6fbe",
                            Data = new[] { usageMw },
                            GaugeMax = board.GaugeMax
                        });

                        AddRichChart(report, board, $"mid_{board.EnsheabId}", "تعرفه میان‌باری", "spline", false, true, null,
                            Series("میان‌باری", "spline", "#8d8d8d", SumMonthly(report, picked.Select(x => (x.Ensheab.Id, x.Mid?.Id)), values, report.Year)));
                        AddRichChart(report, board, $"rate_{board.EnsheabId}", "نرخ قدرت (ریال بر کیلووات)", "spline", false, true, null,
                            Series("نرخ قدرت", "spline", "#d45d8c", SumMonthly(report, picked.Select(x => (x.Ensheab.Id, x.PowerRate?.Id)), values, report.Year)));
                        AddRichChart(report, board, $"colNow_{board.EnsheabId}", "مصرف سال جاری", "column", false, true, null,
                            Series("سال جاری", "column", "#5b9bd5", Scale(currentUse, 1000m)));
                        AddRichChart(report, board, $"colPrev_{board.EnsheabId}", "مصرف سال قبل", "column", false, true, null,
                            Series("سال قبل", "column", "#8fbf73", Scale(previousUse, 1000m)));
                        AddRichChart(report, board, $"energy_{board.EnsheabId}", "انرژی مصرفی (مگاوات ساعت)", "spline", false, true, null,
                            Series("سال جاری", "spline", "#3d7ec9", Scale(currentUse, 1000m)),
                            Series("سال قبل", "spline", "#8fbf73", Scale(previousUse, 1000m)));
                        AddRichChart(report, board, $"cost_{board.EnsheabId}", "هزینه پرداختی (میلیارد ریال)", "spline", false, true, null,
                            Series("سال جاری", "spline", "#e07a3d", Scale(currentCost, 1000000000m)),
                            Series("سال قبل", "spline", "#8fbf73", Scale(previousCost, 1000000000m)));
                        AddRichChart(report, board, $"avg_{board.EnsheabId}", "متوسط نرخ (ریال)", "spline", false, true, null,
                            Series("متوسط نرخ", "spline", "#7a68b0", Divide(currentCost, currentUse)));

                        if (ensheabs.Count > 1)
                        {
                            foreach (var part in picked)
                            {
                                var monthly = Scale(Monthly(report, part.Ensheab.Id, part.Consumption?.Id, values, report.Year), 1000m);
                                var total = Sum(values, part.Ensheab.Id, part.Consumption?.Id, report.Year, 1, report.Year, report.Month);
                                var id = $"mini_{part.Ensheab.Id}";
                                board.MiniCharts.Add(new OverviewChartViewModel { Id = id, Title = part.Ensheab.Title, Size = "mini" });
                                board.MiniTotals.Add(new OverviewStatViewModel { Label = part.Ensheab.Title, Unit = "کیلووات‌ساعت", Value = total });
                                report.Charts.Add(new OverviewChartClientViewModel
                                {
                                    Id = id,
                                    Title = part.Ensheab.Title,
                                    ChartType = "column",
                                    UseMonthNames = true,
                                    Data = monthly,
                                    SeriesName = "مصرف",
                                    Color = "#5b9bd5",
                                    Series = new List<OverviewSeriesClientViewModel> { Series("مصرف", "column", "#5b9bd5", monthly) }
                                });
                            }
                        }
                    }
                    else
                    {
                        AddRichChart(report, board, $"colNow_{board.EnsheabId}", "مصرف سال جاری", "column", false, true, null,
                            Series("سال جاری", "column", "#5b9bd5", currentUse));
                        AddRichChart(report, board, $"colPrev_{board.EnsheabId}", "مصرف سال قبل", "column", false, true, null,
                            Series("سال قبل", "column", "#8fbf73", previousUse));
                        AddRichChart(report, board, $"cost_{board.EnsheabId}", "هزینه پرداختی (میلیارد ریال)", "spline", false, true, null,
                            Series("سال جاری", "spline", "#6aaa45", Scale(currentCost, 1000000000m)),
                            Series("سال قبل", "spline", "#d45d8c", Scale(previousCost, 1000000000m)));
                        AddRichChart(report, board, $"use_{board.EnsheabId}", "متر مکعب مصرفی (میلیون متر مکعب)", "spline", false, true, null,
                            Series("سال جاری", "spline", "#3d7ec9", Scale(currentUse, 1000000m)),
                            Series("سال قبل", "spline", "#8fbf73", Scale(previousUse, 1000000m)));
                        var tariff = SumMonthly(report, picked.Select(x => (x.Ensheab.Id, x.Tariff?.Id)), values, report.Year);
                        if (tariff.All(value => value == 0))
                            tariff = Divide(currentCost, currentUse);
                        AddRichChart(report, board, $"tariff_{board.EnsheabId}", "تعرفه", "spline", false, true, "wide",
                            Series("تعرفه", "spline", "#7f8c9a", tariff));

                        var produced = SumMonthly(report, picked.Select(x => (x.Ensheab.Id, x.Production?.Id)), values, report.Year);
                        if (produced.Any(value => value > 0))
                        {
                            AddRichChart(report, board, $"perTon_{board.EnsheabId}", "هزینه هر تن", "spline", false, true, null,
                                Series("هزینه هر تن", "spline", "#6aaa45", Divide(currentCost, produced)));
                            AddRichChart(report, board, $"prod_{board.EnsheabId}", "تولید", "spline", false, true, null,
                                Series("تولید", "spline", "#5b9bd5", produced));
                        }
                    }

                    return board;
                }

                private static List<OverviewStatViewModel> BuildShares(List<(string Name, decimal Value)> parts)
                {
                    var total = parts.Sum(part => part.Value);
                    if (total <= 0 || parts.Count < 2)
                        return new List<OverviewStatViewModel>();

                    var named = parts.Where(part => Contains(part.Name, "فولاد")).ToList();
                    decimal first = named.Count > 0 && named.Count < parts.Count
                        ? named.Sum(part => part.Value)
                        : parts[0].Value;
                    string firstLabel = named.Count > 0 && named.Count < parts.Count ? "سهم فولاد" : parts[0].Name;
                    decimal second = total - first;
                    return new List<OverviewStatViewModel>
                    {
                        new OverviewStatViewModel { Label = firstLabel, Unit = "%", Value = Math.Round(first / total * 100m, 2) },
                        new OverviewStatViewModel { Label = "سایر", Unit = "%", Value = Math.Round(second / total * 100m, 2) }
                    };
                }

                private static List<OverviewStatViewModel> BuildAggregateStats(
                    OverviewReportViewModel report,
                    IEnumerable<(long EnsheabId, long? ItemId)> sources,
                    Dictionary<(long EnsheabId, long ItemId, int Year, int Month), decimal> values,
                    string unit,
                    string caption)
                {
                    var list = sources.ToList();
                    decimal Total(int fromYear, int fromMonth, int toYear, int toMonth)
                    {
                        return list.Sum(source => Sum(values, source.EnsheabId, source.ItemId, fromYear, fromMonth, toYear, toMonth));
                    }

                    int year = report.Year;
                    int month = report.Month;
                    var start12 = Shift(year, month, -11);
                    var start24 = Shift(year, month, -23);
                    var start36 = Shift(year, month, -35);
                    return new List<OverviewStatViewModel>
                    {
                        Stat($"{caption} این ماه", unit, Total(year, month, year, month)),
                        Stat($"{caption} از اول سال تا کنون", unit, Total(year, 1, year, month)),
                        Stat($"{caption} دوره مشابه سال قبل", unit, Total(year - 1, month, year - 1, month)),
                        Stat($"{caption} در ۱۲ ماه گذشته", unit, Total(start12.Year, start12.Month, year, month)),
                        Stat($"{caption} در ۲۴ ماه گذشته", unit, Total(start24.Year, start24.Month, year, month)),
                        Stat($"{caption} در ۳۶ ماه گذشته", unit, Total(start36.Year, start36.Month, year, month))
                    };
                }

                private static decimal[] SumMonthly(
                    OverviewReportViewModel report,
                    IEnumerable<(long EnsheabId, long? ItemId)> sources,
                    Dictionary<(long EnsheabId, long ItemId, int Year, int Month), decimal> values,
                    int year)
                {
                    var total = new decimal[12];
                    foreach (var source in sources)
                    {
                        var monthValues = Monthly(report, source.EnsheabId, source.ItemId, values, year);
                        for (int i = 0; i < 12; i++)
                            total[i] += monthValues[i];
                    }

                    return total;
                }

                private static OverviewSeriesClientViewModel Series(string name, string type, string color, decimal[] data)
                {
                    return new OverviewSeriesClientViewModel { Name = name, Type = type, Color = color, Data = data };
                }

                private static void AddRichChart(
                    OverviewReportViewModel report,
                    OverviewBoardViewModel board,
                    string id,
                    string title,
                    string chartType,
                    bool dataLabels,
                    bool monthNames,
                    string size,
                    params OverviewSeriesClientViewModel[] series)
                {
                    board.Charts.Add(new OverviewChartViewModel { Id = id, Title = title, Size = size });
                    var first = series.FirstOrDefault();
                    report.Charts.Add(new OverviewChartClientViewModel
                    {
                        Id = id,
                        Title = title,
                        ChartType = chartType,
                        DataLabels = dataLabels,
                        UseMonthNames = monthNames,
                        Series = series.ToList(),
                        Data = first?.Data,
                        SeriesName = first?.Name,
                        Color = first?.Color
                    });
                }

                private static int ChartOrder(string kind, string id)
                {
                    if (kind == "power")
                    {
                        if (id.StartsWith("mid_")) return 1;
                        if (id.StartsWith("energy_")) return 2;
                        if (id.StartsWith("rate_")) return 3;
                        return 4;
                    }

                    if (id.StartsWith("tariff_")) return 1;
                    if (id.StartsWith("cost_")) return 2;
                    return 3;
                }

                private static void AddChart(
                    OverviewReportViewModel report,
                    OverviewBoardViewModel board,
                    string id,
                    string title,
                    string seriesName,
                    string color,
                    decimal[] data)
                {
                    board.Charts.Add(new OverviewChartViewModel { Id = id, Title = title });
                    report.Charts.Add(new OverviewChartClientViewModel
                    {
                        Id = id,
                        Title = title,
                        SeriesName = seriesName,
                        Color = color,
                        Data = data
                    });
                }

                private static List<OverviewItemRowViewModel> BuildItemRows(
                    OverviewReportViewModel report,
                    long ensheabId,
                    List<Domain.EnergyCarrierItems> items,
                    Dictionary<(long EnsheabId, long ItemId, int Year, int Month), decimal> values)
                {
                    return items
                        .OrderBy(item => item.DisplayOrder)
                        .ThenBy(item => item.Title)
                        .Select(item => new OverviewItemRowViewModel
                        {
                            Title = item.Title,
                            Unit = item.Unit?.Title,
                            Months = Monthly(report, ensheabId, item.Id, values, report.Year)
                        })
                        .ToList();
                }

                private static List<OverviewStatViewModel> BuildStats(
                    OverviewReportViewModel report,
                    long ensheabId,
                    long? itemId,
                    Dictionary<(long EnsheabId, long ItemId, int Year, int Month), decimal> values,
                    string unit,
                    string caption)
                {
                    int year = report.Year;
                    int month = report.Month;
                    var start12 = Shift(year, month, -11);
                    var start24 = Shift(year, month, -23);
                    var start36 = Shift(year, month, -35);
                    return new List<OverviewStatViewModel>
                    {
                        Stat($"{caption} این ماه", unit, Sum(values, ensheabId, itemId, year, month, year, month)),
                        Stat($"{caption} از اول سال تا کنون", unit, Sum(values, ensheabId, itemId, year, 1, year, month)),
                        Stat($"{caption} دوره مشابه سال قبل", unit, Sum(values, ensheabId, itemId, year - 1, month, year - 1, month)),
                        Stat($"{caption} در ۱۲ ماه گذشته", unit, Sum(values, ensheabId, itemId, start12.Year, start12.Month, year, month)),
                        Stat($"{caption} در ۲۴ ماه گذشته", unit, Sum(values, ensheabId, itemId, start24.Year, start24.Month, year, month)),
                        Stat($"{caption} در ۳۶ ماه گذشته", unit, Sum(values, ensheabId, itemId, start36.Year, start36.Month, year, month))
                    };
                }

                private static OverviewStatViewModel Stat(string label, string unit, decimal value)
                {
                    return new OverviewStatViewModel { Label = label, Unit = unit, Value = value };
                }

                private static decimal[] Monthly(
                    OverviewReportViewModel report,
                    long ensheabId,
                    long? itemId,
                    Dictionary<(long EnsheabId, long ItemId, int Year, int Month), decimal> values,
                    int year)
                {
                    var data = new decimal[12];
                    for (int month = 1; month <= 12; month++)
                        data[month - 1] = Sum(values, ensheabId, itemId, year, month, year, month);
                    return data;
                }

                private static decimal Sum(
                    Dictionary<(long EnsheabId, long ItemId, int Year, int Month), decimal> values,
                    long ensheabId,
                    long? itemId,
                    int fromYear,
                    int fromMonth,
                    int toYear,
                    int toMonth)
                {
                    if (!itemId.HasValue)
                        return 0;

                    decimal total = 0;
                    int year = fromYear;
                    int month = fromMonth;
                    while (year < toYear || (year == toYear && month <= toMonth))
                    {
                        total += values.GetValueOrDefault((ensheabId, itemId.Value, year, month));
                        month++;
                        if (month > 12)
                        {
                            month = 1;
                            year++;
                        }
                    }

                    return total;
                }

                private static (int Year, int Month) Shift(int year, int month, int delta)
                {
                    int index = (year * 12 + (month - 1)) + delta;
                    return (index / 12, (index % 12) + 1);
                }

                private static decimal[] Scale(decimal[] source, decimal divisor)
                {
                    return source.Select(value => divisor == 0 ? 0 : Math.Round(value / divisor, 2)).ToArray();
                }

                private static decimal[] Divide(decimal[] cost, decimal[] consumption)
                {
                    var result = new decimal[12];
                    for (int i = 0; i < 12; i++)
                        result[i] = consumption[i] == 0 ? 0 : Math.Round(cost[i] / consumption[i], 2);
                    return result;
                }

                private static int PeakIndex(decimal[] monthly, int throughMonth)
                {
                    int index = -1;
                    decimal max = 0;
                    for (int i = 0; i < throughMonth && i < monthly.Length; i++)
                    {
                        if (monthly[i] > max)
                        {
                            max = monthly[i];
                            index = i;
                        }
                    }

                    return index;
                }

                private static decimal ToMegawatt(long value)
                {
                    if (value <= 0)
                        return 0;
                    return value >= 1000 ? Math.Round(value / 1000m, 2) : value;
                }

                private static string HeaderCode(string carrierName, Domain.Ensheab ensheab)
                {
                    var code = FirstText(ensheab.Subscription, ensheab.Number, ensheab.Code);
                    return string.IsNullOrWhiteSpace(code) ? carrierName : $"{carrierName} / {code}";
                }

                private static string FirstText(params string[] values)
                {
                    return values.FirstOrDefault(value => !string.IsNullOrWhiteSpace(value)) ?? string.Empty;
                }

                private static Domain.EnergyCarrierItems PickConsumption(List<Domain.EnergyCarrierItems> items, string kind)
                {
                    bool IsConsumption(string title)
                    {
                        return Contains(title, "مصرف")
                            && !Contains(title, "هزینه")
                            && !Contains(title, "تعرفه")
                            && !Contains(title, "نرخ")
                            && !Contains(title, "مبلغ");
                    }

                    var matched = items.Where(item => IsConsumption(item.Title)).ToList();
                    if (matched.Count == 0 && kind == "power")
                    {
                        matched = items.Where(item =>
                        {
                            var unit = item.Unit?.Title ?? string.Empty;
                            return Contains(unit, "کیلووات") || Contains(item.Title, "انرژی");
                        }).ToList();
                    }

                    return matched
                        .OrderBy(item => ConsumptionRank(item.Title))
                        .ThenBy(item => item.DisplayOrder)
                        .ThenBy(item => item.Title?.Length ?? 0)
                        .FirstOrDefault();
                }

                private static int ConsumptionRank(string title)
                {
                    var text = Normalize(title);
                    if (Contains(text, "میان") || Contains(text, "اوج") || Contains(text, "کمبار") || Contains(text, "راکتیو"))
                        return 40;
                    if (text == "مصرف" || Contains(text, "کل"))
                        return 0;
                    if (Contains(text, "استاندارد"))
                        return 5;
                    return 10;
                }

                private static Domain.EnergyCarrierItems Pick(List<Domain.EnergyCarrierItems> items, Func<string, bool> match)
                {
                    return items
                        .Where(item => match(Normalize(item.Title)))
                        .OrderBy(item => item.DisplayOrder)
                        .ThenBy(item => item.Title?.Length ?? 0)
                        .FirstOrDefault();
                }

                private static bool Contains(string value, string token)
                {
                    return Normalize(value).Contains(Normalize(token), StringComparison.Ordinal);
                }

                private static string Normalize(string value)
                {
                    return (value ?? string.Empty)
                        .Replace(" ", string.Empty)
                        .Replace("\u200c", string.Empty)
                        .Replace("ي", "ی")
                        .Replace("ك", "ک")
                        .Trim();
                }

                private static string DetectKind(string name)
                {
                    var text = Normalize(name);
                    if (text.Contains("برق"))
                        return "power";
                    if (text.Contains("آب") || text.Contains("اب"))
                        return "water";
                    if (text.Contains("گاز"))
                        return "gas";
                    return "other";
                }

                private static DateTime EndOfMonth(PersianCalendar calendar, int year, int month)
                {
                    var days = calendar.GetDaysInMonth(year, month);
                    return calendar.ToDateTime(year, month, days, 23, 59, 59, 999);
                }
            }

        private sealed class FindTableReportOperation{
                private readonly Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext _db;
                public FindTableReportOperation(Infrastructure.PostgreSqlContext.AfaEnergyDashboardPostgreDbContext db)
                {
                    _db = db;
                }

                public async Task<FindTableReportResponse> Handle(FindTableReportQuery request, CancellationToken cancellationToken)
                {
                    var access = await CompanyAccessResolver.ResolveAsync(_db, request.UserId, cancellationToken);
                    request.ensheabIds = await CompanyAccessResolver.FilterEnsheabIdsAsync(_db, access, request.ensheabIds, cancellationToken);
                    request.itemIds = await CompanyAccessResolver.FilterItemIdsAsync(_db, access, request.itemIds, cancellationToken);

                    List<BillReportViewModel> listmodel = new List<BillReportViewModel>();
                    var pc = new PersianCalendar();
                    var startDate = pc.ToDateTime(request.year, 1, 1, 0, 0, 0, 0);
                    var endDate = pc.ToDateTime(request.year, 12, 29, 23, 59, 59, 999);
                    if (pc.IsLeapYear(request.year))
                    {
                        endDate = pc.ToDateTime(request.year, 12, 30, 23, 59, 59, 999);
                    }
                    var bills = await _db.Bills.Where(b => b.EnsheabId != null && request.ensheabIds.Contains(b.EnsheabId.Value) && b.CurrentReadingDate >= startDate && b.CurrentReadingDate <= endDate).Include(b => b.BillEnergyCarrierItems).ThenInclude(x => x.EnergyCarrierItem).ToListAsync();

                    var ensheabs = await _db.Ensheabs.Where(e => request.ensheabIds.Contains(e.Id)).ToListAsync();
                    var items = await _db.EnergyCarrierItems
                        .Where(i => request.itemIds.Contains(i.Id))
                        .OrderBy(i => i.DisplayOrder)
                        .ThenBy(i => i.Title)
                        .ThenBy(i => i.Id)
                        .ToListAsync();
                    var result = new List<BillReportViewModel>();

                    foreach (var ensheab in ensheabs)
                    {
                        var ensheabBills = bills.Where(b => b.EnsheabId == ensheab.Id).ToList();
                        var ensheabItems = items.Where(i => i.EnsheabId == ensheab.Id).ToList();

                        var model = new BillReportViewModel
                        {
                            EnsheabId = ensheab.Id,
                            EnsheabTitle = ensheab.Title,
                            SelectedItems = ensheabItems.Select(i => i.Title).ToList(),
                            SelectedItemIds = ensheabItems.Select(i => i.Id).ToList(),
                            Months = new List<BillReportMonthRow>()
                        };

                        for (int month = 1; month <= 12; month++)
                        {
                            var monthStart = pc.ToDateTime(request.year, month, 1, 0, 0, 0, 0);

                            int daysInMonth = pc.GetDaysInMonth(request.year, month);

                            var monthEnd = pc.ToDateTime(request.year, month, daysInMonth, 23, 59, 59, 999);

                            var monthBills = ensheabBills
                                .Where(b => b.CurrentReadingDate >= monthStart &&
                                            b.CurrentReadingDate <= monthEnd);

                            var row = new BillReportMonthRow
                            {
                                MonthName = GetMonthName(month),
                                Values = ensheabItems.ToDictionary(i => i.Id, i => (decimal?)null)
                            };

                            foreach (var item in ensheabItems)
                            {
                                var value = monthBills
                                    .SelectMany(b => b.BillEnergyCarrierItems ?? Enumerable.Empty<Domain.BillEnergyCarrierItem>())
                                    .FirstOrDefault(x => x.EnergyCarrierItemId.GetValueOrDefault() == item.Id)
                                    ?.Value;

                                row.Values[item.Id] = value;
                            }

                            model.Months.Add(row);
                        }

                        result.Add(model);
                    }

                    return new FindTableReportResponse
                    {
                        BillReports = result
                    };
                }

                private string GetMonthName(int month)
                {
                    string[] months = { "فروردین", "اردیبهشت", "خرداد", "تیر", "مرداد", "شهریور",
                                "مهر", "آبان", "آذر", "دی", "بهمن", "اسفند" };
                    return months[month - 1];
                }
            }

    }
}
