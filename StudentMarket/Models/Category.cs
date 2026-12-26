using System.ComponentModel.DataAnnotations;

namespace StudentMarket.Models
{
    /*
     * دسته‌بندی آگهی‌ها
     * هر دسته می‌تواند چندین آگهی داشته باشد.
     */
    public class Category
    {
        // شناسه یکتا
        public int Id { get; set; }

        // نام دسته
        [Required]
        public string Name { get; set; } = string.Empty;

        // توضیح اختیاری
        public string? Description { get; set; }

        /*
         * Navigation Property
         * یک دسته شامل چندین آگهی است.
         */
        public ICollection<Advertisement> Advertisements { get; set; }
            = new List<Advertisement>();
    }
}