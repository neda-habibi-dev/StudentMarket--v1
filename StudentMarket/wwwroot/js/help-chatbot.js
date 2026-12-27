(() => {
    const launcher = document.getElementById("helpChatbotLauncher");
    const panel = document.getElementById("helpChatbotPanel");
    const closeButton = document.getElementById("helpChatbotClose");
    const form = document.getElementById("helpChatbotForm");
    const input = document.getElementById("helpChatbotInput");
    const messages = document.getElementById("helpChatbotMessages");
    const suggestions = document.getElementById("helpChatbotSuggestions");

    if (!launcher || !panel || !form || !input || !messages) return;

    const normalize = value => value
        .toLowerCase()
        .replace(/[\u064A\u0649]/g, "ی")
        .replace(/[\u0643]/g, "ک")
        .replace(/[\u200c\s]+/g, " ")
        .trim();

    const answers = [
        {
            words: ["ثبت نام", "عضویت", "حساب کاربری", "ساخت حساب"],
            text: "برای ساخت حساب، از بخش «ثبت نام» اطلاعات خواسته‌شده را وارد کن. بعد از ثبت‌نام می‌توانی از امکانات کاربری استفاده کنی.",
            label: "رفتن به ثبت‌نام", url: "/Account/Register"
        },
        {
            words: ["ورود", "وارد حساب", "لاگین"],
            text: "اگر قبلاً حساب ساخته‌ای، از صفحه ورود با اطلاعات حساب خودت وارد شو.",
            label: "صفحه ورود", url: "/Account/Login"
        },
        {
            words: ["ثبت آگهی", "آگهی جدید", "فروش کالا", "فروش محصول"],
            text: "برای ثبت آگهی، وارد بخش ثبت آگهی شو و نوع آگهی را انتخاب کن؛ سپس مشخصات و تصاویر را تکمیل کن.",
            label: "شروع ثبت آگهی", url: "/Advertisements/SelectType"
        },
        {
            words: ["خرید", "فروشگاه", "محصول", "کالا", "آگهی ها"],
            text: "برای دیدن آگهی‌ها و کالاهای ثبت‌شده، وارد فروشگاه شو. می‌توانی آگهی موردنظرت را باز کنی و جزئیات آن را ببینی.",
            label: "مشاهده فروشگاه", url: "/Advertisements"
        },
        {
            words: ["دوره", "کلاس", "آموزشی", "استاد", "آموزش"],
            text: "برای دیدن دوره‌های آموزشی ثبت‌شده توسط استادان، وارد بخش خدمات و زبانه دوره‌های آموزشی شو.",
            label: "مشاهده دوره‌های آموزشی", url: "/Services?tab=courses"
        },
        {
            words: ["خدمات", "خدمت دانشجویی", "خدمات دانشجویی"],
            text: "برای مشاهده خدمات دانشجویی ارائه‌شده، وارد بخش خدمات شو.",
            label: "مشاهده خدمات", url: "/Services"
        },
        {
            words: ["جزوه", "کتاب", "کتاب درسی"],
            text: "برای پیدا کردن یا ثبت جزوه و کتاب‌های دانشجویی، از بخش جزوه و کتاب استفاده کن.",
            label: "جزوه و کتاب", url: "/Books"
        },
        {
            words: ["چت", "گفتگو", "پیام", "ارتباط با فروشنده"],
            text: "برای گفت‌وگو درباره یک آگهی، صفحه همان آگهی را باز کن و گزینه شروع گفتگو را بزن. گفتگوهای قبلی هم از بخش گفتگوها قابل مشاهده‌اند.",
            label: "ورود برای مشاهده گفتگوها", url: "/Account/Login"
        },
        {
            words: ["دانشگاه", "دانشگاه همکار"],
            text: "فهرست دانشگاه‌های همکار از صفحه مربوط به دانشگاه‌ها قابل مشاهده است.",
            label: "دانشگاه‌های همکار", url: "/Universities"
        },
        {
            words: ["قانون", "قوانین", "شرایط", "راهنما", "چطور"],
            text: "راهنمای استفاده و پرسش‌های متداول سایت می‌توانند کمکت کنند. اگر جواب را پیدا نکردی، از صفحه ارتباط با ما پیام بفرست.",
            label: "پرسش‌های متداول", url: "/Pages/Faq"
        },
        {
            words: ["پشتیبانی", "مشکل", "خطا", "تماس", "ارتباط با ما"],
            text: "برای پیگیری مشکل یا ارسال پیام به تیم دانشجو مارکت، از صفحه ارتباط با ما استفاده کن.",
            label: "ارتباط با ما", url: "/Pages/Contact"
        }
    ];

    function addMessage(text, isUser = false, linkLabel = "", linkUrl = "") {
        const bubble = document.createElement("div");
        bubble.className = "help-chatbot-message" + (isUser ? " is-user" : "");
        bubble.textContent = text;
        if (linkLabel && linkUrl) {
            bubble.appendChild(document.createElement("br"));
            const link = document.createElement("a");
            link.href = linkUrl;
            link.textContent = linkLabel + " ←";
            bubble.appendChild(link);
        }
        messages.appendChild(bubble);
        messages.scrollTop = messages.scrollHeight;
    }

    function reply(question) {
        const q = normalize(question);
        const match = answers.find(item => item.words.some(word => q.includes(normalize(word))));
        if (match) {
            addMessage(match.text, false, match.label, match.url);
        } else {
            addMessage("هنوز پاسخ این سؤال را در راهنمای من ندارم. می‌توانی از پرسش‌های متداول کمک بگیری یا از صفحه ارتباط با ما پیام بفرستی.", false, "راهنمای سایت", "/Pages/Faq");
        }
    }

    function send(text) {
        const value = (text || "").trim();
        if (!value) return;
        addMessage(value, true);
        input.value = "";
        window.setTimeout(() => reply(value), 250);
    }

    function openPanel() {
        panel.classList.add("is-open");
        launcher.setAttribute("aria-expanded", "true");
        input.focus();
    }

    function closePanel() {
        panel.classList.remove("is-open");
        launcher.setAttribute("aria-expanded", "false");
    }

    launcher.addEventListener("click", () => panel.classList.contains("is-open") ? closePanel() : openPanel());
    closeButton?.addEventListener("click", closePanel);
    form.addEventListener("submit", event => {
        event.preventDefault();
        send(input.value);
    });

    suggestions?.addEventListener("click", event => {
        const button = event.target.closest("[data-question]");
        if (button) send(button.dataset.question);
    });

    document.addEventListener("keydown", event => {
        if (event.key === "Escape" && panel.classList.contains("is-open")) closePanel();
    });
})();