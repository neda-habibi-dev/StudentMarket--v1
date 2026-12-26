using StudentMarket.Models;

namespace StudentMarket.Models.ViewModels
{
    public class DashboardViewModel
    {
        public ApplicationUser User { get; set; }

        public List<Advertisement> Advertisements { get; set; }
            = new();

        public int AdvertisementCount { get; set; }

        // تعداد علاقه‌مندی‌های واقعی کاربر
        public int FavoriteCount { get; set; }

        // تعداد پیام‌های خوانده‌نشده واقعی کاربر
        public int MessageCount { get; set; }
    }
}