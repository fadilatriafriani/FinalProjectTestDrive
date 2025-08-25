using System;

namespace HandsOnLab.BL.DTO
{
    public class DealerCarDTO
    {
        public int DealerCarId { get; set; }
        public int DealerId { get; set; }
        public int CarModelId { get; set; }
        public long Stock { get; set; }
        public DealerDTO Dealer { get; set; }
        public CarDTO CarModel { get; set; }
        public string ModelName { get; set; }
    }
}
