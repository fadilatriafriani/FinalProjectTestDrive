using HandsOnLab.ASPCoreClient.Models;
using HandsOnLab.ASPCoreClient.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HandsOnLab.ASPCoreClient.Controllers
{
    public class DealerController : Controller
    {
        private readonly IDealerService _dealerService;

        public DealerController(IDealerService dealerService)
        {
            _dealerService = dealerService;
        }

        // GET: DealerController
        public async Task<ActionResult> Index()
        {
            var models = await _dealerService.GetDealersAsync();
            return View(models);
        }

        // GET: DealerController/Details/5
        public async Task<ActionResult> Details(int id)
        {
            var dealer = await _dealerService.GetDealerByIdAsync(id);
            if (dealer == null)
                return NotFound();

            return View(dealer);
        }
    }
}
