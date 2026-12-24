using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AfaEnergyDashboard.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    public class EnergyCarrierItemsController : Controller
    {
        private readonly ILogger<EnergyCarrierItemsController> _logger;
        public EnergyCarrierItemsController(ILogger<EnergyCarrierItemsController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
