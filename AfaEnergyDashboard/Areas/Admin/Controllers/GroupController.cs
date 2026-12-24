
using AfaEnergyDashboard.Application.Group;

using AfaEnergyDashboard.Application.Group.ViewModels;

using Kendo.Mvc.Extensions;

using Kendo.Mvc.UI;

using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

using System.Security.Claims;

namespace AfaEnergyDashboard.Areas.Admin.Controllers

{

    [Authorize]

    [Area("Admin")]

    public class GroupController : Controller

    {


        private readonly ILogger<GroupController> _logger;

        private readonly IGroupService _groupService;
        public GroupController(ILogger<GroupController> logger, IGroupService groupService)

        {
            _groupService = groupService;


            _logger = logger;

        }

        public IActionResult Index()

        {

            return View();

        }

        public async Task<IActionResult> AllGroup_Read([DataSourceRequest] DataSourceRequest request, string SearchValue)

        {

            var model = await _groupService.FindAllPagingGroup(new FindAllPagingGroupQuery { search = SearchValue }, HttpContext.RequestAborted);

            var kendoRequest = new DataSourceRequest

            {

                Page = request.Page,

                PageSize = request.PageSize,

                Filters = request.Filters,

                Sorts = request.Sorts,

                Groups = request.Groups,

                Aggregates = request.Aggregates

            };

            var data = model.Group.Body.ToDataSourceResult(kendoRequest);

            var result = new DataSourceResult()

            {

                AggregateResults = data.AggregateResults,

                Data = data.Data,

                Total = data.Total,

            };

            return new JsonResult(result);

        }

        [HttpGet]

        public async Task<IActionResult> AddEditGroup(long Id)

        {

            var groupViewModel = new GroupViewModel();

            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString();

            if (Id > 0)

            {

                var group = await _groupService.FindByIdGroup(new FindByIdGroupQuery { Id = Id }, HttpContext.RequestAborted);

                if (group.GroupResult != null)

                {

                    groupViewModel = group.GroupResult;

                    _logger.LogInformation("Show Group Info {Group}", group.GroupResult);

                }

                else

                    ModelState.AddModelError(string.Empty, "اطلاعات یافت نشد");

            }

            return PartialView("_AddEditGroup", groupViewModel);

        }

        public async Task<JsonResult> Group_Read([DataSourceRequest] DataSourceRequest request)

        {

            var result = await _groupService.FindAllGroup(new FindAllGroupQuery { }, HttpContext.RequestAborted);

            return Json(result.Group.Body);

        }

        [HttpPost]

        [ValidateAntiForgeryToken]

        public async Task<IActionResult> AddEditGroup(GroupViewModel viewModel)

        {

            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString();

            try

            {

                var result = await _groupService.GroupCreate(new GroupCreateCommand { Model = viewModel }, HttpContext.RequestAborted);

                _logger.LogInformation("Try Duplicate Group Info {Group}", viewModel);

                return Json(result.Result);

            }

            catch (Exception ex)

            {

                _logger.LogError("AddEdit Group Info {Group} - {exception}", viewModel, ex.Message);

                return Json("error");

            }

        }

        [HttpPost]

        public async Task<IActionResult> DeleteGroup(long Id)

        {

            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString();

            var group = await _groupService.FindByIdGroup(new FindByIdGroupQuery { Id = Id }, HttpContext.RequestAborted);

            try

            {

                var result = await _groupService.GroupDelete(new GroupDeleteCommand { Id = Id }, HttpContext.RequestAborted);

                _logger.LogInformation("Delete Group Info {Group}", group.GroupResult);

                return Json(result.Result);

            }

            catch (Exception ex)

            {

                _logger.LogError("Delete Group Info {Group} - {exception}", group.GroupResult, ex.Message);

                return Json("error");

            }

        }

    }

}
