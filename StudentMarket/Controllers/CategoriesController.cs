using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentMarket.Data;

namespace StudentMarket.Controllers
{
    /*
     * مدیریت نمایش آگهی‌های هر دسته‌بندی
     */
    public class CategoriesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        /*
         * /Categories/3
         */
        public IActionResult Index(int id)
        {
            var category = _context.Categories
                                   .FirstOrDefault(c => c.Id == id);

            if (category == null)
                return NotFound();

            ViewBag.CategoryName = category.Name;

            var advertisements = _context.Advertisements
                                         .Where(a => a.CategoryId == id)
                                         .OrderByDescending(a => a.CreatedAt)
                                         .ToList();

            return View(advertisements);
        }
    }
}