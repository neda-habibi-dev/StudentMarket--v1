namespace StudentMarket.Models
{
    public class University
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? City { get; set; }

        public string? Province { get; set; }

        public string? Logo { get; set; }

        public string? Description { get; set; }

        public string? Website { get; set; }

        public bool IsActive { get; set; } = true;

        public int DisplayOrder { get; set; } = 0;
    }
}