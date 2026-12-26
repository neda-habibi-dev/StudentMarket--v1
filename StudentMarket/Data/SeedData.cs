using StudentMarket.Models;

namespace StudentMarket.Data
{
    public static class SeedData
    {
        public static void Initialize(
            ApplicationDbContext context)
        {
            //=================================================
            // 1. ساخت مالک اصلی سایت
            //=================================================

            const int ownerId = 1;

            // این اطلاعات حساب ثابت مالک سایت است
            const string ownerFirstName = " ندا";
            const string ownerLastName = "حبیبی ";

            const string ownerEmail =
                "neda@gmail.com";

            const string ownerPhone =
                "09058739705";

            const string ownerPassword =
                "Neda@123456";


            // اگر مالک وجود ندارد، ساخته شود
            var owner =
                context.Users
                    .FirstOrDefault(x => x.Id == ownerId);


            if (owner == null)
            {
                owner = new ApplicationUser
                {
                    Id = ownerId,

                    FirstName =
                        ownerFirstName,

                    LastName =
                        ownerLastName,

                    Email =
                        ownerEmail,

                    PhoneNumber =
                        ownerPhone,

                    PasswordHash =
                        ownerPassword,

                    ProfileImage =
                        "/images/default-user.jpg",

                    // مالک مدیر سیستم هم هست
                    IsAdmin = true,

                    Role =
                        UserRole.Admin,

                    IsActive = true,

                    IsVerified = true,

                    CreatedAt =
                        DateTime.Now,

                    LastSeen =
                        DateTime.Now,

                    // اطلاعات دانشجویی مالک استفاده نمی‌شود
                    UniversityId = 1,

                    StudentNumber = "",

                    Degree = "",

                    Semester = "",

                    FieldOfStudy = ""
                };

                context.Users.Add(owner);

                context.SaveChanges();
            }
            else
            {
                //=================================================
                // اگر مالک از قبل وجود دارد،
                // همیشه مالک باقی بماند
                //=================================================

                owner.IsAdmin = true;

                owner.Role =
                    UserRole.Admin;

                owner.IsActive = true;

                owner.IsVerified = true;

                context.SaveChanges();
            }


            //=================================================
            // 2. دسته‌بندی‌های اولیه
            //=================================================

            if (!context.Categories.Any())
            {
                context.Categories.AddRange(

                    new Category
                    {
                        Name = "بازاریچه",
                        Description =
                            "خرید و فروش کالا"
                    },

                    new Category
                    {
                        Name = "اجاره",
                        Description =
                            "اجاره خانه و خوابگاه"
                    },

                    new Category
                    {
                        Name = "جزوه و کتاب",
                        Description =
                            "کتاب و جزوه"
                    },

                    new Category
                    {
                        Name = "آموزش",
                        Description =
                            "کلاس و آموزش"
                    },

                    new Category
                    {
                        Name = "خدمات",
                        Description =
                            "خدمات دانشجویی"
                    },

                    new Category
                    {
                        Name = "فرصت های دانشجویی",
                        Description =
                            "کارآموزی و فرصت ها"
                    }
                );

                context.SaveChanges();
            }
        }
    }
}