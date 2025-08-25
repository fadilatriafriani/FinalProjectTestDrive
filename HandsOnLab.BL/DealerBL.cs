using AutoMapper;
using HandsOnLab.BL.DTO;
using HandsOnLab.DAL;
using System.Collections.Generic;

namespace HandsOnLab.BL
{
    public class DealerBL : IDealerBL
    {
        private readonly IDealer _dealerDAL;
        private readonly IMapper _mapper;

        public DealerBL(IDealer dealerDAL, IMapper mapper)
        {
            _dealerDAL = dealerDAL;
            _mapper = mapper;
        }

        public List<DealerDTO> GetAllDealers()
        {
            var dealers = _dealerDAL.GetAll();
            return _mapper.Map<List<DealerDTO>>(dealers);
        }

        public DealerDTO GetDealerById(int dealerId)
        {
            var dealer = _dealerDAL.GetById(dealerId);
            return _mapper.Map<DealerDTO>(dealer);
        }
    }
}
