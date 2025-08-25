using HandsOnLab.BO.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace HandsOnLab.DAL
{
    public class TestDriveDAL : ITestDrive   // <-- Implement interface
    {
        private readonly DBProjectContext _context;

        public TestDriveDAL(DBProjectContext context)
        {
            _context = context;
        }

        public IEnumerable<TestDrive> GetAll()
        {
            return _context.TestDrives.ToList();
        }

        public TestDrive GetById(int id)
        {
            return _context.TestDrives.FirstOrDefault(td => td.TestDriveId == id);
        }

        public TestDrive Create(TestDrive testDrive)
        {
            _context.TestDrives.Add(testDrive);
            _context.SaveChanges();
            return testDrive;
        }

        public void UpdateStatus(int testDriveId, string newStatus)
        {
            var testDrive = _context.TestDrives.FirstOrDefault(td => td.TestDriveId == testDriveId);
            if (testDrive != null)
            {
                testDrive.Status = newStatus;
                testDrive.UpdatedDate = DateTime.Now; // optional
                _context.SaveChanges();
            }
        }
        public void Update(TestDrive testDrive)
        {
            _context.TestDrives.Update(testDrive);
            _context.SaveChanges();
        }

    }
}