using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalReportSystem
{
    public static class Logger
    {
        static string logFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs", "error.log");
        public static void Log(Exception ex)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(logFile) ?? ".");
                File.AppendAllText(logFile, $"[{DateTime.Now}] {ex}\n\n");
            }
            catch {
            }
        }

        public static void LogMessage(string message)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(logFile) ?? ".");
                File.AppendAllText(logFile, $"[{DateTime.Now}] {message}\n");
            }
            catch { }
        }

    }
}
