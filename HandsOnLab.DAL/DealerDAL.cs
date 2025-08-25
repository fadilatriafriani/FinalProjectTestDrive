using HandsOnLab.BO.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace HandsOnLab.DAL
{
    public class DealerDAL : IDealer
    {
        private readonly DBProjectContext _context;

        public DealerDAL(DBProjectContext context)
        {
            _context = context;
        }

        public Dealer Create(Dealer dealer)
        {
            _context.Dealers.Add(dealer);
            _context.SaveChanges();
            return dealer;
        }

        public Dealer GetById(int id)
        {
            return _context.Dealers.FirstOrDefault(d => d.DealerId == id);
        }

        public IEnumerable<Dealer> GetAll()
        {
            return _context.Dealers.ToList();
        }
    }
}
