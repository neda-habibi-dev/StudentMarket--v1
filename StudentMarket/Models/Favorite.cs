using System.ComponentModel.DataAnnotations.Schema;

namespace StudentMarket.Models
{
    public class Favorite
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int AdvertisementId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [ForeignKey(nameof(UserId))]
        public ApplicationUser? User { get; set; }

        [ForeignKey(nameof(AdvertisementId))]
        public Advertisement? Advertisement { get; set; }
    }
}