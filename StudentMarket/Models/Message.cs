using System.ComponentModel.DataAnnotations;

namespace StudentMarket.Models
{
    public class Message
    {
        public int Id { get; set; }

        public int ConversationId { get; set; }
        public Conversation? Conversation { get; set; }

        // فرستنده
        public int SenderId { get; set; }
        public ApplicationUser? Sender { get; set; }

        [Required]
        public string Text { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsRead { get; set; } = false;
    }
}