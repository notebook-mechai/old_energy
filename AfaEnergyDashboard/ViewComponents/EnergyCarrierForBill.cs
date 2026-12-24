using AfaEnergyDashboard.Application.EnergyCarrier;

using Microsoft.AspNetCore.Mvc;

namespace AfaEnergyDashboard.ViewComponents

{

    public class EnergyCarrierForBill : ViewComponent

    {


        private readonly IEnergyCarrierService _energyCarrierService;
        public EnergyCarrierForBill(IEnergyCarrierService energyCarrierService)

        {
            _energyCarrierService = energyCarrierService;


        }

        public async Task<IViewComponentResult> InvokeAsync()

        {

            var result = await _energyCarrierService.FindAllEnergyCarrier(new FindAllEnergyCarrierQuery { }, HttpContext.RequestAborted);

            if (result != null && result.EnergyCarrier != null && result.EnergyCarrier.Body != null && result.EnergyCarrier.Body.Any())

                return View(result.EnergyCarrier.Body);

            else

                return View(new List<Application.EnergyCarrier.ViewModels.EnergyCarrierViewModel>());

        }

    }

}
