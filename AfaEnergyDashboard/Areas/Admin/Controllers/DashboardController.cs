using AfaEnergyDashboard.Application.Dashboard;

using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

using System.Security.Claims;

namespace AfaEnergyDashboard.Areas.Admin.Controllers

{

    [Authorize]

    [Area("Admin")]

    public class DashboardController : Controller

    {


        private readonly ILogger<DashboardController> _logger;

        private readonly IDashboardService _dashboardService;
        public DashboardController(ILogger<DashboardController> logger, IDashboardService dashboardService)

        {
            _dashboardService = dashboardService;


            _logger = logger;

        }

        public async Task<IActionResult> Index()

        {

            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var model = await _dashboardService.FindDashboardInfo(new FindDashboardInfoQuery { UserId = userId });

            return View(model.DashboardCountsResult);

        }

    }

}
