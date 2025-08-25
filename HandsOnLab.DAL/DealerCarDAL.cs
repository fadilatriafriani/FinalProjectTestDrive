using HandsOnLab.BO.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HandsOnLab.DAL
{
    public class DealerCarDAL : IDealerCar
    {
        private readonly DBProjectContext _context;

        public DealerCarDAL(DBProjectContext context)
        {
            _context = context;
        }

        public IEnumerable<DealerCar> GetAll()
        {
            return _context.DealerCars
                .Include(dc => dc.CarModel)
                .Include(dc => dc.Dealer)
                .ToList();
        }

        public DealerCar GetById(int id)
        {
            return _context.DealerCars
                .Include(dc => dc.CarModel)
                .Include(dc => dc.Dealer)
                .FirstOrDefault(dc => dc.DealerCarId == id);
        }

        public IEnumerable<DealerCar> GetCarsByDealerId(int dealerId)
        {
         return _context.DealerCars
        .Include(dc => dc.CarModel)
        .Include(dc => dc.Dealer)
        .Where(dc => dc.DealerId == dealerId)
        .ToList();
        }
    }
}
