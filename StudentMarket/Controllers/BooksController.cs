using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentMarket.Data;

namespace StudentMarket.Controllers
{
    public class BooksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BooksController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(
            string? search,
            int? universityId,
            string? fieldOfStudy,
            string? bookType,
            decimal? minPrice,
            decimal? maxPrice,
            int page = 1)
        {
            int pageSize = 3;

            var query = _context.Advertisements
                .Include(a => a.Category)
                .Include(a => a.User).ThenInclude(u => u!.University)
                .Include(a => a.Images)
                .Where(a => a.CategoryId == 3)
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

            // رشته
            if (!string.IsNullOrWhiteSpace(fieldOfStudy))
            {
                var field = fieldOfStudy.Trim();

                query = query.Where(a =>
                    a.FieldOfStudy != null &&
                    a.FieldOfStudy.Trim() == field);
            }

            // نوع کتاب
            if (!string.IsNullOrWhiteSpace(bookType))
            {
                query = query.Where(a =>
                    a.BookType == bookType);
            }

            // قیمت
            if (minPrice.HasValue)
                query = query.Where(a => a.Price >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(a => a.Price <= maxPrice.Value);

            query = query.OrderByDescending(a => a.CreatedAt);

            int totalItems = query.Count();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var result = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            ViewBag.Universities = _context.Universities
                .OrderBy(x => x.Name)
                .ToList();

            ViewBag.Fields = _context.Advertisements
                .Where(a => a.CategoryId == 3)
                .Select(a => a.FieldOfStudy)
                .Where(x => x != null)
                .Distinct()
                .ToList();

            ViewBag.Search = search;
            ViewBag.UniversityId = universityId;
            ViewBag.FieldOfStudy = fieldOfStudy;
            ViewBag.BookType = bookType;
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;

            return View(result);
        }
    }
}