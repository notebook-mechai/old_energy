using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AfaEnergyDashboard.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    public class BillEnergyCarrierItemController : Controller
    {
        private readonly ILogger<BillEnergyCarrierItemController> _logger;
        public BillEnergyCarrierItemController(ILogger<BillEnergyCarrierItemController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
