using AfaEnergyDashboard.Application.Bill;

using AfaEnergyDashboard.Application.EnergyCarrier;

using AfaEnergyDashboard.Application.EnergyCarrierItems;

using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

using System.Security.Claims;

namespace AfaEnergyDashboard.Areas.Admin.Controllers

{

    [Authorize]

    [Area("Admin")]

    public class UploadOldDataController : Controller

    {


        private readonly ILogger<UploadOldDataController> _logger;

        private readonly IBillService _billService;
        private readonly IEnergyCarrierItemsService _energyCarrierItemsService;
        private readonly IEnergyCarrierService _energyCarrierService;
        public UploadOldDataController(ILogger<UploadOldDataController> logger, IBillService billService, IEnergyCarrierItemsService energyCarrierItemsService, IEnergyCarrierService energyCarrierService)

        {
            _billService = billService;
            _energyCarrierItemsService = energyCarrierItemsService;
            _energyCarrierService = energyCarrierService;


            _logger = logger;

        }

        public IActionResult Index()

        {

            return View();

        }

        [HttpPost]

        public async Task<IActionResult> ImportFromExcel(string subscription, IFormFile file)

        {

            try

            {

                var result = await _energyCarrierItemsService.EnergyCarrierItemsImportFromExcel(new EnergyCarrierItemsImportFromExcelCommand

                {

                    Subscription = subscription,

                    File = file,

                    UserId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value

                }, HttpContext.RequestAborted);

                _logger.LogInformation(

                    "Import EnergyCarrierItems from Excel - Subscription: {Subscription}, Success: {Success}, Failed: {Failed}",

                    subscription,

                    result.Result.Body?.SuccessCount,

                    result.Result.Body?.FailedCount);

                return Json(result.Result);

            }

            catch (Exception ex)

            {

                _logger.LogError(ex, "Import EnergyCarrierItems from Excel failed for subscription {Subscription}", subscription);

                return Json(new { Code = "error", Status = "error", Message = "خطا در بارگذاری فایل اکسل" });

            }

        }

        public async Task<IActionResult> ImportDataFromExcel()

        {

            var energyCarriers = await _energyCarrierService.FindAllEnergyCarrier(new FindAllEnergyCarrierQuery { }, HttpContext.RequestAborted);

            return View(energyCarriers.EnergyCarrier.Body);

        }

        [HttpPost]

        public async Task<IActionResult> ImportBillDatesFromExcel(long ensheabId, IFormFile file)

        {

            try

            {

                var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                var result = await _billService.BillDatesImportFromExcel(new BillDatesImportFromExcelCommand

                {

                    EnsheabId = ensheabId,

                    UserId = userId,

                    File = file

                }, HttpContext.RequestAborted);

                _logger.LogInformation(

                    "Import Bill dates from Excel - EnsheabId: {EnsheabId}, Success: {Success}, Failed: {Failed}",

                    ensheabId,

                    result.Result.Body?.SuccessCount,

                    result.Result.Body?.FailedCount);

                return Json(result.Result);

            }

            catch (Exception ex)

            {

                _logger.LogError(ex, "Import Bill dates from Excel failed for ensheab {EnsheabId}", ensheabId);

                return Json(new { Code = "error", Status = "error", Message = "خطا در بارگذاری فایل اکسل" });

            }

        }

        [HttpPost]

        public async Task<IActionResult> ImportBillDataFromExcel(long ensheabId, string subscription, IFormFile file)

        {

            try

            {

                var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                var result = await _billService.BillImportFromExcel(new BillImportFromExcelCommand

                {

                    EnsheabId = ensheabId,

                    Subscription = subscription,

                    UserId = userId,

                    File = file

                }, HttpContext.RequestAborted);

                _logger.LogInformation(

                    "Import Bill data from Excel - EnsheabId: {EnsheabId}, Subscription: {Subscription}, Success: {Success}, Failed: {Failed}",

                    ensheabId,

                    subscription,

                    result.Result.Body?.SuccessCount,

                    result.Result.Body?.FailedCount);

                return Json(result.Result);

            }

            catch (Exception ex)

            {

                _logger.LogError(ex, "Import Bill data from Excel failed for subscription {Subscription}", subscription);

                return Json(new { Code = "error", Status = "error", Message = "خطا در بارگذاری فایل اکسل" });

            }

        }

        public IActionResult ImportOldData()

        {

            return View();

        }

        [HttpPost]

        public async Task<IActionResult> ImportOldDataFromExcel(string subscription, IFormFile file)

        {

            try

            {

                var result = await _billService.BillValuesImportFromExcel(new BillValuesImportFromExcelCommand

                {

                    Subscription = subscription,

                    File = file,

                    UserId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value

                }, HttpContext.RequestAborted);

                _logger.LogInformation(

                    "Import old bill data from Excel - Subscription: {Subscription}, Success: {Success}, Failed: {Failed}",

                    subscription,

                    result.Result.Body?.SuccessCount,

                    result.Result.Body?.FailedCount);

                return Json(result.Result);

            }

            catch (Exception ex)

            {

                _logger.LogError(ex, "Import old bill data from Excel failed for subscription {Subscription}", subscription);

                return Json(new { Code = "error", Status = "error", Message = "خطا در بارگذاری فایل اکسل" });

            }

        }

    }

}
