using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using StudentMarket.Data;


var builder = WebApplication.CreateBuilder(args);

//=====================================================
// اتصال به دیتابیس
//=====================================================

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));


//=====================================================
// احراز هویت با Cookie
//=====================================================

builder.Services
    .AddAuthentication(
        CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";

        options.AccessDeniedPath = "/Account/Login";

        options.LogoutPath = "/Account/Logout";

        options.Cookie.Name = "StudentMarketAuth";

        options.ExpireTimeSpan =
            TimeSpan.FromDays(30);

        options.SlidingExpiration = true;
    });


//=====================================================
// MVC
//=====================================================

builder.Services.AddControllersWithViews();


//=====================================================
// Session
//=====================================================

builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout =
        TimeSpan.FromHours(2);

    options.Cookie.HttpOnly = true;

    options.Cookie.IsEssential = true;
});


var app = builder.Build();


//=====================================================
// تنظیمات محیط
//=====================================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");

    app.UseHsts();
}


app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthentication();


//=====================================================
// ثبت LastSeen کاربر
//=====================================================

app.Use(async (context, next) =>
{
    if (context.User.Identity != null &&
        context.User.Identity.IsAuthenticated)
    {
        using var scope =
            app.Services.CreateScope();

        var db =
            scope.ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

        var userIdValue =
            context.User.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier
            )?.Value;

        if (int.TryParse(userIdValue, out int userId))
        {
            var user =
                db.Users.Find(userId);

            if (user != null)
            {
                user.LastSeen =
                    DateTime.Now;

                db.SaveChanges();
            }
        }
    }

    await next();
});


app.UseAuthorization();


//=====================================================
// Route
//=====================================================

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);


//=====================================================
// ساخت دیتابیس و اطلاعات اولیه
//=====================================================

using (var scope = app.Services.CreateScope())
{
    var context =
        scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

    // اگر دیتابیس وجود نداشته باشد ساخته می‌شود
    context.Database.EnsureCreated();

    // ساخت اطلاعات اولیه
    SeedData.Initialize(context);

    // داده‌های نمایشی فقط در محیط توسعه ساخته می‌شوند.
    if (app.Environment.IsDevelopment())
    {
        DemoData.Initialize(context);
    }
}


app.Run();