using AfaEnergyDashboard.Application.EnergyCarrierItems;

using AfaEnergyDashboard.Application.Report;

using AfaEnergyDashboard.Application.Report.ViewModels;

using ClosedXML.Excel;

using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

using System.Security.Claims;

using Newtonsoft.Json;

namespace AfaEnergyDashboard.Areas.Admin.Controllers

{

    [Authorize]

    [Area("Admin")]

    public class ReportController : Controller

    {


        private readonly ILogger<ReportController> _logger;

        private readonly IEnergyCarrierItemsService _energyCarrierItemsService;
        private readonly IReportService _reportService;
        public ReportController(ILogger<ReportController> logger, IEnergyCarrierItemsService energyCarrierItemsService, IReportService reportService)

        {
            _energyCarrierItemsService = energyCarrierItemsService;
            _reportService = reportService;


            _logger = logger;

        }

        private string CurrentUserId => User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        [HttpGet]

        public IActionResult ShowTableReport()

        {

            return PartialView("_ShowTableReport");

        }

        [HttpGet]

        public IActionResult ShowChartReport()

        {

            return PartialView("_ShowChartReport");

        }

        [HttpGet]

        public IActionResult ShowDateReport()

        {

            return PartialView("_ShowDateReport");

        }

        [HttpGet]

        public IActionResult ShowAllReport()

        {

            return PartialView("_ShowAllReport");

        }

        [HttpGet]

        public async Task<IActionResult> AllReportShow(long energyCarrierId, int year)

        {

            var model = await _reportService.FindOverviewReport(new FindOverviewReportQuery

            {

                EnergyCarrierId = energyCarrierId,

                Year = year,

                UserId = CurrentUserId

            }, HttpContext.RequestAborted);

            return View(model);

        }

        public async Task<JsonResult> EnergyCarrierItemsByEnsheabs_Read(long[] ensheabIds)

        {

            var result = await _energyCarrierItemsService.FindAllByEnsheabs(new FindAllByEnsheabsQuery { ensheabIds = ensheabIds, UserId = CurrentUserId }, HttpContext.RequestAborted);

            return Json(result.EnergyCarrierItems.Body);

        }

        public async Task<IActionResult> TableReport(int year, string ensheabIds, string itemIds)

        {

            ViewBag.Year = year;

            ViewBag.EnsheabIds = ensheabIds;

            ViewBag.ItemIds = itemIds;

            var ensheabArray = ensheabIds.Split(',').Select(long.Parse).ToArray();

            var itemArray = itemIds.Split(',').Select(long.Parse).ToArray();

            var result = await _reportService.FindTableReport(new FindTableReportQuery { ensheabIds = ensheabArray, itemIds = itemArray, year = year, UserId = CurrentUserId });

            return View(result.BillReports);

        }

        [HttpPost]

        public async Task<IActionResult> ExportExcel(FindTableReportQuery query)

        {

            query.UserId = CurrentUserId;

            var result = await _reportService.FindTableReport(query);

            using (var workbook = new XLWorkbook())

            {

                foreach (var ensheab in result.BillReports)

                {

                    var worksheet = workbook.Worksheets.Add(ensheab.EnsheabTitle);

                    int row = 1;

                    int col = 1;

                    worksheet.Cell(row, col).Value = ensheab.EnsheabTitle;

                    for (int i = 0; i < ensheab.SelectedItems.Count; i++)

                    {

                        worksheet.Cell(row, col + i + 1).Value = ensheab.SelectedItems[i];

                    }

                    row++;

                    foreach (var month in ensheab.Months)

                    {

                        worksheet.Cell(row, 1).Value = month.MonthName;

                        for (int i = 0; i < ensheab.SelectedItemIds.Count; i++)

                        {

                            var itemId = ensheab.SelectedItemIds[i];

                            month.Values.TryGetValue(itemId, out decimal? val);

                            worksheet.Cell(row, i + 2).Value = val ?? 0;

                        }

                        row++;

                    }

                    worksheet.RangeUsed().Style.Border.OutsideBorder = XLBorderStyleValues.Thick;

                    worksheet.RangeUsed().Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    worksheet.Columns().AdjustToContents();

                }

                using (var stream = new MemoryStream())

                {

                    workbook.SaveAs(stream);

                    stream.Position = 0;

                    return File(stream.ToArray(),

                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",

                        "TableReport.xlsx");

                }

            }

        }

        //public async Task<IActionResult> ChartReportView(int year, string ensheabIds, string itemIds, string itemchartIds,string chartTypes)

        //{

        //    ViewBag.Year = year;

        //    ViewBag.EnsheabIds = ensheabIds;

        //    ViewBag.ItemIds = itemIds;

        //    ViewBag.ItemChartIds = itemchartIds;

        //    var ensheabArray = ensheabIds.Split(',').Select(long.Parse).ToArray();

        //    var itemArray = itemIds.Split(',').Select(long.Parse).ToArray();

        //    var itemChartArray = itemchartIds.Split(',').Select(long.Parse).ToArray();

        //    var result = await _reportService.FindChartReport(new FindChartReportQuery { ensheabIds = ensheabArray, itemIds = itemArray, year = year,  itemChartIds = itemChartArray });

        //    return View(result.BillReports); 

        //}

        [HttpPost]

        public async Task<IActionResult> ChartReportView([FromBody] ChartReportRequestViewModel request)

        {

            var result = await _reportService.FindChartReport(new FindChartReportQuery

            {

                ensheabIds = request.EnsheabIds.ToArray(),

                itemIds = request.ItemIds.ToArray(),

                itemChartIds = request.ChartConfigs.Select(x => x.ItemId).ToArray(),

                year = request.Year,

                month = request.Month,

                chartConfigs = request.ChartConfigs,

                stats = request.Stats,

                CompareItemIds = request.CompareItemIds,

                UserId = CurrentUserId

            });

            TempData["ChartReportData"] = JsonConvert.SerializeObject(result.ChartBillReports);

            TempData["ChartReportStats"] = JsonConvert.SerializeObject(result.BillReports);

            TempData["ChartCompare"] = JsonConvert.SerializeObject(result.CompareChart);

            return Ok(new { redirectUrl = Url.Action("ChartReportShow", "Report", new { area = "Admin" }) });

        }

        public async Task<IActionResult> ChartReportShow()

        {

            if (TempData["ChartReportData"] == null)

                return RedirectToAction("Index");

            var model = JsonConvert.DeserializeObject<List<BillReportChartViewModel>>(TempData["ChartReportData"].ToString());

            var stats = JsonConvert.DeserializeObject<BillReportChartViewModel>(TempData["ChartReportStats"]?.ToString() ?? "[]");

            var compare = JsonConvert.DeserializeObject<List<BillReportChartViewModel>>(TempData["ChartCompare"]?.ToString() ?? "[]");

            ViewBag.Stats = stats;

            ViewBag.Compare = compare;

            return View(model);

        }

        public async Task<IActionResult> DateReport()

        {

            return View();

        }

    }

}
