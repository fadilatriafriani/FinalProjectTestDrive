using HandsOnLab.BO.Models;
using System.Collections.Generic;

namespace HandsOnLab.DAL
{
    public interface IDealerCar
    {
        IEnumerable<DealerCar> GetAll();
        DealerCar GetById(int id);
        IEnumerable<DealerCar> GetCarsByDealerId(int dealerId);
    }
}
