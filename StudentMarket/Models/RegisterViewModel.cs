using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;


namespace StudentMarket.Models.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "نام الزامی است.")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "نام خانوادگی الزامی است.")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "ایمیل الزامی است.")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "شماره موبایل الزامی است.")]
        public string PhoneNumber { get; set; } = string.Empty;

        public string? UniversityName { get; set; }

        public string? FieldOfStudy { get; set; }

        [Required(ErrorMessage = "رمز عبور الزامی است.")]
        [DataType(DataType.Password)]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "تکرار رمز الزامی است.")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "رمزها یکسان نیستند.")]
        public string ConfirmPassword { get; set; } = string.Empty;

        public IFormFile? ProfileImage { get; set; }
        [Required(ErrorMessage = "دانشگاه الزامی است.")]
       
        public int UniversityId { get; set; }

        [Required(ErrorMessage = "شماره دانشجویی الزامی است.")]
        public string StudentNumber { get; set; } = "";

        [Required(ErrorMessage = "مقطع تحصیلی الزامی است")]
        public string Degree { get; set; } = "";

        [Required(ErrorMessage = "ترم الزامی است")]
        public string Semester { get; set; } = "";
    }
}