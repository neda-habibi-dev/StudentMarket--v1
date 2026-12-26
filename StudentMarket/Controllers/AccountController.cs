using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudentMarket.Data;
using StudentMarket.Models;
using StudentMarket.Models.ViewModels;
using System.Security.Claims;

namespace StudentMarket.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public AccountController(
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }
     
        [HttpGet]
        public IActionResult Register()
        {
            ViewBag.Universities =
            new SelectList(_context.Universities.OrderBy(x => x.Name), "Id", "Name");

            return View(new RegisterViewModel());
             }

            [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            ViewBag.Universities =
    new SelectList(_context.Universities.OrderBy(x => x.Name),
                   "Id",
                   "Name",
                   model.UniversityId);
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .Select(x => $"{x.Key} => {string.Join(" | ", x.Value.Errors.Select(e => e.ErrorMessage))}");

                throw new Exception(string.Join("\n", errors));
            }

            // ایمیل تکراری
            if (_context.Users.Any(x => x.Email == model.Email))
            {
                ModelState.AddModelError("Email", "این ایمیل قبلاً ثبت شده است.");
                return View(model);
            }

            // شماره موبایل تکراری
            if (_context.Users.Any(x => x.PhoneNumber == model.PhoneNumber))
            {
                ModelState.AddModelError("PhoneNumber", "این شماره موبایل قبلاً ثبت شده است.");
                return View(model);
            }

            string imagePath = "/images/default-user.jpg";

            if (model.ProfileImage != null)
            {
                string folder = Path.Combine(
                    _environment.WebRootPath,
                    "uploads",
                    "profiles");

                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fileName =
                    Guid.NewGuid().ToString()
                    + Path.GetExtension(model.ProfileImage.FileName);

                string filePath =
                    Path.Combine(folder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    model.ProfileImage.CopyTo(stream);
                }

                imagePath = "/uploads/profiles/" + fileName;
            }
            ApplicationUser user = new ApplicationUser
            {
                FirstName = model.FirstName,
                LastName = model.LastName,

                Email = model.Email,

                PhoneNumber = model.PhoneNumber,

                PasswordHash = model.Password,

                UniversityId = model.UniversityId,

                StudentNumber = model.StudentNumber,

                Degree = model.Degree,

                Semester = model.Semester,

                FieldOfStudy = model.FieldOfStudy,

                ProfileImage = imagePath,

                Role = UserRole.Member,

                CreatedAt = DateTime.Now,

                LastSeen = DateTime.Now,

                IsActive = false,

                IsVerified = false

            };
            System.Diagnostics.Debug.WriteLine("====================================");
            System.Diagnostics.Debug.WriteLine($"UniversityId = {model.UniversityId}");
            System.Diagnostics.Debug.WriteLine($"StudentNumber = {model.StudentNumber}");
            System.Diagnostics.Debug.WriteLine($"Degree = {model.Degree}");
            System.Diagnostics.Debug.WriteLine($"Semester = {model.Semester}");
            System.Diagnostics.Debug.WriteLine($"Field = {model.FieldOfStudy}");
            System.Diagnostics.Debug.WriteLine("====================================");
           
            if (_context.Users.Any(x => x.StudentNumber == model.StudentNumber))
            {
                ModelState.AddModelError("StudentNumber",
                    "این شماره دانشجویی قبلاً ثبت شده است.");

                ViewBag.Universities =
                    new SelectList(_context.Universities,
                    "Id",
                    "Name",
                    model.UniversityId);

                return View(model);
            } 
            _context.Users.Add(user);
            _context.SaveChanges();
            System.Diagnostics.Debug.WriteLine("USER SAVED");
            TempData["SuccessMessage"] =
                "ثبت نام با موفقیت انجام شد.";

            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        public async Task<IActionResult> Logout()
        {
            if (User.Identity!.IsAuthenticated)
            {
                int userId = int.Parse(
                    User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

                var user = _context.Users.FirstOrDefault(x => x.Id == userId);

                if (user != null)
                {
                    user.LastSeen = DateTime.Now;

                    _context.SaveChanges();
                }
            }

            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Index", "Home");
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            foreach (var item in ModelState)
            {
                foreach (var error in item.Value.Errors)
                {
                    System.Diagnostics.Debug.WriteLine($"{item.Key} => {error.ErrorMessage}");
                }
            }
            if (!ModelState.IsValid)
                return View(model);

            var user = _context.Users.FirstOrDefault(x =>
                x.Email == model.Email &&
                x.PasswordHash == model.Password);
            System.Diagnostics.Debug.WriteLine("IsAdmin = " + user?.IsAdmin);
            System.Diagnostics.Debug.WriteLine("Role = " + user?.Role);
            if (user == null)
            {
                ModelState.AddModelError("", "ایمیل یا رمز عبور اشتباه است.");
                return View(model);
            }


            if (!user.IsActive && !user.IsAdmin)
            {
                ModelState.AddModelError("",
                "حساب شما در انتظار تایید مدیر است.");

                return View(model);
            }
            var claims = new List<Claim>
{
    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
    new Claim(ClaimTypes.Name, user.FullName),
    new Claim(ClaimTypes.Email, user.Email),
    new Claim(ClaimTypes.Role, user.Role.ToString()),
    new Claim("ProfileImage", user.ProfileImage),

    // فعلاً اولین کاربر مدیر است
new Claim("IsAdmin", user.IsAdmin.ToString()),
new Claim("IsOwner", (user.Id == 1).ToString())};

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = model.RememberMe
                });
            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserName", user.FullName);

            TempData["SuccessMessage"] = "خوش آمدید " + user.FullName;
         
            user.LastSeen = DateTime.Now;

            _context.SaveChanges();
            System.Diagnostics.Debug.WriteLine("Redirect Admin = " + user.IsAdmin);
            // اگر مدیر است
            if (user.IsAdmin)
            {
                return RedirectToAction("Index", "Admin");
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }
    }
}