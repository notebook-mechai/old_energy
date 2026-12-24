
using AfaEnergyDashboard.Application.Ensheab;

using AfaEnergyDashboard.Application.Ensheab.ViewModels;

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

    public class EnsheabController : Controller

    {


        private readonly ILogger<EnsheabController> _logger;

        private readonly IEnsheabService _ensheabService;
        public EnsheabController(ILogger<EnsheabController> logger, IEnsheabService ensheabService)

        {
            _ensheabService = ensheabService;


            _logger = logger;

        }

        private string CurrentUserId => User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        public IActionResult Index()

        {

            return View();

        }

        public async Task<IActionResult> AllEnsheab_Read([DataSourceRequest] DataSourceRequest request, string SearchValue)

        {

            var model = await _ensheabService.FindAllPagingEnsheab(new FindAllPagingEnsheabQuery { search = SearchValue, UserId = CurrentUserId }, HttpContext.RequestAborted);

            var kendoRequest = new DataSourceRequest

            {

                Page = request.Page,

                PageSize = request.PageSize,

                Filters = request.Filters,

                Sorts = request.Sorts,

                Groups = request.Groups,

                Aggregates = request.Aggregates

            };

            var data = model.Ensheab.Body.ToDataSourceResult(kendoRequest);

            var result = new DataSourceResult()

            {

                AggregateResults = data.AggregateResults,

                Data = data.Data,

                Total = data.Total,

            };

            return new JsonResult(result);

        }

        [HttpGet]

        public async Task<IActionResult> AddEditEnsheab(long Id)

        {

            var ensheabViewModel = new EnsheabViewModel();

            ensheabViewModel.PersianExpireDateTime = Application.Utilities.DateTimeExtensions.ConvertMiladiToShamsi(DateTime.Now, "yyyy/MM/dd");

            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString();

            if (Id > 0)

            {

                var ensheab = await _ensheabService.FindByIdEnsheab(new FindByIdEnsheabQuery { Id = Id, UserId = userId }, HttpContext.RequestAborted);

                if (ensheab.EnsheabResult != null)

                {

                    ensheabViewModel = ensheab.EnsheabResult;

                    ensheabViewModel.PersianExpireDateTime = Application.Utilities.DateTimeExtensions.ConvertMiladiToShamsi(ensheab.EnsheabResult.ExpireDateTime,"yyyy/MM/dd");

                    _logger.LogInformation("Show Ensheab Info {Ensheab}", ensheab.EnsheabResult);

                }

                else

                    ModelState.AddModelError(string.Empty, "اطلاعات یافت نشد");

            }

            return PartialView("_AddEditEnsheab", ensheabViewModel);

        }

        public async Task<JsonResult> Ensheab_Read([DataSourceRequest] DataSourceRequest request)

        {

            var result = await _ensheabService.FindAllEnsheab(new FindAllEnsheabQuery { UserId = CurrentUserId }, HttpContext.RequestAborted);

            return Json(result.Ensheab.Body);

        }

        public async Task<JsonResult> EnsheabByEnergyCarrier_Read([DataSourceRequest] DataSourceRequest request, long energycarrierId)

        {

            var result = await _ensheabService.FindAllByEnergyCarrierEnsheab(new FindAllByEnergyCarrierEnsheabQuery { energycarrierId = energycarrierId, UserId = CurrentUserId }, HttpContext.RequestAborted);

            return Json(result.Ensheab.Body);

        }

        public async Task<JsonResult> EnsheabByEnergyCarrierBycompany_Read([DataSourceRequest] DataSourceRequest request, long energycarrierId, long companyId)

        {

            var result = await _ensheabService.FindAllByEnergyCarrierCompanyEnsheab(new FindAllByEnergyCarrierCompanyEnsheabQuery { energycarrierId = energycarrierId, comapnyId = companyId, UserId = CurrentUserId }, HttpContext.RequestAborted);

            return Json(result.Ensheab.Body);

        }

        [HttpPost]

        [ValidateAntiForgeryToken]

        public async Task<IActionResult> AddEditEnsheab(EnsheabViewModel viewModel)

        {

            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString();

            try

            {

                var result = await _ensheabService.EnsheabCreate(new EnsheabCreateCommand { Model = viewModel, UserId = userId }, HttpContext.RequestAborted);

                _logger.LogInformation("Try Duplicate Ensheab Info {Ensheab}", viewModel);

                return Json(result.Result);

            }

            catch (Exception ex)

            {

                _logger.LogError("AddEdit Ensheab Info {Ensheab} - {exception}", viewModel, ex.Message);

                return Json("error");

            }

        }

        [HttpGet]

        public async Task<IActionResult> DownloadAttachment(long id)

        {

            var ensheab = await _ensheabService.FindByIdEnsheab(new FindByIdEnsheabQuery { Id = id, UserId = CurrentUserId }, HttpContext.RequestAborted);

            if (ensheab.EnsheabResult == null || string.IsNullOrEmpty(ensheab.EnsheabResult.AttachmentFileName))

                return NotFound();

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "upload", "ensheab", ensheab.EnsheabResult.AttachmentFileName);

            if (!System.IO.File.Exists(filePath))

                return NotFound();

            var contentType = "application/octet-stream";

            var downloadName = string.IsNullOrEmpty(ensheab.EnsheabResult.AttachmentOriginalFileName)

                ? ensheab.EnsheabResult.AttachmentFileName

                : ensheab.EnsheabResult.AttachmentOriginalFileName;

            return PhysicalFile(filePath, contentType, downloadName);

        }

        [HttpGet]

        public IActionResult DownloadExcelTemplate()

        {

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "files", "templates", "ensheab-import-template.xlsx");

            if (!System.IO.File.Exists(filePath))

                return NotFound();

            return PhysicalFile(filePath, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "ensheab-import-template.xlsx");

        }

        [HttpPost]

        public async Task<IActionResult> ImportFromExcel(IFormFile file)

        {

            try

            {

                var result = await _ensheabService.EnsheabImportFromExcel(new EnsheabImportFromExcelCommand { File = file, UserId = CurrentUserId }, HttpContext.RequestAborted);

                _logger.LogInformation("Import Ensheab from Excel - Success: {Success}, Failed: {Failed}",

                    result.Result.Body?.SuccessCount, result.Result.Body?.FailedCount);

                return Json(result.Result);

            }

            catch (Exception ex)

            {

                _logger.LogError(ex, "Import Ensheab from Excel failed");

                return Json(new { Code = "error", Status = "error", Message = "خطا در بارگذاری فایل اکسل" });

            }

        }

        [HttpPost]

        public async Task<IActionResult> DeleteEnsheab(long Id)

        {

            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString();

            var ensheab = await _ensheabService.FindByIdEnsheab(new FindByIdEnsheabQuery { Id = Id, UserId = userId }, HttpContext.RequestAborted);

            try

            {

                var result = await _ensheabService.EnsheabDelete(new EnsheabDeleteCommand { Id = Id, UserId = userId }, HttpContext.RequestAborted);

                _logger.LogInformation("Delete Ensheab Info {Ensheab}", ensheab.EnsheabResult);

                return Json(result.Result);

            }

            catch (Exception ex)

            {

                _logger.LogError("Delete Ensheab Info {Ensheab} - {exception}", ensheab.EnsheabResult, ex.Message);

                return Json("error");

            }

        }

    }

}
