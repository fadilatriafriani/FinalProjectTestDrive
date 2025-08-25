using AutoMapper;
using HandsOnLab.BL.DTO;
using HandsOnLab.BO.Models;
using HandsOnLab.DAL;
using System;
using System.Collections.Generic;

namespace HandsOnLab.BL
{
    public class TestDriveBL : ITestDriveBL
    {
        private readonly ITestDrive _testDriveDAL;
        private readonly IMapper _mapper;

        public TestDriveBL(ITestDrive testDriveDAL, IMapper mapper)
        {
            _testDriveDAL = testDriveDAL;
            _mapper = mapper;
        }

        public IEnumerable<TestDriveDTO> GetAllTestDrives()
        {
            var testDrives = _testDriveDAL.GetAll();
            return _mapper.Map<IEnumerable<TestDriveDTO>>(testDrives);
        }

        public TestDriveDTO GetTestDriveById(int id)
        {
            var testDrive = _testDriveDAL.GetById(id);
            return _mapper.Map<TestDriveDTO>(testDrive);
        }

        public TestDriveDTO CreateTestDrive(TestDriveInsertDTO testDriveInsertDTO)
        {
            var testDrive = _mapper.Map<TestDrive>(testDriveInsertDTO);
            testDrive.CreatedDate = DateTime.Now;
            testDrive.Status = "Pending";

            var addedTestDrive = _testDriveDAL.Create(testDrive);
            return _mapper.Map<TestDriveDTO>(addedTestDrive);
        }

        public void UpdateStatus(int testDriveId, string newStatus)
        {
            var testDrive = _testDriveDAL.GetById(testDriveId);
            if (testDrive == null)
            {
                throw new ArgumentException($"TestDrive dengan ID {testDriveId} tidak ditemukan.");
            }

            testDrive.Status = newStatus;
            testDrive.UpdatedDate = DateTime.Now;

            _testDriveDAL.Update(testDrive); 
        }

    }
}