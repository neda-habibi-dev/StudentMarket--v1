using Microsoft.AspNetCore.Mvc;
using StudentMarket.Data;
using StudentMarket.Models;
using System.Security.Claims;

namespace StudentMarket.Controllers
{
    public class PagesController : Controller
    {

        private readonly ApplicationDbContext _context;


        public PagesController(ApplicationDbContext context)
        {
            _context = context;
        }



        //========================
        // راهنمای استفاده
        //========================

        public IActionResult Guide()
        {
            return View();
        }



        //========================
        // پرسش های متداول
        //========================

        public IActionResult Faq()
        {
            return View();
        }



        //========================
        // درباره ما
        //========================

        public IActionResult About()
        {
            return View();
        }



        //========================
        // قوانین
        //========================

        public IActionResult Rules()
        {
            return View();
        }





        //========================
        // ارتباط با ما
        // نمایش فرم
        //========================

        [HttpGet]
        public IActionResult Contact()
        {

            var model = new ContactMessage();


            if (User.Identity != null &&
                User.Identity.IsAuthenticated)
            {

                var email =
                    User.FindFirstValue(ClaimTypes.Email);


                if (!string.IsNullOrEmpty(email))
                {
                    model.UserEmail = email;
                }

            }


            return View(model);

        }





        //========================
        // ارسال پیام
        //========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(ContactMessage model)
        {


            if (!ModelState.IsValid)
            {
                return View(model);
            }



            model.CreatedAt = DateTime.Now;


            model.IsRead = false;



            _context.ContactMessages.Add(model);



            await _context.SaveChangesAsync();



            TempData["Success"] =
                "پیام شما با موفقیت ارسال شد. تیم پشتیبانی در اولین فرصت پاسخ خواهد داد.";



            return RedirectToAction(nameof(Contact));

        }


    }
}