namespace StudentMarket.Models
{
    public class UniversityRequest
    {
        public int Id { get; set; }


        public string UniversityName { get; set; } = string.Empty;


        public string RepresentativeName { get; set; } = string.Empty;


        public string Phone { get; set; } = string.Empty;


        public string Email { get; set; } = string.Empty;


        public string? Description { get; set; }


        public DateTime CreatedAt { get; set; }


        public bool IsApproved { get; set; } = false;

    }
}