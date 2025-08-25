using HandsOnLab.BO;
using HandsOnLab.BO.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HandsOnLab.DAL
{
    public class VisitorDAL : IVisitor
    {
        private readonly DBProjectContext _context;

        public VisitorDAL(DBProjectContext context)
        {
            _context = context;
        }

        public Visitor Create(Visitor visitor)
        {
            _context.Visitors.Add(visitor);
            _context.SaveChanges();
            return visitor;
        }

        public Visitor GetById(int id)
        {
            return _context.Visitors.FirstOrDefault(v => v.VisitorId == id);
        }

        public IEnumerable<Visitor> GetAll()
        {
            return _context.Visitors.ToList();
        }
    }
}
