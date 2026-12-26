using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace StudentMarket.ViewModels
{
    public class RegisterViewModel
    {
        [Display(Name = "تصویر پروفایل")]
        public IFormFile? ProfileImage { get; set; }

        [Required(ErrorMessage = "نام الزامی است.")]
        [Display(Name = "نام")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "نام خانوادگی الزامی است.")]
        [Display(Name = "نام خانوادگی")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "ایمیل الزامی است.")]
        [EmailAddress(ErrorMessage = "ایمیل معتبر نیست.")]
        [Display(Name = "ایمیل")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "شماره موبایل الزامی است.")]
        [Display(Name = "شماره موبایل")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "رمز عبور الزامی است.")]
        [DataType(DataType.Password)]
        [Display(Name = "رمز عبور")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "تکرار رمز عبور الزامی است.")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "رمزها یکسان نیستند.")]
        [Display(Name = "تکرار رمز عبور")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Display(Name = "دانشگاه")]
        public string? UniversityName { get; set; }

        [Display(Name = "رشته")]
        public string? FieldOfStudy { get; set; }
    }
}