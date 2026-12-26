using Microsoft.AspNetCore.Mvc;

namespace StudentMarket.Controllers
{
    public class HelpController : Controller
    {
        public IActionResult HowItWorks()
        {
            return View();
        }
    }
}