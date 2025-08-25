using AutoMapper;
using HandsOnLab.BL.DTO;
using HandsOnLab.BO.Models;
using HandsOnLab.DAL;
using System.Collections.Generic;

namespace HandsOnLab.BL
{
    public class CarBL : ICarBL
    {
        private readonly ICar _carDAL;
        private readonly IMapper _mapper;

        public CarBL(ICar carDAL, IMapper mapper)
        {
            _carDAL = carDAL;
            _mapper = mapper;
        }

        public IEnumerable<CarDTO> GetAllCars()
        {
            var cars = _carDAL.GetAll();
            return _mapper.Map<IEnumerable<CarDTO>>(cars);
        }

        public CarDTO GetCarById(int id)
        {
            var car = _carDAL.GetById(id);
            return _mapper.Map<CarDTO>(car);
        }
    }
}
