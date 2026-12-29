using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace ResumeStudio
{
    /// <summary>Builds a standalone RTL HTML resume file from ResumeData.</summary>
    public static class HtmlGenerator
    {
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

        public static List<string> Generate(ResumeData d, string outputPath)
        {
            List<string> warnings = new List<string>();
            string full = Path.GetFullPath(outputPath);
            string outDir = Path.GetDirectoryName(full);
            if (!string.IsNullOrEmpty(outDir) && !Directory.Exists(outDir)) Directory.CreateDirectory(outDir);

            string accent = NormalizeAccent(d.Accent);
            string name = string.IsNullOrWhiteSpace(d.Name) ? "رزومه" : d.Name.Trim();
            string title = d.Title ?? "";
            string tagline = d.Tagline ?? "";

            List<SectionState> visible = new List<SectionState>();
            foreach (SectionState s in d.Sections) if (s.Visible) visible.Add(s);

            bool showContact = false;
            foreach (SectionState s in visible) if (s.Key == "contact") showContact = true;

            // Build section bodies first, so the nav only lists sections that really have content.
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
            sb.Append("<!DOCTYPE html>\n<html lang=\"fa\" dir=\"rtl\">\n<head>\n");
            sb.Append("<meta charset=\"utf-8\" />\n");
            sb.Append("<meta name=\"viewport\" content=\"width=device-width, initial-scale=1\" />\n");
            sb.Append("<script>try{if(localStorage.getItem('resume-theme')==='light')document.documentElement.setAttribute('data-theme','light');}catch(e){}</script>\n");
            sb.Append("<title>").Append(E(name + (title.Length > 0 ? " | " + title : ""))).Append("</title>\n");
            sb.Append("<link rel=\"preconnect\" href=\"https://fonts.googleapis.com\" />\n");
            sb.Append("<link rel=\"preconnect\" href=\"https://fonts.gstatic.com\" crossorigin />\n");
            sb.Append("<link href=\"https://fonts.googleapis.com/css2?family=Vazirmatn:wght@300;400;500;600;700;800&display=swap\" rel=\"stylesheet\" />\n");
            sb.Append("<style>\n");
            sb.Append(Css.Replace("__ACCENT__", accent));
            sb.Append("</style>\n</head>\n<body>\n");
            sb.Append("<canvas id=\"stars\" aria-hidden=\"true\"></canvas>\n");
            sb.Append("<div class=\"glow a\" aria-hidden=\"true\"></div>\n<div class=\"glow b\" aria-hidden=\"true\"></div>\n<div class=\"bg-grid\" aria-hidden=\"true\"></div>\n");

            // ---- top navigation ----
            sb.Append("<nav class=\"topnav\"><div class=\"inner\"><div class=\"nav-links\">\n");
            if (showContact) sb.Append("<a class=\"chip\" href=\"#sec-contact\">\u2709\uFE0F تماس با من</a>\n");
            foreach (SectionState s in rendered)
            {
                string icon = IconOf(s.Key);
                sb.Append("<a class=\"chip\" href=\"#sec-").Append(s.Key).Append("\">").Append(icon).Append(" ").Append(E(s.Title)).Append("</a>\n");
            }
            sb.Append("</div><button id=\"theme-btn\" class=\"btn ghost\" type=\"button\" aria-label=\"تغییر تم روشن و تیره\">\u2600\uFE0F تم روشن</button><button class=\"btn\" type=\"button\" onclick=\"window.print()\">\uD83D\uDDA8\uFE0F چاپ / PDF</button></div></nav>\n");

            sb.Append("<main class=\"wrap\">\n");

            // ---- hero ----
            sb.Append("<header id=\"sec-contact\" class=\"hero card\">\n");
            if (d.ShowPhoto)
            {
                string photo = PhotoUrl(d.Photo, outDir, warnings);
                if (photo != null)
                    sb.Append("<div class=\"avatar\"><img class=\"zoomable\" src=\"").Append(E(photo)).Append("\" alt=\"").Append(E(name)).Append("\" title=\"برای بزرگنمایی کلیک کنید\" /></div>\n");
                else
                {
                    string initial = name.Length > 0 ? name.Substring(0, 1) : "ر";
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

            // ---- sections ----
            foreach (SectionState s in rendered)
            {
                sb.Append("<section class=\"card\" id=\"sec-").Append(s.Key).Append("\">\n");
                sb.Append("<h2 class=\"sec-title\"><span class=\"ico\">").Append(IconOf(s.Key)).Append("</span><span>").Append(E(s.Title)).Append("</span></h2>\n");
                sb.Append(bodies[s.Key]);
                sb.Append("</section>\n");
            }

            // ---- footer ----
            sb.Append("<footer>");
            string footer = (d.Footer ?? "").Trim();
            if (footer.Length > 0) sb.Append("<p>").Append(E(footer)).Append("</p>");
            sb.Append("<p>\u00A9 ").Append(DateTime.Now.Year.ToString(CultureInfo.InvariantCulture)).Append(" ").Append(E(name)).Append("</p>");
            sb.Append("</footer>\n");
            sb.Append("</main>\n");

            sb.Append("<div id=\"lightbox\" role=\"dialog\" aria-modal=\"true\" aria-label=\"نمایش تصویر\"><div class=\"lb-pop\"><button id=\"lb-close\" class=\"close\" type=\"button\" aria-label=\"بستن\">\u2715</button><img id=\"lb-img\" alt=\"\" /><div id=\"lb-cap\" class=\"cap\"></div></div></div>\n");

            sb.Append("<script>\n");
            sb.Append(Script);
            sb.Append("</script>\n</body>\n</html>\n");

            File.WriteAllText(full, sb.ToString(), new UTF8Encoding(false));
            return warnings;
        }

        static string IconOf(string key)
        {
            string icon;
            return Icons.TryGetValue(key, out icon) ? icon : "\u2728";
        }

        static bool IsExternal(string url)
        {
            return url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || url.StartsWith("https://", StringComparison.OrdinalIgnoreCase);
        }

        static string NormalizeAccent(string accent)
        {
            if (!string.IsNullOrEmpty(accent) && Regex.IsMatch(accent.Trim(), "^#([0-9a-fA-F]{3}|[0-9a-fA-F]{6}|[0-9a-fA-F]{8})$"))
                return accent.Trim();
            return "#7c5cff";
        }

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

        static string TextWithBreaks(string s)
        {
            return E((s ?? "").Trim()).Replace("\r\n", "\n").Replace("\n", "<br />");
        }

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

        static string PhotoUrl(string photo, string outDir, List<string> warnings)
        {
            if (string.IsNullOrWhiteSpace(photo)) return null;
            string p = photo.Trim();
            if (p.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || p.StartsWith("https://", StringComparison.OrdinalIgnoreCase) || p.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
                return p;
            if (!File.Exists(p))
            {
                warnings.Add("فایل عکس پروفایل پیدا نشد: " + p);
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
                warnings.Add("خطا در کپی عکس پروفایل: " + ex.Message);
                return null;
            }
        }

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

        static string RenderSummary(ResumeData d)
        {
            if (string.IsNullOrWhiteSpace(d.Summary)) return "";
            return "<p class=\"lead\">" + TextWithBreaks(d.Summary) + "</p>\n";
        }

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
                    warnings.Add("فایل رسانه پیدا نشد: " + src);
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
                        warnings.Add("خطا در خواندن " + src + ": " + ex.Message);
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
                        warnings.Add("خطا در کپی " + src + ": " + ex.Message);
                        continue;
                    }
                }

                string cap = string.IsNullOrWhiteSpace(m.Caption) ? "" : "<figcaption>" + TextWithBreaks(m.Caption) + "</figcaption>";
                if (isVideo)
                    sb.Append("<figure><video controls preload=\"metadata\" src=\"").Append(E(url)).Append("\"></video>").Append(cap).Append("</figure>\n");
                else
                    sb.Append("<figure><img class=\"zoomable\" src=\"").Append(E(url)).Append("\" alt=\"").Append(E((m.Caption ?? "").Trim())).Append("\" title=\"برای بزرگنمایی کلیک کنید\" loading=\"lazy\" />").Append(cap).Append("</figure>\n");
                rendered++;
            }
            sb.Append("</div>\n");
            return rendered > 0 ? sb.ToString() : "";
        }

        // ---------------- static CSS / JS ----------------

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
@media (max-width:600px){.card{padding:20px 18px;border-radius:18px}.hero{padding:30px 18px 24px}.hero h1{font-size:1.55rem}.wrap{padding:18px 12px 30px}}
@media print{
  :root{--accent:#2b2b2b;--bg:#fff;--text:#111;--muted:#555;--line:#d5d5d5;--card:#fff;--text-soft:#222;--text-strong:#222;--tag-text:#222;--surface:#fff;--surface-2:#f4f4f4;--nav:#fff;--chip-hover:#111;--hero-b:#fff;--initials-bg:#eee;--pop:#fff;--lb-bg:transparent;--shadow:none;--grid-dot:transparent}
  #stars,.glow,.bg-grid,.topnav,#lightbox{display:none!important}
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

        const string Script = @"
(function(){
  var root=document.documentElement, tbtn=document.getElementById('theme-btn');
  function themeLabel(light){ if(tbtn) tbtn.textContent = light ? '\uD83C\uDF19 تم تیره' : '\u2600\uFE0F تم روشن'; }
  function setTheme(light, save){
    if(light) root.setAttribute('data-theme','light'); else root.removeAttribute('data-theme');
    themeLabel(light);
    if(save){ try{ localStorage.setItem('resume-theme', light ? 'light' : 'dark'); }catch(e){} }
  }
  setTheme(root.getAttribute('data-theme')==='light', false);
  if(tbtn) tbtn.addEventListener('click', function(){ setTheme(root.getAttribute('data-theme')!=='light', true); });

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
