using AfaEnergyDashboard.Application.ConsumtionType;

using AfaEnergyDashboard.Application.ConsumtionType.ViewModels;

using Kendo.Mvc.Extensions;

using Kendo.Mvc.UI;

using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

using System.Security.Claims;

namespace AfaEnergyDashboard.Areas.Admin.Controllers

{

    [Authorize]

    [Area("Admin")]

    public class ConsumtionTypeController : Controller

    {


        private readonly ILogger<ConsumtionTypeController> _logger;

        private readonly IConsumtionTypeService _consumtionTypeService;
        public ConsumtionTypeController(ILogger<ConsumtionTypeController> logger, IConsumtionTypeService consumtionTypeService)

        {
            _consumtionTypeService = consumtionTypeService;


            _logger = logger;

        }

        public IActionResult Index()

        {

            return View();

        }

        public async Task<IActionResult> AllConsumtionType_Read([DataSourceRequest] DataSourceRequest request, string SearchValue)

        {

            var model = await _consumtionTypeService.FindAllPagingConsumtionType(new FindAllPagingConsumtionTypeQuery { search = SearchValue }, HttpContext.RequestAborted);

            var kendoRequest = new DataSourceRequest

            {

                Page = request.Page,

                PageSize = request.PageSize,

                Filters = request.Filters,

                Sorts = request.Sorts,

                Groups = request.Groups,

                Aggregates = request.Aggregates

            };

            var data = model.ConsumtionType.Body.ToDataSourceResult(kendoRequest);

            var result = new DataSourceResult()

            {

                AggregateResults = data.AggregateResults,

                Data = data.Data,

                Total = data.Total,

            };

            return new JsonResult(result);

        }

        [HttpGet]

        public async Task<IActionResult> AddEditConsumtionType(long Id)

        {

            var consumtionTypeViewModel = new ConsumtionTypeViewModel();

            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString();

            if (Id > 0)

            {

                var consumtionType = await _consumtionTypeService.FindByIdConsumtionType(new FindByIdConsumtionTypeQuery { Id = Id }, HttpContext.RequestAborted);

                if (consumtionType.ConsumtionTypeResult != null)

                {

                    consumtionTypeViewModel = consumtionType.ConsumtionTypeResult;

                    _logger.LogInformation("Show ConsumtionType Info {ConsumtionType}", consumtionType.ConsumtionTypeResult);

                }

                else

                    ModelState.AddModelError(string.Empty, "اطلاعات یافت نشد");

            }

            return PartialView("_AddEditConsumtionType", consumtionTypeViewModel);

        }

        public async Task<JsonResult> ConsumtionType_Read([DataSourceRequest] DataSourceRequest request)

        {

            var result = await _consumtionTypeService.FindAllConsumtionType(new FindAllConsumtionTypeQuery { }, HttpContext.RequestAborted);

            return Json(result.ConsumtionType.Body);

        }

        [HttpPost]

        [ValidateAntiForgeryToken]

        public async Task<IActionResult> AddEditConsumtionType(ConsumtionTypeViewModel viewModel)

        {

            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString();

            try

            {

                var result = await _consumtionTypeService.ConsumtionTypeCreate(new ConsumtionTypeCreateCommand { Model = viewModel }, HttpContext.RequestAborted);

                _logger.LogInformation("Try Duplicate ConsumtionType Info {ConsumtionType}", viewModel);

                return Json(result.Result);

            }

            catch (Exception ex)

            {

                _logger.LogError("AddEdit ConsumtionType Info {ConsumtionType} - {exception}", viewModel, ex.Message);

                return Json("error");

            }

        }

        [HttpPost]

        public async Task<IActionResult> DeleteConsumtionType(long Id)

        {

            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString();

            var consumtionType = await _consumtionTypeService.FindByIdConsumtionType(new FindByIdConsumtionTypeQuery { Id = Id }, HttpContext.RequestAborted);

            try

            {

                var result = await _consumtionTypeService.ConsumtionTypeDelete(new ConsumtionTypeDeleteCommand { Id = Id }, HttpContext.RequestAborted);

                _logger.LogInformation("Delete ConsumtionType Info {ConsumtionType}", consumtionType.ConsumtionTypeResult);

                return Json(result.Result);

            }

            catch (Exception ex)

            {

                _logger.LogError("Delete ConsumtionType Info {ConsumtionType} - {exception}", consumtionType.ConsumtionTypeResult, ex.Message);

                return Json("error");

            }

        }

    }

}
