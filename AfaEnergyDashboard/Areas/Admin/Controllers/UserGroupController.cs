using AfaEnergyDashboard.Application.Group;

using AfaEnergyDashboard.Application.UserGroup;

using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

using System.Security.Claims;

namespace AfaEnergyDashboard.Areas.Admin.Controllers

{

    [Authorize]

    [Area("Admin")]

    public class UserGroupController : Controller

    {


        private readonly ILogger<UserGroupController> _logger;

        private readonly IGroupService _groupService;
        private readonly IUserGroupService _userGroupService;
        public UserGroupController(ILogger<UserGroupController> logger, IGroupService groupService, IUserGroupService userGroupService)

        {
            _groupService = groupService;
            _userGroupService = userGroupService;


            _logger = logger;

        }

        public async Task<IActionResult> Index(long id)

        {

            var result = await _userGroupService.FindUserGroupViewList(new FindUserGroupViewListQuery { groupId = id }, HttpContext.RequestAborted);

            var group = await _groupService.FindByIdGroup(new FindByIdGroupQuery { Id = id }, HttpContext.RequestAborted);

            ViewBag.GroupId = id;

            ViewBag.Title = group.GroupResult.Title;

            return View(result.UserGroupViewModelDtoResult);

        }

        [HttpPost]

        public async Task<IActionResult> Assign(long groupId, List<string> userIds)

        {

            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString();

            var result = await _userGroupService.UserGroupCreate(new UserGroupCreateCommand { groupId = groupId, userIds = userIds }, HttpContext.RequestAborted);

            _logger.LogInformation("Insert UserGroup Info {UserGroup}", result.Result);

            return Json(result.Result);

        }

        [HttpPost]

        public async Task<IActionResult> Delete(string userId, long groupId)

        {

            var UserId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString();

            var result = await _userGroupService.UserGroupDelete(new UserGroupDeleteCommand { groupId = groupId, userId = userId }, HttpContext.RequestAborted);

            _logger.LogInformation("Delete UserGroup Info {UserGroup}", result.Result);

            return Json(result.Result);

        }

        public async Task<IActionResult> List()

        {

            var usergroup = await _userGroupService.FindUserGroup(new FindUserGroupQuery { }, HttpContext.RequestAborted);

            return View(usergroup.GroupWithUsers.Body);

        }

    }

}
