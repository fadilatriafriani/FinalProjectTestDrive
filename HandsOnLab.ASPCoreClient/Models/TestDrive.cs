namespace HandsOnLab.ASPCoreClient.Models
{
    public class TestDrive
    {
        public int TestDriveId { get; set; }

        public int VisitorId { get; set; }             
        public int DealerCarId { get; set; }            

        public string VisitorName { get; set; }
        public string Gender { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }

        public string DealerName { get; set; }
        public string CarModelName { get; set; }

        public DateTime DateTestDrive { get; set; }
        public string Status { get; set; }
        public string Note { get; set; }
    }

}
