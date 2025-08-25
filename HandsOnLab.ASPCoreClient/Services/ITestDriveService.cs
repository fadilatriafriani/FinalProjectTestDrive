using HandsOnLab.ASPCoreClient.Models;

namespace HandsOnLab.ASPCoreClient.Services
{
    public interface ITestDriveService
    {
        Task<IEnumerable<TestDrive>> GetTestDrivesAsync(string token = "");
        Task<TestDrive> GetTestDriveByIdAsync(int id, string token = "");
        Task<bool> UpdateTestDriveStatusAsync(int id, string newStatus, string token = "");

    }
}
