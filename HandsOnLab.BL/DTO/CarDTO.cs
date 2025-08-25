using System;

namespace HandsOnLab.BL.DTO
{
    public class CarDTO
    {
        public int CarModelId { get; set; }

        public string ModelName { get; set; }

        public short Year { get; set; }

        public long BasePrice { get; set; }

        public string Color { get; set; }
    }
}
