using AutoMapper;
using HandsOnLab.BL.DTO;
using HandsOnLab.BO.Models;
using HandsOnLab.DAL;
using System.Collections.Generic;
using System.Linq;

namespace HandsOnLab.BL
{
    public class DealerCarBL : IDealerCarBL
    {
        private readonly IDealerCar _dealerCarDAL;
        private readonly IMapper _mapper;

        public DealerCarBL(IDealerCar dealerCarDAL, IMapper mapper)
        {
            _dealerCarDAL = dealerCarDAL;
            _mapper = mapper;
        }

        public IEnumerable<DealerCarDTO> GetAllDealerCars()
        {
            var dealerCars = _dealerCarDAL.GetAll();
            return _mapper.Map<IEnumerable<DealerCarDTO>>(dealerCars);
        }

        public IEnumerable<DealerCarDTO> GetDealerCarsByDealerId(int dealerId)
        {
            var dealerCars = _dealerCarDAL.GetAll().Where(dc => dc.DealerId == dealerId);
            return _mapper.Map<IEnumerable<DealerCarDTO>>(dealerCars);
        }

        public DealerCarDTO GetDealerCarById(int id)
        {
            var dealerCar = _dealerCarDAL.GetById(id);
            return _mapper.Map<DealerCarDTO>(dealerCar);
        }

    }
}
