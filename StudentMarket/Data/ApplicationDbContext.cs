using Microsoft.EntityFrameworkCore;
using StudentMarket.Models;

namespace StudentMarket.Data
{
    /*
     * مسئول ارتباط پروژه با پایگاه داده SQLite
     * تمام موجودیت‌های پروژه (Entityها) در این کلاس معرفی می‌شوند.
     */
    public class ApplicationDbContext : DbContext
    {
        // سازنده کلاس
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // جدول کاربران
        public DbSet<ApplicationUser> Users { get; set; }

        // جدول آگهی‌ها
        public DbSet<Advertisement> Advertisements { get; set; }

        // جدول دسته‌بندی‌ها
        public DbSet<Category> Categories { get; set; }
        // جدول علاقه‌مندی‌ها
        public DbSet<Favorite> Favorites { get; set; }
        public DbSet<Conversation> Conversations { get; set; }

        public DbSet<Message> Messages { get; set; }
        public DbSet<University> Universities { get; set; }
        public DbSet<UniversityRequest> UniversityRequests { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =====================================================
            // دانشگاه‌ها
            // =====================================================

            modelBuilder.Entity<University>().HasData(

                new University
                {
                    Id = 1,
                    Name = "دانشگاه تهران",
                    City = "تهران",
                    Province = "تهران",
                    Logo = "/images/universities/tehran.jpg",
                    IsActive = true,
                    DisplayOrder = 1
                },

                new University
                {
                    Id = 2,
                    Name = "دانشگاه صنعتی شریف",
                    City = "تهران",
                    Province = "تهران",
                    Logo = "/images/universities/sharif.jpg",
                    IsActive = true,
                    DisplayOrder = 2
                },

                new University
                {
                    Id = 3,
                    Name = "دانشگاه صنعتی امیرکبیر",
                    City = "تهران",
                    Province = "تهران",
                    Logo = "/images/universities/amirkabir.jpg",
                    IsActive = true,
                    DisplayOrder = 3
                },

                new University
                {
                    Id = 4,
                    Name = "دانشگاه اصفهان",
                    City = "اصفهان",
                    Province = "اصفهان",
                    Logo = "/images/universities/isfahan.jpg",
                    IsActive = true,
                    DisplayOrder = 4
                },

                new University
                {
                    Id = 5,
                    Name = "دانشگاه صنعتی اصفهان",
                    City = "اصفهان",
                    Province = "اصفهان",
                    Logo = "/images/universities/iut.jpg",
                    IsActive = true,
                    DisplayOrder = 5
                },

                new University
                {
                    Id = 6,
                    Name = "دانشگاه یزد",
                    City = "یزد",
                    Province = "یزد",
                    Logo = "/images/universities/yazd.jpg",
                    IsActive = true,
                    DisplayOrder = 6
                },

                new University
                {
                    Id = 7,
                    Name = "دانشگاه آزاد اسلامی",
                    City = "تهران",
                    Province = "تهران",
                    Logo = "/images/universities/azad.jpg",
                    IsActive = true,
                    DisplayOrder = 7
                },

                new University
                {
                    Id = 8,
                    Name = "دانشگاه ملی مهارت",
                    City = "تهران",
                    Province = "تهران",
                    Logo = "/images/universities/national-skill.jpg",
                    IsActive = true,
                    DisplayOrder = 8
                },

                new University
                {
                    Id = 9,
                    Name = "دانشگاه پیام نور",
                    City = "تهران",
                    Province = "تهران",
                    Logo = "/images/universities/pnu.jpg",
                    IsActive = true,
                    DisplayOrder = 9
                },

                new University
                {
                    Id = 10,
                    Name = "دانشگاه علمی کاربردی",
                    City = "تهران",
                    Province = "تهران",
                    Logo = "/images/universities/uast.jpg",
                    IsActive = true,
                    DisplayOrder = 10
                }
            );
            modelBuilder.Entity<Conversation>()
                .HasOne(c => c.Advertisement)
                .WithMany()
                .HasForeignKey(c => c.AdvertisementId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Conversation>()
                .HasOne(c => c.Seller)
                .WithMany()
                .HasForeignKey(c => c.SellerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Conversation>()
                .HasOne(c => c.Buyer)
                .WithMany()
                .HasForeignKey(c => c.BuyerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Message>()
                .HasOne(m => m.Conversation)
                .WithMany(c => c.Messages)
                .HasForeignKey(m => m.ConversationId)
                .OnDelete(DeleteBehavior.Cascade);

        }
        public DbSet<AdvertisementImage> AdvertisementImages
        {
            get;
            set;
        }

    }
}