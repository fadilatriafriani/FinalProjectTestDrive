using HandsOnLab.BO.Models;
using System.Collections.Generic;


namespace HandsOnLab.DAL
{
    public interface IDealer
    {
        Dealer Create(Dealer dealer);
        Dealer GetById(int id);
        IEnumerable<Dealer> GetAll();
    }
}
