using System;
using System.Collections.Generic;
using System.IO;

namespace Purupuru.ThreeLayer.Common
{
    /// <summary>
    /// Minimal INI reader: [Section] headers, Key=Value lines, '#' or ';' comments.
    /// Kept tiny on purpose: Common must stay free of SQL and UI, and should not grow a framework.
    /// </summary>
    public sealed class IniFile
    {
        private readonly Dictionary<string, Dictionary<string, string>> _sections =
            new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);

        public static IniFile Load(string path)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException("INI file not found: " + path, path);
            }

            var ini = new IniFile();
            var section = "";
            foreach (var rawLine in File.ReadAllLines(path))
            {
                var line = rawLine.Trim();
                if (line.Length == 0 || line[0] == '#' || line[0] == ';')
                {
                    continue;
                }

                if (line[0] == '[' && line[line.Length - 1] == ']')
                {
                    section = line.Substring(1, line.Length - 2).Trim();
                    continue;
                }

                var eq = line.IndexOf('=');
                if (eq <= 0)
                {
                    continue;
                }

                ini.Set(section, line.Substring(0, eq).Trim(), line.Substring(eq + 1).Trim());
            }

            return ini;
        }

        public string Get(string section, string key, string defaultValue = null)
        {
            Dictionary<string, string> keys;
            string value;
            if (_sections.TryGetValue(section, out keys) && keys.TryGetValue(key, out value))
            {
                return value;
            }

            return defaultValue;
        }

        private void Set(string section, string key, string value)
        {
            Dictionary<string, string> keys;
            if (!_sections.TryGetValue(section, out keys))
            {
                keys = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                _sections[section] = keys;
            }

            keys[key] = value;
        }
    }
}
