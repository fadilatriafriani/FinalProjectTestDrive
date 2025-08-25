using HandsOnLab.BO.Models;
using System.Collections.Generic;

namespace HandsOnLab.DAL
{
    public interface ICar
    {
        IEnumerable<Car> GetAll();
        Car GetById(int id);
    }
}
