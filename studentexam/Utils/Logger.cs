using System;
using System.IO;

namespace StudentExam.Utils
{
    public static class Logger
    {
        private static readonly object _lock = new();

        public static void Log(string path, string message)
        {
            lock (_lock)
            {
                try
                {
                    using var sw = new StreamWriter(path, append: true);
                    sw.WriteLine($"{DateTime.Now:u} | {message}");
                }
                catch
                {
                    // best-effort logging
                }
            }
        }
    }
}