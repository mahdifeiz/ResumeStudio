using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ResumeStudio
{
    /// <summary>
    /// نقطه شروع برنامه: اجرای حالت پنجره‌ای یا حالت خط فرمان.
    /// </summary>
    static class Program
    {
        // اتصال به کنسول والد برای نوشتن پیام‌ها در حالت خط فرمان.
        [DllImport("kernel32.dll")]
        static extern bool AttachConsole(int processId);

        /// <summary>ورودی اصلی برنامه.</summary>
        [STAThread]
        static int Main(string[] args)
        {
            // حالت خط فرمان (بدون پنجره):
            //   ResumeStudio.exe --sample <out.json>
            //   ResumeStudio.exe --export <project.json> <out.html>
            if (args.Length > 0 && (args[0] == "--export" || args[0] == "--sample"))
            {
                AttachConsole(-1);
                try
                {
                    // ساخت پروژه نمونه و ذخیره آن در فایل.
                    if (args[0] == "--sample" && args.Length >= 2)
                    {
                        ResumeIO.Save(args[1], ResumeIO.CreateSample());
                        Console.WriteLine("sample saved: " + args[1]);
                        return 0;
                    }

                    // خواندن پروژه و ساخت خروجی HTML.
                    if (args[0] == "--export" && args.Length >= 3)
                    {
                        ResumeData d = ResumeIO.Load(args[1]);
                        List<string> warnings = HtmlGenerator.Generate(d, args[2]);
                        Console.WriteLine("html saved: " + args[2]);
                        foreach (string w in warnings) Console.WriteLine("warning: " + w);
                        return 0;
                    }

                    // راهنمای استفاده وقتی آرگومان‌ها کامل نیستند.
                    Console.WriteLine("usage: ResumeStudio.exe --sample <out.json>");
                    Console.WriteLine("       ResumeStudio.exe --export <project.json> <out.html>");
                    return 1;
                }
                catch (Exception ex)
                {
                    // خطای اجرای خط فرمان.
                    Console.WriteLine("error: " + ex.Message);
                    return 2;
                }
            }

            // حالت معمولی: باز کردن پنجره اصلی برنامه.
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            string openPath = args.Length > 0 ? args[0] : null;
            Application.Run(new MainForm(openPath));
            return 0;
        }
    }
}
