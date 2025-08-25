using HandsOnLab.BL;
using HandsOnLab.BL.DTO;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace HandsOnLab.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DealerController : ControllerBase
    {
        private readonly IDealerBL _dealerBL;

        public DealerController(IDealerBL dealerBL)
        {
            _dealerBL = dealerBL;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            List<DealerDTO> dealers = _dealerBL.GetAllDealers();
            return Ok(dealers);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var dealer = _dealerBL.GetDealerById(id);
            if (dealer == null)
                return NotFound();
            return Ok(dealer);
        }
      
    }
}
