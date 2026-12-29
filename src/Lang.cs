using System;
using System.Collections.Generic;
using System.Globalization;

namespace ResumeStudio
{
    /// <summary>
    /// مدیریت دو زبانه بودن برنامه (فارسی و انگلیسی).
    /// متن‌های رابط کاربری با متن فارسی به عنوان کلید نگهداری می‌شوند و
    /// در حالت انگلیسی به متن معادل انگلیسی ترجمه می‌شوند.
    /// </summary>
    public static class Lang
    {
        /// <summary>زبان فعلی برنامه: true یعنی فارسی، false یعنی انگلیسی.</summary>
        public static bool IsFa = true;

        /// <summary>جدول ترجمه: کلید فارسی به متن انگلیسی.</summary>
        private static readonly Dictionary<string, string> FaToEn = new Dictionary<string, string>
        {
            // ---- عنوان برنامه و نوار ابزار بالا ----
            { "استودیو رزومه", "ResumeStudio" },
            { "🌱 داده نمونه", "🌱 Sample data" },
            { "📂 باز کردن پروژه", "📂 Open project" },
            { "💾 ذخیره پروژه", "💾 Save project" },
            { "🌐 خروجی HTML", "🌐 Export HTML" },
            { "👁 پیش‌نمایش", "👁 Preview" },

            // ---- پنل بخش‌ها ----
            { "بخش‌ها (تیک = نمایش در خروجی)", "Sections (tick = show in output)" },
            { "ترتیب خروجی = ترتیب همین فهرست. بخش «اطلاعات تماس» فقط نوار تماس را در سربرگ نشان می‌دهد.", "Output order = order of this list. The «Contact info» section only adds the contact bar to the header." },
            { "▲ بالا", "▲ Up" },
            { "▼ پایین", "▼ Down" },
            { "عنوان:", "Title:" },

            // ---- عنوان تب‌ها ----
            { "اطلاعات پایه", "Basic info" },
            { "خلاصه", "Summary" },
            { "مهارت‌ها", "Skills" },
            { "سوابق شغلی", "Experience" },
            { "تحصیلات", "Education" },
            { "گواهینامه‌ها", "Certificates" },
            { "پژوهش و مقالات", "Research & papers" },
            { "زبان‌ها", "Languages" },
            { "رسانه (عکس و ویدیو)", "Media (images & video)" },
            { "ظاهر و پانویس", "Appearance & footer" },

            // ---- تب اطلاعات پایه ----
            { "نمایش عکس در خروجی", "Show photo in output" },
            { "انتخاب عکس...", "Choose photo..." },
            { "حذف عکس", "Remove photo" },
            { "افزودن مورد", "Add item" },
            { "حذف مورد", "Delete item" },
            { "نام و نام خانوادگی:", "Full name:" },
            { "عنوان شغلی:", "Job title:" },
            { "توضیح کوتاه زیر عنوان:", "Short tagline under the title:" },
            { "عکس پروفایل:", "Profile photo:" },
            { "اطلاعات تماس:", "Contact info:" },
            { "عنوان (مثلاً ایمیل):", "Label (e.g. Email):" },
            { "مقدار:", "Value:" },
            { "نشانی اینترنتی (اختیاری):", "Web address (optional):" },
            { "اگر نشانی خالی باشد و مقدار ایمیل باشد، پیوند ایمیل ساخته می‌شود.", "If the address is empty and the value is an email, an email link is made." },

            // ---- تب خلاصه ----
            { "متن «درباره من»:", "«About me» text:" },

            // ---- دکمه‌های عمومی فهرست‌ها ----
            { "افزودن", "Add" },
            { "حذف", "Delete" },

            // ---- تب مهارت‌ها ----
            { "دسته‌بندی:", "Category:" },
            { "موارد (با ویرگول جدا کنید):", "Items (separate with commas):" },
            { "مثال: C#، .NET، SQL Server", "Example: C#, .NET, SQL Server" },

            // ---- تب سوابق شغلی ----
            { "سازمان / شرکت:", "Organization / company:" },
            { "محل:", "Location:" },
            { "بازه زمانی:", "Period:" },
            { "وظایف و دستاوردها (هر مورد یک خط):", "Tasks and achievements (one per line):" },
            { "هر خط در خروجی به یک مورد فهرست تبدیل می‌شود.", "Each line becomes one list item in the output." },

            // ---- تب تحصیلات ----
            { "مدرک و رشته:", "Degree & field:" },
            { "موسسه / دانشگاه:", "Institution / university:" },
            { "توضیح (اختیاری):", "Description (optional):" },

            // ---- تب گواهینامه‌ها ----
            { "عنوان گواهینامه:", "Certificate title:" },
            { "صادرکننده:", "Issuer:" },
            { "تاریخ:", "Date:" },

            // ---- تب پژوهش و مقالات ----
            { "هر مقاله یا پژوهش در یک خط:", "One paper or research item per line:" },

            // ---- تب زبان‌ها ----
            { "زبان:", "Language:" },
            { "سطح:", "Level:" },
            { "مثال: انگلیسی — پیشرفته", "Example: English — Advanced" },

            // ---- تب رسانه ----
            { "تصویر", "Image" },
            { "ویدیو", "Video" },
            { "انتخاب فایل...", "Choose file..." },
            { "افزودن تصویر...", "Add image..." },
            { "افزودن ویدیو...", "Add video..." },
            { "جاسازی فایل داخل HTML (base64)", "Embed file inside HTML (base64)" },
            { "نوع:", "Type:" },
            { "فایل یا نشانی اینترنتی:", "File or web address:" },
            { "عنوان و توضیحات:", "Caption and description:" },
            { "جاسازی:", "Embed:" },
            { "پیش‌فرض: تصویر کنار HTML در پوشه assets کپی می‌شود؛ HTML و پوشه assets را با هم آپلود کنید.", "Default: each image is copied to the assets folder beside the HTML; upload the HTML and the assets folder together." },
            { "برای ویدیوی اینترنتی، نشانی مستقیم فایل (mp4 یا webm) را وارد کنید.", "For an online video, enter the direct file address (mp4 or webm)." },

            // ---- تب ظاهر و پانویس ----
            { "انتخاب رنگ...", "Choose color..." },
            { "رنگ اصلی (کد رنگ):", "Accent color (hex code):" },
            { "نمونه: #7c5cff یا #14b8a6 — در خروجی HTML استفاده می‌شود.", "Example: #7c5cff or #14b8a6 — used in the HTML output." },
            { "تم صفحه:", "Page theme:" },
            { "تیره", "Dark" },
            { "روشن", "Light" },
            { "تم پیش‌فرض خروجی HTML؛ بازدیدکننده می‌تواند با دکمه تم در صفحه آن را عوض کند.", "Default theme of the HTML output; visitors can change it with the theme button on the page." },
            { "متن پانویس:", "Footer text:" },
            { "زیر بخش‌ها و بالای خط پایانی نمایش داده می‌شود.", "Shown below the sections and above the bottom line." },

            // ---- متن‌های خروجی HTML ----
            { "رزومه", "Resume" },
            { "ر", "R" },
            { "اطلاعات تماس", "Contact info" },
            { "درباره من", "About me" },
            { "رسانه و گالری", "Media & gallery" },
            { "\u2709\uFE0F تماس با من", "\u2709\uFE0F Contact me" },
            { "\uD83C\uDF19 تم تیره", "\uD83C\uDF19 Dark" },
            { "\u2600\uFE0F تم روشن", "\u2600\uFE0F Light" },
            { "\uD83D\uDCF1 کیوآرکد", "\uD83D\uDCF1 QR code" },
            { "\uD83D\uDDA8\uFE0F چاپ / PDF", "\uD83D\uDDA8\uFE0F Print / PDF" },
            { "نمایش کیوآرکد صفحه", "Show page QR code" },
            { "تغییر تم روشن و تیره", "Toggle light and dark theme" },
            { "برای بزرگنمایی کلیک کنید", "Click to zoom" },
            { "نمایش تصویر", "Image viewer" },
            { "بستن", "Close" },
            { "کیوآرکد این صفحه", "QR code of this page" },
            { "این کیوآرکد را با دوربین گوشی اسکن کنید تا همین صفحه باز شود.", "Scan this QR code with your phone camera to open this page." },
            { "ساخت کیوآرکد ممکن نشد.", "Could not create the QR code." },
            { "فایل عکس پروفایل پیدا نشد: ", "Profile photo file not found: " },
            { "خطا در کپی عکس پروفایل: ", "Error copying the profile photo: " },
            { "فایل رسانه پیدا نشد: ", "Media file not found: " },
            { "خطا در خواندن ", "Error reading " },
            { "خطا در کپی ", "Error copying " },

            // ---- متن‌های فهرست‌ها در مدل داده ----
            { "(بدون عنوان)", "(untitled)" },
            { "[تصویر] ", "[image] " },
            { "[ویدیو] ", "[video] " },

            // ---- پیام‌ها و وضعیت‌ها ----
            { "خطا در باز کردن فایل: {0}", "Error opening file: {0}" },
            { "آماده — داده نمونه بارگذاری شد. با دکمه‌های بالا خروجی بگیرید.", "Ready — sample data loaded. Use the buttons above to export." },
            { "عکس پروفایل حذف شد.", "Profile photo removed." },
            { "زبان برنامه تغییر کرد.", "App language changed." },

            // ---- مقادیر پیش‌فرض آیتم‌های جدید ----
            { "عنوان", "Label" },
            { "مقدار", "Value" },
            { "دسته جدید", "New category" },
            { "عنوان شغلی جدید", "New job title" },
            { "مدرک جدید", "New degree" },
            { "گواهینامه جدید", "New certificate" },
            { "زبان جدید", "New language" },

            // ---- کادرهای انتخاب فایل و پیام‌ها ----
            { "انتخاب عکس پروفایل", "Choose profile photo" },
            { "فایل تصویر|*.jpg;*.jpeg;*.png;*.gif;*.webp;*.bmp", "Image file|*.jpg;*.jpeg;*.png;*.gif;*.webp;*.bmp" },
            { "عکس پروفایل انتخاب شد.", "Profile photo selected." },
            { "انتخاب ویدیو", "Choose video" },
            { "انتخاب تصویر", "Choose image" },
            { "فایل ویدیو|*.mp4;*.webm;*.ogg;*.ogv;*.mov;*.m4v|همه فایل‌ها|*.*", "Video file|*.mp4;*.webm;*.ogg;*.ogv;*.mov;*.m4v|All files|*.*" },
            { "فایل تصویر|*.jpg;*.jpeg;*.png;*.gif;*.webp;*.bmp|همه فایل‌ها|*.*", "Image file|*.jpg;*.jpeg;*.png;*.gif;*.webp;*.bmp|All files|*.*" },
            { "ویدیو اضافه شد؛ در خروجی کنار HTML کپی می‌شود.", "Video added; it is copied beside the HTML in the output." },
            { "تصویر اضافه شد؛ در خروجی کنار HTML کپی می‌شود.", "Image added; it is copied beside the HTML in the output." },
            { "انتخاب فایل رسانه", "Choose media file" },
            { "فایل‌های رسانه|*.jpg;*.jpeg;*.png;*.gif;*.webp;*.bmp;*.mp4;*.webm;*.ogg;*.ogv;*.mov;*.m4v|همه فایل‌ها|*.*", "Media files|*.jpg;*.jpeg;*.png;*.gif;*.webp;*.bmp;*.mp4;*.webm;*.ogg;*.ogv;*.mov;*.m4v|All files|*.*" },
            { "داده‌های فعلی با نمونه جایگزین شود؟", "Replace the current data with the sample?" },
            { "داده نمونه بارگذاری شد.", "Sample data loaded." },
            { "باز کردن پروژه رزومه", "Open resume project" },
            { "پروژه رزومه (*.resume.json)|*.resume.json|فایل JSON (*.json)|*.json|همه فایل‌ها|*.*", "Resume project (*.resume.json)|*.resume.json|JSON file (*.json)|*.json|All files|*.*" },
            { "خواندن فایل ممکن نشد:\n", "Could not read the file:\n" },
            { "خطا در باز کردن فایل.", "Error opening file." },
            { "فایل باز شد: {0}", "File opened: {0}" },
            { "ذخیره پروژه رزومه", "Save resume project" },
            { "پروژه رزومه (*.resume.json)|*.resume.json|فایل JSON (*.json)|*.json", "Resume project (*.resume.json)|*.resume.json|JSON file (*.json)|*.json" },
            { "ذخیره فایل ممکن نشد:\n", "Could not save the file:\n" },
            { "پروژه ذخیره شد: {0}", "Project saved: {0}" },
            { "خطا در ذخیره فایل.", "Error saving file." },
            { "خروجی HTML", "Export HTML" },
            { "صفحه HTML (*.html)|*.html", "HTML page (*.html)|*.html" },
            { "فایل HTML ساخته شد:\n{0}", "HTML file created:\n{0}" },
            { "هشدارها:\n• ", "Warnings:\n• " },
            { "خروجی HTML ساخته شد: {0}", "HTML exported: {0}" },
            { "ساخت خروجی ممکن نشد:\n", "Could not create the output:\n" },
            { "خطا در ساخت خروجی.", "Error creating output." },
            { "پیش‌نمایش باز شد (با هشدار).", "Preview opened (with warnings)." },
            { "پیش‌نمایش در مرورگر باز شد.", "Preview opened in the browser." },
            { "باز کردن پیش‌نمایش ممکن نشد:\n", "Could not open the preview:\n" }
        };

        /// <summary>جدول ترجمه معکوس: متن انگلیسی به متن فارسی.</summary>
        private static readonly Dictionary<string, string> EnToFa = new Dictionary<string, string>();

        /// <summary>سازنده ایستا: جدول معکوس را از روی جدول اصلی می‌سازد.</summary>
        static Lang()
        {
            foreach (KeyValuePair<string, string> kv in FaToEn)
                EnToFa[kv.Value] = kv.Key;
        }

        /// <summary>متن فارسی داده‌شده را بر اساس زبان فعلی برمی‌گرداند (انگلیسی اگر زبان انگلیسی باشد).</summary>
        public static string T(string fa)
        {
            if (IsFa || fa == null) return fa;
            string en;
            return FaToEn.TryGetValue(fa, out en) ? en : fa;
        }

        /// <summary>مثل T ولی قالب‌بندی {0} و {1} و ... را هم انجام می‌دهد.</summary>
        public static string F(string fa, params object[] args)
        {
            return string.Format(CultureInfo.InvariantCulture, T(fa), args);
        }

        /// <summary>متن فارسی را به انگلیسی برمی‌گرداند؛ اگر ترجمه نبود همان متن را می‌دهد.</summary>
        public static string ToEn(string fa)
        {
            if (string.IsNullOrEmpty(fa)) return fa;
            string en;
            return FaToEn.TryGetValue(fa, out en) ? en : fa;
        }

        /// <summary>متن انگلیسی را به فارسی برمی‌گرداند؛ اگر پیدا نشد همان متن را می‌دهد.</summary>
        public static string ToFa(string en)
        {
            if (string.IsNullOrEmpty(en)) return en;
            string fa;
            return EnToFa.TryGetValue(en, out fa) ? fa : en;
        }
    }
}
