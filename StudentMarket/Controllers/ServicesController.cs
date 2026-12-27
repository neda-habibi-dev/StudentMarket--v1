using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentMarket.Data;

namespace StudentMarket.Controllers
{
    public class ServicesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ServicesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(
            string? search,
            int? universityId,
            string? serviceCategory,
            decimal? minPrice,
            decimal? maxPrice,
            string? tab = "services",
            int page = 1)
        {
            int pageSize = 6;
            if (page < 1) page = 1;
            var activeTab = tab == "courses" ? "courses" : "services";
            var categoryId = activeTab == "courses" ? 4 : 5;

            var query = _context.Advertisements
                .Include(a => a.Category)
                .Include(a => a.User).ThenInclude(u => u!.University)
                .Include(a => a.Images)
                .Where(a => a.CategoryId == categoryId)
                .AsQueryable();

            // جستجو
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(a =>
                    a.Title.Contains(search) ||
                    a.Description.Contains(search));
            }

            // دانشگاه
            if (universityId.HasValue)
            {
                query = query.Where(a =>
                    a.User != null &&
                    a.User.UniversityId == universityId.Value);
            }

            // دسته خدمت
            if (activeTab == "services" && !string.IsNullOrWhiteSpace(serviceCategory))
            {
                serviceCategory = serviceCategory.Trim();

                query = query.Where(a =>
                    a.ServiceCategory != null &&
                    a.ServiceCategory.Trim() == serviceCategory);
            }

            // قیمت
            if (minPrice.HasValue)
                query = query.Where(a => a.Price >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(a => a.Price <= maxPrice.Value);

            // مرتب سازی
            query = query.OrderByDescending(a => a.CreatedAt);

            int totalItems = query.Count();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var result = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.ActiveTab = activeTab;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            ViewBag.Universities = _context.Universities
                .OrderBy(x => x.Name)
                .ToList();

            ViewBag.ServiceCategories = _context.Advertisements
                .Where(a => a.CategoryId == 5 &&
                            !string.IsNullOrEmpty(a.ServiceCategory))
                .Select(a => a.ServiceCategory)
                .Distinct()
                .OrderBy(x => x)
                .ToList();

            ViewBag.Search = search;
            ViewBag.UniversityId = universityId;
            ViewBag.ServiceCategory = serviceCategory;
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;

            return View(result);
        }
    }
}