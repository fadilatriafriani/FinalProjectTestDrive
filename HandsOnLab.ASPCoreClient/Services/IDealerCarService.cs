using HandsOnLab.ASPCoreClient.Models;

namespace HandsOnLab.ASPCoreClient.Services
{
    public interface IDealerCarService
    {
        Task<IEnumerable<DealerCar>> GetDealerCarsAsync(string token = "");
        Task<DealerCar> GetDealerCarByIdAsync(int id, string token = "");

    }
}
