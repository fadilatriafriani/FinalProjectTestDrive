using HandsOnLab.BO;
using HandsOnLab.BO.Models;
using System.Collections.Generic;

namespace HandsOnLab.DAL
{
    public interface IVisitor
    {
        Visitor Create(Visitor visitor);
        Visitor GetById(int id);
        IEnumerable<Visitor> GetAll();
    }
}
