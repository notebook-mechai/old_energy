
using AfaEnergyDashboard.Application.EnergyCarrier;

using AfaEnergyDashboard.Application.EnergyCarrier.ViewModels;

using Kendo.Mvc.Extensions;

using Kendo.Mvc.UI;

using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

using System.Security.Claims;

namespace AfaEnergyDashboard.Areas.Admin.Controllers

{

    [Authorize]

    [Area("Admin")]

    public class EnergyCarrierController : Controller

    {


        private readonly ILogger<EnergyCarrierController> _logger;

        private readonly IEnergyCarrierService _energyCarrierService;
        public EnergyCarrierController(ILogger<EnergyCarrierController> logger, IEnergyCarrierService energyCarrierService)

        {
            _energyCarrierService = energyCarrierService;


            _logger = logger;

        }

        public IActionResult Index()

        {

            return View();

        }

        public async Task<IActionResult> AllEnergyCarrier_Read([DataSourceRequest] DataSourceRequest request, string SearchValue)

        {

            var model = await _energyCarrierService.FindAllPagingEnergyCarrier(new FindAllPagingEnergyCarrierQuery { search = SearchValue }, HttpContext.RequestAborted);

            var kendoRequest = new DataSourceRequest

            {

                Page = request.Page,

                PageSize = request.PageSize,

                Filters = request.Filters,

                Sorts = request.Sorts,

                Groups = request.Groups,

                Aggregates = request.Aggregates

            };

            var data = model.EnergyCarrier.Body.ToDataSourceResult(kendoRequest);

            var result = new DataSourceResult()

            {

                AggregateResults = data.AggregateResults,

                Data = data.Data,

                Total = data.Total,

            };

            return new JsonResult(result);

        }

        [HttpGet]

        public async Task<IActionResult> AddEditEnergyCarrier(long Id)

        {

            var energyCarrierViewModel = new EnergyCarrierViewModel();

            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString();

            if (Id > 0)

            {

                var energyCarrier = await _energyCarrierService.FindByIdEnergyCarrier(new FindByIdEnergyCarrierQuery { Id = Id }, HttpContext.RequestAborted);

                if (energyCarrier.EnergyCarrierResult != null)

                {

                    energyCarrierViewModel = energyCarrier.EnergyCarrierResult;

                    _logger.LogInformation("Show EnergyCarrier Info {EnergyCarrier}", energyCarrier.EnergyCarrierResult);

                }

                else

                    ModelState.AddModelError(string.Empty, "اطلاعات یافت نشد");

            }

            return PartialView("_AddEditEnergyCarrier", energyCarrierViewModel);

        }

        public async Task<JsonResult> EnergyCarrier_Read([DataSourceRequest] DataSourceRequest request)

        {

            var result = await _energyCarrierService.FindAllEnergyCarrier(new FindAllEnergyCarrierQuery { }, HttpContext.RequestAborted);

            return Json(result.EnergyCarrier.Body);

        }

        [HttpPost]

        [ValidateAntiForgeryToken]

        public async Task<IActionResult> AddEditEnergyCarrier(EnergyCarrierViewModel viewModel)

        {

            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString();

            try

            {

                var result = await _energyCarrierService.EnergyCarrierCreate(new EnergyCarrierCreateCommand { Model = viewModel }, HttpContext.RequestAborted);

                _logger.LogInformation("Try Duplicate EnergyCarrier Info {EnergyCarrier}", viewModel);

                return Json(result.Result);

            }

            catch (Exception ex)

            {

                _logger.LogError("AddEdit EnergyCarrier Info {EnergyCarrier} - {exception}", viewModel, ex.Message);

                return Json("error");

            }

        }

        [HttpPost]

        public async Task<IActionResult> DeleteEnergyCarrier(long Id)

        {

            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString();

            var energyCarrier = await _energyCarrierService.FindByIdEnergyCarrier(new FindByIdEnergyCarrierQuery { Id = Id }, HttpContext.RequestAborted);

            try

            {

                var result = await _energyCarrierService.EnergyCarrierDelete(new EnergyCarrierDeleteCommand { Id = Id }, HttpContext.RequestAborted);

                _logger.LogInformation("Delete EnergyCarrier Info {EnergyCarrier}", energyCarrier.EnergyCarrierResult);

                return Json(result.Result);

            }

            catch (Exception ex)

            {

                _logger.LogError("Delete EnergyCarrier Info {EnergyCarrier} - {exception}", energyCarrier.EnergyCarrierResult, ex.Message);

                return Json("error");

            }

        }

    }

}
