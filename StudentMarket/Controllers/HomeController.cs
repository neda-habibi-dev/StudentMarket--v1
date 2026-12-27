using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentMarket.Data;
using StudentMarket.Models;
using System.Diagnostics;

namespace StudentMarket.Controllers
{
    /*
     * کنترلر صفحه اصلی سایت
     * مسئول نمایش آخرین آگهی‌ها
     */
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        // ارتباط با دیتابیس
        private readonly ApplicationDbContext _context;

        /*
         * Constructor
         * Dependency Injection
         */
        public HomeController(
            ILogger<HomeController> logger,
            ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        /*
         * صفحه اصلی
         * نمایش آخرین آگهی‌های تایید شده
         */
        public IActionResult Index()
        {
            // دانشگاه‌های همکار
            ViewBag.Universities = _context.Universities
                .OrderBy(x => x.Name)
                .ToList();

            // جدیدترین آگهی‌ها
            ViewBag.LatestAdvertisements = _context.Advertisements
                .Include(a => a.Images)
                .Include(a => a.Category)
                .Include(a => a.User).ThenInclude(u => u!.University)
                .OrderByDescending(a => a.CreatedAt)
                .Take(4)
                .ToList();

            return View();
        }
        /*
         * صفحه قوانین یا حریم خصوصی
         */
        public IActionResult Privacy()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Search(string q)
        {
            if (string.IsNullOrWhiteSpace(q))
                return RedirectToAction(nameof(Index));

            q = q.Trim().ToLower();

            var advertisements = _context.Advertisements
       .Include(a => a.User).ThenInclude(u => u!.University)
       .Include(a => a.Category)
       .Include(a => a.Images)
                   .Where(a =>
                    a.Title.ToLower().Contains(q) ||
                    a.Description.ToLower().Contains(q) ||
                    (a.Category != null &&
                     a.Category.Name.ToLower().Contains(q)))
                .OrderByDescending(a => a.CreatedAt)
                .ToList();

            ViewBag.SearchText = q;
            ViewBag.ResultCount = advertisements.Count;

            return View(advertisements);
        }
        //====================================
        // صفحه ارتباط با ما
        //====================================

        [HttpGet]
        public IActionResult Contact()
        {
            return View();
        }




        //====================================
        // دریافت پیام ارتباط با ما
        //====================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Contact(ContactMessage model)
        {

            if (!ModelState.IsValid)
                return View(model);



            model.CreatedAt = DateTime.Now;

            model.IsRead = false;



            _context.ContactMessages.Add(model);


            _context.SaveChanges();



            TempData["SuccessMessage"] =
                "پیام شما با موفقیت ارسال شد.";



            return RedirectToAction(nameof(Contact));

        }
        /*
         * صفحه خطا
         */
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}