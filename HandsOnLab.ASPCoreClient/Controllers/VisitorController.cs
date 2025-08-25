using HandsOnLab.ASPCoreClient.Models;
using HandsOnLab.ASPCoreClient.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HandsOnLab.ASPCoreClient.Controllers
{
    public class VisitorController : Controller
    {
        private readonly IVisitorService _visitorService;

        public VisitorController(IVisitorService visitorService)
        {
            _visitorService = visitorService;
        }

        // GET: VisitorController
        public async Task<ActionResult> Index()
        {
            var models = await _visitorService.GetVisitorsAsync();
            return View(models);
        }

        // GET: VisitorController/Details/5
        public async Task<ActionResult> Details(int id)
        {
            var visitor = await _visitorService.GetVisitorByIdAsync(id);
            if (visitor == null)
                return NotFound();

            return View(visitor);
        }
    }
}
