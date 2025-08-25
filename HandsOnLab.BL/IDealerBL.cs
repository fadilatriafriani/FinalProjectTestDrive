using System.Collections.Generic;
using HandsOnLab.BL.DTO;

namespace HandsOnLab.BL
{
    public interface IDealerBL
    {
        List<DealerDTO> GetAllDealers();
        DealerDTO GetDealerById(int id);
    }
}
