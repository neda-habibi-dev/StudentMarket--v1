using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentMarket.Data;
using StudentMarket.Models;
using System.Security.Claims;

namespace StudentMarket.Controllers
{

    /*
     * مسئول مدیریت آگهی‌ها
     */
    public class AdvertisementsController : Controller
    {
        private readonly ApplicationDbContext _context;

        /*
         * محیط پروژه
         * برای ذخیره فایل داخل wwwroot
         */
        private readonly IWebHostEnvironment _environment;

        /*
         * Constructor
         */
        public AdvertisementsController(
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }
        public IActionResult Search(string? q)
        {
            var advertisements = _context.Advertisements
                .Include(a => a.Category)
                .Include(a => a.User).ThenInclude(u => u!.University)
                .Include(x => x.Images)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim();

                advertisements = advertisements.Where(a =>
                    a.Title.Contains(q) ||
                    a.Description.Contains(q) ||

                    (a.CourseName != null && a.CourseName.Contains(q)) ||
                    (a.ProfessorName != null && a.ProfessorName.Contains(q)) ||
                    (a.University != null && a.University.Contains(q)) ||
                    (a.FieldOfStudy != null && a.FieldOfStudy.Contains(q)) ||

                    (a.ProductCategory != null && a.ProductCategory.Contains(q)) ||

                    (a.ServiceCategory != null && a.ServiceCategory.Contains(q)));
            }

            ViewBag.SearchText = q;

            return View("Index",
                advertisements
                .OrderByDescending(a => a.CreatedAt)
                .ToList());
        }
        /*
         * لیست آگهی‌ها
         */
        public IActionResult Index(
            int? categoryId,
            int? universityId,
            string? city,
            decimal? minPrice,
            decimal? maxPrice,
            string? search,
            string? sort,
            int page = 1)
        {

            int pageSize = 10;


            if (page < 1)
                page = 1;



            var advertisements = _context.Advertisements

                .Include(a => a.Category)
                .Include(a => a.Images)
                .Include(a => a.User).ThenInclude(u => u!.University)

                .AsNoTracking()

                .AsQueryable();



            //========================
            // دسته بندی
            //========================

            if (categoryId.HasValue)
            {
                advertisements =
                    advertisements.Where(a =>
                    a.CategoryId == categoryId.Value);
            }



            //========================
            // دانشگاه
            //========================

            if (universityId.HasValue)
            {
                advertisements =
                    advertisements.Where(a =>
                    a.User.UniversityId == universityId.Value);
            }

            //========================
            // اطلاعات دانشگاه انتخاب شده
            //========================

            if (universityId.HasValue)
            {
                var university =
                    _context.Universities
                    .FirstOrDefault(x => x.Id == universityId.Value);


                if (university != null)
                {
                    ViewBag.SelectedUniversity = university.Name;
                }
            }
            else
            {
                ViewBag.SelectedUniversity = null;
            }

            //========================
            // شهر
            //========================

            if (!string.IsNullOrWhiteSpace(city))
            {
                advertisements =
                    advertisements.Where(a =>
                    a.City == city);
            }



            //========================
            // قیمت
            //========================

            if (minPrice.HasValue)
            {
                advertisements =
                    advertisements.Where(a =>
                    a.Price >= minPrice.Value);
            }


            if (maxPrice.HasValue)
            {
                advertisements =
                    advertisements.Where(a =>
                    a.Price <= maxPrice.Value);
            }



            //========================
            // جستجو
            //========================

            if (!string.IsNullOrWhiteSpace(search))
            {

                search = search.Trim();


                advertisements =
                    advertisements.Where(a =>

                    a.Title.Contains(search)

                    ||

                    a.Description.Contains(search)

                    ||

                    (a.ProductCategory != null &&
                     a.ProductCategory.Contains(search))

                    ||

                    (a.ServiceCategory != null &&
                     a.ServiceCategory.Contains(search))

                    ||

                    (a.CourseName != null &&
                     a.CourseName.Contains(search))

                    ||

                    (a.ProfessorName != null &&
                     a.ProfessorName.Contains(search))

                    );

            }





            //========================
            // تعداد کل نتایج
            //========================

            int totalItems =
                advertisements.Count();




            //========================
            // مرتب سازی
            //========================

            advertisements = sort switch
            {

                "cheap" =>
                    advertisements.OrderBy(a => a.Price),


                "expensive" =>
                    advertisements.OrderByDescending(a => a.Price),


                "oldest" =>
                    advertisements.OrderBy(a => a.CreatedAt),


                "new" =>
                    advertisements.OrderByDescending(a => a.CreatedAt),


                _ =>
                    advertisements.OrderByDescending(a => a.CreatedAt)

            };





            //========================
            // صفحات
            //========================

            int totalPages =
                (int)Math.Ceiling(
                    totalItems / (double)pageSize);





            //========================
            // گرفتن آگهی های صفحه جاری
            //========================

            var result =
                advertisements

                .Skip((page - 1) * pageSize)

                .Take(pageSize)

                .ToList();







            //========================
            // اطلاعات صفحه
            //========================


            ViewBag.CurrentPage = page;

            ViewBag.TotalPages = totalPages;


            // تعداد کل آگهی‌ها برای بنر
            ViewBag.TotalAds = totalItems;



            ViewBag.CategoryId = categoryId;

            ViewBag.UniversityId = universityId;

            ViewBag.City = city;

            ViewBag.Search = search;

            ViewBag.MinPrice = minPrice;

            ViewBag.MaxPrice = maxPrice;

            ViewBag.Sort = sort;



            ViewBag.CategoryCount =
                _context.Categories.Count();



            ViewBag.UniversityCount =
                _context.Universities.Count();



            ViewBag.Universities =
                _context.Universities

                .OrderBy(x => x.Name)

                .ToList();




            return View(result);

        }
        /*
==========================================
انتخاب نوع آگهی

کاربر ابتدا نوع آگهی را انتخاب می‌کند
و سپس فرم مناسب نمایش داده می‌شود.

این طراحی مطابق سند تحلیل پروژه است.
==========================================
*/

        public IActionResult SelectType()
        {
            return View();
        }

        public IActionResult CreateMarketplace()
        {
            ViewBag.Universities = _context.Universities
                .OrderBy(x => x.Name)
                .ToList();

            return View(new Advertisement
            {
                CategoryId = 1
            });
        }

        public IActionResult CreateBook()
        {
            ViewBag.Universities = _context.Universities
                .OrderBy(x => x.Name)
                .ToList();

            return View(new Advertisement
            {
                CategoryId = 3
            });
        }

       public IActionResult CreateService()
{
    ViewBag.Universities = _context.Universities
        .OrderBy(x => x.Name)
        .ToList();

    return View(new Advertisement { CategoryId = 5 });
}

[HttpGet]
public IActionResult CreateCourse()
{
    if (User.Identity?.IsAuthenticated != true)
        return RedirectToAction("Login", "Account");

    return View(new Advertisement { CategoryId = 4 });
}
        /*
         * فرم ثبت آگهی
         */
        [HttpGet]

        public IActionResult Create()
        {
            LoadCategories();

            ViewBag.Universities = _context.Universities
                .OrderBy(x => x.Name)
                .ToList();

            return View();
        }
      
        /*
         * ثبت آگهی
         */
        [HttpPost]
        public IActionResult Create(Advertisement advertisement)
        {
            if (advertisement.CategoryId == 4)
            {
                ModelState.Remove(nameof(advertisement.ServiceCategory));
                ModelState.Remove(nameof(advertisement.ServiceDuration));
                ModelState.Remove(nameof(advertisement.ProductCategory));
                ModelState.Remove(nameof(advertisement.ProductCondition));
                ModelState.Remove(nameof(advertisement.City));
                ModelState.Remove(nameof(advertisement.DeliveryMethod));
                ModelState.Remove(nameof(advertisement.University));
                ModelState.Remove(nameof(advertisement.FieldOfStudy));
                ModelState.Remove(nameof(advertisement.Semester));
                ModelState.Remove(nameof(advertisement.BookType));
                ModelState.Remove(nameof(advertisement.Degree));

                if (!Uri.TryCreate(advertisement.CourseUrl, UriKind.Absolute, out var courseUri) ||
                    (courseUri.Scheme != Uri.UriSchemeHttp && courseUri.Scheme != Uri.UriSchemeHttps))
                    ModelState.AddModelError(nameof(advertisement.CourseUrl), "لینک معتبر با http یا https وارد کنید.");
            }

   
            if (advertisement.CategoryId == 3)
            {
                // فیلدهای بازارچه
                ModelState.Remove(nameof(advertisement.ProductCategory));
                ModelState.Remove(nameof(advertisement.ProductCondition));
                ModelState.Remove(nameof(advertisement.City));
                ModelState.Remove(nameof(advertisement.DeliveryMethod));

                // فیلدهای خدمات
                ModelState.Remove(nameof(advertisement.ServiceCategory));
                ModelState.Remove(nameof(advertisement.ServiceDuration));
            }
            if (advertisement.CategoryId == 1)
            {
                // فیلدهای جزوه
                ModelState.Remove(nameof(advertisement.University));
                ModelState.Remove(nameof(advertisement.FieldOfStudy));
                ModelState.Remove(nameof(advertisement.CourseName));
                ModelState.Remove(nameof(advertisement.ProfessorName));
                ModelState.Remove(nameof(advertisement.Semester));
                ModelState.Remove(nameof(advertisement.BookType));
                ModelState.Remove(nameof(advertisement.Degree));

                // خدمات
                ModelState.Remove(nameof(advertisement.ServiceCategory));
                ModelState.Remove(nameof(advertisement.ServiceDuration));
            }
            if (advertisement.CategoryId == 5)
            {
                // بازارچه
                ModelState.Remove(nameof(advertisement.ProductCategory));
                ModelState.Remove(nameof(advertisement.ProductCondition));
                ModelState.Remove(nameof(advertisement.City));
                ModelState.Remove(nameof(advertisement.DeliveryMethod));

                // جزوه
                ModelState.Remove(nameof(advertisement.University));
                ModelState.Remove(nameof(advertisement.FieldOfStudy));
                ModelState.Remove(nameof(advertisement.CourseName));
                ModelState.Remove(nameof(advertisement.ProfessorName));
                ModelState.Remove(nameof(advertisement.Semester));
                ModelState.Remove(nameof(advertisement.BookType));
                ModelState.Remove(nameof(advertisement.Degree));
            }
            if (!ModelState.IsValid)
            {
                LoadCategories();
                ViewBag.Universities = _context.Universities
       .OrderBy(x => x.Name)
       .ToList();
                switch (advertisement.CategoryId)
                {
                    case 1:
                        return View("CreateMarketplace", advertisement);

                    case 3:
                        return View("CreateBook", advertisement);

                    case 5:
                        return View("CreateService", advertisement);
                    case 4:
                        return View("CreateCourse", advertisement);

                    default:
                        return View("Create", advertisement);
                }
            }

            /*
             * اگر کاربر عکس انتخاب کرده باشد
             */



            if (advertisement.CategoryId == 4)
                advertisement.PdfPath = advertisement.CourseUrl?.Trim();

            advertisement.CreatedAt = DateTime.Now;
            advertisement.Status = AdvertisementStatus.Active;
            advertisement.IsApproved = true;

            if (!User.Identity!.IsAuthenticated)
                return RedirectToAction("Login", "Account");

            int userId = int.Parse(
                User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            advertisement.UserId = userId;

            /* اول آگهی ذخیره شود */
 
            if (!_context.Categories.Any(c => c.Id == advertisement.CategoryId))
            {
                throw new Exception($"CategoryId {advertisement.CategoryId} وجود ندارد.");
            }

            if (!_context.Users.Any(u => u.Id == advertisement.UserId))
            {
                throw new Exception($"UserId {advertisement.UserId} وجود ندارد.");
            }

            _context.Advertisements.Add(advertisement);

            _context.SaveChanges();

            /* حالا Id ساخته شده */

            if (advertisement.ImageFiles != null &&
                advertisement.ImageFiles.Any())
            {
                string folder = Path.Combine(
                    _environment.WebRootPath,
                    "uploads",
                    "advertisements");

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                foreach (var file in advertisement.ImageFiles)
                {
                    if (file.Length == 0)
                        continue;
                    string fileName =
                        Guid.NewGuid().ToString() +
                        Path.GetExtension(file.FileName);

                    string filePath =
                        Path.Combine(folder, fileName);

                    using (var stream =
                        new FileStream(filePath, FileMode.Create))
                    {
                        file.CopyTo(stream);
                    }

                    _context.AdvertisementImages.Add(
                        new AdvertisementImage
                        {
                            AdvertisementId = advertisement.Id,
                            ImagePath =
                                "/uploads/advertisements/" + fileName
                        });
                }

                _context.SaveChanges();
            }

            TempData["SuccessMessage"] =
                "آگهی با موفقیت ثبت شد.";

            return advertisement.CategoryId == 4
                ? RedirectToAction("Index", "Services", new { tab = "courses" })
                : RedirectToAction("Index", "Home");
             }
        /*
         * جزئیات آگهی
         */
        public IActionResult Details(int id)
        {
            var advertisement = _context.Advertisements
                .Include(a => a.User).ThenInclude(u => u!.University)
                .Include(a => a.Category)
                .Include(a => a.Images)
                .FirstOrDefault(a => a.Id == id);

            if (advertisement == null)
                return NotFound();

            return View(advertisement);
        }
        /*
 * نمایش فرم ویرایش آگهی
 */

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

            var advertisement = _context.Advertisements
     .Include(a => a.User).ThenInclude(u => u!.University)
     .Include(a => a.Category)
     .Include(a => a.Images)
     .FirstOrDefault(x => x.Id == id);

            if (advertisement == null)
                return NotFound();

            // فقط صاحب آگهی اجازه ویرایش دارد
            if (advertisement.UserId != userId)
                return Forbid();

            LoadCategories();

            switch (advertisement.CategoryId)
            {
                case 1:
                    return View("CreateMarketplace", advertisement);

                case 3:
                    return View("CreateBook", advertisement);

                case 5:
                    return View("CreateService", advertisement);
                case 4:
                    return View("CreateCourse", advertisement);

                default:
                    return View("Create", advertisement);
            }


        }
        /*
 * ذخیره ویرایش
 */

        [HttpPost]
        public IActionResult Edit(Advertisement advertisement)
        {
            if (advertisement.CategoryId == 4)
            {
                ModelState.Remove(nameof(advertisement.ServiceCategory));
                ModelState.Remove(nameof(advertisement.ServiceDuration));
                ModelState.Remove(nameof(advertisement.ProductCategory));
                ModelState.Remove(nameof(advertisement.ProductCondition));
                ModelState.Remove(nameof(advertisement.City));
                ModelState.Remove(nameof(advertisement.DeliveryMethod));
                ModelState.Remove(nameof(advertisement.University));
                ModelState.Remove(nameof(advertisement.FieldOfStudy));
                ModelState.Remove(nameof(advertisement.Semester));
                ModelState.Remove(nameof(advertisement.BookType));
                ModelState.Remove(nameof(advertisement.Degree));

                if (!Uri.TryCreate(advertisement.CourseUrl, UriKind.Absolute, out var courseUri) ||
                    (courseUri.Scheme != Uri.UriSchemeHttp && courseUri.Scheme != Uri.UriSchemeHttps))
                    ModelState.AddModelError(nameof(advertisement.CourseUrl), "لینک معتبر با http یا https وارد کنید.");
            }

            if (advertisement.CategoryId == 3)
            {
                // فیلدهای بازارچه
                ModelState.Remove(nameof(advertisement.ProductCategory));
                ModelState.Remove(nameof(advertisement.ProductCondition));
                ModelState.Remove(nameof(advertisement.City));
                ModelState.Remove(nameof(advertisement.DeliveryMethod));

                // فیلدهای خدمات
                ModelState.Remove(nameof(advertisement.ServiceCategory));
                ModelState.Remove(nameof(advertisement.ServiceDuration));
            }
            if (advertisement.CategoryId == 1)
            {
                // فیلدهای جزوه
                ModelState.Remove(nameof(advertisement.University));
                ModelState.Remove(nameof(advertisement.FieldOfStudy));
                ModelState.Remove(nameof(advertisement.CourseName));
                ModelState.Remove(nameof(advertisement.ProfessorName));
                ModelState.Remove(nameof(advertisement.Semester));
                ModelState.Remove(nameof(advertisement.BookType));
                ModelState.Remove(nameof(advertisement.Degree));

                // خدمات
                ModelState.Remove(nameof(advertisement.ServiceCategory));
                ModelState.Remove(nameof(advertisement.ServiceDuration));
            }
            if (advertisement.CategoryId == 5)
            {
                // بازارچه
                ModelState.Remove(nameof(advertisement.ProductCategory));
                ModelState.Remove(nameof(advertisement.ProductCondition));
                ModelState.Remove(nameof(advertisement.City));
                ModelState.Remove(nameof(advertisement.DeliveryMethod));

                // جزوه
                ModelState.Remove(nameof(advertisement.University));
                ModelState.Remove(nameof(advertisement.FieldOfStudy));
                ModelState.Remove(nameof(advertisement.CourseName));
                ModelState.Remove(nameof(advertisement.ProfessorName));
                ModelState.Remove(nameof(advertisement.Semester));
                ModelState.Remove(nameof(advertisement.BookType));
                ModelState.Remove(nameof(advertisement.Degree));
            }
            if (!ModelState.IsValid)
            {
                LoadCategories();
                return advertisement.CategoryId == 4
                    ? View("CreateCourse", advertisement)
                    : View(advertisement);
            }

            var oldAdvertisement = _context.Advertisements
       .Include(a => a.Images)
       .FirstOrDefault(x => x.Id == advertisement.Id);
            if (oldAdvertisement == null)
                return NotFound();
            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

            if (oldAdvertisement.UserId != userId)
                return Forbid();
            oldAdvertisement.Title = advertisement.Title;
            oldAdvertisement.Description = advertisement.Description;
            oldAdvertisement.Price = advertisement.Price;
            oldAdvertisement.CategoryId = advertisement.CategoryId;
            oldAdvertisement.ProductCategory = advertisement.ProductCategory;
            oldAdvertisement.ProductCondition = advertisement.ProductCondition;
            oldAdvertisement.University = advertisement.University;
            oldAdvertisement.City = advertisement.City;
            oldAdvertisement.DeliveryMethod = advertisement.DeliveryMethod;
            oldAdvertisement.CourseName = advertisement.CourseName;
            oldAdvertisement.ProfessorName = advertisement.ProfessorName;
            if (advertisement.CategoryId == 4)
                oldAdvertisement.PdfPath = advertisement.CourseUrl?.Trim();
            /*
             * اگر عکس جدید انتخاب شد
             */

            if (advertisement.ImageFiles != null &&
     advertisement.ImageFiles.Any())
            {
                string folder = Path.Combine(
                    _environment.WebRootPath,
                    "uploads",
                    "advertisements");

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

            
                // ذخیره تصاویر جدید
                foreach (var file in advertisement.ImageFiles)
                {
                    if (file.Length == 0)
                        continue;

                    string fileName =
                        Guid.NewGuid().ToString() +
                        Path.GetExtension(file.FileName);

                    string filePath =
                        Path.Combine(folder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        file.CopyTo(stream);
                    }

                    _context.AdvertisementImages.Add(
                        new AdvertisementImage
                        {
                            AdvertisementId = oldAdvertisement.Id,
                            ImagePath = "/uploads/advertisements/" + fileName
                        });
                }
            }

            // ذخیره فایل PDF
            if (advertisement.PdfFile != null)
            {
                string pdfName =
                    Guid.NewGuid().ToString()
                    + Path.GetExtension(advertisement.PdfFile.FileName);

                string pdfFolder =
                    Path.Combine(
                        _environment.WebRootPath,
                        "uploads",
                        "pdf");

                if (!Directory.Exists(pdfFolder))
                {
                    Directory.CreateDirectory(pdfFolder);
                }

                string pdfPath =
                    Path.Combine(pdfFolder, pdfName);

                using (var stream = new FileStream(pdfPath, FileMode.Create))
                {
                    advertisement.PdfFile.CopyTo(stream);
                }

                advertisement.PdfPath =
                    "/uploads/pdf/" + pdfName;
            }
            _context.SaveChanges();

            TempData["SuccessMessage"] =
                "آگهی با موفقیت ویرایش شد.";

            return RedirectToAction(
                "Index",
                "Profile");
        }

        [HttpPost]
        public IActionResult DeleteImage(int id)
        {
            var image = _context.AdvertisementImages
                .FirstOrDefault(x => x.Id == id);

            if (image == null)
                return Json(false);

            string path = Path.Combine(
                _environment.WebRootPath,
                image.ImagePath.TrimStart('/')
                    .Replace("/", Path.DirectorySeparatorChar.ToString()));

            if (System.IO.File.Exists(path))
            {
                System.IO.File.Delete(path);
            }

            _context.AdvertisementImages.Remove(image);

            _context.SaveChanges();

            return Json(true);
        }
        /*
* حذف آگهی
 */
        public IActionResult Delete(int id)
        {
            var advertisement =
                _context.Advertisements
                .FirstOrDefault(x => x.Id == id);

            if (advertisement == null)
                return NotFound();

            var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

            if (advertisement.UserId != userId)
                return Forbid();

            _context.Advertisements.Remove(advertisement);

            _context.SaveChanges();

            TempData["SuccessMessage"] = "آگهی حذف شد.";

            return RedirectToAction("Index", "Profile");
        }
        /*
         * متد کمکی
         * بارگذاری دسته‌بندی‌ها
         */
        private void LoadCategories()
        {
            ViewBag.Categories = new List<SelectListItem>
            {
                new SelectListItem { Value="1", Text="بازاریچه" },
                new SelectListItem { Value="2", Text="اجاره" },
                new SelectListItem { Value="3", Text="جزوه و کتاب" },
                new SelectListItem { Value="4", Text="آموزش" },
                new SelectListItem { Value="5", Text="خدمات" },
                new SelectListItem { Value="6", Text="فرصت های دانشجویی" }
            };
        }
    }
}
