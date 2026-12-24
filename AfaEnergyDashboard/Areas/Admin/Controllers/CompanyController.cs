using AfaEnergyDashboard.Application.Company;

using AfaEnergyDashboard.Application.Company.ViewModels;

using Kendo.Mvc.Extensions;

using Kendo.Mvc.UI;

using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

using System.Security.Claims;

namespace AfaEnergyDashboard.Areas.Admin.Controllers

{

    [Authorize]

    [Area("Admin")]

    public class CompanyController : Controller

    {


        private readonly ILogger<CompanyController> _logger;

        private readonly ICompanyService _companyService;
        public CompanyController(ILogger<CompanyController> logger, ICompanyService companyService)

        {
            _companyService = companyService;


            _logger = logger;

        }

        public IActionResult Index()

        {

            return View();

        }

        public async Task<IActionResult> AllCompany_Read([DataSourceRequest] DataSourceRequest request, string SearchValue)

        {

            var model = await _companyService.FindAllPagingCompany(new FindAllPagingCompanyQuery { search = SearchValue }, HttpContext.RequestAborted);

            var kendoRequest = new DataSourceRequest

            {

                Page = request.Page,

                PageSize = request.PageSize,

                Filters = request.Filters,

                Sorts = request.Sorts,

                Groups = request.Groups,

                Aggregates = request.Aggregates

            };

            var data = model.Company.Body.ToDataSourceResult(kendoRequest);

            var result = new DataSourceResult()

            {

                AggregateResults = data.AggregateResults,

                Data = data.Data,

                Total = data.Total,

            };

            return new JsonResult(result);

        }

        [HttpGet]

        public async Task<IActionResult> AddEditCompany(long Id)

        {

            var companyViewModel = new CompanyViewModel();

            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString();

            if (Id > 0)

            {

                var company = await _companyService.FindByIdCompany(new FindByIdCompanyQuery { Id = Id }, HttpContext.RequestAborted);

                if (company.CompanyResult != null)

                {

                    companyViewModel = company.CompanyResult;

                    _logger.LogInformation("Show Company Info {Company}", company.CompanyResult);

                }

                else

                    ModelState.AddModelError(string.Empty, "اطلاعات یافت نشد");

            }

            return PartialView("_AddEditCompany", companyViewModel);

        }

        public async Task<JsonResult> Company_Read([DataSourceRequest] DataSourceRequest request)

        {

            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var result = await _companyService.FindAllCompany(new FindAllCompanyQuery { UserId = userId }, HttpContext.RequestAborted);

            return Json(result.Company.Body);

        }

        [HttpPost]

        [ValidateAntiForgeryToken]

        public async Task<IActionResult> AddEditCompany(CompanyViewModel viewModel)

        {

            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString();

            try

            {

                var result = await _companyService.CompanyCreate(new CompanyCreateCommand { Model = viewModel }, HttpContext.RequestAborted);

                _logger.LogInformation("Try Duplicate Company Info {Company}", viewModel);

                return Json(result.Result);

            }

            catch (Exception ex)

            {

                _logger.LogError("AddEdit Company Info {Company} - {exception}", viewModel, ex.Message);

                return Json("error");

            }

        }

        [HttpPost]

        public async Task<IActionResult> DeleteCompany(long Id)

        {

            var userId = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier).Value.ToString();

            var company = await _companyService.FindByIdCompany(new FindByIdCompanyQuery { Id = Id }, HttpContext.RequestAborted);

            try

            {

                var result = await _companyService.CompanyDelete(new CompanyDeleteCommand { Id = Id }, HttpContext.RequestAborted);

                _logger.LogInformation("Delete Company Info {Company}", company.CompanyResult);

                return Json(result.Result);

            }

            catch (Exception ex)

            {

                _logger.LogError("Delete Company Info {Company} - {exception}", company.CompanyResult, ex.Message);

                return Json("error");

            }

        }

    }

}
