using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentMarket.Models
{
    public class ApplicationUser
    {
        public bool IsAdmin { get; set; }
        public int Id { get; set; }

        [Required(ErrorMessage = "نام الزامی است.")]
        public string FirstName { get; set; } = "";

        [Required(ErrorMessage = "نام خانوادگی الزامی است.")]
        public string LastName { get; set; } = "";

        [Required(ErrorMessage = "ایمیل الزامی است.")]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "شماره موبایل الزامی است.")]
        public string PhoneNumber { get; set; } = "";

        [Required]
        public string PasswordHash { get; set; } = "";

        //========================
        // اطلاعات دانشجو
        //========================

        [Required(ErrorMessage = "دانشگاه را انتخاب کنید.")]
        public int UniversityId { get; set; }
        [ForeignKey(nameof(UniversityId))]
        public University? University { get; set; }
        [ForeignKey(nameof(UniversityId))]
     

        [Required(ErrorMessage = "شماره دانشجویی الزامی است.")]
        [StringLength(30)]
        public string StudentNumber { get; set; } = "";

        [Required(ErrorMessage = "مقطع را انتخاب کنید.")]
        [StringLength(30)]
        public string Degree { get; set; } = "";

        [Required(ErrorMessage = "ترم را انتخاب کنید.")]
        [StringLength(20)]
        public string Semester { get; set; } = "";

        [Required(ErrorMessage = "رشته تحصیلی الزامی است.")]
        [StringLength(100)]
        public string FieldOfStudy { get; set; } = "";

        //========================

        public string ProfileImage { get; set; } = "/images/default-user.jpg";

        public UserRole Role { get; set; } = UserRole.Member;

        public bool IsActive { get; set; } = true;
        public bool IsVerified { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime LastSeen { get; set; } = DateTime.Now;

        [NotMapped]
        public string FullName => $"{FirstName} {LastName}";
    }
}