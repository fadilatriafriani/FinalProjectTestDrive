using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HandsOnLab.WebFormClient.Models
{
    public class Visitor
    {
        public int VisitorId { get; set; }

        public string VisitorName { get; set; }

        public string Gender { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}