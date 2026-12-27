using StudentMarket.Models;

namespace StudentMarket.Data
{
    /// <summary>
    /// اطلاعات نمایشی فقط برای محیط توسعه؛ این رکوردها کاربر یا آگهی واقعی نیستند.
    /// اجرای چندباره این متد رکورد تکراری ایجاد نمی‌کند.
    /// </summary>
    public static class DemoData
    {
        public static void Initialize(ApplicationDbContext context)
        {
            var users = new[]
            {
                CreateUser("آرمان", "رضایی", "arman.demo@example.test", "09120000001", "DEMO-1001", 4, "مهندسی کامپیوتر", "کارشناسی", "ترم ۶", 12),
                CreateUser("سارا", "محمدی", "sara.demo@example.test", "09120000002", "DEMO-1002", 5, "مهندسی صنایع", "کارشناسی", "ترم ۴", 47),
                CreateUser("پارسا", "کریمی", "parsa.demo@example.test", "09120000003", "DEMO-1003", 4, "مهندسی برق", "کارشناسی", "ترم ۷", 13),
                CreateUser("نگار", "احمدی", "negar.demo@example.test", "09120000004", "DEMO-1004", 1, "مدیریت", "کارشناسی ارشد", "ترم ۲", 44),
                CreateUser("محمد", "صالحی", "mohammad.demo@example.test", "09120000005", "DEMO-1005", 5, "مهندسی کامپیوتر", "کارشناسی ارشد", "ترم ۲", 14),
                CreateUser("هستی", "جعفری", "hasti.demo@example.test", "09120000006", "DEMO-1006", 4, "زبان انگلیسی", "کارشناسی", "ترم ۵", 45)
            };

            var userMap = new Dictionary<string, ApplicationUser>();
            foreach (var candidate in users)
            {
                var user = context.Users.FirstOrDefault(x => x.Email == candidate.Email);
                if (user == null)
                {
                    context.Users.Add(candidate);
                    user = candidate;
                }
                userMap[candidate.Email] = user;
            }
            context.SaveChanges();

            var ads = new[]
            {
                new DemoAd("لپ‌تاپ دانشجویی Lenovo IdeaPad", "لپ‌تاپ تمیز و سالم، مناسب برنامه‌نویسی، پروژه‌های دانشگاهی و کارهای روزمره. امکان بررسی حضوری قبل از خرید وجود دارد.", 18500000, 1, "arman.demo@example.test", "کالای دیجیتال", "در حد نو", "اصفهان", "تحویل حضوری", "https://images.unsplash.com/photo-1496181133206-80ce9b88a853?auto=format&fit=crop&w=1000&q=85", 2),
                new DemoAd("هدفون بی‌سیم JBL", "هدفون با صدای شفاف و باتری سالم؛ مناسب مطالعه در کتابخانه و رفت‌وآمد روزانه. همراه با کابل شارژ.", 1950000, 1, "sara.demo@example.test", "لوازم دیجیتال", "سالم", "اصفهان", "تحویل حضوری", "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?auto=format&fit=crop&w=1000&q=85", 4),
                new DemoAd("میز مطالعه مینیمال", "میز جمع‌وجور و کاربردی برای اتاق دانشجویی؛ سطح سالم و فضای مناسب برای لپ‌تاپ و کتاب.", 2400000, 1, "negar.demo@example.test", "لوازم خوابگاه", "کارکرده تمیز", "خمینی‌شهر", "هماهنگی برای ارسال", "https://images.unsplash.com/photo-1497366754035-f200968a6e72?auto=format&fit=crop&w=1000&q=85", 5),
                new DemoAd("کتانی ورزشی سایز ۳۸", "کتانی سبک و راحت با استفاده کم؛ مناسب پیاده‌روی و فعالیت روزانه. امکان پرو حضوری.", 1250000, 1, "hasti.demo@example.test", "پوشاک و کفش", "در حد نو", "اصفهان", "تحویل حضوری", "https://images.unsplash.com/photo-1542291026-7eec264c27ff?auto=format&fit=crop&w=1000&q=85", 6),

                new DemoAd("جزوه جامع ساختمان داده", "جزوه مرتب و خلاصه‌شده شامل آرایه، لیست پیوندی، پشته، صف، درخت و گراف به همراه مثال‌های حل‌شده.", 85000, 3, "arman.demo@example.test", null, null, "اصفهان", null, "https://images.unsplash.com/photo-1544947950-fa07a98d237f?auto=format&fit=crop&w=1000&q=85", 1, "دانشگاه اصفهان", "مهندسی کامپیوتر", "ساختمان داده", "دکتر رضایی", "ترم ۴", "جزوه تایپ‌شده"),
                new DemoAd("کتاب مرجع طراحی الگوریتم", "نسخه تمیز و سالم کتاب مرجع درس طراحی الگوریتم؛ بدون پارگی و با جلد سالم.", 420000, 3, "parsa.demo@example.test", null, null, "اصفهان", null, "https://images.unsplash.com/photo-1512820790803-83ca734da794?auto=format&fit=crop&w=1000&q=85", 3, "دانشگاه صنعتی اصفهان", "مهندسی برق", "طراحی الگوریتم", "دکتر احمدی", "ترم ۵", "کتاب چاپی"),
                new DemoAd("خلاصه درس پایگاه داده", "خلاصه مفهومی SQL، نرمال‌سازی، ERD و تراکنش‌ها؛ مناسب مرور سریع پیش از امتحان.", 65000, 3, "mohammad.demo@example.test", null, null, "اصفهان", null, "https://images.unsplash.com/photo-1507842217343-583bb7270b66?auto=format&fit=crop&w=1000&q=85", 7, "دانشگاه صنعتی اصفهان", "مهندسی کامپیوتر", "پایگاه داده", "مهندس موسوی", "ترم ۳", "جزوه PDF"),

                new DemoAd("دوره مبانی برنامه‌نویسی پایتون", "آموزش مرحله‌به‌مرحله مفاهیم پایه، شرط‌ها، حلقه‌ها، توابع و حل مسئله؛ مناسب شروع برنامه‌نویسی.", 390000, 4, "parsa.demo@example.test", null, null, "اصفهان", null, "https://images.unsplash.com/photo-1516321318423-f06f85e504b3?auto=format&fit=crop&w=1000&q=85", 3, null, null, "برنامه‌نویسی پایتون", "پارسا کریمی", "دوره مقدماتی", null, "https://www.freecodecamp.org/learn/scientific-computing-with-python/"),
                new DemoAd("کارگاه تحلیل داده با Python", "آشنایی عملی با پاک‌سازی داده، تحلیل اکتشافی، نمودارها و کتابخانه‌های Pandas و Matplotlib.", 590000, 4, "mohammad.demo@example.test", null, null, "اصفهان", null, "https://images.unsplash.com/photo-1551288049-bebda4e38f71?auto=format&fit=crop&w=1000&q=85", 5, null, null, "تحلیل داده", "محمد صالحی", "کارگاه تخصصی", null, "https://www.coursera.org/specializations/data-science-python"),
                new DemoAd("آموزش طراحی رابط کاربری", "اصول طراحی تجربه کاربری، ساخت وایرفریم، طراحی صفحات واکنش‌گرا و آماده‌سازی فایل برای توسعه‌دهنده.", 450000, 4, "sara.demo@example.test", null, null, "اصفهان", null, "https://images.unsplash.com/photo-1522202176988-66273c2fd55f?auto=format&fit=crop&w=1000&q=85", 8, null, null, "طراحی UI/UX", "سارا محمدی", "دوره پروژه‌محور", null, "https://www.coursera.org/learn/ui-ux-design"),

                new DemoAd("طراحی پوستر و محتوای شبکه‌های اجتماعی", "طراحی مجموعه پست و استوری با هویت بصری هماهنگ؛ تحویل فایل نهایی و نسخه قابل ویرایش.", 650000, 5, "sara.demo@example.test", "طراحی و تولید محتوا", null, "اصفهان", null, "https://images.unsplash.com/photo-1558655146-9f40138edfeb?auto=format&fit=crop&w=1000&q=85", 1, null, null, null, null, null, null, null, "طراحی گرافیک", "۳ روز کاری"),
                new DemoAd("تایپ و صفحه‌آرایی پروژه دانشگاهی", "تایپ فارسی و انگلیسی، تنظیم تیترها، فهرست خودکار، شماره‌گذاری و صفحه‌آرایی استاندارد در Word.", 180000, 5, "hasti.demo@example.test", null, null, "خمینی‌شهر", null, "https://images.unsplash.com/photo-1455390582262-044cdead277a?auto=format&fit=crop&w=1000&q=85", 2, null, null, null, null, null, null, null, "ترجمه و تایپ", "۱ تا ۲ روز"),
                new DemoAd("پیاده‌سازی وب‌سایت معرفی کسب‌وکار", "طراحی و پیاده‌سازی وب‌سایت واکنش‌گرا با صفحات معرفی، خدمات و فرم تماس؛ مناسب کسب‌وکارهای کوچک.", 3200000, 5, "arman.demo@example.test", null, null, "اصفهان", null, "https://images.unsplash.com/photo-1498050108023-c5249f4df085?auto=format&fit=crop&w=1000&q=85", 4, null, null, null, null, null, null, null, "فناوری و برنامه‌نویسی", "۷ تا ۱۰ روز"),
                new DemoAd("ترجمه تخصصی متن انگلیسی", "ترجمه متون عمومی و دانشگاهی با بازبینی نگارشی و حفظ اصطلاحات تخصصی؛ تحویل فایل Word.", 220000, 5, "negar.demo@example.test", null, null, "اصفهان", null, "https://images.unsplash.com/photo-1456513080510-7bf3a84b82f8?auto=format&fit=crop&w=1000&q=85", 9, null, null, null, null, null, null, null, "ترجمه و تایپ", "۲ روز کاری")
            };

            foreach (var spec in ads)
            {
                var seller = userMap[spec.SellerEmail];
                if (context.Advertisements.Any(a => a.UserId == seller.Id && a.Title == spec.Title))
                    continue;

                var ad = new Advertisement
                {
                    Title = spec.Title,
                    Description = spec.Description,
                    Price = spec.Price,
                    CategoryId = spec.CategoryId,
                    UserId = seller.Id,
                    Status = AdvertisementStatus.Active,
                    IsApproved = true,
                    CreatedAt = DateTime.Now.AddDays(-spec.DaysAgo),
                    City = spec.City,
                    ProductCategory = spec.ProductCategory,
                    ProductCondition = spec.ProductCondition,
                    DeliveryMethod = spec.DeliveryMethod,
                    University = spec.University,
                    FieldOfStudy = spec.FieldOfStudy,
                    CourseName = spec.CourseName,
                    ProfessorName = spec.ProfessorName,
                    Semester = spec.Semester,
                    BookType = spec.BookType,
                    PdfPath = spec.CourseUrl,
                    ServiceCategory = spec.ServiceCategory,
                    ServiceDuration = spec.ServiceDuration,
                    Images = new List<AdvertisementImage>
                    {
                        new AdvertisementImage { ImagePath = spec.ImageUrl }
                    }
                };

                context.Advertisements.Add(ad);
            }
            context.SaveChanges();

            SeedDemoConversations(context, userMap);
        }

        private static ApplicationUser CreateUser(
            string firstName, string lastName, string email, string phone,
            string studentNumber, int universityId, string field,
            string degree, string semester, int avatar)
        {
            return new ApplicationUser
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                PhoneNumber = phone,
                // رمز تصادفی؛ حساب‌های نمایشی برای ورود ساخته نشده‌اند.
                PasswordHash = Guid.NewGuid().ToString("N"),
                UniversityId = universityId,
                StudentNumber = studentNumber,
                Degree = degree,
                Semester = semester,
                FieldOfStudy = field,
                ProfileImage = $"https://randomuser.me/api/portraits/{(avatar < 30 ? "men" : "women")}/{avatar}.jpg",
                Role = UserRole.Member,
                IsActive = true,
                IsVerified = true,
                CreatedAt = DateTime.Now.AddDays(-30),
                LastSeen = DateTime.Now.AddMinutes(-avatar)
            };
        }

        private static void SeedDemoConversations(
            ApplicationDbContext context,
            IDictionary<string, ApplicationUser> users)
        {
            const int ownerId = 1;
            var samples = new[]
            {
                ("arman.demo@example.test", "لپ‌تاپ دانشجویی Lenovo IdeaPad", "سلام، امکان بررسی دستگاه قبل از خرید وجود دارد؟", "بله، برای هماهنگی زمان بازدید پیام بدهید."),
                ("sara.demo@example.test", "هدفون بی‌سیم JBL", "سلام، هدفون هنوز موجود است؟", "بله، موجود است و می‌توانید حضوری تست کنید."),
                ("parsa.demo@example.test", "دوره مبانی برنامه‌نویسی پایتون", "سلام، این دوره برای شروع از صفر مناسب است؟", "بله، از مبانی شروع می‌شود و تمرین هم دارد."),
                ("hasti.demo@example.test", "ترجمه تخصصی متن انگلیسی", "سلام، ترجمه یک مقاله حدوداً ۵ صفحه‌ای انجام می‌دهید؟", "بله، لطفاً فایل و مهلت موردنظرتان را ارسال کنید.")
            };

            foreach (var sample in samples)
            {
                var seller = users[sample.Item1];
                var ad = context.Advertisements.FirstOrDefault(a =>
                    a.UserId == seller.Id && a.Title == sample.Item2);
                if (ad == null)
                    continue;

                var conversation = context.Conversations.FirstOrDefault(c =>
                    c.AdvertisementId == ad.Id &&
                    c.SellerId == seller.Id &&
                    c.BuyerId == ownerId);

                if (conversation != null)
                    continue;

                conversation = new Conversation
                {
                    AdvertisementId = ad.Id,
                    SellerId = seller.Id,
                    BuyerId = ownerId,
                    CreatedAt = DateTime.Now.AddHours(-3)
                };
                context.Conversations.Add(conversation);
                context.SaveChanges();

                context.Messages.AddRange(
                    new Message
                    {
                        ConversationId = conversation.Id,
                        SenderId = ownerId,
                        Text = sample.Item3,
                        CreatedAt = DateTime.Now.AddHours(-2),
                        IsRead = true
                    },
                    new Message
                    {
                        ConversationId = conversation.Id,
                        SenderId = seller.Id,
                        Text = sample.Item4,
                        CreatedAt = DateTime.Now.AddHours(-1),
                        IsRead = false
                    });
                context.SaveChanges();
            }
        }

        private sealed record DemoAd(
            string Title, string Description, decimal Price, int CategoryId,
            string SellerEmail, string? ProductCategory, string? ProductCondition,
            string? City, string? DeliveryMethod, string ImageUrl, int DaysAgo,
            string? University = null, string? FieldOfStudy = null,
            string? CourseName = null, string? ProfessorName = null,
            string? Semester = null, string? BookType = null,
            string? CourseUrl = null, string? ServiceCategory = null,
            string? ServiceDuration = null);
    }
}