using HandsOnLab.BL.DTO;
using System.Collections.Generic;

namespace HandsOnLab.BL
{
    public interface ICarBL
    {
        IEnumerable<CarDTO> GetAllCars();
        CarDTO GetCarById(int id);
    }
}
