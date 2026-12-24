using AfaEnergyDashboard.Application.Group;

using AfaEnergyDashboard.Application.PostGroup;

using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

using System.Security.Claims;

namespace AfaEnergyDashboard.Areas.Admin.Controllers

{

    [Authorize]

    [Area("Admin")]

    public class PostGroupController : Controller

    {


        private readonly ILogger<PostGroupController> _logger;

        private readonly IGroupService _groupService;
        private readonly IPostGroupService _postGroupService;
        public PostGroupController(ILogger<PostGroupController> logger, IGroupService groupService, IPostGroupService postGroupService)

        {
            _groupService = groupService;
            _postGroupService = postGroupService;


            _logger = logger;

        }

        public async Task<IActionResult> Index(long id)

        {

            var result = await _postGroupService.FindPostGroupViewList(new FindPostGroupViewListQuery { groupId = id }, HttpContext.RequestAborted);

            var group = await _groupService.FindByIdGroup(new FindByIdGroupQuery { Id = id }, HttpContext.RequestAborted);

            ViewBag.GroupId = id;

            ViewBag.Title = group.GroupResult.Title;

            return View(result.PostGroupViewModelDtoResult);

        }

        [HttpPost]

        public async Task<IActionResult> Assign(long groupId, List<long> postIds)

        {

            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString();

            var result = await _postGroupService.PostGroupCreate(new PostGroupCreateCommand { groupId = groupId, businessStructureIds = postIds }, HttpContext.RequestAborted);

            _logger.LogInformation("Insert PostGroup Info {PostGroup}", result.Result);

            return Json(result.Result);

        }

        [HttpPost]

        public async Task<IActionResult> Delete(long businessStructureId, long groupId)

        {

            var UserId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString();

            var result = await _postGroupService.PostGroupDelete(new PostGroupDeleteCommand { groupId = groupId, businessStructureId = businessStructureId }, HttpContext.RequestAborted);

            _logger.LogInformation("Delete PostGroup Info {PostGroup}", result.Result);

            return Json(result.Result);

        }

        public async Task<IActionResult> List()

        {

            var postgroup = await _postGroupService.FindPostGroup(new FindPostGroupQuery { }, HttpContext.RequestAborted);

            return View(postgroup.GroupWithPosts.Body);

        }

    }

}
