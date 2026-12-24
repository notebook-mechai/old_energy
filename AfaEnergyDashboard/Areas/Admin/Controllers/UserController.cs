
using AfaEnergyDashboard.Application.User;

using AfaEnergyDashboard.Application.User.ViewModels;

using Kendo.Mvc.Extensions;

using Kendo.Mvc.UI;

using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

using System.Security.Claims;

namespace AfaEnergyDashboard.Areas.Admin.Controllers

{

    [Authorize]

    [Area("Admin")]

    public class UserController : Controller

    {


        private readonly ILogger<UserController> _logger;

        private readonly IUserService _userService;
        public UserController(ILogger<UserController> logger, IUserService userService)

        {
            _userService = userService;


            _logger = logger;

        }

        public IActionResult Index()

        {

            return View();

        }

        public async Task<IActionResult> AllUser_Read([DataSourceRequest] DataSourceRequest request, string SearchValue)

        {

            var model = await _userService.FindAllPagingUser(new FindAllPagingUserQuery { search = SearchValue }, HttpContext.RequestAborted);

            var kendoRequest = new DataSourceRequest

            {

                Page = request.Page,

                PageSize = request.PageSize,

                Filters = request.Filters,

                Sorts = request.Sorts,

                Groups = request.Groups,

                Aggregates = request.Aggregates

            };

            var data = model.User.Body.ToDataSourceResult(kendoRequest);

            var result = new DataSourceResult()

            {

                AggregateResults = data.AggregateResults,

                Data = data.Data,

                Total = data.Total,

            };

            return new JsonResult(result);

        }

        [HttpGet]

        public async Task<IActionResult> AddEditUser(string Id)

        {

            var userViewModel = new UserViewModel();

            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString();

            if (!string.IsNullOrEmpty(Id) && Id != "0")

            {

                var user = await _userService.FindUserById(new FindUserByIdQuery { Id = Id }, HttpContext.RequestAborted);

                if (user.UserResult != null)

                {

                    userViewModel = user.UserResult;

                    _logger.LogInformation("Show User Info {User}", user.UserResult);

                }

                else

                    ModelState.AddModelError(string.Empty, "اطلاعات یافت نشد");

            }

            return PartialView("_AddEditUser", userViewModel);

        }

        public async Task<JsonResult> User_Read([DataSourceRequest] DataSourceRequest request)

        {

            var result = await _userService.FindAllUser(new FindAllUserQuery { }, HttpContext.RequestAborted);

            return Json(result.User.Body);

        }

        [HttpPost]

        [ValidateAntiForgeryToken]

        public async Task<IActionResult> AddEditUser(UserViewModel viewModel)

        {

            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString();

            try

            {

                var result = await _userService.UserCreate(new UserCreateCommand { Model = viewModel, ActorUserId = userId }, HttpContext.RequestAborted);

                _logger.LogInformation("Try Duplicate User Info {User}", viewModel);

                return Json(result.Result);

            }

            catch (Exception ex)

            {

                _logger.LogError("AddEdit User Info {User} - {exception}", viewModel, ex.Message);

                return Json("error");

            }

        }

        [HttpPost]

        public async Task<IActionResult> DeleteUser(string Id)

        {

            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString();

            var user = await _userService.FindUserById(new FindUserByIdQuery { Id = Id }, HttpContext.RequestAborted);

            try

            {

                var result = await _userService.UserDelete(new UserDeleteCommand { Id = Id }, HttpContext.RequestAborted);

                _logger.LogInformation("Delete User Info {User}", user.UserResult);

                return Json(result.Result);

            }

            catch (Exception ex)

            {

                _logger.LogError("Delete User Info {User} - {exception}", user.UserResult, ex.Message);

                return Json("error");

            }

        }

    }

}
