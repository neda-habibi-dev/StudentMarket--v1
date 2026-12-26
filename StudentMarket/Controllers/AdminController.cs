using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentMarket.Data;
using StudentMarket.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
namespace StudentMarket.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;


        public AdminController(
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }



        //=====================================================
        // بررسی دسترسی مدیر
        //=====================================================

        private IActionResult? CheckAdmin()
        {
            if (User.Identity == null ||
                !User.Identity.IsAuthenticated)
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }


            var isAdmin =
                User.FindFirst("IsAdmin")?.Value;


            if (isAdmin != "True")
            {
                return Forbid();
            }


            return null;
        }




        //=====================================================
        // داشبورد
        //=====================================================

        public IActionResult Index()
        {

            var access = CheckAdmin();

            if (access != null)
                return access;



            var model =
                new AdminDashboardViewModel();



            model.UsersCount =
                _context.Users.Count();



            model.AdvertisementsCount =
                _context.Advertisements.Count();



            model.MessagesCount =
                _context.ContactMessages.Count();

            model.RequestsCount =
    _context.UniversityRequests
    .Count(x => !x.IsApproved);


            model.LatestAdvertisements =
                _context.Advertisements

                .Include(a => a.User)

                .Include(a => a.Category)

                .OrderByDescending(a => a.CreatedAt)

                .Take(5)

                .ToList();





            model.LatestMessages =
                _context.ContactMessages

                .OrderByDescending(x => x.CreatedAt)

                .Take(5)

                .ToList();

            model.RequestsCount =
    _context.UniversityRequests.Count();


            model.LatestUniversityRequests =
                _context.UniversityRequests
                .OrderByDescending(x => x.CreatedAt)
                .Take(5)
                .ToList();



            model.LatestUsers =
                _context.Users

                .Include(x => x.University)

                .OrderByDescending(x => x.Id)

                .Take(5)

                .ToList();





            model.CategoryStatistics =
                _context.Advertisements

                .Include(a => a.Category)

                .GroupBy(a => a.Category.Name)

                .ToDictionary(
                    x => x.Key,
                    x => x.Count()
                );



            return View(model);
        }






        //=====================================================
        // مدیریت آگهی ها
        //=====================================================

        //=====================================================
        // مدیریت آگهی ها + صفحه بندی
        //=====================================================
        //=====================================================
        // مدیریت آگهی ها
        //=====================================================

        public IActionResult Advertisements(
            string? search,
            int page = 1)
        {

            var access = CheckAdmin();

            if (access != null)
                return access;



            int pageSize = 6;



            var query =
                _context.Advertisements

                .Include(a => a.User)
                    .ThenInclude(u => u.University)

                .Include(a => a.Category)

                .Include(a => a.Images)

                .AsQueryable();





            //========================
            // جستجو
            //========================

            if (!string.IsNullOrWhiteSpace(search))
            {

                search = search.Trim();


                query = query.Where(a =>

                    a.Title.Contains(search)

                    ||

                    a.Description.Contains(search)

                    ||

                    a.User.FirstName.Contains(search)

                    ||

                    a.User.LastName.Contains(search)

                );

            }





            int totalItems = query.Count();



            int totalPages =
                (int)Math.Ceiling(
                    totalItems /
                    (double)pageSize
                );





            if (page < 1)
                page = 1;



            if (page > totalPages && totalPages > 0)
                page = totalPages;





            var advertisements =

                query

                .OrderByDescending(a => a.CreatedAt)

                .Skip(
                    (page - 1) * pageSize
                )

                .Take(pageSize)

                .ToList();







            ViewBag.Search = search;


            ViewBag.CurrentPage = page;


            ViewBag.TotalPages = totalPages;



            return View(advertisements);

        }








        //=====================================================
        // جزئیات آگهی
        //=====================================================


        public IActionResult AdvertisementDetails(int id)
        {


            var access = CheckAdmin();

            if (access != null)
                return access;



            var advertisement =
                _context.Advertisements

                .Include(a => a.User)

                .Include(a => a.Category)

                .Include(a => a.Images)

                .FirstOrDefault(a => a.Id == id);



            if (advertisement == null)
                return NotFound();



            return View(advertisement);

        }









        //=====================================================
        // حذف آگهی
        //=====================================================


        public IActionResult DeleteAdvertisement(int id)
        {


            var access = CheckAdmin();

            if (access != null)
                return access;




            var advertisement =
                _context.Advertisements

                .Include(a => a.Images)

                .FirstOrDefault(a => a.Id == id);



            if (advertisement == null)
                return NotFound();




            // حذف تصاویر از سرور

            foreach (var image in advertisement.Images)
            {

                var path =
                    Path.Combine(
                    _environment.WebRootPath,
                    image.ImagePath.TrimStart('/')
                    .Replace("/",
                    Path.DirectorySeparatorChar.ToString()));



                if (System.IO.File.Exists(path))
                {
                    System.IO.File.Delete(path);
                }

            }




            _context.Advertisements.Remove(advertisement);


            _context.SaveChanges();




            TempData["SuccessMessage"] =
                "آگهی حذف شد.";



            return RedirectToAction(
                nameof(Advertisements));

        }







        //=====================================================
        // تغییر وضعیت آگهی
        //=====================================================


        public IActionResult ToggleAdvertisement(int id)
        {


            var access = CheckAdmin();

            if (access != null)
                return access;




            var advertisement =
                _context.Advertisements
                .FirstOrDefault(a => a.Id == id);



            if (advertisement == null)
                return NotFound();




            advertisement.IsApproved =
                !advertisement.IsApproved;



            _context.SaveChanges();




            return RedirectToAction(
                nameof(Advertisements));

        }







        //=====================================================
        // کاربران
        //=====================================================


        //=====================================================
        // مدیریت کاربران + جستجو + صفحه بندی
        //=====================================================

        public IActionResult Users(
            string? search,
            int page = 1)
        {

            var access = CheckAdmin();

            if (access != null)
                return access;



            int pageSize = 10;



            var query =
     _context.Users
     .Include(x => x.University)
     .AsNoTracking()
     .AsQueryable();




            //========================
            // جستجوی کاربران
            //========================

            if (!string.IsNullOrWhiteSpace(search))
            {

                search = search.Trim();


                query =
                    query.Where(x =>

                        x.FirstName.Contains(search)

                        ||

                        x.LastName.Contains(search)

                        ||

                        x.Email.Contains(search)

                        ||

                        x.PhoneNumber.Contains(search)

                        ||

                        x.StudentNumber.Contains(search)

                    );

            }





            //========================
            // تعداد کل کاربران
            //========================

            int totalUsers =
                query.Count();



            int totalPages =
                (int)Math.Ceiling(
                    totalUsers /
                    (double)pageSize);





            if (page < 1)
                page = 1;



            if (page > totalPages && totalPages > 0)
                page = totalPages;






            //========================
            // کاربران صفحه جاری
            //========================


            var users =

                query

                .OrderByDescending(x => x.CreatedAt)

                .Skip(
                    (page - 1) * pageSize
                )

                .Take(pageSize)

                .ToList();






            ViewBag.Search = search;


            ViewBag.CurrentPage = page;


            ViewBag.TotalPages = totalPages;




            // تعداد کاربران منتظر تایید

            ViewBag.PendingUsers =
                _context.Users
                .Count(x => !x.IsVerified);




            // تعداد کاربران تایید شده

            ViewBag.VerifiedUsers =
                _context.Users
                .Count(x => x.IsVerified);




            return View(users);

        }







        //=====================================================
        // پیام ها
        //=====================================================


        //=====================================================
        // مدیریت پیام های ارتباط با ما
        //=====================================================

        public IActionResult Messages(
            string? search,
            int page = 1)
        {

            var access = CheckAdmin();

            if (access != null)
                return access;


            int pageSize = 10;


            var query =
                _context.ContactMessages
                .AsQueryable();



            // جستجو

            if (!string.IsNullOrWhiteSpace(search))
            {

                search = search.Trim();


                query = query.Where(x =>

                    x.Name!.Contains(search)

                    ||

                    x.UserEmail!.Contains(search)

                    ||

                    x.Subject!.Contains(search)

                    ||

                    x.Message!.Contains(search)

                );

            }



            int total =
                query.Count();



            int totalPages =
                (int)Math.Ceiling(
                    total / (double)pageSize);



            if (page < 1)
                page = 1;


            if (page > totalPages && totalPages > 0)
                page = totalPages;



            var messages =
                query

                .OrderByDescending(x => x.CreatedAt)

                .Skip(
                    (page - 1) * pageSize)

                .Take(pageSize)

                .ToList();



            ViewBag.Search = search;

            ViewBag.CurrentPage = page;

            ViewBag.TotalPages = totalPages;



            ViewBag.UnreadMessages =
                _context.ContactMessages
                .Count(x => !x.IsRead);



            return View(messages);

        }



        //=====================================================
        // خواندن پیام
        //=====================================================

        public IActionResult ReadMessage(int id)
        {

            var access = CheckAdmin();

            if (access != null)
                return access;


            var message =
                _context.ContactMessages
                .FirstOrDefault(x => x.Id == id);



            if (message == null)
                return NotFound();



            message.IsRead = true;


            _context.SaveChanges();


            return RedirectToAction(nameof(Messages));

        }



        public IActionResult DeleteMessage(int id)
        {

            var access = CheckAdmin();

            if (access != null)
                return access;



            var message =
                _context.ContactMessages
                .FirstOrDefault(x => x.Id == id);



            if (message == null)
                return NotFound();



            _context.ContactMessages.Remove(message);


            _context.SaveChanges();



            TempData["SuccessMessage"] =
                "پیام حذف شد.";


            return RedirectToAction(nameof(Messages));

        }


        public IActionResult ToggleUser(int id)
        {

            var access = CheckAdmin();

            if (access != null)
                return access;



            var user =
                _context.Users
                .FirstOrDefault(x => x.Id == id);



            if (user == null)
                return NotFound();



            user.IsActive =
                !user.IsActive;



            _context.SaveChanges();



            return RedirectToAction(nameof(Users));
           
        }




        //=====================================================
        // تایید کاربر
        //=====================================================
        //=====================================================
        // تایید کاربر توسط مدیر
        //=====================================================

        public IActionResult ApproveUser(int id)
        {
            var access = CheckAdmin();

            if (access != null)
                return access;


            var user = _context.Users
                .FirstOrDefault(x => x.Id == id);


            if (user == null)
                return NotFound();



            // تایید واقعی کاربر

            user.IsVerified = true;

            user.IsActive = true;



            _context.SaveChanges();



            TempData["SuccessMessage"] =
                "کاربر با موفقیت تایید شد.";



            return RedirectToAction(nameof(Users));
        }

        //=====================================================
        // تغییر سطح دسترسی کاربر
        //=====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleAdmin(int id)
        {
            var access = CheckAdmin();

            if (access != null)
                return access;

            var currentUserIdValue =
                User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(currentUserIdValue, out int currentUserId))
                return RedirectToAction("Login", "Account");

            // جلوگیری از حذف دسترسی مدیر فعلی
            if (currentUserId == id)
            {
                TempData["ErrorMessage"] =
                    "شما نمی‌توانید سطح دسترسی حساب خودتان را تغییر دهید.";

                return RedirectToAction(nameof(Users));
            }

            var user = _context.Users
                .FirstOrDefault(x => x.Id == id);

            if (user == null)
                return NotFound();

            // تغییر سطح دسترسی
            user.IsAdmin = !user.IsAdmin;

            _context.SaveChanges();

            TempData["SuccessMessage"] = user.IsAdmin
                ? $"دسترسی مدیریت برای {user.FullName} فعال شد."
                : $"دسترسی مدیریت برای {user.FullName} لغو شد.";

            return RedirectToAction(nameof(Users));
        }


        //=====================================================
        // حذف کاربر
        //=====================================================

        public IActionResult DeleteUser(int id)
        {
            var access = CheckAdmin();

            if (access != null)
                return access;


            var user = _context.Users
                .FirstOrDefault(x => x.Id == id);


            if (user == null)
                return NotFound();


            _context.Users.Remove(user);


            _context.SaveChanges();


            TempData["SuccessMessage"] =
                "کاربر حذف شد.";


            return RedirectToAction(nameof(Users));
        }
        //=====================================================
        // مدیریت دانشگاه ها
        //=====================================================

        public IActionResult Universities()
        {
            var access = CheckAdmin();

            if (access != null)
                return access;



            var universities =
                _context.Universities

                .OrderBy(x => x.DisplayOrder)

                .ThenBy(x => x.Name)

                .ToList();



            var requests =
                _context.UniversityRequests

                .OrderByDescending(x => x.CreatedAt)

                .ToList();




            ViewBag.UniversityCount =
                universities.Count;



            ViewBag.ActiveCount =
                universities.Count(x => x.IsActive);



            ViewBag.RequestCount =
                requests.Count(x => !x.IsApproved);



            ViewBag.UniversityRequests =
                requests;



            return View(universities);
        }



        //=====================================================
        // پروفایل مالک سایت
        // فقط مالک اصلی سایت اجازه ورود دارد
        //=====================================================

        public IActionResult OwnerProfile()
        {
            var access = CheckAdmin();

            if (access != null)
                return access;


            // شناسه مالک اصلی سایت
            const int ownerId = 1;


            // شناسه کاربر واردشده
            var userIdValue =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;


            if (!int.TryParse(userIdValue, out int currentUserId))
                return Forbid();


            // فقط مالک اصلی اجازه ورود دارد
            if (currentUserId != ownerId)
                return Forbid();


            // دریافت اطلاعات مالک
            var owner =
                _context.Users
                .FirstOrDefault(x => x.Id == ownerId);


            if (owner == null)
                return NotFound();


            return View(owner);
        }


        //=====================================================
        // ذخیره تغییرات پروفایل مالک
        // فقط مالک اصلی سایت اجازه تغییر دارد
        //=====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult OwnerProfile(
            ApplicationUser model,
            IFormFile? ProfileImage,
            string? NewPassword)
        {
            var access = CheckAdmin();

            if (access != null)
                return access;


            // شناسه مالک اصلی
            const int ownerId = 1;


            // شناسه کاربر واردشده
            var userIdValue =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;


            if (!int.TryParse(userIdValue, out int currentUserId))
                return Forbid();


            // مدیر عادی اجازه تغییر پروفایل مالک را ندارد
            if (currentUserId != ownerId)
                return Forbid();


            // دریافت مالک
            var owner =
                _context.Users
                .FirstOrDefault(x => x.Id == ownerId);


            if (owner == null)
                return NotFound();


            //=================================================
            // اطلاعات مالک
            //=================================================

            owner.FirstName =
                model.FirstName;

            owner.LastName =
                model.LastName;

            owner.Email =
                model.Email;

            owner.PhoneNumber =
                model.PhoneNumber;


            //=================================================
            // تغییر رمز عبور
            //=================================================

            if (!string.IsNullOrWhiteSpace(NewPassword))
            {
                owner.PasswordHash =
                    NewPassword;
            }


            //=================================================
            // تغییر تصویر پروفایل
            //=================================================

            if (ProfileImage != null &&
                ProfileImage.Length > 0)
            {
                string folder =
                    Path.Combine(
                        _environment.WebRootPath,
                        "uploads",
                        "profiles");


                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }


                string extension =
                    Path.GetExtension(
                        ProfileImage.FileName);


                string fileName =
                    Guid.NewGuid().ToString()
                    + extension;


                string filePath =
                    Path.Combine(
                        folder,
                        fileName);


                using (var stream =
                       new FileStream(
                           filePath,
                           FileMode.Create))
                {
                    ProfileImage.CopyTo(stream);
                }


                owner.ProfileImage =
                    "/uploads/profiles/"
                    + fileName;
            }


            //=================================================
            // مالک اصلی همیشه مالک باقی می‌ماند
            //=================================================

            owner.IsAdmin = true;

            owner.Role =
                UserRole.Admin;

            owner.IsActive = true;

            owner.IsVerified = true;


            // ذخیره تغییرات
            _context.SaveChanges();


            TempData["SuccessMessage"] =
                "پروفایل مالک سایت با موفقیت به‌روزرسانی شد.";


            return RedirectToAction(
                nameof(OwnerProfile));
        }
        //=====================================================
        // ثبت دانشگاه از درخواست همکاری
        //=====================================================


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateUniversityFromRequest(
            University university,
            int requestId)
        {

            var access = CheckAdmin();

            if (access != null)
                return access;




            if (!ModelState.IsValid)
            {

                TempData["ErrorMessage"] =
                    "اطلاعات دانشگاه صحیح نیست.";

                return RedirectToAction(
                    nameof(Universities));

            }





            _context.Universities.Add(university);





            var request =
                _context.UniversityRequests
                .FirstOrDefault(x => x.Id == requestId);




            if (request != null)
            {

                request.IsApproved = true;

            }





            _context.SaveChanges();




            TempData["SuccessMessage"] =
                "دانشگاه با موفقیت ثبت شد.";





            return RedirectToAction(
                nameof(Universities));

        }








        //=====================================================
        // افزودن دستی دانشگاه
        //=====================================================


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateUniversity(
            University university)
        {

            var access = CheckAdmin();

            if (access != null)
                return access;



            if (!ModelState.IsValid)
            {

                return RedirectToAction(
                    nameof(Universities));

            }



            _context.Universities.Add(university);


            _context.SaveChanges();




            TempData["SuccessMessage"] =
                "دانشگاه اضافه شد.";



            return RedirectToAction(
                nameof(Universities));

        }









        //=====================================================
        // ویرایش دانشگاه
        //=====================================================


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditUniversity(
            University university)
        {

            var access = CheckAdmin();

            if (access != null)
                return access;



            var old =
                _context.Universities
                .FirstOrDefault(x =>
                x.Id == university.Id);



            if (old == null)
                return NotFound();




            old.Name =
                university.Name;


            old.City =
                university.City;


            old.Province =
                university.Province;


            old.Logo =
                university.Logo;


            old.Website =
                university.Website;


            old.Description =
                university.Description;


            old.DisplayOrder =
                university.DisplayOrder;


            old.IsActive =
                university.IsActive;




            _context.SaveChanges();




            TempData["SuccessMessage"] =
                "اطلاعات دانشگاه ویرایش شد.";




            return RedirectToAction(
                nameof(Universities));

        }










        //=====================================================
        // حذف دانشگاه
        //=====================================================


        public IActionResult DeleteUniversity(int id)
        {

            var access = CheckAdmin();

            if (access != null)
                return access;




            var university =
                _context.Universities
                .FirstOrDefault(x => x.Id == id);



            if (university == null)
                return NotFound();




            _context.Universities.Remove(university);


            _context.SaveChanges();



            TempData["SuccessMessage"] =
                "دانشگاه حذف شد.";



            return RedirectToAction(
                nameof(Universities));

        }









        //=====================================================
        // تغییر وضعیت دانشگاه
        //=====================================================


        public IActionResult ToggleUniversity(int id)
        {

            var access = CheckAdmin();

            if (access != null)
                return access;




            var university =
                _context.Universities
                .FirstOrDefault(x => x.Id == id);



            if (university == null)
                return NotFound();




            university.IsActive =
                !university.IsActive;



            _context.SaveChanges();




            return RedirectToAction(
                nameof(Universities));

        }









        //=====================================================
        // حذف درخواست همکاری
        //=====================================================


        public IActionResult DeleteUniversityRequest(int id)
        {

            var access = CheckAdmin();

            if (access != null)
                return access;




            var request =
                _context.UniversityRequests
                .FirstOrDefault(x => x.Id == id);



            if (request == null)
                return NotFound();




            _context.UniversityRequests.Remove(request);



            _context.SaveChanges();




            TempData["SuccessMessage"] =
                "درخواست حذف شد.";




            return RedirectToAction(
                nameof(Universities));

        }
    }
}