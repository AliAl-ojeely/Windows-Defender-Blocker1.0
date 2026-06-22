using System;
using System.IO;

namespace WindowsDefenderBlocker_1._0
{
    public static class Logger
    {
        private static readonly string logDirectory;
        private static readonly string logFilePath;
        private static readonly object lockObject = new object();

        static Logger()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            logDirectory = Path.Combine(appData, "WindowsDefenderBlocker");
            logFilePath = Path.Combine(logDirectory, "logs.txt");

            if (!Directory.Exists(logDirectory))
                Directory.CreateDirectory(logDirectory);
        }

        public static void Log(string message, bool isError = false)
        {
            lock (lockObject)
            {
                try
                {
                    string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    string logEntry = $"[{timestamp}] {(isError ? "ERROR" : "INFO")}: {message}";
                    File.AppendAllText(logFilePath, logEntry + Environment.NewLine);
                }
                catch { } // ignore logging errors
            }
        }

        public static void LogError(string message)
        {
            Log(message, true);
        }

        public static void LogRegistryChange(string keyPath, string valueName, string valueData, string action)
        {
            Log($"Registry {action}: {keyPath}\\{valueName} = {valueData}");
        }
    }
}