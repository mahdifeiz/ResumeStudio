using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ResumeStudio
{
    static class Program
    {
        [DllImport("kernel32.dll")]
        static extern bool AttachConsole(int processId);

        [STAThread]
        static int Main(string[] args)
        {
            // Command line mode (no window):
            //   ResumeStudio.exe --sample <out.json>
            //   ResumeStudio.exe --export <project.json> <out.html>
            if (args.Length > 0 && (args[0] == "--export" || args[0] == "--sample"))
            {
                AttachConsole(-1);
                try
                {
                    if (args[0] == "--sample" && args.Length >= 2)
                    {
                        ResumeIO.Save(args[1], ResumeIO.CreateSample());
                        Console.WriteLine("sample saved: " + args[1]);
                        return 0;
                    }
                    if (args[0] == "--export" && args.Length >= 3)
                    {
                        ResumeData d = ResumeIO.Load(args[1]);
                        List<string> warnings = HtmlGenerator.Generate(d, args[2]);
                        Console.WriteLine("html saved: " + args[2]);
                        foreach (string w in warnings) Console.WriteLine("warning: " + w);
                        return 0;
                    }
                    Console.WriteLine("usage: ResumeStudio.exe --sample <out.json>");
                    Console.WriteLine("       ResumeStudio.exe --export <project.json> <out.html>");
                    return 1;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("error: " + ex.Message);
                    return 2;
                }
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            string openPath = args.Length > 0 ? args[0] : null;
            Application.Run(new MainForm(openPath));
            return 0;
        }
    }
}
