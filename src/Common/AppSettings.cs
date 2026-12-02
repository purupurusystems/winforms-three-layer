using System;
using System.IO;

namespace Purupuru.ThreeLayer.Common
{
    /// <summary>
    /// Settings read from app.ini next to the executable.
    /// Common knows that a "connection string" exists as text. It does not know what to do with it.
    /// </summary>
    public sealed class AppSettings
    {
        /// <summary>"Fake" (in-memory, no database needed) or "SqlServer".</summary>
        public string Provider { get; private set; }

        public string ConnectionString { get; private set; }

        public static AppSettings Load()
        {
            return Load(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "app.ini"));
        }

        public static AppSettings Load(string iniPath)
        {
            var ini = IniFile.Load(iniPath);
            return new AppSettings
            {
                Provider = ini.Get("Database", "Provider", "Fake"),
                ConnectionString = ini.Get("Database", "ConnectionString", "")
            };
        }
    }
}
