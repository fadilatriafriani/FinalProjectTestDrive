using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HandsOnLab.WebFormClient.Models
{
    public class TestDrive
    {
        public int TestDriveId { get; set; }

        public int VisitorId { get; set; }

        public int DealerCarId { get; set; }

        public int SalesPersonId { get; set; }

        public DateTime DateTestDrive { get; set; }

        public string Status { get; set; }

        public string Note { get; set; }
    }
}