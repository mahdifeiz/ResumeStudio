using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace ResumeStudio
{
    /// <summary>یک مورد اطلاعات تماس (عنوان، مقدار و نشانی اینترنتی).</summary>
    public class ContactItem
    {
        public string Label = "";
        public string Value = "";
        public string Url = "";

        /// <summary>متن نمایشی این مورد در فهرست‌ها.</summary>
        public override string ToString()
        {
            if (string.IsNullOrEmpty(Value)) return Label ?? "";
            if (string.IsNullOrEmpty(Label)) return Value;
            return Label + ": " + Value;
        }
    }

    /// <summary>یک دسته از مهارت‌ها همراه با فهرست موارد.</summary>
    public class SkillGroup
    {
        public string Category = "";
        public string Items = "";

        /// <summary>متن نمایشی در فهرست مهارت‌ها.</summary>
        public override string ToString() { return string.IsNullOrEmpty(Category) ? Lang.T("(بدون عنوان)") : Category; }
    }

    /// <summary>یک سابقه شغلی.</summary>
    public class Job
    {
        public string Role = "";
        public string Org = "";
        public string Location = "";
        public string Period = "";
        public string Bullets = "";

        /// <summary>متن نمایشی در فهرست سوابق شغلی.</summary>
        public override string ToString()
        {
            if (string.IsNullOrEmpty(Role)) return string.IsNullOrEmpty(Org) ? Lang.T("(بدون عنوان)") : Org;
            if (string.IsNullOrEmpty(Org)) return Role;
            return Role + " | " + Org;
        }
    }

    /// <summary>یک مورد تحصیلی.</summary>
    public class Edu
    {
        public string Degree = "";
        public string School = "";
        public string Period = "";
        public string Description = "";

        /// <summary>متن نمایشی در فهرست تحصیلات.</summary>
        public override string ToString() { return string.IsNullOrEmpty(Degree) ? (string.IsNullOrEmpty(School) ? Lang.T("(بدون عنوان)") : School) : Degree; }
    }

    /// <summary>یک گواهینامه.</summary>
    public class Cert
    {
        public string Title = "";
        public string Issuer = "";
        public string Date = "";
        public string Description = "";

        /// <summary>متن نمایشی در فهرست گواهینامه‌ها.</summary>
        public override string ToString() { return string.IsNullOrEmpty(Title) ? Lang.T("(بدون عنوان)") : Title; }
    }

    /// <summary>یک زبان و سطح آن.</summary>
    public class LanguageItem
    {
        public string Name = "";
        public string Level = "";

        /// <summary>متن نمایشی در فهرست زبان‌ها.</summary>
        public override string ToString()
        {
            if (string.IsNullOrEmpty(Level)) return Name;
            if (string.IsNullOrEmpty(Name)) return Level;
            return Name + " (" + Level + ")";
        }
    }

    /// <summary>یک تصویر یا ویدیوی گالری.</summary>
    public class MediaItem
    {
        public string Type = "image";   // image | video (نوع رسانه)
        public string Source = "file";  // file | url (منبع: فایل محلی یا نشانی اینترنتی)
        public string Data = "";        // مسیر فایل یا نشانی اینترنتی
        public string Caption = "";     // عنوان و توضیحات
        public bool Embed = false;      // false = کپی در پوشه assets کنار HTML، true = base64 داخل HTML

        /// <summary>متن نمایشی در فهرست رسانه‌ها.</summary>
        public override string ToString()
        {
            // پیشوند نوع رسانه.
            string prefix = Type == "video" ? Lang.T("[ویدیو] ") : Lang.T("[تصویر] ");
            // نام نمایشی: عنوان، و اگر خالی بود نام فایل یا نشانی.
            string name = Caption ?? "";
            if (string.IsNullOrWhiteSpace(name))
            {
                name = Data ?? "";
                int slash = name.LastIndexOfAny(new char[] { '/', '\\' });
                if (slash >= 0) name = name.Substring(slash + 1);
            }
            return prefix + name;
        }
    }

    /// <summary>وضعیت یک بخش رزومه: کلید، عنوان و نمایش در خروجی.</summary>
    public class SectionState
    {
        public string Key = "";
        public string Title = "";
        public bool Visible = true;

        /// <summary>متن نمایشی در فهرست بخش‌ها.</summary>
        public override string ToString() { return Title ?? Key; }
    }

    /// <summary>همه داده‌های یک رزومه: اطلاعات شخصی، بخش‌ها و تنظیمات ظاهری.</summary>
    public class ResumeData
    {
        public string Name = "";
        public string Title = "";
        public string Tagline = "";
        public string Photo = "";
        public bool ShowPhoto = true;
        public string Accent = "#7c5cff";
        // تم پیش‌فرض خروجی HTML: dark یا light.
        public string Theme = "dark";
        public string Footer = "";
        public string Summary = "";

        public List<ContactItem> Contacts = new List<ContactItem>();
        public List<SkillGroup> Skills = new List<SkillGroup>();
        public List<Job> Experience = new List<Job>();
        public List<Edu> Education = new List<Edu>();
        public List<Cert> Certificates = new List<Cert>();
        public List<string> Research = new List<string>();
        public List<LanguageItem> Languages = new List<LanguageItem>();
        public List<MediaItem> Media = new List<MediaItem>();
        public List<SectionState> Sections = new List<SectionState>();
    }

    /// <summary>خواندن، نوشتن و ساخت داده نمونه برای پروژه رزومه.</summary>
    public static class ResumeIO
    {
        /// <summary>عنوان پیش‌فرض هر بخش بر اساس کلید آن (به فارسی، چون بخشی از داده پروژه است).</summary>
        public static string DefaultTitle(string key)
        {
            switch (key)
            {
                case "contact": return "اطلاعات تماس";
                case "summary": return "درباره من";
                case "skills": return "مهارت‌ها";
                case "experience": return "سوابق شغلی";
                case "education": return "تحصیلات";
                case "certificates": return "گواهینامه‌ها";
                case "research": return "پژوهش و مقالات";
                case "languages": return "زبان‌ها";
                case "media": return "رسانه و گالری";
            }
            return null;
        }

        /// <summary>
        /// فهرست بخش‌ها را کامل می‌کند: بخش‌های نامعتبر و تکراری را حذف می‌کند،
        /// عنوان خالی را پیش‌فرض می‌گذارد و بخش‌های جاافتاده را اضافه می‌کند.
        /// </summary>
        public static void EnsureSections(ResumeData d)
        {
            List<SectionState> result = new List<SectionState>();
            // بررسی بخش‌های موجود.
            foreach (SectionState s in d.Sections)
            {
                if (s == null || string.IsNullOrEmpty(s.Key)) continue;
                if (DefaultTitle(s.Key) == null) continue;
                bool dup = false;
                foreach (SectionState r in result) if (r.Key == s.Key) dup = true;
                if (dup) continue;
                if (string.IsNullOrWhiteSpace(s.Title)) s.Title = DefaultTitle(s.Key);
                result.Add(s);
            }
            // ترتیب استاندارد کلیدها و اضافه کردن بخش‌های جاافتاده.
            string[] keys = new string[] { "contact", "summary", "skills", "experience", "education", "certificates", "research", "languages", "media" };
            foreach (string k in keys)
            {
                bool found = false;
                foreach (SectionState r in result) if (r.Key == k) found = true;
                if (!found) result.Add(new SectionState { Key = k, Title = DefaultTitle(k), Visible = true });
            }
            d.Sections = result;
        }

        /// <summary>خواندن پروژه از فایل JSON.</summary>
        public static ResumeData Load(string path)
        {
            string json = File.ReadAllText(path, Encoding.UTF8);
            return FromJson(json);
        }

        /// <summary>ذخیره پروژه در فایل JSON (بدون BOM).</summary>
        public static void Save(string path, ResumeData d)
        {
            EnsureSections(d);
            if (d.Sections.Count > 0 && d.Sections[0].Visible)
            {
                // نمایش بخش «اطلاعات تماس» فقط به نوار تماس در سربرگ مربوط است.
            }
            // ساخت پوشه مقصد اگر وجود ندارد.
            string dir = Path.GetDirectoryName(Path.GetFullPath(path));
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
            File.WriteAllText(path, ToJson(d), new UTF8Encoding(false));
        }

        /// <summary>تبدیل داده‌های رزومه به متن JSON.</summary>
        public static string ToJson(ResumeData d)
        {
            Dictionary<string, object> root = new Dictionary<string, object>();
            // اطلاعات پایه.
            root["name"] = d.Name ?? "";
            root["title"] = d.Title ?? "";
            root["tagline"] = d.Tagline ?? "";
            root["photo"] = d.Photo ?? "";
            root["showPhoto"] = d.ShowPhoto;
            root["accent"] = d.Accent ?? "";
            root["theme"] = d.Theme == "light" ? "light" : "dark";
            root["footer"] = d.Footer ?? "";
            root["summary"] = d.Summary ?? "";

            // اطلاعات تماس.
            List<object> contacts = new List<object>();
            foreach (ContactItem c in d.Contacts)
            {
                Dictionary<string, object> o = new Dictionary<string, object>();
                o["label"] = c.Label ?? "";
                o["value"] = c.Value ?? "";
                o["url"] = c.Url ?? "";
                contacts.Add(o);
            }
            root["contacts"] = contacts;

            // مهارت‌ها.
            List<object> skills = new List<object>();
            foreach (SkillGroup s in d.Skills)
            {
                Dictionary<string, object> o = new Dictionary<string, object>();
                o["category"] = s.Category ?? "";
                o["items"] = s.Items ?? "";
                skills.Add(o);
            }
            root["skills"] = skills;

            // سوابق شغلی.
            List<object> exp = new List<object>();
            foreach (Job j in d.Experience)
            {
                Dictionary<string, object> o = new Dictionary<string, object>();
                o["role"] = j.Role ?? "";
                o["org"] = j.Org ?? "";
                o["location"] = j.Location ?? "";
                o["period"] = j.Period ?? "";
                o["bullets"] = j.Bullets ?? "";
                exp.Add(o);
            }
            root["experience"] = exp;

            // تحصیلات.
            List<object> edu = new List<object>();
            foreach (Edu e in d.Education)
            {
                Dictionary<string, object> o = new Dictionary<string, object>();
                o["degree"] = e.Degree ?? "";
                o["school"] = e.School ?? "";
                o["period"] = e.Period ?? "";
                o["description"] = e.Description ?? "";
                edu.Add(o);
            }
            root["education"] = edu;

            // گواهینامه‌ها.
            List<object> certs = new List<object>();
            foreach (Cert c in d.Certificates)
            {
                Dictionary<string, object> o = new Dictionary<string, object>();
                o["title"] = c.Title ?? "";
                o["issuer"] = c.Issuer ?? "";
                o["date"] = c.Date ?? "";
                o["description"] = c.Description ?? "";
                certs.Add(o);
            }
            root["certificates"] = certs;

            // پژوهش‌ها و مقالات.
            List<object> research = new List<object>();
            foreach (string r in d.Research) research.Add(r ?? "");
            root["research"] = research;

            // زبان‌ها.
            List<object> langs = new List<object>();
            foreach (LanguageItem l in d.Languages)
            {
                Dictionary<string, object> o = new Dictionary<string, object>();
                o["name"] = l.Name ?? "";
                o["level"] = l.Level ?? "";
                langs.Add(o);
            }
            root["languages"] = langs;

            // رسانه‌ها.
            List<object> media = new List<object>();
            foreach (MediaItem m in d.Media)
            {
                Dictionary<string, object> o = new Dictionary<string, object>();
                o["type"] = m.Type ?? "image";
                o["source"] = m.Source ?? "file";
                o["data"] = m.Data ?? "";
                o["caption"] = m.Caption ?? "";
                o["embed"] = m.Embed;
                media.Add(o);
            }
            root["media"] = media;

            // بخش‌ها.
            List<object> sections = new List<object>();
            foreach (SectionState s in d.Sections)
            {
                Dictionary<string, object> o = new Dictionary<string, object>();
                o["key"] = s.Key ?? "";
                o["title"] = s.Title ?? "";
                o["visible"] = s.Visible;
                sections.Add(o);
            }
            root["sections"] = sections;

            return Json.Serialize(root);
        }

        /// <summary>تبدیل متن JSON به داده‌های رزومه.</summary>
        public static ResumeData FromJson(string json)
        {
            Dictionary<string, object> root = Json.Parse(json) as Dictionary<string, object>;
            if (root == null) throw new FormatException("ساختار فایل پروژه معتبر نیست.");

            ResumeData d = new ResumeData();
            // اطلاعات پایه.
            d.Name = S(root, "name");
            d.Title = S(root, "title");
            d.Tagline = S(root, "tagline");
            d.Photo = S(root, "photo");
            d.ShowPhoto = B(root, "showPhoto", true);
            d.Accent = S(root, "accent", "#7c5cff");
            d.Theme = S(root, "theme") == "light" ? "light" : "dark";
            d.Footer = S(root, "footer");
            d.Summary = S(root, "summary");

            // اطلاعات تماس.
            foreach (Dictionary<string, object> o in Arr(root, "contacts"))
                d.Contacts.Add(new ContactItem { Label = S(o, "label"), Value = S(o, "value"), Url = S(o, "url") });

            // مهارت‌ها.
            foreach (Dictionary<string, object> o in Arr(root, "skills"))
                d.Skills.Add(new SkillGroup { Category = S(o, "category"), Items = S(o, "items") });

            // سوابق شغلی.
            foreach (Dictionary<string, object> o in Arr(root, "experience"))
                d.Experience.Add(new Job { Role = S(o, "role"), Org = S(o, "org"), Location = S(o, "location"), Period = S(o, "period"), Bullets = S(o, "bullets") });

            // تحصیلات.
            foreach (Dictionary<string, object> o in Arr(root, "education"))
                d.Education.Add(new Edu { Degree = S(o, "degree"), School = S(o, "school"), Period = S(o, "period"), Description = S(o, "description") });

            // گواهینامه‌ها.
            foreach (Dictionary<string, object> o in Arr(root, "certificates"))
                d.Certificates.Add(new Cert { Title = S(o, "title"), Issuer = S(o, "issuer"), Date = S(o, "date"), Description = S(o, "description") });

            // پژوهش‌ها و مقالات.
            d.Research.AddRange(StrArr(root, "research"));

            // زبان‌ها.
            foreach (Dictionary<string, object> o in Arr(root, "languages"))
                d.Languages.Add(new LanguageItem { Name = S(o, "name"), Level = S(o, "level") });

            // رسانه‌ها.
            foreach (Dictionary<string, object> o in Arr(root, "media"))
            {
                MediaItem m = new MediaItem();
                m.Type = S(o, "type", "image") == "video" ? "video" : "image";
                m.Source = S(o, "source", "file") == "url" ? "url" : "file";
                m.Data = S(o, "data");
                m.Caption = S(o, "caption");
                m.Embed = B(o, "embed", false);
                d.Media.Add(m);
            }

            // بخش‌ها.
            foreach (Dictionary<string, object> o in Arr(root, "sections"))
                d.Sections.Add(new SectionState { Key = S(o, "key"), Title = S(o, "title"), Visible = B(o, "visible", true) });

            EnsureSections(d);
            return d;
        }

        // ---------------- توابع کمکی ----------------

        /// <summary>خواندن یک مقدار رشته‌ای از دیکشنری.</summary>
        static string S(Dictionary<string, object> o, string key, string def = "")
        {
            object v;
            if (o != null && o.TryGetValue(key, out v) && v != null)
            {
                string s = v as string;
                if (s != null) return s;
                return Convert.ToString(v, CultureInfo.InvariantCulture);
            }
            return def;
        }

        /// <summary>خواندن یک مقدار بولی از دیکشنری.</summary>
        static bool B(Dictionary<string, object> o, string key, bool def)
        {
            object v;
            if (o != null && o.TryGetValue(key, out v) && v is bool) return (bool)v;
            return def;
        }

        /// <summary>خواندن یک آرایه از شیءها (مثل فهرست اطلاعات تماس یا سوابق شغلی).</summary>
        static List<Dictionary<string, object>> Arr(Dictionary<string, object> o, string key)
        {
            List<Dictionary<string, object>> res = new List<Dictionary<string, object>>();
            object v;
            if (o != null && o.TryGetValue(key, out v))
            {
                List<object> l = v as List<object>;
                if (l != null)
                {
                    foreach (object it in l)
                    {
                        Dictionary<string, object> dd = it as Dictionary<string, object>;
                        if (dd != null) res.Add(dd);
                    }
                }
            }
            return res;
        }

        /// <summary>خواندن یک آرایه از رشته‌ها (مثل فهرست پژوهش‌ها).</summary>
        static List<string> StrArr(Dictionary<string, object> o, string key)
        {
            List<string> res = new List<string>();
            object v;
            if (o != null && o.TryGetValue(key, out v))
            {
                List<object> l = v as List<object>;
                if (l != null)
                {
                    foreach (object it in l)
                    {
                        if (it == null) continue;
                        string s = it as string;
                        res.Add(s != null ? s : Convert.ToString(it, CultureInfo.InvariantCulture));
                    }
                }
            }
            return res;
        }

        // ---------------- داده نمونه ----------------

        /// <summary>ساخت یک رزومه نمونه کامل برای شروع کار.</summary>
        public static ResumeData CreateSample()
        {
            ResumeData d = new ResumeData();
            // اطلاعات پایه.
            d.Name = "مهسا کریمی";
            d.Title = "توسعه‌دهنده نرم‌افزار";
            d.Tagline = "ساخت وب‌اپلیکیشن‌های سریع و تمیز با C# و .NET";
            d.Accent = "#6c8cff";
            d.Footer = "این رزومه با استودیو رزومه ساخته شده است.";

            // اطلاعات تماس نمونه.
            d.Contacts.Add(new ContactItem { Label = "شماره تماس", Value = "۰۹۱۲ ۰۰۰ ۰۰۰۰", Url = "tel:+989120000000" });
            d.Contacts.Add(new ContactItem { Label = "ایمیل", Value = "mahsa@example.com", Url = "mailto:mahsa@example.com" });
            d.Contacts.Add(new ContactItem { Label = "شهر", Value = "تهران" });
            d.Contacts.Add(new ContactItem { Label = "لینکدین", Value = "linkedin.com/in/mahsa-karimi", Url = "https://linkedin.com/in/mahsa-karimi" });
            d.Contacts.Add(new ContactItem { Label = "گیت‌هاب", Value = "github.com/mahsakarimi", Url = "https://github.com/mahsakarimi" });

            // متن درباره من.
            d.Summary = "توسعه‌دهنده نرم‌افزار با ۴ سال تجربه در طراحی و توسعه وب‌اپلیکیشن‌های سازمانی با C# و ASP.NET Core. علاقه‌مند به کد تمیز، تست خودکار و تجربه کاربری خوب. تجربه کار تیمی در پروژه‌های چابک و ارتباط مؤثر با تیم محصول.";

            // مهارت‌ها.
            d.Skills.Add(new SkillGroup { Category = "زبان‌ها و چارچوب‌ها", Items = "C#، .NET 8، ASP.NET Core، Entity Framework Core، JavaScript، TypeScript" });
            d.Skills.Add(new SkillGroup { Category = "پایگاه داده", Items = "SQL Server، PostgreSQL، Redis" });
            d.Skills.Add(new SkillGroup { Category = "ابزارها", Items = "Git، Docker، Azure DevOps، REST API، xUnit" });
            d.Skills.Add(new SkillGroup { Category = "مهارت‌های نرم", Items = "کار تیمی، حل مسئله، مستندسازی" });

            // سوابق شغلی نمونه.
            Job j1 = new Job();
            j1.Role = "توسعه‌دهنده ارشد نرم‌افزار";
            j1.Org = "شرکت داده‌پردازان آریا";
            j1.Location = "تهران";
            j1.Period = "۱۴۰۲ تا اکنون";
            j1.Bullets = "طراحی و پیاده‌سازی سرویس‌های وب REST با ASP.NET Core برای بیش از ۵۰ هزار کاربر روزانه\nبازنویسی ماژول گزارش‌گیری و کاهش زمان تولید گزارش از ۴۰ ثانیه به ۶ ثانیه\nراه‌اندازی تست‌های خودکار و کاهش خطاهای نسخه جدید تا ۳۵ درصد\nمنتورینگ دو توسعه‌دهنده جوان و بازبینی کد تیم";
            d.Experience.Add(j1);

            Job j2 = new Job();
            j2.Role = "توسعه‌دهنده نرم‌افزار";
            j2.Org = "استارتاپ فناوران پارس";
            j2.Location = "تهران";
            j2.Period = "۱۴۰۰ تا ۱۴۰۲";
            j2.Bullets = "توسعه پنل مدیریت فروشگاه اینترنتی با ASP.NET MVC و SQL Server\nپیاده‌سازی درگاه پرداخت و سیستم ارسال خودکار پیامک\nهمکاری با تیم طراحی برای بهبود سرعت بارگذاری صفحات";
            d.Experience.Add(j2);

            // تحصیلات نمونه.
            d.Education.Add(new Edu { Degree = "کارشناسی مهندسی نرم‌افزار", School = "دانشگاه تهران", Period = "۱۳۹۶ تا ۱۴۰۰", Description = "پروژه پایانی: سامانه مدیریت وظایف تیمی با ASP.NET Core" });

            // گواهینامه‌های نمونه.
            d.Certificates.Add(new Cert { Title = "برنامه‌نویسی پیشرفته C#", Issuer = "مکتب‌خونه", Date = "۱۴۰۳", Description = "" });
            d.Certificates.Add(new Cert { Title = "دوره Docker و کانتینرسازی", Issuer = "فرادرس", Date = "۱۴۰۲", Description = "" });
            d.Certificates.Add(new Cert { Title = "مدیریت پروژه چابک (Scrum)", Issuer = "LinkedIn Learning", Date = "۱۴۰۲", Description = "" });

            // پژوهش نمونه.
            d.Research.Add("مقاله: بهینه‌سازی پرس‌وجوهای پایگاه داده در سامانه‌های گزارش‌گیری، کنفرانس ملی فناوری اطلاعات، ۱۴۰۳");

            // زبان‌ها.
            d.Languages.Add(new LanguageItem { Name = "انگلیسی", Level = "پیشرفته" });
            d.Languages.Add(new LanguageItem { Name = "آلمانی", Level = "مقدماتی" });

            EnsureSections(d);
            return d;
        }
    }
}
