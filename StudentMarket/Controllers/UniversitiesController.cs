using Microsoft.AspNetCore.Mvc;
using StudentMarket.Data;
using StudentMarket.Models;

namespace StudentMarket.Controllers
{
    public class UniversitiesController : Controller
    {

        private readonly ApplicationDbContext _context;


        public UniversitiesController(ApplicationDbContext context)
        {
            _context = context;
        }




        // لیست دانشگاه ها

        public IActionResult Index()
        {

            var universities =
                _context.Universities

                .Where(x => x.IsActive)

                .OrderBy(x => x.DisplayOrder)

                .ThenBy(x => x.Name)

                .ToList();


            return View(universities);

        }





        // سایت دانشگاه

        public IActionResult Website(int id)
        {

            var university =
                _context.Universities
                .FirstOrDefault(x => x.Id == id);



            if (university == null)
                return NotFound();



            if (string.IsNullOrEmpty(university.Website))
                return RedirectToAction(nameof(Index));



            return Redirect(university.Website);

        }





        // ثبت درخواست همکاری

        [HttpPost]
        [ValidateAntiForgeryToken]

        public IActionResult CooperationRequest(
            string UniversityName,
            string RepresentativeName,
            string Phone,
            string Email,
            string? Description)
        {



            if (string.IsNullOrWhiteSpace(UniversityName)
                ||
               string.IsNullOrWhiteSpace(RepresentativeName)
                ||
               string.IsNullOrWhiteSpace(Phone)
                ||
               string.IsNullOrWhiteSpace(Email))
            {


                TempData["Error"] =
                "لطفاً اطلاعات ضروری را تکمیل کنید.";


                return RedirectToAction(nameof(Index));

            }




            var request =
                new UniversityRequest
                {


                    UniversityName =
                    UniversityName.Trim(),


                    RepresentativeName =
                    RepresentativeName.Trim(),


                    Phone =
                    Phone.Trim(),


                    Email =
                    Email.Trim(),


                    Description =
                    Description,


                    CreatedAt =
                    DateTime.Now

                };




            _context.UniversityRequests.Add(request);


            _context.SaveChanges();



            TempData["Success"] =
            "درخواست همکاری شما ارسال شد.";




            return RedirectToAction(nameof(Index));


        }

    }
}