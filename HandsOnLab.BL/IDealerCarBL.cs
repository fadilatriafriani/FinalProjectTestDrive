using System.Collections.Generic;
using HandsOnLab.BL.DTO;
using HandsOnLab.BO.Models;

namespace HandsOnLab.BL
{
    public interface IDealerCarBL
    {
        IEnumerable<DealerCarDTO> GetAllDealerCars();
        IEnumerable<DealerCarDTO> GetDealerCarsByDealerId(int dealerId);
        DealerCarDTO GetDealerCarById(int id);
    }
}
