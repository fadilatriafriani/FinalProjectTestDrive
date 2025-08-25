using HandsOnLab.BL;
using HandsOnLab.BL.DTO;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace HandsOnLab.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DealerCarController : ControllerBase
    {
        private readonly IDealerCarBL _dealerCarBL;

        public DealerCarController(IDealerCarBL dealerCarBL)
        {
            _dealerCarBL = dealerCarBL;
        }

        // GET: api/DealerCar
        [HttpGet]
        public IActionResult GetAll()
        {
            var result = _dealerCarBL.GetAllDealerCars();
            return Ok(result);
        }

        // GET: api/DealerCar/5
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var result = _dealerCarBL.GetDealerCarById(id);
            if (result == null)
                return NotFound($"DealerCar with ID {id} not found.");

            return Ok(result);
        }

        // GET: api/DealerCar/ByDealer/3
        [HttpGet("ByDealer/{dealerId}")]
        public IActionResult GetByDealerId(int dealerId)
        {
            var result = _dealerCarBL.GetDealerCarsByDealerId(dealerId);
            if (result == null || !result.Any())
                return NotFound($"No cars found for dealer with ID {dealerId}.");

            return Ok(result);
        }
    }
}
