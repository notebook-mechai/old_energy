
using AfaEnergyDashboard.Application.BusinessStructure;

using AfaEnergyDashboard.Application.BusinessStructure.ViewModels;

using Kendo.Mvc.Extensions;

using Kendo.Mvc.UI;

using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

using System.Security.Claims;

namespace AfaEnergyDashboard.Areas.Admin.Controllers

{

    [Authorize]

    [Area("Admin")]

    public class BusinessStructureController : Controller

    {


        private readonly ILogger<BusinessStructureController> _logger;

        private readonly IBusinessStructureService _businessStructureService;
        public BusinessStructureController(ILogger<BusinessStructureController> logger, IBusinessStructureService businessStructureService)

        {
            _businessStructureService = businessStructureService;


            _logger = logger;

        }

        public IActionResult Index()

        {

            return View();

        }

        public async Task<IActionResult> AllBusinessStructure_Read([DataSourceRequest] DataSourceRequest request, string SearchValue)

        {

            var model = await _businessStructureService.FindAllPagingBusinessStructure(new FindAllPagingBusinessStructureQuery { search = SearchValue }, HttpContext.RequestAborted);

            var kendoRequest = new DataSourceRequest

            {

                Page = request.Page,

                PageSize = request.PageSize,

                Filters = request.Filters,

                Sorts = request.Sorts,

                Groups = request.Groups,

                Aggregates = request.Aggregates

            };

            var data = model.BusinessStructure.Body.ToDataSourceResult(kendoRequest);

            var result = new DataSourceResult()

            {

                AggregateResults = data.AggregateResults,

                Data = data.Data,

                Total = data.Total,

            };

            return new JsonResult(result);

        }

        [HttpGet]

        public async Task<IActionResult> AddEditBusinessStructure(long Id)

        {

            var businessStructureViewModel = new BusinessStructureViewModel();

            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString();

            if (Id > 0)

            {

                var businessStructure = await _businessStructureService.FindByIdBusinessStructure(new FindByIdBusinessStructureQuery { Id = Id }, HttpContext.RequestAborted);

                if (businessStructure.BusinessStructureResult != null)

                {

                    businessStructureViewModel = businessStructure.BusinessStructureResult;

                    _logger.LogInformation("Show BusinessStructure Info {BusinessStructure}", businessStructure.BusinessStructureResult);

                }

                else

                    ModelState.AddModelError(string.Empty, "اطلاعات یافت نشد");

            }

            return PartialView("_AddEditBusinessStructure", businessStructureViewModel);

        }

        public async Task<JsonResult> BusinessStructure_Read([DataSourceRequest] DataSourceRequest request)

        {

            var result = await _businessStructureService.FindAllBusinessStructure(new FindAllBusinessStructureQuery { }, HttpContext.RequestAborted);

            return Json(result.BusinessStructure.Body);

        }

        [HttpPost]

        [ValidateAntiForgeryToken]

        public async Task<IActionResult> AddEditBusinessStructure(BusinessStructureViewModel viewModel)

        {

            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString();

            try

            {

                var result = await _businessStructureService.BusinessStructureCreate(new BusinessStructureCreateCommand { Model = viewModel }, HttpContext.RequestAborted);

                _logger.LogInformation("Try Duplicate BusinessStructure Info {BusinessStructure}", viewModel);

                return Json(result.Result);

            }

            catch (Exception ex)

            {

                _logger.LogError("AddEdit BusinessStructure Info {BusinessStructure} - {exception}", viewModel, ex.Message);

                return Json("error");

            }

        }

        [HttpPost]

        public async Task<IActionResult> DeleteBusinessStructure(long Id)

        {

            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString();

            var businessStructure = await _businessStructureService.FindByIdBusinessStructure(new FindByIdBusinessStructureQuery { Id = Id }, HttpContext.RequestAborted);

            try

            {

                var result = await _businessStructureService.BusinessStructureDelete(new BusinessStructureDeleteCommand { Id = Id }, HttpContext.RequestAborted);

                _logger.LogInformation("Delete BusinessStructure Info {BusinessStructure}", businessStructure.BusinessStructureResult);

                return Json(result.Result);

            }

            catch (Exception ex)

            {

                _logger.LogError("Delete BusinessStructure Info {BusinessStructure} - {exception}", businessStructure.BusinessStructureResult, ex.Message);

                return Json("error");

            }

        }

    }

}
