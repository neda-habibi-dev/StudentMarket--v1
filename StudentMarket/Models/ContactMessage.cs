using System.ComponentModel.DataAnnotations;

namespace StudentMarket.Models
{
    public class ContactMessage
    {

        public int Id { get; set; }



        [EmailAddress]
        public string? UserEmail { get; set; }



        public string? Name { get; set; }



        public string? Subject { get; set; }



        public string? Message { get; set; }



        public DateTime CreatedAt { get; set; }



        public bool IsRead { get; set; }

    }
}