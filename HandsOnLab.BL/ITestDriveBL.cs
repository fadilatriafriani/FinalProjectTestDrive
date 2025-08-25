using HandsOnLab.BL.DTO;
using System.Collections.Generic;

namespace HandsOnLab.BL
{
    public interface ITestDriveBL
    {
        IEnumerable<TestDriveDTO> GetAllTestDrives();
        TestDriveDTO GetTestDriveById(int id);
        TestDriveDTO CreateTestDrive(TestDriveInsertDTO testDriveInsertDTO);
        void UpdateStatus(int testDriveId, string newStatus);

    }
}