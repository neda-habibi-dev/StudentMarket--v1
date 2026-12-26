using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace StudentMarket.Models.ViewModels
{
    public class EditProfileViewModel
    {
        public int Id { get; set; }


        [Required(ErrorMessage = "نام الزامی است.")]
        public string FirstName { get; set; } = "";


        [Required(ErrorMessage = "نام خانوادگی الزامی است.")]
        public string LastName { get; set; } = "";


        [Required(ErrorMessage = "ایمیل الزامی است.")]
        [EmailAddress(ErrorMessage = "فرمت ایمیل صحیح نیست.")]
        public string Email { get; set; } = "";


        [Required(ErrorMessage = "شماره موبایل الزامی است.")]
        public string PhoneNumber { get; set; } = "";


        [Required(ErrorMessage = "دانشگاه را انتخاب کنید.")]
        public int UniversityId { get; set; }


        [Required(ErrorMessage = "شماره دانشجویی الزامی است.")]
        public string StudentNumber { get; set; } = "";


        [Required(ErrorMessage = "مقطع الزامی است.")]
        public string Degree { get; set; } = "";


        [Required(ErrorMessage = "ترم الزامی است.")]
        public string Semester { get; set; } = "";


        [Required(ErrorMessage = "رشته تحصیلی الزامی است.")]
        public string FieldOfStudy { get; set; } = "";


        public string ProfileImage { get; set; } = "";


        public IFormFile? NewProfileImage { get; set; }
    }
}