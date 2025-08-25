using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HandsOnLab.WebFormClient.Models
{
    public class DealerCar
    {
        public int DealerCarId { get; set; }

        public int DealerId { get; set; }

        public int CarModelId { get; set; }
        public string ModelName { get; set; }

    }
}