using Microsoft.AspNetCore.Mvc;

namespace StudentMarket.Controllers
{
    // Controller مربوط به اجاره وسایل دانشجویی
    public class RentalsController : Controller
    {
        // نمایش صفحه اجاره
        public IActionResult Index()
        {
            return View();
        }
    }
}