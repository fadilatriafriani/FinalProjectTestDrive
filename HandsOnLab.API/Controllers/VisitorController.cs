using HandsOnLab.BL;
using HandsOnLab.BL.DTO;
using Microsoft.AspNetCore.Mvc;

namespace HandsOnLab.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VisitorController : ControllerBase
    {
        private readonly IVisitorBL _visitorBL;

        public VisitorController(IVisitorBL visitorBL)
        {
            _visitorBL = visitorBL;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var visitors = _visitorBL.GetAll();
            return Ok(visitors);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var visitor = _visitorBL.GetById(id);
            if (visitor == null)
                return NotFound();
            return Ok(visitor);
        }

        [HttpPost]
        public IActionResult Create([FromBody] VisitorInsertDTO visitorDTO)
        {
            var created = _visitorBL.Create(visitorDTO);
            return Ok(created);
        }
    }

}
