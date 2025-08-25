using HandsOnLab.ASPCoreClient.Models;
using HandsOnLab.ASPCoreClient.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace HandsOnLab.ASPCoreClient.Controllers
{
    public class TestDriveController : Controller
    {
        private readonly ITestDriveService _testDriveService;
        private readonly IVisitorService _visitorService;
        private readonly IDealerCarService _dealerCarService;
        private readonly IDealerService _dealerService;
        private readonly ICarService _carService;

        public TestDriveController(
            ITestDriveService testDriveService,
            IVisitorService visitorService,
            IDealerCarService dealerCarService,
            IDealerService dealerService,
            ICarService carService)
        {
            _testDriveService = testDriveService;
            _visitorService = visitorService;
            _dealerCarService = dealerCarService;
            _dealerService = dealerService;
            _carService = carService;
        }

        // GET: TestDrive/InputDealer
        public IActionResult InputDealer()
        {
            var account = HttpContext.Session.GetString("account");
            if (string.IsNullOrEmpty(account))
            {
                return RedirectToAction("Login", "Accounts");
            }
            // Halaman untuk memasukkan Dealer ID
            return View();
        }

        // GET: TestDrive/Index?dealerId=1
        public async Task<IActionResult> Index(int? dealerId)
        {
            var account = HttpContext.Session.GetString("account");
            if (string.IsNullOrEmpty(account))
            {
                return RedirectToAction("Login", "Accounts");
            }

            var user = JsonSerializer.Deserialize<UserViewModel>(account);
            var token = user?.Token;

            if (dealerId == null || dealerId < 1 || dealerId > 5)
            {
                return RedirectToAction("InputDealer");
            }

            HttpContext.Session.SetInt32("DealerId", dealerId.Value);

            var testDrives = await _testDriveService.GetTestDrivesAsync(token);
            var visitors = await _visitorService.GetVisitorsAsync(token);
            var dealerCars = await _dealerCarService.GetDealerCarsAsync(token);
            var dealers = await _dealerService.GetDealersAsync(token);
            var cars = await _carService.GetCarsAsync(token);

            var dealerCarIds = dealerCars
                .Where(dc => dc.DealerId == dealerId.Value)
                .Select(dc => dc.DealerCarId)
                .ToList();

            var filteredTestDrives = testDrives
                .Where(td => dealerCarIds.Contains(td.DealerCarId))
                .ToList();

            var viewModels = filteredTestDrives.Select(td =>
            {
                var visitor = visitors.FirstOrDefault(v => v.VisitorId == td.VisitorId);
                var dealerCar = dealerCars.FirstOrDefault(dc => dc.DealerCarId == td.DealerCarId);
                var dealer = dealers.FirstOrDefault(d => d.DealerId == dealerCar?.DealerId);
                var car = cars.FirstOrDefault(c => c.CarModelId == dealerCar?.CarModelId);

                return new TestDrive
                {
                    TestDriveId = td.TestDriveId,
                    VisitorName = visitor?.VisitorName ?? "-",
                    Gender = visitor?.Gender ?? "-",
                    Phone = visitor?.Phone ?? "-",
                    Email = visitor?.Email ?? "-",
                    DealerName = dealer?.DealerName ?? "-",
                    CarModelName = car?.ModelName ?? "-",
                    DateTestDrive = td.DateTestDrive,
                    Status = td.Status,
                    Note = td.Note
                };
            }).ToList();

            return View(viewModels);
        }

        // GET: TestDrive/Details/5
        public async Task<IActionResult> Detail(int id)
        {
            var account = HttpContext.Session.GetString("account");
            if (string.IsNullOrEmpty(account))
            {
                return RedirectToAction("Login", "Accounts");
            }

            var user = JsonSerializer.Deserialize<UserViewModel>(account);
            var token = user?.Token;

            var td = await _testDriveService.GetTestDriveByIdAsync(id, token);
            if (td == null)
            {
                return NotFound();
            }

            var visitor = await _visitorService.GetVisitorByIdAsync(td.VisitorId, token);
            var dealerCar = await _dealerCarService.GetDealerCarByIdAsync(td.DealerCarId, token);
            var dealer = dealerCar != null ? await _dealerService.GetDealerByIdAsync(dealerCar.DealerId, token) : null;
            var car = dealerCar != null ? await _carService.GetCarByIdAsync(dealerCar.CarModelId, token) : null;

            var viewModel = new TestDrive
            {
                TestDriveId = td.TestDriveId,
                VisitorName = visitor?.VisitorName ?? "-",
                Gender = visitor?.Gender ?? "-",
                Phone = visitor?.Phone ?? "-",
                Email = visitor?.Email ?? "-",
                DealerName = dealer?.DealerName ?? "-",
                CarModelName = car?.ModelName ?? "-",
                DateTestDrive = td.DateTestDrive,
                Status = td.Status,
                Note = td.Note
            };

            return View(viewModel);
        }

        // PUT: TestDrive/UpdateStatus/5
        [HttpPut]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] string newStatus)
        {
            try
            {
                var account = HttpContext.Session.GetString("account");
                if (string.IsNullOrEmpty(account))
                {
                    return Unauthorized("User is not logged in.");
                }

                var user = JsonSerializer.Deserialize<UserViewModel>(account);
                var token = user?.Token;

                bool updated = await _testDriveService.UpdateTestDriveStatusAsync(id, newStatus, token);
                if (updated)
                    return Ok(new { message = "Status updated successfully." });

                return BadRequest("Failed to update status.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
