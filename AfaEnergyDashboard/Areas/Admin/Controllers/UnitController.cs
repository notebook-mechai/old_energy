using AfaEnergyDashboard.Application.Unit;

using AfaEnergyDashboard.Application.Unit.ViewModels;

using Kendo.Mvc.Extensions;

using Kendo.Mvc.UI;

using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

using System.Security.Claims;

namespace AfaEnergyDashboard.Areas.Admin.Controllers

{

    [Authorize]

    [Area("Admin")]

    public class UnitController : Controller

    {


        private readonly ILogger<UnitController> _logger;

        private readonly IUnitService _unitService;
        public UnitController(ILogger<UnitController> logger, IUnitService unitService)

        {
            _unitService = unitService;


            _logger = logger;

        }

        public IActionResult Index()

        {

            return View();

        }

        public async Task<IActionResult> AllUnit_Read([DataSourceRequest] DataSourceRequest request, string SearchValue)

        {

            var model = await _unitService.FindAllPagingUnit(new FindAllPagingUnitQuery { search = SearchValue }, HttpContext.RequestAborted);

            var kendoRequest = new DataSourceRequest

            {

                Page = request.Page,

                PageSize = request.PageSize,

                Filters = request.Filters,

                Sorts = request.Sorts,

                Groups = request.Groups,

                Aggregates = request.Aggregates

            };

            var data = model.Unit.Body.ToDataSourceResult(kendoRequest);

            var result = new DataSourceResult()

            {

                AggregateResults = data.AggregateResults,

                Data = data.Data,

                Total = data.Total,

            };

            return new JsonResult(result);

        }

        [HttpGet]

        public async Task<IActionResult> AddEditUnit(long Id)

        {

            var unitViewModel = new UnitViewModel();

            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString();

            if (Id > 0)

            {

                var unit = await _unitService.FindByIdUnit(new FindByIdUnitQuery { Id = Id }, HttpContext.RequestAborted);

                if (unit.UnitResult != null)

                {

                    unitViewModel = unit.UnitResult;

                    _logger.LogInformation("Show Unit Info {Unit}", unit.UnitResult);

                }

                else

                    ModelState.AddModelError(string.Empty, "اطلاعات یافت نشد");

            }

            return PartialView("_AddEditUnit", unitViewModel);

        }

        public async Task<JsonResult> Unit_Read([DataSourceRequest] DataSourceRequest request)

        {

            var result = await _unitService.FindAllUnit(new FindAllUnitQuery { }, HttpContext.RequestAborted);

            return Json(result.Unit.Body);

        }

        [HttpPost]

        [ValidateAntiForgeryToken]

        public async Task<IActionResult> AddEditUnit(UnitViewModel viewModel)

        {

            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString();

            try

            {

                var result = await _unitService.UnitCreate(new UnitCreateCommand { Model = viewModel }, HttpContext.RequestAborted);

                _logger.LogInformation("Try Duplicate Unit Info {Unit}", viewModel);

                return Json(result.Result);

            }

            catch (Exception ex)

            {

                _logger.LogError("AddEdit Unit Info {Unit} - {exception}", viewModel, ex.Message);

                return Json("error");

            }

        }

        [HttpPost]

        public async Task<IActionResult> DeleteUnit(long Id)

        {

            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString();

            var unit = await _unitService.FindByIdUnit(new FindByIdUnitQuery { Id = Id }, HttpContext.RequestAborted);

            try

            {

                var result = await _unitService.UnitDelete(new UnitDeleteCommand { Id = Id }, HttpContext.RequestAborted);

                _logger.LogInformation("Delete Unit Info {Unit}", unit.UnitResult);

                return Json(result.Result);

            }

            catch (Exception ex)

            {

                _logger.LogError("Delete Unit Info {Unit} - {exception}", unit.UnitResult, ex.Message);

                return Json("error");

            }

        }

    }

}
