using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentMarket.Data;

namespace StudentMarket.Controllers
{
    public class MarketplaceController : Controller
    {
        private readonly ApplicationDbContext _context;


        public MarketplaceController(ApplicationDbContext context)
        {
            _context = context;
        }



        public IActionResult Index(
            string? search,
            int? universityId,
            string? condition,
            string? productCategory,
            decimal? minPrice,
            decimal? maxPrice,
            string? sort,
            int page = 1)
        {


            int pageSize = 3;


            if (page < 1)
                page = 1;



            var query = _context.Advertisements

                .Include(a => a.Category)

                .Include(a => a.User).ThenInclude(u => u!.University)

                .Include(a => a.Images)

                .Where(a => a.CategoryId == 1)

                .AsNoTracking()

                .AsQueryable();





            //--------------------------------
            // دسته های بازارچه
            //--------------------------------

            ViewBag.MarketCategories = new List<string>
            {
                "کالای دیجیتال",
                "پوشاک و کفش",
                "لوازم خوابگاه",
                "لوازم شخصی",
                "وسایل ورزشی",
                "سایر"
            };






            //--------------------------------
            // جستجو
            //--------------------------------

            if (!string.IsNullOrWhiteSpace(search))
            {

                search = search.Trim();


                query = query.Where(a =>

                    a.Title.Contains(search)

                    ||

                    a.Description.Contains(search)

                );

            }





            //--------------------------------
            // دانشگاه
            //--------------------------------

            if (universityId.HasValue)
            {
                query =
                    query.Where(a =>
                    a.User.UniversityId == universityId.Value);
            }





            //--------------------------------
            // وضعیت کالا
            //--------------------------------

            if (!string.IsNullOrWhiteSpace(condition))
            {

                query =
                    query.Where(a =>
                    a.ProductCondition == condition);

            }





            //--------------------------------
            // دسته کالا
            //--------------------------------

            if (!string.IsNullOrWhiteSpace(productCategory))
            {

                query =
                    query.Where(a =>
                    a.ProductCategory == productCategory);

            }






            //--------------------------------
            // قیمت
            //--------------------------------

            if (minPrice.HasValue)
            {

                query =
                    query.Where(a =>
                    a.Price >= minPrice.Value);

            }



            if (maxPrice.HasValue)
            {

                query =
                    query.Where(a =>
                    a.Price <= maxPrice.Value);

            }






            //--------------------------------
            // تعداد کل آگهی ها
            //--------------------------------

            int totalItems = query.Count();






            //--------------------------------
            // مرتب سازی
            //--------------------------------

            query = sort switch
            {

                "cheap" =>
                    query.OrderBy(a => a.Price),


                "expensive" =>
                    query.OrderByDescending(a => a.Price),


                "old" =>
                    query.OrderBy(a => a.CreatedAt),


                _ =>
                    query.OrderByDescending(a => a.CreatedAt)

            };







            //--------------------------------
            // صفحات
            //--------------------------------


            int totalPages =
                (int)Math.Ceiling(
                    totalItems / (double)pageSize);








            //--------------------------------
            // فقط آگهی های همین صفحه
            //--------------------------------

            var advertisements =
                query

                .Skip((page - 1) * pageSize)

                .Take(pageSize)

                .ToList();







            //--------------------------------
            // اطلاعات صفحه
            //--------------------------------

            ViewBag.CurrentPage = page;

            ViewBag.TotalPages = totalPages;

            ViewBag.TotalAds = totalItems;





            ViewBag.Universities =
                _context.Universities

                .OrderBy(x => x.Name)

                .ToList();




            ViewBag.Search = search;

            ViewBag.UniversityId = universityId;

            ViewBag.Condition = condition;

            ViewBag.ProductCategory = productCategory;

            ViewBag.MinPrice = minPrice;

            ViewBag.MaxPrice = maxPrice;

            ViewBag.Sort = sort;





            return View(advertisements);

        }


    }
}