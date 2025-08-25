using HandsOnLab.ASPCoreClient.Models;
using HandsOnLab.ASPCoreClient.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HandsOnLab.ASPCoreClient.Controllers
{
    public class DealerCarController : Controller
    {
        private readonly IDealerCarService _dealerCarService;

        public DealerCarController(IDealerCarService dealerCarService)
        {
            _dealerCarService = dealerCarService;
        }

        public async Task<IActionResult> Index()
        {
            var dealerCars = await _dealerCarService.GetDealerCarsAsync();
            return View(dealerCars);
        }

        public async Task<IActionResult> Details(int id)
        {
            var dealerCar = await _dealerCarService.GetDealerCarByIdAsync(id);
            if (dealerCar == null) return NotFound();

            return View(dealerCar);
        }
    }

}
