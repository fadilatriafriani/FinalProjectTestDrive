using HandsOnLab.ASPCoreClient.Models;

namespace HandsOnLab.ASPCoreClient.Services
{
    public interface IDealerService
    {
        Task<IEnumerable<Dealer>> GetDealersAsync(string token = "");
        Task<Dealer> GetDealerByIdAsync(int id, string token = "");
    }
}
