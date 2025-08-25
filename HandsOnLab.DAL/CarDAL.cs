using HandsOnLab.BO.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace HandsOnLab.DAL
{
    public class CarDAL : ICar
    {
        private readonly DBProjectContext _context;

        public CarDAL(DBProjectContext context)
        {
            _context = context;
        }

        public IEnumerable<Car> GetAll()
        {
            return _context.Cars.ToList();
        }

        public Car GetById(int id)
        {
            return _context.Cars.FirstOrDefault(c => c.CarModelId == id);
        }
    }
}
