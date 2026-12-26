namespace StudentMarket.Models
{
    public class Store
    {
        public int Id { get; set; }

        public string StoreName { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}