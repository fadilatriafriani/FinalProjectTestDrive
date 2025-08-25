using System;

namespace HandsOnLab.BL.DTO
{
    public class TestDriveInsertDTO
    {
        public int VisitorId { get; set; }

        public int DealerCarId { get; set; }

        public int SalesPersonId { get; set; }

        public DateTime DateTestDrive { get; set; }

        public string Status { get; set; }

        public string Note { get; set; }
    }
}
