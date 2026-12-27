using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentMarket.Models
{
    public class Advertisement
    {
        public int Id { get; set; }

        //=====================
        // اطلاعات اصلی
        //=====================

        [Required(ErrorMessage = "عنوان آگهی الزامی است.")]
        [StringLength(100,
            MinimumLength = 2,
            ErrorMessage = "عنوان باید بین ۵ تا ۱۰۰ کاراکتر باشد.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "توضیحات آگهی الزامی است.")]
        [StringLength(1000,
            MinimumLength = 20,
            ErrorMessage = "توضیحات حداقل ۲۰ کاراکتر باشد.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "قیمت را وارد کنید.")]
        [Range(1, 999999999,
            ErrorMessage = "قیمت معتبر وارد کنید.")]
        public decimal Price { get; set; }

        public string? ImagePath { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [ForeignKey(nameof(CategoryId))]
        public Category? Category { get; set; }

        public int UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public ApplicationUser? User { get; set; }

        public AdvertisementStatus Status { get; set; }

        public bool IsApproved { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        //=====================
        // تصاویر
        //=====================

        [NotMapped]
        public List<IFormFile>? ImageFiles { get; set; }

        public ICollection<AdvertisementImage> Images { get; set; }
            = new List<AdvertisementImage>();

        //=====================
        // جزوه و کتاب
        //=====================
        //=====================
        // جزوه و کتاب
        //=====================

        [StringLength(100)]
        public string? University { get; set; }

        [StringLength(50)]
        public string? Degree { get; set; }

        [StringLength(100)]
        public string? FieldOfStudy { get; set; }

        [StringLength(100)]
        public string? CourseName { get; set; }

        [StringLength(100)]
        public string? ProfessorName { get; set; }

        [StringLength(50)]
        public string? Semester { get; set; }

        [StringLength(50)]
        public string? BookType { get; set; }

        [NotMapped]
        public IFormFile? PdfFile { get; set; }

        public string? PdfPath { get; set; }

        // لینک دوره از ستون موجود ذخیره می‌شود تا به مهاجرت دیتابیس نیاز نباشد.
        [NotMapped]
        public string? CourseUrl
        {
            get => PdfPath;
            set => PdfPath = value;
        }
        //=====================
        // جزوه و کتاب
        //=====================

        //=====================
        // بازارچه
        //=====================

        public string? ProductCategory { get; set; }

        public string? ProductCondition { get; set; }

        [StringLength(100)]
        public string? City { get; set; }

        public string? DeliveryMethod { get; set; }
        //=====================
        // بازارچه
        //=====================


        //=====================
        // خدمات
        //=====================

        public string? ServiceCategory { get; set; }

        public string? ServiceDuration { get; set; }
    }
}