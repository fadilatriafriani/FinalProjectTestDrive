using System;

namespace HandsOnLab.BL.DTO
{
    public class TestDriveDTO
    {
        public int TestDriveID { get; set; }
        public int VisitorID { get; set; }
        public int DealerCarID { get; set; }
        public int SalesPersonID { get; set; }
        public DateTime DateTestDrive { get; set; }
        public string Status { get; set; } = default!;
        public string? Note { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
