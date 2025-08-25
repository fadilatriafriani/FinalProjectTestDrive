using HandsOnLab.BO.Models;
using System.Collections.Generic;

namespace HandsOnLab.DAL
{
    public interface ITestDrive
    {
        IEnumerable<TestDrive> GetAll();
        TestDrive GetById(int id);
        TestDrive Create(TestDrive testDrive);
        void UpdateStatus(int testDriveId, string newStatus);
        void Update(TestDrive testDrive);

    }
}
