using HandsOnLab.ASPCoreClient.Models;

namespace HandsOnLab.ASPCoreClient.Services
{
    public interface ICarService
    {
        Task<IEnumerable<Car>> GetCarsAsync(string token = "");
        Task<Car> GetCarByIdAsync(int id, string token = "");
    }
}
