using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace ResumeStudio
{
    /// <summary>
    /// خواننده و نویسنده ساده JSON تا برنامه به کتابخانه بیرونی نیاز نداشته باشد.
    /// </summary>
    public static class Json
    {
        /// <summary>متن JSON را می‌خواند و به شیء تبدیل می‌کند (دیکشنری، فهرست، رشته، عدد یا بولی).</summary>
        public static object Parse(string text)
        {
            int i = 0;
            object v = ParseValue(text, ref i);
            SkipWs(text, ref i);
            // اگر بعد از پایان مقدار هنوز کاراکتری مانده باشد، فایل معتبر نیست.
            if (i < text.Length) throw new FormatException("JSON: extra characters at position " + i.ToString(CultureInfo.InvariantCulture));
            return v;
        }

        /// <summary>شیء را به متن JSON با قالب‌بندی خوانا تبدیل می‌کند.</summary>
        public static string Serialize(object v)
        {
            StringBuilder sb = new StringBuilder();
            WriteValue(sb, v, 0);
            sb.Append("\n");
            return sb.ToString();
        }

        // ---------------- بخش نوشتن ----------------

        /// <summary>تو رفتگی هر سطح از JSON را اضافه می‌کند.</summary>
        static void Indent(StringBuilder sb, int level)
        {
            sb.Append(' ', level * 2);
        }

        /// <summary>یک مقدار را بر اساس نوع آن به JSON می‌نویسد.</summary>
        static void WriteValue(StringBuilder sb, object v, int level)
        {
            // مقدار خالی.
            if (v == null) { sb.Append("null"); return; }

            // رشته.
            string s = v as string;
            if (s != null) { WriteString(sb, s); return; }

            // عدد صحیح و اعشاری.
            if (v is bool) { sb.Append(((bool)v) ? "true" : "false"); return; }
            if (v is int) { sb.Append(((int)v).ToString(CultureInfo.InvariantCulture)); return; }
            if (v is double) { sb.Append(((double)v).ToString("R", CultureInfo.InvariantCulture)); return; }

            // شیء (دیکشنری).
            Dictionary<string, object> d = v as Dictionary<string, object>;
            if (d != null)
            {
                if (d.Count == 0) { sb.Append("{}"); return; }
                sb.Append("{\n");
                int i = 0;
                foreach (KeyValuePair<string, object> kv in d)
                {
                    Indent(sb, level + 1);
                    WriteString(sb, kv.Key);
                    sb.Append(": ");
                    WriteValue(sb, kv.Value, level + 1);
                    i++;
                    // ویرگول بین اعضا، به جز آخرین عضو.
                    if (i < d.Count) sb.Append(",");
                    sb.Append("\n");
                }
                Indent(sb, level);
                sb.Append("}");
                return;
            }

            // آرایه (فهرست).
            List<object> l = v as List<object>;
            if (l != null)
            {
                if (l.Count == 0) { sb.Append("[]"); return; }
                sb.Append("[\n");
                for (int i = 0; i < l.Count; i++)
                {
                    Indent(sb, level + 1);
                    WriteValue(sb, l[i], level + 1);
                    if (i < l.Count - 1) sb.Append(",");
                    sb.Append("\n");
                }
                Indent(sb, level);
                sb.Append("]");
                return;
            }

            // نوع پشتیبانی‌نشده.
            throw new FormatException("JSON: unsupported value type " + v.GetType().Name);
        }

        /// <summary>یک رشته را با escape کردن کاراکترهای ویژه داخل گیومه می‌نویسد.</summary>
        static void WriteString(StringBuilder sb, string s)
        {
            sb.Append('"');
            foreach (char c in s)
            {
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    case '\b': sb.Append("\\b"); break;
                    case '\f': sb.Append("\\f"); break;
                    default:
                        // کاراکترهای کنترلی و جداکننده‌های خط یونیکد به صورت \uXXXX نوشته می‌شوند.
                        if (c < 0x20 || c == '\u2028' || c == '\u2029')
                            sb.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                        else
                            sb.Append(c);
                        break;
                }
            }
            sb.Append('"');
        }

        // ---------------- بخش خواندن ----------------

        /// <summary>فاصله‌ها، تب‌ها، خطوط جدید و BOM را رد می‌کند.</summary>
        static void SkipWs(string s, ref int i)
        {
            while (i < s.Length && (s[i] == ' ' || s[i] == '\t' || s[i] == '\r' || s[i] == '\n' || s[i] == '\uFEFF')) i++;
        }

        /// <summary>کلمه‌ای مثل true یا false یا null را در متن پیدا می‌کند و نشانگر را جلو می‌برد.</summary>
        static bool MatchWord(string s, ref int i, string word)
        {
            if (i + word.Length > s.Length) return false;
            if (string.CompareOrdinal(s, i, word, 0, word.Length) != 0) return false;
            i += word.Length;
            return true;
        }

        /// <summary>یک مقدار JSON را از متن می‌خواند و بر اساس کاراکتر اول نوع آن را تشخیص می‌دهد.</summary>
        static object ParseValue(string s, ref int i)
        {
            SkipWs(s, ref i);
            if (i >= s.Length) throw new FormatException("JSON: unexpected end of text");
            char c = s[i];
            if (c == '{') return ParseObject(s, ref i);
            if (c == '[') return ParseArray(s, ref i);
            if (c == '"') return ParseString(s, ref i);
            if (c == 't') { if (MatchWord(s, ref i, "true")) return true; throw new FormatException("JSON: bad literal at " + i.ToString(CultureInfo.InvariantCulture)); }
            if (c == 'f') { if (MatchWord(s, ref i, "false")) return false; throw new FormatException("JSON: bad literal at " + i.ToString(CultureInfo.InvariantCulture)); }
            if (c == 'n') { if (MatchWord(s, ref i, "null")) return null; throw new FormatException("JSON: bad literal at " + i.ToString(CultureInfo.InvariantCulture)); }
            return ParseNumber(s, ref i);
        }

        /// <summary>یک شیء JSON (بین آکولاد) را می‌خواند و به دیکشنری تبدیل می‌کند.</summary>
        static Dictionary<string, object> ParseObject(string s, ref int i)
        {
            Dictionary<string, object> d = new Dictionary<string, object>();
            i++; // رد کردن {
            SkipWs(s, ref i);
            // شیء خالی.
            if (i < s.Length && s[i] == '}') { i++; return d; }
            while (true)
            {
                SkipWs(s, ref i);
                // انتظار کلید رشته‌ای.
                if (i >= s.Length || s[i] != '"') throw new FormatException("JSON: expected key at " + i.ToString(CultureInfo.InvariantCulture));
                string key = ParseString(s, ref i);
                SkipWs(s, ref i);
                // انتظار دو نقطه بعد از کلید.
                if (i >= s.Length || s[i] != ':') throw new FormatException("JSON: expected ':' at " + i.ToString(CultureInfo.InvariantCulture));
                i++;
                d[key] = ParseValue(s, ref i);
                SkipWs(s, ref i);
                if (i >= s.Length) throw new FormatException("JSON: unexpected end of object");
                // ویرگول یعنی عضو بعدی، آکولاد یعنی پایان شیء.
                if (s[i] == ',') { i++; continue; }
                if (s[i] == '}') { i++; return d; }
                throw new FormatException("JSON: expected ',' or '}' at " + i.ToString(CultureInfo.InvariantCulture));
            }
        }

        /// <summary>یک آرایه JSON (بین کروشه) را می‌خواند و به فهرست تبدیل می‌کند.</summary>
        static List<object> ParseArray(string s, ref int i)
        {
            List<object> l = new List<object>();
            i++; // رد کردن [
            SkipWs(s, ref i);
            // آرایه خالی.
            if (i < s.Length && s[i] == ']') { i++; return l; }
            while (true)
            {
                l.Add(ParseValue(s, ref i));
                SkipWs(s, ref i);
                if (i >= s.Length) throw new FormatException("JSON: unexpected end of array");
                // ویرگول یعنی عضو بعدی، کروشه یعنی پایان آرایه.
                if (s[i] == ',') { i++; continue; }
                if (s[i] == ']') { i++; return l; }
                throw new FormatException("JSON: expected ',' or ']' at " + i.ToString(CultureInfo.InvariantCulture));
            }
        }

        /// <summary>یک رشته JSON را می‌خواند و escapeها را به کاراکتر واقعی تبدیل می‌کند.</summary>
        static string ParseString(string s, ref int i)
        {
            StringBuilder sb = new StringBuilder();
            i++; // رد کردن گیومه باز
            while (true)
            {
                if (i >= s.Length) throw new FormatException("JSON: unterminated string");
                char c = s[i++];
                if (c == '"') return sb.ToString();
                // کاراکتر معمولی.
                if (c != '\\') { sb.Append(c); continue; }
                if (i >= s.Length) throw new FormatException("JSON: bad escape");
                char e = s[i++];
                switch (e)
                {
                    case '"': sb.Append('"'); break;
                    case '\\': sb.Append('\\'); break;
                    case '/': sb.Append('/'); break;
                    case 'n': sb.Append('\n'); break;
                    case 'r': sb.Append('\r'); break;
                    case 't': sb.Append('\t'); break;
                    case 'b': sb.Append('\b'); break;
                    case 'f': sb.Append('\f'); break;
                    case 'u':
                        // کد یونیکد چهاررقمی مثل \u06A9.
                        if (i + 4 > s.Length) throw new FormatException("JSON: bad unicode escape");
                        int code;
                        if (!int.TryParse(s.Substring(i, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out code))
                            throw new FormatException("JSON: bad unicode escape");
                        sb.Append((char)code);
                        i += 4;
                        break;
                    default:
                        throw new FormatException("JSON: bad escape \\" + e);
                }
            }
        }

        /// <summary>یک عدد JSON را می‌خواند و به double تبدیل می‌کند.</summary>
        static object ParseNumber(string s, ref int i)
        {
            int start = i;
            // همه کاراکترهای مجاز عدد را جمع می‌کند.
            while (i < s.Length && ("-+.eE0123456789".IndexOf(s[i]) >= 0)) i++;
            if (i == start) throw new FormatException("JSON: unexpected character at " + start.ToString(CultureInfo.InvariantCulture));
            double val;
            if (!double.TryParse(s.Substring(start, i - start), NumberStyles.Float, CultureInfo.InvariantCulture, out val))
                throw new FormatException("JSON: bad number at " + start.ToString(CultureInfo.InvariantCulture));
            return val;
        }
    }
}
