using AfaEnergyDashboard.Application.Bill;

using AfaEnergyDashboard.Application.Bill.ViewModels;

using AfaEnergyDashboard.Application.BillEnergyCarrierItem;

using AfaEnergyDashboard.Application.BillEnergyCarrierItem.ViewModels;

using AfaEnergyDashboard.Application.EnergyCarrierItems;

using AfaEnergyDashboard.Application.Utilities;

using AfaEnergyDashboard.Domain;

using Kendo.Mvc.Extensions;

using Kendo.Mvc.UI;

using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

using System.Security.Claims;

namespace AfaEnergyDashboard.Areas.Admin.Controllers

{

    [Authorize]

    [Area("Admin")]

    public class BillController : Controller

    {


        private readonly ILogger<BillController> _logger;

        private readonly IBillEnergyCarrierItemService _billEnergyCarrierItemService;
        private readonly IBillService _billService;
        private readonly IEnergyCarrierItemsService _energyCarrierItemsService;
        public BillController(ILogger<BillController> logger, IBillEnergyCarrierItemService billEnergyCarrierItemService, IBillService billService, IEnergyCarrierItemsService energyCarrierItemsService)

        {
            _billEnergyCarrierItemService = billEnergyCarrierItemService;
            _billService = billService;
            _energyCarrierItemsService = energyCarrierItemsService;


            _logger = logger;

        }

        private string CurrentUserId => User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        public IActionResult Index(long id)

        {

            return View();

        }

        [HttpGet]

        public async Task<IActionResult> ShowBill(long Id, long EnergyCarrierId)

        {

            var billViewModel = new BillViewModel();

            ViewBag.EnergyCarrierId = EnergyCarrierId;

            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString();

            if (Id > 0)

            {

                var bill = await _billService.FindByIdBill(new FindByIdBillQuery { Id = Id, UserId = userId }, HttpContext.RequestAborted);

                if (bill.BillResult != null)

                {

                    billViewModel = bill.BillResult;

                    _logger.LogInformation("Show Bill Info {Bill}", bill.BillResult);

                }

                else

                    ModelState.AddModelError(string.Empty, "اطلاعات یافت نشد");

            }

            return PartialView("_AddEditBill", billViewModel);

        }

        public async Task<IActionResult> AllBill_Read([DataSourceRequest] DataSourceRequest request, string SearchValue)

        {

            var model = await _billService.FindAllPagingBill(new FindAllPagingBillQuery { search = SearchValue, UserId = CurrentUserId }, HttpContext.RequestAborted);

            var kendoRequest = new DataSourceRequest

            {

                Page = request.Page,

                PageSize = request.PageSize,

                Filters = request.Filters,

                Sorts = request.Sorts,

                Groups = request.Groups,

                Aggregates = request.Aggregates

            };

            var data = model.Bill.Body.ToDataSourceResult(kendoRequest);

            var result = new DataSourceResult()

            {

                AggregateResults = data.AggregateResults,

                Data = data.Data,

                Total = data.Total,

            };

            return new JsonResult(result);

        }

        [HttpGet]

        public async Task<IActionResult> AddEditBill(long Id, long EnergyCarrierId)

        {

            var billViewModel = new BillViewModel();

            billViewModel.EnergyCarrierId = EnergyCarrierId;

            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString();

            if (Id > 0)

            {

                var bill = await _billService.FindByIdBill(new FindByIdBillQuery { Id = Id, UserId = userId }, HttpContext.RequestAborted);

                if (bill.BillResult != null)

                {

                    billViewModel = bill.BillResult;

                    billViewModel.EnergyCarrierId = EnergyCarrierId;

                    billViewModel.PersianCurrentReadingDate = AfaEnergyDashboard.Application.Utilities.DateTimeExtensions.ConvertMiladiToShamsi(bill.BillResult.CurrentReadingDate, "yyyy/MM/dd");

                    billViewModel.PersianPreviousReadingDate = AfaEnergyDashboard.Application.Utilities.DateTimeExtensions.ConvertMiladiToShamsi(bill.BillResult.PreviousReadingDate, "yyyy/MM/dd");

                    _logger.LogInformation("Show Bill Info {Bill}", bill.BillResult);

                }

                else

                    ModelState.AddModelError(string.Empty, "اطلاعات یافت نشد");

            }

            return PartialView("_EditBillInfo", billViewModel);

        }

        [HttpGet]

        public async Task<IActionResult> AddBillInfo()

        {

            var billViewModel = new BillViewModel();

            return PartialView("_AddBillInfo", billViewModel);

        }

        [HttpPost]

        [ValidateAntiForgeryToken]

        public async Task<IActionResult> AddEditBill(BillViewModel viewModel)

        {

            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString();

            viewModel.UserId = userId;

            try

            {

                var result = await _billService.BillCreate(new BillCreateCommand { Model = viewModel }, HttpContext.RequestAborted);

                _logger.LogInformation("Try Duplicate Bill Info {Bill}", viewModel);

                return Json(result.Result);

            }

            catch (Exception ex)

            {

                _logger.LogError("AddEdit Bill Info {Bill} - {exception}", viewModel, ex.Message);

                return Json("error");

            }

        }

        [HttpGet]

        public async Task<IActionResult> GetBillDependencies(long Id)

        {

            var result = await _billService.FindBillDependencies(new FindBillDependenciesQuery { Id = Id, UserId = CurrentUserId }, HttpContext.RequestAborted);

            return Json(result.Result);

        }

        [HttpGet]

        public async Task<IActionResult> DownloadBillFile(long id)

        {

            var file = await _billService.FindBillFile(new FindBillFileQuery { Id = id, UserId = CurrentUserId }, HttpContext.RequestAborted);

            if (file.File == null || string.IsNullOrEmpty(file.File.FileName))

                return NotFound();

            var filePath = AfaEnergyDashboard.Application.Bill.BillFileStorage.PhysicalPath(file.BillId, file.File.FileName);

            if (!System.IO.File.Exists(filePath))

                return NotFound();

            var contentType = string.IsNullOrWhiteSpace(file.File.ContentType) ? "application/octet-stream" : file.File.ContentType;

            var downloadName = string.IsNullOrWhiteSpace(file.File.OriginalFileName) ? file.File.FileName : file.File.OriginalFileName;

            return PhysicalFile(filePath, contentType, downloadName);

        }

        [HttpPost]

        [ValidateAntiForgeryToken]

        public async Task<IActionResult> DeleteBillFile(long id)

        {

            try

            {

                var result = await _billService.BillFileDelete(new BillFileDeleteCommand { Id = id, UserId = CurrentUserId }, HttpContext.RequestAborted);

                return Json(result.Result);

            }

            catch (Exception ex)

            {

                _logger.LogError("Delete Bill File {Id} - {exception}", id, ex.Message);

                return Json("error");

            }

        }

        [HttpPost]

        public async Task<IActionResult> DeleteBill(long Id)

        {

            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString();

            var bill = await _billService.FindByIdBill(new FindByIdBillQuery { Id = Id, UserId = userId }, HttpContext.RequestAborted);

            try

            {

                var result = await _billService.BillDelete(new BillDeleteCommand { Id = Id, UserId = userId }, HttpContext.RequestAborted);

                _logger.LogInformation("Delete Bill Info {Bill}", bill.BillResult);

                return Json(result.Result);

            }

            catch (Exception ex)

            {

                _logger.LogError("Delete Bill Info {Bill} - {exception}", bill.BillResult, ex.Message);

                return Json("error");

            }

        }

        [HttpGet]

        public async Task<IActionResult> CompleteInfo(long id)

        {

            var result = await _billService.FindBillInfo(new FindBillInfoQuery { Id = id, UserId = CurrentUserId }, HttpContext.RequestAborted);

            if (result.BillResult == null)

                return NotFound();

            var itemList = await _energyCarrierItemsService.FindAllByEnsheabIdEnergyCarrierItems(new FindAllByEnsheabIdEnergyCarrierItemsQuery { EnsheabId = result.BillResult.EnsheabId, billId = id, UserId = CurrentUserId }, HttpContext.RequestAborted);

            return View(new CompleteBillViewModel

            {

                Bill = result.BillResult,

                Items = itemList.EnergyCarrierItems.Body

            });

        }

        [HttpPost]

        public async Task<IActionResult> CalculateFormulas([FromBody] CalculateFormulasRequest request)

        {

            var bill = await _billService.FindByIdBill(new FindByIdBillQuery { Id = request.BillId, UserId = CurrentUserId }, HttpContext.RequestAborted);

            if (bill.BillResult == null)

                return Json(new Dictionary<string, decimal>());

            var itemList = await _energyCarrierItemsService.FindAllByEnsheabIdEnergyCarrierItems(new FindAllByEnsheabIdEnergyCarrierItemsQuery

            {

                EnsheabId = bill.BillResult.EnsheabId,

                billId = request.BillId,

                UserId = CurrentUserId

            }, HttpContext.RequestAborted);

            var formulas = itemList.EnergyCarrierItems.Body

                .Where(x => x.Type == "فرمول" && !string.IsNullOrWhiteSpace(x.Formula))

                .Select(x => (x.Code, x.Formula))

                .ToList();

            var result = FormulaCalculator.Calculate(formulas, request.Values ?? new Dictionary<string, decimal>());

            return Json(result);

        }

        [HttpPost]

        public async Task<IActionResult> SaveBillValues([FromBody] List<BillEnergyCarrierItemInput> items)

        {

            var result = await _billEnergyCarrierItemService.BillEnergyCarrierItemCreate(new BillEnergyCarrierItemCreateCommand { Items = items, UserId = CurrentUserId }, HttpContext.RequestAborted);

            return Json(result.Result);

        }

    }

}
