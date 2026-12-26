using Microsoft.AspNetCore.Mvc;
using StudentMarket.Data;
using StudentMarket.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace StudentMarket.Controllers
{
    public class FavoritesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FavoritesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // صفحه علاقه‌مندی‌ها
        public IActionResult Index()
        {
            if (!User.Identity!.IsAuthenticated)
                return RedirectToAction("Login", "Account");

            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var favorites = _context.Favorites
                .Where(f => f.UserId == userId)
                .Include(f => f.Advertisement)
                    .ThenInclude(a => a.Category)
                .Include(f => f.Advertisement)
                    .ThenInclude(a => a.Images)
                .OrderByDescending(f => f.CreatedAt)
                .ToList();

            return View(favorites);
        }

        // اضافه یا حذف از علاقه‌مندی‌ها
        [HttpPost]
        public IActionResult Toggle(int advertisementId)
        {
            if (!User.Identity!.IsAuthenticated)
                return Json(new
                {
                    success = false,
                    loginRequired = true
                });

            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var favorite = _context.Favorites.FirstOrDefault(x =>
                x.UserId == userId &&
                x.AdvertisementId == advertisementId);

            if (favorite == null)
            {
                _context.Favorites.Add(new Favorite
                {
                    UserId = userId,
                    AdvertisementId = advertisementId
                });

                _context.SaveChanges();

                return Json(new
                {
                    success = true,
                    favorite = true
                });
            }

            _context.Favorites.Remove(favorite);
            _context.SaveChanges();

            return Json(new
            {
                success = true,
                favorite = false
            });
        }
    }
}