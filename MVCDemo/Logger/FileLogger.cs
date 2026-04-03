using System;
using System.IO;

namespace MVCDemo.Logger
{
    public class FileLogger
    {
        private static FileLogger _fileLogger = new FileLogger();
        private FileLogger() { }

        public static FileLogger CurrentLogger
        {
            get { return _fileLogger; }
        }

        // Synchronize file access to avoid concurrent write conflicts.
        private static readonly object _sync = new object();

        public void Log(string message)
        {
            /*
             // Original implementation (kept for reference):
             string path = "C:\\Log\\Log.txt";

             // Ensure directory exists; FileStream will not create missing directories.
             string? dir = Path.GetDirectoryName(path);
             if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
             {
                 Directory.CreateDirectory(dir);
             }

             // Use append mode and proper disposal to avoid locking and resource leaks.
             using (var stream = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.Read))
             using (var writer = new StreamWriter(stream))
             {
                 writer.WriteLine("Logged at " + DateTime.Now.ToString() + " - " + message);
             }
            */

            // New resilient implementation:
            // - Uses an application-local Logs directory (avoids requiring C:\ root access)
            // - Ensures the directory exists
            // - Synchronizes access to the file
            // - Swallows any exceptions to avoid breaking the request pipeline
            try
            {
                string logDir = Path.Combine(AppContext.BaseDirectory, "Logs");
                string path = Path.Combine(logDir, "Log.txt");

                if (!Directory.Exists(logDir))
                {
                    Directory.CreateDirectory(logDir);
                }

                string line = $"Logged at {DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} - {message}" + Environment.NewLine;

                lock (_sync)
                {
                    // AppendAllText is simple and adequate here; use FileShare.Read to allow other processes to read the file.
                    File.AppendAllText(path, line);
                }
            }
            catch
            {
                // Intentionally swallow exceptions. Logging must not break the request pipeline.
            }
        }
    }
}
