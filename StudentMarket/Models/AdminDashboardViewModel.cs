namespace StudentMarket.Models
{
    public class AdminDashboardViewModel
    {

        // آمار کلی

        public int UsersCount { get; set; }

        public int AdvertisementsCount { get; set; }

        public int MessagesCount { get; set; }

        public int RequestsCount { get; set; }



        // آخرین آگهی ها

        public List<Advertisement> LatestAdvertisements { get; set; }
            = new();



        // آخرین پیام ها

        public List<ContactMessage> LatestMessages { get; set; }
            = new();



        // آخرین کاربران

        public List<ApplicationUser> LatestUsers { get; set; }
            = new();



        // درخواست همکاری دانشگاه

        public List<UniversityRequest> LatestUniversityRequests { get; set; }
            = new();




        // نمودار دسته بندی

        public Dictionary<string, int> CategoryStatistics { get; set; }
            = new();


    }
}