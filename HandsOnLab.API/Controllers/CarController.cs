using HandsOnLab.BL;
using HandsOnLab.BL.DTO;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace HandsOnLab.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarController : ControllerBase
    {
        private readonly ICarBL _carBL;

        public CarController(ICarBL carBL)
        {
            _carBL = carBL;
        }

        [HttpGet]
        public ActionResult<IEnumerable<CarDTO>> GetAll()
        {
            var cars = _carBL.GetAllCars();
            return Ok(cars);
        }

        [HttpGet("{id}")]
        public ActionResult<CarDTO> GetById(int id)
        {
            var car = _carBL.GetCarById(id);
            if (car == null) return NotFound();
            return Ok(car);
        }
    }
}
