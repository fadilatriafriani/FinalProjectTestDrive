using HandsOnLab.ASPCoreClient.Models;

namespace HandsOnLab.ASPCoreClient.Services
{
    public interface IVisitorService
    {
        Task<IEnumerable<Visitor>> GetVisitorsAsync(string token = "");
        Task<Visitor> GetVisitorByIdAsync(int id, string token = "");
    }
}
