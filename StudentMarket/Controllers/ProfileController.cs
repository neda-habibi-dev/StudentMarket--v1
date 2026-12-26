using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentMarket.Data;
using StudentMarket.Models.ViewModels;
using System.Security.Claims;

namespace StudentMarket.Controllers
{
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;


        public ProfileController(
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }



        //=====================================================
        // پروفایل کاربر
        //=====================================================

        [HttpGet]
        public IActionResult Index()
        {
            var userIdValue =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userIdValue))
                return RedirectToAction("Login", "Account");

            if (!int.TryParse(userIdValue, out int userId))
                return RedirectToAction("Login", "Account");

            var user =
                _context.Users
                .Include(x => x.University)
                .FirstOrDefault(x => x.Id == userId);

            if (user == null)
                return RedirectToAction("Login", "Account");

            ViewBag.IsOwner = user.Id == 1;

            // ==========================================
            // آگهی‌های کاربر
            // ==========================================

            var ads =
                _context.Advertisements
                .Include(x => x.Category)
                .Include(x => x.Images)
                .Where(x => x.UserId == user.Id)
                .OrderByDescending(x => x.CreatedAt)
                .ToList();

            // ==========================================
            // تعداد علاقه‌مندی‌های واقعی کاربر
            // ==========================================

            int favoriteCount =
                _context.Favorites
                .Count(x => x.UserId == user.Id);

            // ==========================================
            // تعداد پیام‌های خوانده نشده کاربر
            // ==========================================
            int messageCount = _context.Messages.Count(m =>
                !m.IsRead &&
                m.SenderId != user.Id &&
                m.Conversation != null &&
                (
                    m.Conversation.BuyerId == user.Id ||
                    m.Conversation.SellerId == user.Id
                )
            );

            // ==========================================
            // ساخت ViewModel
            // ==========================================

            var model = new DashboardViewModel
            {
                User = user,

                Advertisements = ads,

                AdvertisementCount = ads.Count,

                FavoriteCount = favoriteCount,

                MessageCount = messageCount
            };

            return View(model);
        }

        //=====================================================
        // صفحه ویرایش پروفایل
        //=====================================================

        [HttpGet]
        public IActionResult EditProfile()
        {
            var userIdValue =
                User.FindFirstValue(ClaimTypes.NameIdentifier);


            if (string.IsNullOrWhiteSpace(userIdValue))
                return RedirectToAction("Login", "Account");


            if (!int.TryParse(userIdValue, out int userId))
                return RedirectToAction("Login", "Account");



            var user =
                _context.Users
                .FirstOrDefault(x => x.Id == userId);


            if (user == null)
                return RedirectToAction("Login", "Account");



            var model = new EditProfileViewModel
            {
                Id = user.Id,

                FirstName = user.FirstName,

                LastName = user.LastName,

                Email = user.Email,

                PhoneNumber = user.PhoneNumber,

                UniversityId = user.UniversityId,

                StudentNumber = user.StudentNumber,

                Degree = user.Degree,

                Semester = user.Semester,

                FieldOfStudy = user.FieldOfStudy,

                ProfileImage = user.ProfileImage
            };



            LoadUniversities(user.UniversityId);



            return View(model);
        }



        //=====================================================
        // ذخیره ویرایش پروفایل
        //=====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditProfile(
            EditProfileViewModel model)
        {
            var userIdValue =
                User.FindFirstValue(ClaimTypes.NameIdentifier);


            if (string.IsNullOrWhiteSpace(userIdValue))
                return RedirectToAction("Login", "Account");


            if (!int.TryParse(userIdValue, out int userId))
                return RedirectToAction("Login", "Account");



            var user =
                _context.Users
                .FirstOrDefault(x => x.Id == userId);


            if (user == null)
                return RedirectToAction("Login", "Account");



            // جلوگیری از ویرایش اطلاعات کاربر دیگر
            model.Id = user.Id;



            //===============================
            // اعتبارسنجی
            //===============================

            if (!ModelState.IsValid)
            {
                LoadUniversities(user.UniversityId);

                model.ProfileImage = user.ProfileImage;

                return View(model);
            }



            //===============================
            // بررسی دانشگاه
            //===============================

            var universityExists =
                _context.Universities
                .Any(x => x.Id == model.UniversityId);


            if (!universityExists)
            {
                ModelState.AddModelError(
                    nameof(model.UniversityId),
                    "دانشگاه انتخاب شده معتبر نیست."
                );


                LoadUniversities(user.UniversityId);

                model.ProfileImage = user.ProfileImage;

                return View(model);
            }



            //===============================
            // بررسی ایمیل
            //===============================

            var emailExists =
                _context.Users.Any(x =>
                    x.Email == model.Email &&
                    x.Id != user.Id);


            if (emailExists)
            {
                ModelState.AddModelError(
                    nameof(model.Email),
                    "این ایمیل قبلاً توسط کاربر دیگری استفاده شده است."
                );


                LoadUniversities(user.UniversityId);

                model.ProfileImage = user.ProfileImage;

                return View(model);
            }



            //===============================
            // به‌روزرسانی اطلاعات
            //===============================

            user.FirstName =
                model.FirstName.Trim();


            user.LastName =
                model.LastName.Trim();


            user.Email =
                model.Email.Trim();


            user.PhoneNumber =
                model.PhoneNumber.Trim();


            user.UniversityId =
                model.UniversityId;


            user.StudentNumber =
                model.StudentNumber.Trim();


            user.Degree =
                model.Degree.Trim();


            user.Semester =
                model.Semester.Trim();


            user.FieldOfStudy =
                model.FieldOfStudy.Trim();



            //===============================
            // تصویر پروفایل
            //===============================

            if (model.NewProfileImage != null &&
                model.NewProfileImage.Length > 0)
            {
                string folder =
                    Path.Combine(
                        _environment.WebRootPath,
                        "uploads",
                        "profiles"
                    );


                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);



                string extension =
                    Path.GetExtension(
                        model.NewProfileImage.FileName
                    );


                string[] allowedExtensions =
                {
                    ".jpg",
                    ".jpeg",
                    ".png",
                    ".webp"
                };


                if (!allowedExtensions
                    .Contains(extension.ToLower()))
                {
                    ModelState.AddModelError(
                        nameof(model.NewProfileImage),
                        "فرمت تصویر مجاز نیست."
                    );


                    LoadUniversities(user.UniversityId);

                    model.ProfileImage =
                        user.ProfileImage;

                    return View(model);
                }



                string fileName =
                    $"{Guid.NewGuid()}{extension}";


                string path =
                    Path.Combine(
                        folder,
                        fileName
                    );



                using (var stream =
                       new FileStream(
                           path,
                           FileMode.Create))
                {
                    model.NewProfileImage.CopyTo(stream);
                }



                user.ProfileImage =
                    "/uploads/profiles/" + fileName;
            }



            //===============================
            // ذخیره نهایی
            //===============================

            user.LastSeen = DateTime.Now;


            _context.SaveChanges();



            TempData["SuccessMessage"] =
                "اطلاعات پروفایل شما با موفقیت ویرایش شد.";


            return RedirectToAction(nameof(Index));
        }



        //=====================================================
        // لیست دانشگاه ها
        //=====================================================

        private void LoadUniversities(int? selectedUniversityId)
        {
            ViewBag.Universities =
                new SelectList(
                    _context.Universities
                    .Where(x => x.IsActive)
                    .OrderBy(x => x.Name)
                    .ToList(),
                    "Id",
                    "Name",
                    selectedUniversityId
                );
        }
    }
}