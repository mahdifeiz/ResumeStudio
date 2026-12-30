// ------------------------------------------------------------------
// سازنده خروجی HTML رزومه: HTML، CSS و JavaScript را به صورت یک فایل مستقل می‌سازد.
// ------------------------------------------------------------------
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace ResumeStudio
{
    /// <summary>ساخت فایل HTML مستقل و راست‌به‌چپ رزومه از روی داده‌های ResumeData.</summary>
    public static class HtmlGenerator
    {
        /// <summary>آیکون هر بخش بر اساس کلید آن.</summary>
        static readonly Dictionary<string, string> Icons = new Dictionary<string, string>
        {
            { "contact", "\u2709\uFE0F" },
            { "summary", "\uD83D\uDC64" },
            { "skills", "\uD83D\uDEE0\uFE0F" },
            { "experience", "\uD83D\uDCBC" },
            { "education", "\uD83C\uDF93" },
            { "certificates", "\uD83D\uDCDC" },
            { "research", "\uD83D\uDCDD" },
            { "languages", "\uD83C\uDF10" },
            { "media", "\uD83D\uDDBC\uFE0F" }
        };

        /// <summary>ساخت خروجی HTML در مسیر داده‌شده. فهرست هشدارها را برمی‌گرداند.</summary>
        public static List<string> Generate(ResumeData d, string outputPath)
        {
            List<string> warnings = new List<string>();
            string full = Path.GetFullPath(outputPath);
            string outDir = Path.GetDirectoryName(full);
            if (!string.IsNullOrEmpty(outDir) && !Directory.Exists(outDir)) Directory.CreateDirectory(outDir);

            string accent = NormalizeAccent(d.Accent);
            string name = string.IsNullOrWhiteSpace(d.Name) ? Lang.T("رزومه") : d.Name.Trim();
            string title = d.Title ?? "";
            string tagline = d.Tagline ?? "";

            List<SectionState> visible = new List<SectionState>();
            foreach (SectionState s in d.Sections) if (s.Visible) visible.Add(s);

            bool showContact = false;
            foreach (SectionState s in visible) if (s.Key == "contact") showContact = true;

            // اول بدنه بخش‌ها ساخته می‌شود تا نوار ناوبری فقط بخش‌های دارای محتوا را نشان دهد.
            List<SectionState> rendered = new List<SectionState>();
            Dictionary<string, string> bodies = new Dictionary<string, string>();
            foreach (SectionState s in visible)
            {
                if (s.Key == "contact") continue;
                string body = RenderSection(s.Key, d, outDir, warnings);
                if (!string.IsNullOrEmpty(body))
                {
                    rendered.Add(s);
                    bodies[s.Key] = body;
                }
            }

            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE html>\n<html lang=\"").Append(Lang.IsFa ? "fa" : "en").Append("\" dir=\"").Append(Lang.IsFa ? "rtl" : "ltr").Append("\">\n<head>\n");
            sb.Append("<meta charset=\"utf-8\" />\n");
            sb.Append("<meta name=\"viewport\" content=\"width=device-width, initial-scale=1\" />\n");
            // تم پیش‌فرض از تنظیم «تم صفحه» در پروژه می‌آید؛ انتخاب ذخیره‌شده بازدیدکننده فقط اگر با همان پیش‌فرض ذخیره شده باشد اولویت دارد.
            bool lightTheme = (d.Theme ?? "") == "light";
            string themeDefault = lightTheme ? "light" : "dark";
            // انتخاب بازدیدکننده همراه پیش‌فرض ذخیره می‌شود تا اگر پیش‌فرض خروجی جدید عوض شد،
            // انتخاب قدیمی مرورگر جلوی اعمال پیش‌فرض جدید را نگیرد.
            sb.Append("<script>try{var __rd='").Append(themeDefault).Append("';var __rk='resume-theme';var __rs=localStorage.getItem(__rk);var __rd0=localStorage.getItem('resume-theme-default');if((__rs==='light'||__rs==='dark')&&__rd0===__rd){if(__rs==='light')document.documentElement.setAttribute('data-theme','light');}else{if(__rd==='light')document.documentElement.setAttribute('data-theme','light');}window.__resumeThemeKey=__rk;window.__resumeThemeDefault=__rd;}catch(e){}</script>\n");
            sb.Append("<title>").Append(E(name + (title.Length > 0 ? " | " + title : ""))).Append("</title>\n");
            sb.Append("<link rel=\"preconnect\" href=\"https://fonts.googleapis.com\" />\n");
            sb.Append("<link rel=\"preconnect\" href=\"https://fonts.gstatic.com\" crossorigin />\n");
            sb.Append("<link href=\"https://fonts.googleapis.com/css2?family=Vazirmatn:wght@300;400;500;600;700;800&display=swap\" rel=\"stylesheet\" />\n");
            sb.Append("<style>\n");
            sb.Append(Css.Replace("__ACCENT__", accent));
            sb.Append("</style>\n</head>\n<body>\n");
            sb.Append("<canvas id=\"stars\" aria-hidden=\"true\"></canvas>\n");
            sb.Append("<div class=\"glow a\" aria-hidden=\"true\"></div>\n<div class=\"glow b\" aria-hidden=\"true\"></div>\n<div class=\"bg-grid\" aria-hidden=\"true\"></div>\n");

            // ---- نوار ناوبری بالا (تماس، بخش‌ها، کیوآرکد، تم، چاپ) ----
            sb.Append("<nav class=\"topnav\"><div class=\"inner\"><div class=\"nav-links\">\n");
            if (showContact) sb.Append("<a class=\"chip\" href=\"#sec-contact\">").Append(Lang.T("\u2709\uFE0F تماس با من")).Append("</a>\n");
            foreach (SectionState s in rendered)
            {
                string icon = IconOf(s.Key);
                sb.Append("<a class=\"chip\" href=\"#sec-").Append(s.Key).Append("\">").Append(icon).Append(" ").Append(E(Lang.T(s.Title))).Append("</a>\n");
            }
            string themeBtn = lightTheme ? Lang.T("\uD83C\uDF19 تم تیره") : Lang.T("\u2600\uFE0F تم روشن");
            sb.Append("</div><button id=\"qr-btn\" class=\"btn ghost qr-only\" type=\"button\" aria-label=\"").Append(E(Lang.T("نمایش کیوآرکد صفحه"))).Append("\">").Append(Lang.T("\uD83D\uDCF1 کیوآرکد")).Append("</button><button id=\"theme-btn\" class=\"btn ghost\" type=\"button\" aria-label=\"").Append(E(Lang.T("تغییر تم روشن و تیره"))).Append("\">").Append(E(themeBtn)).Append("</button><button class=\"btn\" type=\"button\" onclick=\"window.print()\">").Append(Lang.T("\uD83D\uDDA8\uFE0F چاپ / PDF")).Append("</button></div></nav>\n");

            sb.Append("<main class=\"wrap\">\n");

            // ---- سربرگ رزومه: عکس یا حروف اول، نام، عنوان، توضیح کوتاه و اطلاعات تماس ----
            sb.Append("<header id=\"sec-contact\" class=\"hero card\">\n");
            if (d.ShowPhoto)
            {
                string photo = PhotoUrl(d.Photo, outDir, warnings);
                if (photo != null)
                    sb.Append("<div class=\"avatar\"><img class=\"zoomable\" src=\"").Append(E(photo)).Append("\" alt=\"").Append(E(name)).Append("\" title=\"").Append(E(Lang.T("برای بزرگنمایی کلیک کنید"))).Append("\" /></div>\n");
                else
                {
                    string initial = name.Length > 0 ? name.Substring(0, 1) : Lang.T("ر");
                    sb.Append("<div class=\"avatar initials\"><span>").Append(E(initial)).Append("</span></div>\n");
                }
            }
            sb.Append("<h1>").Append(E(name)).Append("</h1>\n");
            if (title.Length > 0) sb.Append("<div class=\"role\">").Append(E(title)).Append("</div>\n");
            if (tagline.Length > 0) sb.Append("<p class=\"tagline\">").Append(E(tagline)).Append("</p>\n");
            if (showContact && d.Contacts.Count > 0)
            {
                sb.Append("<div class=\"contacts\">\n");
                foreach (ContactItem c in d.Contacts)
                {
                    if (c == null) continue;
                    string label = (c.Label ?? "").Trim();
                    string value = (c.Value ?? "").Trim();
                    string url = (c.Url ?? "").Trim();
                    if (value.Length == 0 && url.Length == 0) continue;
                    if (value.Length == 0) value = url;
                    if (url.Length == 0 && value.IndexOf('@') > 0 && value.IndexOf(' ') < 0)
                        url = "mailto:" + value;
                    if (url.Length > 0)
                    {
                        sb.Append("<a class=\"contact\" href=\"").Append(E(url)).Append("\"");
                        if (IsExternal(url)) sb.Append(" target=\"_blank\" rel=\"noopener\"");
                        sb.Append(">");
                    }
                    else sb.Append("<span class=\"contact\">");
                    if (label.Length > 0) sb.Append("<b>").Append(E(label)).Append(":</b> ");
                    sb.Append(E(value));
                    sb.Append(url.Length > 0 ? "</a>\n" : "</span>\n");
                }
                sb.Append("</div>\n");
            }
            sb.Append("</header>\n");

            // ---- بخش‌های اصلی رزومه با ترتیب انتخاب‌شده ----
            foreach (SectionState s in rendered)
            {
                sb.Append("<section class=\"card\" id=\"sec-").Append(s.Key).Append("\">\n");
                sb.Append("<h2 class=\"sec-title\"><span class=\"ico\">").Append(IconOf(s.Key)).Append("</span><span>").Append(E(Lang.T(s.Title))).Append("</span></h2>\n");
                sb.Append(bodies[s.Key]);
                sb.Append("</section>\n");
            }

            // ---- پانویس و کپی‌رایت ----
            sb.Append("<footer>");
            string footer = (d.Footer ?? "").Trim();
            if (footer.Length > 0) sb.Append("<p>").Append(E(footer)).Append("</p>");
            sb.Append("<p>\u00A9 ").Append(DateTime.Now.Year.ToString(CultureInfo.InvariantCulture)).Append(" ").Append(E(name)).Append("</p>");
            sb.Append("</footer>\n");
            sb.Append("</main>\n");

            sb.Append("<div id=\"lightbox\" role=\"dialog\" aria-modal=\"true\" aria-label=\"").Append(E(Lang.T("نمایش تصویر"))).Append("\"><div class=\"lb-pop\"><button id=\"lb-close\" class=\"close\" type=\"button\" aria-label=\"").Append(E(Lang.T("بستن"))).Append("\">\u2715</button><img id=\"lb-img\" alt=\"\" /><div id=\"lb-cap\" class=\"cap\"></div></div></div>\n");
            sb.Append("<div id=\"qrbox\" role=\"dialog\" aria-modal=\"true\" aria-label=\"").Append(E(Lang.T("کیوآرکد این صفحه"))).Append("\"><div class=\"qr-pop\"><button id=\"qr-close\" class=\"close\" type=\"button\" aria-label=\"").Append(E(Lang.T("بستن"))).Append("\">\u2715</button><div class=\"qr-title\">").Append(E(Lang.T("این کیوآرکد را با دوربین گوشی اسکن کنید تا همین صفحه باز شود."))).Append("</div><canvas id=\"qr-canvas\" width=\"240\" height=\"240\"></canvas><div id=\"qr-url\" class=\"qr-url\"></div></div></div>\n");

            sb.Append("<script>\n");
            sb.Append(QrScript);
            sb.Append(Script.Replace("__THEME_DARK__", JsText(Lang.T("\uD83C\uDF19 تم تیره"))).Replace("__THEME_LIGHT__", JsText(Lang.T("\u2600\uFE0F تم روشن"))).Replace("__QR_ERR__", JsText(Lang.T("ساخت کیوآرکد ممکن نشد."))));
            sb.Append("</script>\n</body>\n</html>\n");

            File.WriteAllText(full, sb.ToString(), new UTF8Encoding(false));
            return warnings;
        }

        /// <summary>آیکون بخش بر اساس کلید؛ اگر پیدا نشد یک آیکون پیش‌فرض برمی‌گرداند.</summary>
        static string IconOf(string key)
        {
            string icon;
            return Icons.TryGetValue(key, out icon) ? icon : "\u2728";
        }

        /// <summary>آیا نشانی اینترنتی بیرونی است (http یا https)؟</summary>
        static bool IsExternal(string url)
        {
            return url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || url.StartsWith("https://", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>بررسی و پاک‌سازی کد رنگ اصلی؛ اگر نامعتبر بود رنگ پیش‌فرض برمی‌گردد.</summary>
        static string NormalizeAccent(string accent)
        {
            if (!string.IsNullOrEmpty(accent) && Regex.IsMatch(accent.Trim(), "^#([0-9a-fA-F]{3}|[0-9a-fA-F]{6}|[0-9a-fA-F]{8})$"))
                return accent.Trim();
            return "#7c5cff";
        }

        /// <summary>امن کردن متن برای قرار گرفتن داخل رشته JavaScript.</summary>
        static string JsText(string s)
        {
            if (s == null) return "";
            return s.Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ");
        }

        /// <summary>escape کردن کاراکترهای ویژه HTML در متن.</summary>
        static string E(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            StringBuilder b = new StringBuilder(s.Length + 16);
            foreach (char c in s)
            {
                switch (c)
                {
                    case '&': b.Append("&amp;"); break;
                    case '<': b.Append("&lt;"); break;
                    case '>': b.Append("&gt;"); break;
                    case '"': b.Append("&quot;"); break;
                    case '\'': b.Append("&#39;"); break;
                    default: b.Append(c); break;
                }
            }
            return b.ToString();
        }

        /// <summary>تبدیل متن چندخطی به HTML با خط شکسته (br).</summary>
        static string TextWithBreaks(string s)
        {
            return E((s ?? "").Trim()).Replace("\r\n", "\n").Replace("\n", "<br />");
        }

        /// <summary>شکستن متن به خطوط و حذف علامت‌های فهرست مثل - یا • از ابتدای خط.</summary>
        static List<string> SplitLines(string s)
        {
            List<string> res = new List<string>();
            if (string.IsNullOrEmpty(s)) return res;
            foreach (string raw in s.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n'))
            {
                string t = raw.Trim();
                if (t.Length == 0) continue;
                if (t.StartsWith("- ") || t.StartsWith("• ") || t.StartsWith("– ")) t = t.Substring(2).Trim();
                if (t.StartsWith("*- ") || t.StartsWith("* ")) t = t.Substring(t.IndexOf(' ') + 1).Trim();
                if (t.Length > 0) res.Add(t);
            }
            return res;
        }

        /// <summary>جدا کردن موارد مهارت یا رشته‌ها با ویرگول فارسی و انگلیسی، نقطه‌ویرگول، خط جدید یا خط عمودی.</summary>
        static List<string> SplitItems(string s)
        {
            List<string> res = new List<string>();
            if (string.IsNullOrEmpty(s)) return res;
            foreach (string raw in s.Replace("\r\n", "\n").Split(new char[] { ',', '،', ';', '؛', '\n', '|' }))
            {
                string t = raw.Trim();
                if (t.Length > 0) res.Add(t);
            }
            return res;
        }

        /// <summary>نوع MIME فایل بر اساس پسوند آن.</summary>
        static string Mime(string path)
        {
            string ext = Path.GetExtension(path).ToLowerInvariant();
            switch (ext)
            {
                case ".jpg":
                case ".jpeg": return "image/jpeg";
                case ".png": return "image/png";
                case ".gif": return "image/gif";
                case ".webp": return "image/webp";
                case ".bmp": return "image/bmp";
                case ".svg": return "image/svg+xml";
                case ".mp4":
                case ".m4v": return "video/mp4";
                case ".webm": return "video/webm";
                case ".ogg":
                case ".ogv": return "video/ogg";
                case ".mov": return "video/quicktime";
            }
            return "application/octet-stream";
        }

        /// <summary>تعیین نشانی عکس پروفایل: نشانی اینترنتی، data URL یا کپی فایل در پوشه assets.</summary>
        static string PhotoUrl(string photo, string outDir, List<string> warnings)
        {
            if (string.IsNullOrWhiteSpace(photo)) return null;
            string p = photo.Trim();
            if (p.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || p.StartsWith("https://", StringComparison.OrdinalIgnoreCase) || p.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
                return p;
            if (!File.Exists(p))
            {
                warnings.Add(Lang.T("فایل عکس پروفایل پیدا نشد: ") + p);
                return null;
            }
            try
            {
                string assets = Path.Combine(outDir, "assets");
                if (!Directory.Exists(assets)) Directory.CreateDirectory(assets);
                string fname = "photo" + Path.GetExtension(p).ToLowerInvariant();
                File.Copy(p, Path.Combine(assets, fname), true);
                return "assets/" + fname;
            }
            catch (Exception ex)
            {
                warnings.Add(Lang.T("خطا در کپی عکس پروفایل: ") + ex.Message);
                return null;
            }
        }

        /// <summary>ساخت بدنه HTML یک بخش بر اساس کلید آن.</summary>
        static string RenderSection(string key, ResumeData d, string outDir, List<string> warnings)
        {
            switch (key)
            {
                case "summary": return RenderSummary(d);
                case "skills": return RenderSkills(d);
                case "experience": return RenderExperience(d);
                case "education": return RenderEducation(d);
                case "certificates": return RenderCertificates(d);
                case "research": return RenderResearch(d);
                case "languages": return RenderLanguages(d);
                case "media": return RenderMedia(d, outDir, warnings);
            }
            return "";
        }

        /// <summary>ساخت بخش «درباره من».</summary>
        static string RenderSummary(ResumeData d)
        {
            if (string.IsNullOrWhiteSpace(d.Summary)) return "";
            return "<p class=\"lead\">" + TextWithBreaks(d.Summary) + "</p>\n";
        }

        /// <summary>ساخت بخش مهارت‌ها به صورت دسته‌بندی و برچسب‌های کنار هم.</summary>
        static string RenderSkills(ResumeData d)
        {
            StringBuilder sb = new StringBuilder();
            bool any = false;
            foreach (SkillGroup g in d.Skills)
            {
                if (g == null) continue;
                List<string> items = SplitItems(g.Items);
                string cat = (g.Category ?? "").Trim();
                if (cat.Length == 0 && items.Count == 0) continue;
                any = true;
                sb.Append("<div class=\"skill-group\">\n");
                if (cat.Length > 0) sb.Append("<h3>").Append(E(cat)).Append("</h3>\n");
                if (items.Count > 0)
                {
                    sb.Append("<div class=\"tags\">");
                    foreach (string it in items) sb.Append("<span class=\"tag\">").Append(E(it)).Append("</span>");
                    sb.Append("</div>\n");
                }
                sb.Append("</div>\n");
            }
            return any ? sb.ToString() : "";
        }

        /// <summary>ساخت بخش سوابق شغلی به صورت خط زمانی همراه با وظایف.</summary>
        static string RenderExperience(ResumeData d)
        {
            StringBuilder sb = new StringBuilder();
            bool any = false;
            foreach (Job j in d.Experience)
            {
                if (j == null) continue;
                string role = (j.Role ?? "").Trim();
                string org = (j.Org ?? "").Trim();
                if (role.Length == 0 && org.Length == 0) continue;
                if (!any) { sb.Append("<div class=\"timeline\">\n"); any = true; }
                sb.Append("<div class=\"job\">\n");
                if (role.Length > 0) sb.Append("<h3>").Append(E(role)).Append("</h3>\n");
                if (org.Length > 0) sb.Append("<div class=\"org\">").Append(E(org)).Append("</div>\n");
                List<string> meta = new List<string>();
                if (!string.IsNullOrWhiteSpace(j.Location)) meta.Add(j.Location.Trim());
                if (!string.IsNullOrWhiteSpace(j.Period)) meta.Add(j.Period.Trim());
                if (meta.Count > 0) sb.Append("<div class=\"meta\">").Append(E(string.Join(" • ", meta.ToArray()))).Append("</div>\n");
                List<string> bullets = SplitLines(j.Bullets);
                if (bullets.Count > 0)
                {
                    sb.Append("<ul>\n");
                    foreach (string b in bullets) sb.Append("<li>").Append(E(b)).Append("</li>\n");
                    sb.Append("</ul>\n");
                }
                sb.Append("</div>\n");
            }
            if (any) sb.Append("</div>\n");
            return sb.ToString();
        }

        /// <summary>ساخت بخش تحصیلات.</summary>
        static string RenderEducation(ResumeData d)
        {
            StringBuilder sb = new StringBuilder();
            bool any = false;
            foreach (Edu e in d.Education)
            {
                if (e == null) continue;
                string degree = (e.Degree ?? "").Trim();
                string school = (e.School ?? "").Trim();
                if (degree.Length == 0 && school.Length == 0) continue;
                if (any) sb.Append("<hr class=\"soft\" />\n");
                any = true;
                sb.Append("<div class=\"edu-item\">\n");
                sb.Append("<h3>").Append(E(degree.Length > 0 ? degree : school)).Append("</h3>\n");
                if (!string.IsNullOrWhiteSpace(e.Period)) sb.Append("<span class=\"meta\">").Append(E(e.Period.Trim())).Append("</span>\n");
                sb.Append("</div>\n");
                if (degree.Length > 0 && school.Length > 0) sb.Append("<div class=\"meta\">").Append(E(school)).Append("</div>\n");
                if (!string.IsNullOrWhiteSpace(e.Description)) sb.Append("<p class=\"edu-desc\">").Append(TextWithBreaks(e.Description)).Append("</p>\n");
            }
            return sb.ToString();
        }

        /// <summary>ساخت بخش گواهینامه‌ها به صورت کارت‌های کنار هم.</summary>
        static string RenderCertificates(ResumeData d)
        {
            StringBuilder sb = new StringBuilder();
            int n = 0;
            foreach (Cert c in d.Certificates)
            {
                if (c == null || string.IsNullOrWhiteSpace(c.Title)) continue;
                if (n == 0) sb.Append("<div class=\"certs\">\n");
                n++;
                sb.Append("<div class=\"cert\">\n");
                sb.Append("<div class=\"t\">").Append(E(c.Title.Trim())).Append("</div>\n");
                List<string> meta = new List<string>();
                if (!string.IsNullOrWhiteSpace(c.Issuer)) meta.Add(c.Issuer.Trim());
                if (!string.IsNullOrWhiteSpace(c.Date)) meta.Add(c.Date.Trim());
                if (meta.Count > 0) sb.Append("<div class=\"m\">").Append(E(string.Join(" • ", meta.ToArray()))).Append("</div>\n");
                if (!string.IsNullOrWhiteSpace(c.Description)) sb.Append("<div class=\"d\">").Append(E(c.Description.Trim())).Append("</div>\n");
                sb.Append("</div>\n");
            }
            if (n > 0) sb.Append("</div>\n");
            return sb.ToString();
        }

        /// <summary>ساخت بخش پژوهش‌ها و مقالات.</summary>
        static string RenderResearch(ResumeData d)
        {
            List<string> lines = new List<string>();
            foreach (string r in d.Research)
            {
                foreach (string l in SplitLines(r)) lines.Add(l);
            }
            if (lines.Count == 0) return "";
            StringBuilder sb = new StringBuilder();
            sb.Append("<ul class=\"simple-list\">\n");
            foreach (string l in lines) sb.Append("<li>").Append(E(l)).Append("</li>\n");
            sb.Append("</ul>\n");
            return sb.ToString();
        }

        /// <summary>ساخت بخش زبان‌ها همراه با سطح هر زبان.</summary>
        static string RenderLanguages(ResumeData d)
        {
            StringBuilder sb = new StringBuilder();
            bool any = false;
            foreach (LanguageItem l in d.Languages)
            {
                if (l == null) continue;
                string nm = (l.Name ?? "").Trim();
                string lv = (l.Level ?? "").Trim();
                if (nm.Length == 0 && lv.Length == 0) continue;
                any = true;
                sb.Append("<div class=\"lang-row\"><span>").Append(E(nm)).Append("</span><span class=\"lv\">").Append(E(lv)).Append("</span></div>\n");
            }
            return any ? sb.ToString() : "";
        }

        /// <summary>ساخت گالری تصویر و ویدیو؛ فایل‌ها را کپی یا به base64 تبدیل می‌کند.</summary>
        static string RenderMedia(ResumeData d, string outDir, List<string> warnings)
        {
            if (d.Media.Count == 0) return "";
            string assets = Path.Combine(outDir, "assets");
            StringBuilder sb = new StringBuilder();
            sb.Append("<div class=\"gallery\">\n");
            int rendered = 0;
            int index = 0;
            foreach (MediaItem m in d.Media)
            {
                if (m == null || string.IsNullOrWhiteSpace(m.Data)) continue;
                index++;
                bool isVideo = string.Equals(m.Type, "video", StringComparison.OrdinalIgnoreCase);
                string src = m.Data.Trim();
                string url = null;

                bool remote = m.Source == "url"
                    || src.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                    || src.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
                    || src.StartsWith("data:", StringComparison.OrdinalIgnoreCase);

                if (remote)
                {
                    url = src;
                }
                else if (!File.Exists(src))
                {
                    warnings.Add(Lang.T("فایل رسانه پیدا نشد: ") + src);
                    continue;
                }
                else if (m.Embed)
                {
                    try
                    {
                        url = "data:" + Mime(src) + ";base64," + Convert.ToBase64String(File.ReadAllBytes(src));
                    }
                    catch (Exception ex)
                    {
                        warnings.Add(Lang.T("خطا در خواندن ") + src + ": " + ex.Message);
                        continue;
                    }
                }
                else
                {
                    try
                    {
                        if (!Directory.Exists(assets)) Directory.CreateDirectory(assets);
                        string fname = "media-" + index.ToString(CultureInfo.InvariantCulture) + Path.GetExtension(src).ToLowerInvariant();
                        File.Copy(src, Path.Combine(assets, fname), true);
                        url = "assets/" + fname;
                    }
                    catch (Exception ex)
                    {
                        warnings.Add(Lang.T("خطا در کپی ") + src + ": " + ex.Message);
                        continue;
                    }
                }

                string cap = string.IsNullOrWhiteSpace(m.Caption) ? "" : "<figcaption>" + TextWithBreaks(m.Caption) + "</figcaption>";
                if (isVideo)
                    sb.Append("<figure><video controls preload=\"metadata\" src=\"").Append(E(url)).Append("\"></video>").Append(cap).Append("</figure>\n");
                else
                    sb.Append("<figure><img class=\"zoomable\" src=\"").Append(E(url)).Append("\" alt=\"").Append(E((m.Caption ?? "").Trim())).Append("\" title=\"").Append(E(Lang.T("برای بزرگنمایی کلیک کنید"))).Append("\" loading=\"lazy\" />").Append(cap).Append("</figure>\n");
                rendered++;
            }
            sb.Append("</div>\n");
            return rendered > 0 ? sb.ToString() : "";
        }

        // ---------------- CSS و JavaScript ثابت خروجی ----------------

        /// <summary>استایل‌های صفحه (تم تیره و روشن، چیدمان راست‌به‌چپ و استایل چاپ).</summary>
        const string Css = @"
:root{--accent:__ACCENT__;--bg:#060917;--text:#e9edfb;--muted:#98a3c7;--line:rgba(255,255,255,.09);--card:rgba(15,21,45,.74);--text-soft:#cdd5ee;--text-strong:#dbe2fb;--tag-text:#e3e8ff;--surface:rgba(255,255,255,.03);--surface-2:rgba(255,255,255,.05);--nav:rgba(6,9,23,.8);--chip-hover:#fff;--hero-b:rgba(15,21,45,.8);--initials-bg:rgba(6,9,23,.72);--pop:#0d132b;--lb-bg:rgba(3,5,12,.72);--shadow:0 22px 50px rgba(0,0,0,.28);--grid-dot:rgba(255,255,255,.055)}
html[data-theme=""light""]{--bg:#f2f5fb;--text:#111827;--muted:#5b6478;--line:rgba(15,23,42,.13);--card:rgba(255,255,255,.88);--text-soft:#334155;--text-strong:#1f2937;--tag-text:#1f2937;--surface:rgba(15,23,42,.03);--surface-2:rgba(15,23,42,.05);--nav:rgba(255,255,255,.82);--chip-hover:#111827;--hero-b:rgba(255,255,255,.9);--initials-bg:rgba(255,255,255,.85);--pop:#fff;--lb-bg:rgba(15,23,42,.45);--shadow:0 18px 40px rgba(15,23,42,.12);--grid-dot:rgba(15,23,42,.08)}
*{box-sizing:border-box}
html{scroll-behavior:smooth}
body{margin:0;font-family:'Vazirmatn',Tahoma,'Segoe UI',sans-serif;background:var(--bg);color:var(--text);font-size:15px;line-height:1.95;overflow-x:hidden;-webkit-font-smoothing:antialiased;transition:background .25s,color .25s}
#stars{position:fixed;inset:0;width:100%;height:100%;z-index:0;pointer-events:none}
html[data-theme=""light""] #stars{display:none}
.glow{position:fixed;z-index:0;border-radius:50%;filter:blur(110px);opacity:.3;pointer-events:none}
html[data-theme=""light""] .glow{opacity:.16}
.glow.a{width:520px;height:520px;top:-180px;right:-140px;background:var(--accent)}
.glow.b{width:460px;height:460px;bottom:-200px;left:-140px;background:#1478ff}
.bg-grid{position:fixed;inset:0;z-index:0;pointer-events:none;background-image:radial-gradient(var(--grid-dot) 1px,transparent 1px);background-size:34px 34px;-webkit-mask-image:linear-gradient(to bottom,rgba(0,0,0,.8),transparent 70%);mask-image:linear-gradient(to bottom,rgba(0,0,0,.8),transparent 70%)}
.topnav{position:sticky;top:0;z-index:30;background:var(--nav);border-bottom:1px solid var(--line);-webkit-backdrop-filter:blur(14px);backdrop-filter:blur(14px)}
.topnav .inner{max-width:1000px;margin:0 auto;padding:10px 16px;display:flex;align-items:center;gap:10px;flex-wrap:wrap}
.nav-links{display:flex;flex-wrap:wrap;gap:6px;flex:1}
.chip{display:inline-block;font-size:.78rem;line-height:1.7;color:var(--muted);text-decoration:none;padding:3px 12px;border-radius:999px;border:1px solid var(--line);transition:color .2s,border-color .2s,background .2s}
.chip:hover,.chip.active{color:var(--chip-hover);border-color:var(--accent);background:rgba(124,92,255,.22);background:color-mix(in srgb,var(--accent) 22%,transparent)}
.btn{font-family:inherit;font-size:.8rem;cursor:pointer;color:#fff;background:var(--accent);border:0;border-radius:999px;padding:7px 16px;transition:filter .2s}
.btn:hover{filter:brightness(1.15)}
.btn.ghost{background:var(--surface-2);color:var(--text);border:1px solid var(--line)}
.btn.ghost:hover{border-color:var(--accent);filter:none}
.wrap{position:relative;z-index:1;max-width:960px;margin:0 auto;padding:26px 16px 40px}
.card{background:var(--card);border:1px solid var(--line);border-radius:22px;padding:26px 28px;margin:0 0 18px;-webkit-backdrop-filter:blur(10px);backdrop-filter:blur(10px);box-shadow:var(--shadow)}
.hero{text-align:center;padding:38px 28px 30px;margin-top:6px;background:linear-gradient(160deg,rgba(60,74,140,.5),var(--hero-b));background:linear-gradient(160deg,color-mix(in srgb,var(--accent) 16%,var(--hero-b)),var(--hero-b))}
.avatar{width:118px;height:118px;border-radius:50%;margin:0 auto 14px;padding:4px;background:linear-gradient(135deg,var(--accent),#22d3ee,#a855f7);box-shadow:0 0 40px rgba(124,92,255,.45);box-shadow:0 0 40px color-mix(in srgb,var(--accent) 55%,transparent)}
.avatar img{width:100%;height:100%;border-radius:50%;object-fit:cover;display:block;border:3px solid var(--bg);cursor:zoom-in}
.avatar.initials{display:flex;align-items:center;justify-content:center;font-size:2.6rem;font-weight:800;color:var(--text)}
.avatar.initials span{width:100%;height:100%;border-radius:50%;display:flex;align-items:center;justify-content:center;background:var(--initials-bg)}
.hero h1{margin:0;font-size:2rem;font-weight:800;letter-spacing:-.5px}
.hero .role{color:var(--accent);font-weight:600;font-size:1.02rem;margin-top:4px}
.hero .tagline{color:var(--muted);font-size:.92rem;max-width:600px;margin:10px auto 0}
.contacts{display:flex;flex-wrap:wrap;justify-content:center;gap:8px;margin-top:18px}
.contact{display:inline-flex;gap:5px;align-items:center;font-size:.8rem;color:var(--text-soft);background:var(--surface-2);border:1px solid var(--line);border-radius:999px;padding:4px 14px;text-decoration:none;transition:border-color .2s,color .2s}
a.contact:hover{border-color:var(--accent);color:var(--chip-hover)}
.contact b{font-weight:600;color:var(--muted)}
html[dir=""ltr""] .timeline{padding-right:0;padding-left:24px}
html[dir=""ltr""] .timeline:before{right:auto;left:4px}
html[dir=""ltr""] .job:before{right:auto;left:-24px}
html[dir=""ltr""] .job ul,html[dir=""ltr""] .simple-list{padding-right:0;padding-left:18px}
h2.sec-title{display:flex;align-items:center;gap:10px;font-size:1.12rem;font-weight:700;margin:0 0 18px;padding-bottom:12px;border-bottom:1px dashed var(--line)}
h2.sec-title .ico{font-size:1.1rem;line-height:1}
.lead{margin:0;color:var(--text-soft);font-size:.93rem}
.skill-group{margin-bottom:14px}
.skill-group:last-child{margin-bottom:0}
.skill-group h3{margin:0 0 8px;font-size:.9rem;font-weight:600;color:var(--text-strong)}
.tags{display:flex;flex-wrap:wrap;gap:7px}
.tag{font-size:.8rem;line-height:1.7;padding:2px 12px;border-radius:999px;background:rgba(124,92,255,.15);background:color-mix(in srgb,var(--accent) 15%,transparent);border:1px solid rgba(124,92,255,.38);border-color:color-mix(in srgb,var(--accent) 38%,transparent);color:var(--tag-text)}
.timeline{position:relative;padding-right:24px}
.timeline:before{content:'';position:absolute;right:4px;top:8px;bottom:10px;width:2px;border-radius:2px;background:linear-gradient(to bottom,var(--accent),rgba(124,92,255,.15))}
.job{position:relative;margin-bottom:22px}
.job:last-child{margin-bottom:0}
.job:before{content:'';position:absolute;right:-24px;top:9px;width:10px;height:10px;border-radius:50%;background:var(--accent);box-shadow:0 0 0 4px rgba(124,92,255,.28);box-shadow:0 0 0 4px color-mix(in srgb,var(--accent) 28%,transparent)}
.job h3{margin:0;font-size:.98rem;font-weight:700}
.job .org{color:var(--accent);font-size:.86rem;font-weight:600}
.job .meta{color:var(--muted);font-size:.76rem;margin:1px 0 6px}
.job ul{margin:6px 0 0;padding-right:18px;color:var(--text-soft);font-size:.88rem}
.job li{margin-bottom:3px}
.job li::marker{color:var(--accent)}
.simple-list{margin:0;padding-right:18px;color:var(--text-soft);font-size:.9rem}
.simple-list li{margin-bottom:6px}
.simple-list li::marker{color:var(--accent)}
h3 + .meta{color:var(--muted);font-size:.78rem}
hr.soft{border:0;border-top:1px dashed var(--line);margin:14px 0}
.edu-item{display:flex;flex-wrap:wrap;justify-content:space-between;gap:4px;align-items:baseline}
.edu-item h3{margin:0;font-size:.95rem;font-weight:700}
.edu-item .meta{color:var(--muted);font-size:.78rem}
.edu-desc{color:var(--text-soft);font-size:.86rem;margin:4px 0 0}
.certs{display:grid;grid-template-columns:repeat(auto-fill,minmax(250px,1fr));gap:12px}
.cert{border:1px solid var(--line);border-radius:14px;padding:12px 14px;background:var(--surface)}
.cert .t{font-weight:600;font-size:.88rem;line-height:1.7}
.cert .m{color:var(--accent);font-size:.76rem;margin-top:2px}
.cert .d{color:var(--muted);font-size:.78rem;margin-top:2px}
.lang-row{display:flex;justify-content:space-between;align-items:center;gap:10px;padding:7px 0;border-bottom:1px dashed var(--line);font-size:.9rem}
.lang-row:last-child{border-bottom:0}
.lang-row .lv{color:var(--muted);font-size:.8rem}
.gallery{display:grid;grid-template-columns:repeat(auto-fill,minmax(230px,1fr));gap:14px}
figure{margin:0;border:1px solid var(--line);border-radius:16px;overflow:hidden;background:var(--surface)}
figure img{display:block;width:100%;height:200px;object-fit:cover;cursor:zoom-in;transition:transform .35s}
figure img:hover{transform:scale(1.04)}
figure video{display:block;width:100%;max-height:340px;background:#000}
figcaption{padding:8px 12px 10px;font-size:.78rem;line-height:1.8;color:var(--muted)}
footer{text-align:center;color:var(--muted);font-size:.76rem;padding:10px 0 6px}
footer p{margin:2px 0}
#lightbox{position:fixed;inset:0;z-index:60;background:var(--lb-bg);display:none;align-items:center;justify-content:center;padding:24px;-webkit-backdrop-filter:blur(7px);backdrop-filter:blur(7px)}
#lightbox.open{display:flex}
#lightbox .lb-pop{position:relative;display:flex;flex-direction:column;align-items:center;gap:10px;max-width:min(92vw,980px);max-height:92vh;padding:16px 16px 12px;border-radius:20px;border:1px solid var(--line);background:var(--pop);box-shadow:0 30px 90px rgba(0,0,0,.55);animation:lbIn .2s ease-out}
#lightbox .lb-pop.zoom{max-width:94vw;max-height:94vh;overflow:auto;align-items:flex-start}
#lightbox img{display:block;max-width:100%;max-height:74vh;width:auto;height:auto;border-radius:12px;cursor:zoom-in;object-fit:contain}
#lightbox img.zoomed{max-width:none;max-height:none;cursor:zoom-out}
#lightbox .cap{max-width:100%;text-align:center;color:var(--text-soft);font-size:.86rem;line-height:1.85}
#lightbox .cap:empty{display:none}
#lightbox .close{position:absolute;top:10px;left:10px;z-index:2;font-size:1rem;color:#fff;background:var(--accent);border:2px solid var(--pop);border-radius:50%;width:34px;height:34px;cursor:pointer;line-height:1;box-shadow:0 6px 18px rgba(0,0,0,.35)}
@keyframes lbIn{from{opacity:0;transform:scale(.94)}to{opacity:1;transform:scale(1)}}
.qr-only{display:none}
#qrbox{position:fixed;inset:0;z-index:60;background:var(--lb-bg);display:none;align-items:center;justify-content:center;padding:24px;-webkit-backdrop-filter:blur(7px);backdrop-filter:blur(7px)}
#qrbox.open{display:flex}
.qr-pop{position:relative;display:flex;flex-direction:column;align-items:center;gap:12px;max-width:min(92vw,420px);padding:20px 20px 16px;border-radius:20px;border:1px solid var(--line);background:var(--pop);box-shadow:0 30px 90px rgba(0,0,0,.55);animation:lbIn .2s ease-out}
.qr-title{max-width:320px;text-align:center;color:var(--text-soft);font-size:.86rem;line-height:1.8}
#qr-canvas{display:block;width:240px;height:240px;max-width:70vw;max-height:70vw;background:#fff;border-radius:12px;padding:8px}
.qr-url{max-width:100%;direction:ltr;text-align:center;color:var(--muted);font-size:.74rem;line-height:1.6;word-break:break-all}
#qrbox .close{position:absolute;top:10px;left:10px;z-index:2;font-size:1rem;color:#fff;background:var(--accent);border:2px solid var(--pop);border-radius:50%;width:34px;height:34px;cursor:pointer;line-height:1;box-shadow:0 6px 18px rgba(0,0,0,.35)}
@media (max-width:600px){.card{padding:20px 18px;border-radius:18px}.hero{padding:30px 18px 24px}.hero h1{font-size:1.55rem}.wrap{padding:18px 12px 30px}.topnav .inner{padding:8px 10px;gap:6px}.topnav .btn{padding:6px 11px;font-size:.74rem}.nav-links{order:2;flex:1 1 100%;min-width:0;flex-wrap:nowrap;overflow-x:auto;gap:6px;padding-bottom:2px;scrollbar-width:none;-ms-overflow-style:none;-webkit-overflow-scrolling:touch}.nav-links::-webkit-scrollbar{display:none}.nav-links .chip{flex:0 0 auto;white-space:nowrap}}
@media print{
  :root{--accent:#2b2b2b;--bg:#fff;--text:#111;--muted:#555;--line:#d5d5d5;--card:#fff;--text-soft:#222;--text-strong:#222;--tag-text:#222;--surface:#fff;--surface-2:#f4f4f4;--nav:#fff;--chip-hover:#111;--hero-b:#fff;--initials-bg:#eee;--pop:#fff;--lb-bg:transparent;--shadow:none;--grid-dot:transparent}
  #stars,.glow,.bg-grid,.topnav,#lightbox,#qrbox{display:none!important}
  body{background:#fff;color:#111;font-size:11pt;line-height:1.7}
  .wrap{max-width:100%;padding:0}
  .card{background:#fff;border:1px solid #dcdcdc;box-shadow:none;-webkit-backdrop-filter:none;backdrop-filter:none;padding:14px 16px;margin-bottom:10px;border-radius:10px;break-inside:avoid}
  .hero{background:#fff}
  .tag,.contact{background:#f4f4f4!important;color:#222!important;border-color:#ccc!important}
  .job .org,.cert .m{color:#222!important}
  .job:before{background:#333!important;box-shadow:none!important}
  .timeline:before{background:#bbb!important}
  .job ul,.lead,.simple-list,.edu-desc,.skill-group h3{color:#222!important}
  .avatar{box-shadow:none;background:#ddd}
  figure img{height:auto;max-height:240px}
  .gallery{grid-template-columns:repeat(2,1fr)}
  .cert{background:#fff}
  a{color:inherit;text-decoration:none}
}
";

        /// <summary>کد JavaScript ساخت کیوآرکد: رمزگذار QR (حالت byte، نسخه‌های ۱ تا ۱۰) و رسم روی canvas.</summary>
        const string QrScript = @"
function utf8Bytes(str){
  var out=[];
  for(var i=0;i<str.length;i++){
    var c=str.charCodeAt(i);
    if(c<0x80) out.push(c);
    else if(c<0x800){ out.push(0xC0|(c>>6),0x80|(c&63)); }
    else if(c>=0xD800 && c<=0xDBFF && i+1<str.length){
      var c2=str.charCodeAt(++i);
      var cp=0x10000+((c-0xD800)<<10)+(c2-0xDC00);
      out.push(0xF0|(cp>>18),0x80|((cp>>12)&63),0x80|((cp>>6)&63),0x80|(cp&63));
    } else { out.push(0xE0|(c>>12),0x80|((c>>6)&63),0x80|(c&63)); }
  }
  return out;
}
var QR_ECC={
  L:[null,[7,[[1,19]]],[10,[[1,34]]],[15,[[1,55]]],[20,[[1,80]]],[26,[[1,108]]],[18,[[2,68]]],[20,[[2,78]]],[24,[[2,97]]],[30,[[2,116]]],[18,[[2,68],[2,69]]]],
  M:[null,[10,[[1,16]]],[16,[[1,28]]],[26,[[1,44]]],[18,[[2,32]]],[24,[[2,43]]],[16,[[4,27]]],[18,[[4,31]]],[22,[[2,38],[2,39]]],[22,[[3,36],[2,37]]],[26,[[4,43],[1,44]]]]
};
var QR_ALIGN=[null,[],[6,18],[6,22],[6,26],[6,30],[6,34],[6,22,38],[6,24,42],[6,26,46],[6,28,50]];
var QR_EXP=[],QR_LOG=[];
(function(){ var x=1; for(var i=0;i<255;i++){ QR_EXP[i]=x; QR_LOG[x]=i; x<<=1; if(x&256) x^=285; } })();
function qrMul(a,b){ if(!a||!b) return 0; return QR_EXP[(QR_LOG[a]+QR_LOG[b])%255]; }
function qrGen(deg){
  var g=[1];
  for(var i=0;i<deg;i++){
    var ng=[];
    for(var j=0;j<=g.length;j++) ng.push(0);
    for(j=0;j<g.length;j++){ ng[j]^=g[j]; ng[j+1]^=qrMul(g[j],QR_EXP[i]); }
    g=ng;
  }
  return g;
}
function qrEc(data,ecLen){
  var gen=qrGen(ecLen), msg=data.slice();
  for(var i=0;i<ecLen;i++) msg.push(0);
  for(i=0;i<data.length;i++){
    var coef=msg[i];
    if(coef){ for(var j=0;j<gen.length;j++) msg[i+j]^=qrMul(gen[j],coef); }
  }
  return msg.slice(data.length);
}
function qrCap(ver,level){
  var t=QR_ECC[level][ver], data=0;
  for(var i=0;i<t[1].length;i++) data+=t[1][i][0]*t[1][i][1];
  return Math.floor((data*8-4-(ver<10?8:16))/8);
}
function qrEncode(text){
  var bytes=utf8Bytes(text);
  var ver=0, level='', v;
  for(v=1;v<=10;v++){
    if(bytes.length<=qrCap(v,'M')){ ver=v; level='M'; break; }
    if(bytes.length<=qrCap(v,'L')){ ver=v; level='L'; break; }
  }
  if(!ver) throw new Error('too long');
  var bits=[];
  function put(val,len){ for(var k=len-1;k>=0;k--) bits.push((val>>>k)&1); }
  put(4,4);
  put(bytes.length, ver<10?8:16);
  for(var i=0;i<bytes.length;i++) put(bytes[i],8);
  var spec=QR_ECC[level][ver], ecLen=spec[0], groups=spec[1], dataCw=0;
  for(i=0;i<groups.length;i++) dataCw+=groups[i][0]*groups[i][1];
  var capBits=dataCw*8;
  var term=Math.min(4,capBits-bits.length);
  for(i=0;i<term;i++) bits.push(0);
  while(bits.length%8) bits.push(0);
  var dataBytes=[];
  for(i=0;i<bits.length;i+=8){
    var bVal=0; for(var j=0;j<8;j++) bVal=(bVal<<1)|bits[i+j];
    dataBytes.push(bVal);
  }
  for(var pad=0xEC; dataBytes.length<dataCw; pad^=0xFD) dataBytes.push(pad);
  var blocks=[], off=0;
  for(i=0;i<groups.length;i++) for(var g=0;g<groups[i][0];g++){
    var dl=groups[i][1];
    var blk=dataBytes.slice(off,off+dl); off+=dl;
    blocks.push({d:blk,e:qrEc(blk,ecLen)});
  }
  var cw=[], maxD=0;
  for(i=0;i<blocks.length;i++) if(blocks[i].d.length>maxD) maxD=blocks[i].d.length;
  for(i=0;i<maxD;i++) for(var bi=0;bi<blocks.length;bi++) if(i<blocks[bi].d.length) cw.push(blocks[bi].d[i]);
  for(i=0;i<ecLen;i++) for(bi=0;bi<blocks.length;bi++) cw.push(blocks[bi].e[i]);
  var size=ver*4+17, modules=[], fn=[];
  for(var y=0;y<size;y++){ modules.push([]); fn.push([]); for(var x=0;x<size;x++){ modules[y].push(false); fn[y].push(false); } }
  function setF(x,y,val){ if(x<0||y<0||x>=size||y>=size) return; modules[y][x]=!!val; fn[y][x]=true; }
  for(i=0;i<size;i++){ setF(6,i,i%2===0); setF(i,6,i%2===0); }
  function finder(cx,cy){
    for(var dy=-4;dy<=4;dy++) for(var dx=-4;dx<=4;dx++){
      var dist=Math.max(Math.abs(dx),Math.abs(dy));
      setF(cx+dx,cy+dy,dist!==2&&dist!==4);
    }
  }
  finder(3,3); finder(size-4,3); finder(3,size-4);
  var pos=QR_ALIGN[ver];
  for(var ai=0;ai<pos.length;ai++) for(var aj=0;aj<pos.length;aj++){
    if((ai===0&&aj===0)||(ai===0&&aj===pos.length-1)||(ai===pos.length-1&&aj===0)) continue;
    var ax=pos[ai], ay=pos[aj];
    for(var dy2=-2;dy2<=2;dy2++) for(var dx2=-2;dx2<=2;dx2++) setF(ax+dx2,ay+dy2,Math.max(Math.abs(dx2),Math.abs(dy2))!==1);
  }
  var eclBit=(level==='L')?1:0;
  function drawFormat(mask){
    var data=(eclBit<<3)|mask, rem=data;
    for(var k=0;k<10;k++) rem=(rem<<1)^((rem>>>9)*0x537);
    var fb=((data<<10)|rem)^0x5412;
    function bit(k){ return ((fb>>>k)&1)!==0; }
    for(var k2=0;k2<=5;k2++) setF(8,k2,bit(k2));
    setF(8,7,bit(6)); setF(8,8,bit(7)); setF(7,8,bit(8));
    for(k2=9;k2<15;k2++) setF(14-k2,8,bit(k2));
    for(k2=0;k2<8;k2++) setF(size-1-k2,8,bit(k2));
    for(k2=8;k2<15;k2++) setF(8,size-15+k2,bit(k2));
    setF(8,size-8,true);
  }
  drawFormat(0);
  if(ver>=7){
    var vr=ver;
    for(i=0;i<12;i++) vr=(vr<<1)^((vr>>>11)*0x1F25);
    var vbits=(ver<<12)|vr;
    for(i=0;i<18;i++){
      var bv=((vbits>>>i)&1)!==0;
      var va=size-11+(i%3), vbb=Math.floor(i/3);
      setF(va,vbb,bv); setF(vbb,va,bv);
    }
  }
  var bitIndex=0, totalBits=cw.length*8;
  for(var right=size-1;right>=1;right-=2){
    if(right===6) right=5;
    for(var vert=0;vert<size;vert++){
      for(var j2=0;j2<2;j2++){
        var px=right-j2;
        var up=((right+1)&2)===0;
        var py=up?size-1-vert:vert;
        if(!fn[py][px]&&bitIndex<totalBits){
          modules[py][px]=((cw[bitIndex>>3]>>>(7-(bitIndex&7)))&1)!==0;
          bitIndex++;
        }
      }
    }
  }
  function maskOn(mask,x,y){
    switch(mask){
      case 0: return (x+y)%2===0;
      case 1: return y%2===0;
      case 2: return x%3===0;
      case 3: return (x+y)%3===0;
      case 4: return (Math.floor(y/2)+Math.floor(x/3))%2===0;
      case 5: return ((x*y)%2)+((x*y)%3)===0;
      case 6: return (((x*y)%2)+((x*y)%3))%2===0;
      case 7: return (((x+y)%2)+((x*y)%3))%2===0;
    }
    return false;
  }
  function score(m){
    var s=0, dark=0;
    for(var y2=0;y2<size;y2++){
      var run=0, col=false;
      for(var x2=0;x2<size;x2++){
        if(m[y2][x2]===col) run++; else { col=m[y2][x2]; run=1; }
        if(run===5) s+=3; else if(run>5) s+=1;
        if(m[y2][x2]) dark++;
      }
    }
    for(var x3=0;x3<size;x3++){
      run=0; col=false;
      for(var y3=0;y3<size;y3++){
        if(m[y3][x3]===col) run++; else { col=m[y3][x3]; run=1; }
        if(run===5) s+=3; else if(run>5) s+=1;
      }
    }
    for(var y4=0;y4<size-1;y4++) for(var x4=0;x4<size-1;x4++){
      var c0=m[y4][x4];
      if(c0===m[y4][x4+1]&&c0===m[y4+1][x4]&&c0===m[y4+1][x4+1]) s+=3;
    }
    var tot=size*size;
    s+=Math.floor(Math.abs(dark*20-tot*10)/tot)*10;
    return s;
  }
  var best=null, bestScore=Infinity;
  for(var mk=0;mk<8;mk++){
    drawFormat(mk);
    var cand=[];
    for(var my=0;my<size;my++){
      cand.push([]);
      for(var mx=0;mx<size;mx++){
        var val=modules[my][mx];
        if(!fn[my][mx]&&maskOn(mk,mx,my)) val=!val;
        cand[my].push(val);
      }
    }
    var sc=score(cand);
    if(sc<bestScore){ bestScore=sc; best=cand; }
  }
  return { size: size, modules: best };
}
function drawQr(canvas,text){
  var qr=qrEncode(text), n=qr.size, m=qr.modules, quiet=4, total=n+quiet*2;
  var scale=Math.max(2,Math.ceil(240/total));
  var px=total*scale;
  canvas.width=px; canvas.height=px;
  var ctx=canvas.getContext('2d');
  ctx.fillStyle='#ffffff'; ctx.fillRect(0,0,px,px);
  ctx.fillStyle='#000000';
  for(var y=0;y<n;y++) for(var x=0;x<n;x++) if(m[y][x]) ctx.fillRect((x+quiet)*scale,(y+quiet)*scale,scale,scale);
}
";

        /// <summary>کد JavaScript صفحه: تم، دکمه کیوآرکد، ستاره‌های پس‌زمینه، نمایش بزرگ عکس و ناوبری فعال.</summary>
        const string Script = @"
(function(){
  var root=document.documentElement, tbtn=document.getElementById('theme-btn');
  function themeLabel(light){ if(tbtn) tbtn.textContent = light ? '__THEME_DARK__' : '__THEME_LIGHT__'; }
  function setTheme(light, save){
    if(light) root.setAttribute('data-theme','light'); else root.removeAttribute('data-theme');
    themeLabel(light);
    if(save){ try{ localStorage.setItem(window.__resumeThemeKey||'resume-theme', light ? 'light' : 'dark'); localStorage.setItem('resume-theme-default', window.__resumeThemeDefault||'dark'); }catch(e){} }
  }
  setTheme(root.getAttribute('data-theme')==='light', false);
  if(tbtn) tbtn.addEventListener('click', function(){ setTheme(root.getAttribute('data-theme')!=='light', true); });

  var qrBtn=document.getElementById('qr-btn');
  if(qrBtn && (location.protocol==='http:' || location.protocol==='https:')){
    var qrBox=document.getElementById('qrbox'), qrClose=document.getElementById('qr-close'), qrCanvas=document.getElementById('qr-canvas'), qrUrl=document.getElementById('qr-url');
    var qrReady=false;
    qrBtn.style.display='inline-block';
    qrBtn.addEventListener('click', function(){
      if(!qrBox) return;
      if(qrUrl) qrUrl.textContent=location.href;
      if(!qrReady){
        qrReady=true;
        try{ drawQr(qrCanvas, location.href); }catch(e){ if(qrUrl) qrUrl.textContent='__QR_ERR__'; }
      }
      qrBox.classList.add('open');
    });
    if(qrClose) qrClose.addEventListener('click', function(){ qrBox.classList.remove('open'); });
    if(qrBox) qrBox.addEventListener('click', function(e){ if(e.target===qrBox) qrBox.classList.remove('open'); });
    document.addEventListener('keydown', function(e){ if(e.key==='Escape' && qrBox) qrBox.classList.remove('open'); });
  }

  var c=document.getElementById('stars'); if(!c) return;
  var x=c.getContext('2d'), W=0, H=0, stars=[], dpr=Math.min(window.devicePixelRatio||1,2);
  function resize(){
    W=c.width=Math.floor(window.innerWidth*dpr); H=c.height=Math.floor(window.innerHeight*dpr);
    c.style.width=window.innerWidth+'px'; c.style.height=window.innerHeight+'px';
    stars=[]; var n=Math.min(170, Math.floor(window.innerWidth*window.innerHeight/9000));
    for(var i=0;i<n;i++) stars.push({x:Math.random()*W, y:Math.random()*H, r:(Math.random()*1.3+0.3)*dpr, p:Math.random()*6.283, s:Math.random()*0.9+0.2, v:Math.random()*0.05+0.015});
  }
  function draw(t){
    x.clearRect(0,0,W,H);
    for(var i=0;i<stars.length;i++){
      var s=stars[i]; s.y-=s.v*dpr; if(s.y<-2) s.y=H+2;
      var a=0.3+0.7*Math.abs(Math.sin(t/1100*s.s+s.p));
      x.beginPath(); x.arc(s.x, s.y, s.r, 0, 6.283);
      x.fillStyle='rgba(206,222,255,'+a.toFixed(2)+')'; x.fill();
    }
    requestAnimationFrame(draw);
  }
  window.addEventListener('resize', resize); resize(); requestAnimationFrame(draw);

  var lb=document.getElementById('lightbox'), lbImg=document.getElementById('lb-img'), lbCap=document.getElementById('lb-cap'), lbPop=lb ? lb.querySelector('.lb-pop') : null;
  if(lb && lbImg){
    var zoom=document.querySelectorAll('img.zoomable');
    for(var i=0;i<zoom.length;i++){
      zoom[i].addEventListener('click', function(){
        lbImg.src=this.src; lbImg.classList.remove('zoomed'); if(lbPop) lbPop.classList.remove('zoom');
        var cap=this.parentNode ? this.parentNode.querySelector('figcaption') : null;
        if(lbCap) lbCap.innerHTML = cap ? cap.innerHTML : '';
        lb.classList.add('open');
      });
    }
    lbImg.addEventListener('click', function(e){ e.stopPropagation(); var z=lbImg.classList.toggle('zoomed'); if(lbPop) lbPop.classList.toggle('zoom', z); });
    lb.addEventListener('click', function(e){ if(e.target===lb || e.target.id==='lb-close') lb.classList.remove('open'); });
    document.addEventListener('keydown', function(e){ if(e.key==='Escape') lb.classList.remove('open'); });
  }
  if('IntersectionObserver' in window){
    var links=document.querySelectorAll('.nav-links .chip');
    var obs=new IntersectionObserver(function(es){
      es.forEach(function(en){
        if(en.isIntersecting){
          for(var i=0;i<links.length;i++){
            links[i].classList.toggle('active', links[i].getAttribute('href')==='#'+en.target.id);
          }
        }
      });
    },{rootMargin:'-45% 0px -50% 0px'});
    var secs=document.querySelectorAll('header[id], section[id]');
    for(var j=0;j<secs.length;j++) obs.observe(secs[j]);
  }
})();
";
    }
}
