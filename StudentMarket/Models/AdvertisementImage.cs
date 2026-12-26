namespace StudentMarket.Models
{
    public class AdvertisementImage
    {
        public int Id { get; set; }

        public string ImagePath { get; set; } = string.Empty;

        public int AdvertisementId { get; set; }

        public Advertisement? Advertisement { get; set; }
    }
}