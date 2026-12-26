using System.ComponentModel.DataAnnotations;

namespace StudentMarket.Models
{
    public class Conversation
    {
        public int Id { get; set; }

        // آگهی مربوط به گفتگو
        public int? AdvertisementId { get; set; }

        public Advertisement? Advertisement { get; set; }
        // فروشنده
        public int SellerId { get; set; }
        public ApplicationUser? Seller { get; set; }

        // خریدار
        public int BuyerId { get; set; }
        public ApplicationUser? Buyer { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<Message> Messages { get; set; }
            = new List<Message>();
    }
}