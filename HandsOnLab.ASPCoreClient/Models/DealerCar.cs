namespace HandsOnLab.ASPCoreClient.Models
{
    public class DealerCar
    {
        public int DealerCarId { get; set; }

        public int DealerId { get; set; }

        public int CarModelId { get; set; }
        public string ModelName { get; set; }

        public Dealer? Dealer { get; set; }
        public Car? Car { get; set; }
    }
}
