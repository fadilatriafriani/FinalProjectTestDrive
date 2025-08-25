using System;

namespace HandsOnLab.BL.DTO
{
    public class VisitorInsertDTO
    {
        public string VisitorName { get; set; }

        public string Gender { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
