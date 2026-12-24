using AfaEnergyDashboard.Application.EnergyCarrier;

using AfaEnergyDashboard.Application.Utilities;

using AfaEnergyDashboard.Application.EnergyCarrierItems;

using AfaEnergyDashboard.Application.EnergyCarrierItems.ViewModels;

using AfaEnergyDashboard.Application.Ensheab;

using AfaEnergyDashboard.Application.Unit;

using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

using System.Security.Claims;

namespace AfaEnergyDashboard.Areas.Admin.Controllers

{

    [Authorize]

    [Area("Admin")]

    public class EnergyCarrierItemController : Controller

    {


        private readonly ILogger<EnergyCarrierItemController> _logger;

        private readonly IEnergyCarrierItemsService _energyCarrierItemsService;
        private readonly IEnergyCarrierService _energyCarrierService;
        private readonly IEnsheabService _ensheabService;
        private readonly IUnitService _unitService;
        public EnergyCarrierItemController(ILogger<EnergyCarrierItemController> logger, IEnergyCarrierItemsService energyCarrierItemsService, IEnergyCarrierService energyCarrierService, IEnsheabService ensheabService, IUnitService unitService)

        {
            _energyCarrierItemsService = energyCarrierItemsService;
            _energyCarrierService = energyCarrierService;
            _ensheabService = ensheabService;
            _unitService = unitService;


            _logger = logger;

        }

        private string CurrentUserId => User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        public async Task<IActionResult> Index(long id)

        {

            var result = await _energyCarrierService.FindByIdEnergyCarrier(new FindByIdEnergyCarrierQuery { Id = id }, HttpContext.RequestAborted);

            ViewBag.Energycarrier = result.EnergyCarrierResult.Name;

            ViewBag.EnergycarrierId = id;

            var ensheabs = await _ensheabService.FindAllEnsheab(new FindAllEnsheabQuery { UserId = CurrentUserId }, HttpContext.RequestAborted);

            var units = await _unitService.FindAllUnit(new FindAllUnitQuery { }, HttpContext.RequestAborted);

            ViewBag.Units = units.Unit.Body;

            return View(ensheabs.Ensheab.Body);

        }

        [HttpGet]

        public async Task<IActionResult> GetItems(long? ensheabId, long energyCarrierId)

        {

            var items = await _energyCarrierItemsService.FindAllByEnsheabIdEnergyCarrierItems(new FindAllByEnsheabIdEnergyCarrierItemsQuery { EnsheabId = ensheabId, energyCarrierId = energyCarrierId, UserId = CurrentUserId }, HttpContext.RequestAborted);

            return Json(items.EnergyCarrierItems.Body);

        }

        [HttpPost]

        public async Task<IActionResult> AddItem(long? ensheabId, string title, string code, string type, string formula, string formulaEffectiveDate, long? unitId, int displayOrder = 0)

        {

            var item = new EnergyCarrierItemsViewModel

            {

                EnsheabId = ensheabId,

                Title = title,

                Code = code,

                Type = type,

                Formula = formula,

                FormulaEffectiveDate = ParseFormulaEffectiveDate(formulaEffectiveDate),

                UnitId = unitId,

                DisplayOrder = displayOrder

            };

            var result = await _energyCarrierItemsService.EnergyCarrierItemsCreate(new EnergyCarrierItemsCreateCommand { Model = item, UserId = CurrentUserId }, HttpContext.RequestAborted);

            return Json(result.Result);

        }

        [HttpPost]

        public async Task<IActionResult> UpdateItem(long id, long? ensheabId, string title, string code, string type, string formula, string formulaEffectiveDate, long? unitId, int displayOrder = 0)

        {

            var item = new EnergyCarrierItemsViewModel

            {

                Id = id,

                EnsheabId = ensheabId,

                Title = title,

                Code = code,

                Type = type,

                Formula = formula,

                FormulaEffectiveDate = ParseFormulaEffectiveDate(formulaEffectiveDate),

                UnitId = unitId,

                DisplayOrder = displayOrder

            };

            var result = await _energyCarrierItemsService.EnergyCarrierItemsCreate(new EnergyCarrierItemsCreateCommand { Model = item, UserId = CurrentUserId }, HttpContext.RequestAborted);

            return Json(result.Result);

        }

        [HttpPost]

        public async Task<IActionResult> UpdateItemOrder(long id, int displayOrder)

        {

            var result = await _energyCarrierItemsService.EnergyCarrierItemsUpdateOrder(new EnergyCarrierItemsUpdateOrderCommand

            {

                Id = id,

                DisplayOrder = displayOrder,

                UserId = CurrentUserId

            }, HttpContext.RequestAborted);

            return Json(result.Result);

        }

        [HttpPost]

        public async Task<IActionResult> MoveItem(long id, string direction)

        {

            var result = await _energyCarrierItemsService.EnergyCarrierItemsUpdateOrder(new EnergyCarrierItemsUpdateOrderCommand

            {

                Id = id,

                Move = direction,

                UserId = CurrentUserId

            }, HttpContext.RequestAborted);

            return Json(result.Result);

        }

        [HttpGet]

        public async Task<IActionResult> CopyPreview(long sourceEnsheabId, long targetEnsheabId, long energyCarrierId)

        {

            var result = await _energyCarrierItemsService.EnergyCarrierItemsCopyPreview(new EnergyCarrierItemsCopyPreviewQuery

            {

                SourceEnsheabId = sourceEnsheabId,

                TargetEnsheabId = targetEnsheabId,

                EnergyCarrierId = energyCarrierId,

                UserId = CurrentUserId

            }, HttpContext.RequestAborted);

            return Json(result.Result);

        }

        [HttpPost]

        public async Task<IActionResult> CopyItems(long sourceEnsheabId, long targetEnsheabId, long energyCarrierId)

        {

            var result = await _energyCarrierItemsService.EnergyCarrierItemsCopy(new EnergyCarrierItemsCopyCommand

            {

                SourceEnsheabId = sourceEnsheabId,

                TargetEnsheabId = targetEnsheabId,

                EnergyCarrierId = energyCarrierId,

                UserId = CurrentUserId

            }, HttpContext.RequestAborted);

            return Json(result.Result);

        }

        [HttpGet]

        public async Task<IActionResult> DeletePreview(long id)

        {

            var result = await _energyCarrierItemsService.EnergyCarrierItemsDelete(new EnergyCarrierItemsDeleteCommand

            {

                Id = id,

                Preview = true,

                UserId = CurrentUserId

            }, HttpContext.RequestAborted);

            return Json(result.Result);

        }

        [HttpPost]

        public async Task<IActionResult> DeleteItem(long id, bool deleteValues = false)

        {

            var result = await _energyCarrierItemsService.EnergyCarrierItemsDelete(new EnergyCarrierItemsDeleteCommand

            {

                Id = id,

                DeleteRelatedValues = deleteValues,

                UserId = CurrentUserId

            }, HttpContext.RequestAborted);

            return Json(result.Result);

        }

        private static DateTime? ParseFormulaEffectiveDate(string formulaEffectiveDate)

        {

            if (string.IsNullOrWhiteSpace(formulaEffectiveDate))

                return null;

            var dateResult = formulaEffectiveDate.CheckShamsiDateTime();

            return dateResult.IsShamsi ? dateResult.MiladiDate : null;

        }

    }

}
