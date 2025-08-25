using HandsOnLab.ASPCoreClient.Models;
using HandsOnLab.ASPCoreClient.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HandsOnLab.ASPCoreClient.Controllers
{
    public class CarController : Controller
    {
        private readonly ICarService _carService;

        public CarController(ICarService carService)
        {
            _carService = carService;
        }

        // GET: CarController
        public async Task<ActionResult> Index()
        {
            var models = await _carService.GetCarsAsync();
            return View(models);
        }

        // GET: CarController/Details/5
        public async Task<ActionResult> Details(int id)
        {
            var car = await _carService.GetCarByIdAsync(id);
            if (car == null)
                return NotFound();

            return View(car);
        }
    }
}
