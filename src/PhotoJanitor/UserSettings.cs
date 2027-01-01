using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using log4net;

namespace PhotoJanitor
{
    /// <summary>
    /// What the application remembers between sessions, stored in a text file with one key=value per line.
    /// </summary>
    public class UserSettings
    {
        private const int MaxRecent = 10;

        private static readonly ILog Log = LogManager.GetLogger(typeof(UserSettings));

        private readonly string _path;
        private readonly Dictionary<string, string> _values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        private UserSettings(string path)
        {
            _path = path;
        }

        /// <summary>
        /// The SettingsFile setting (relative to the folder of the application), or by default the folder of the user.
        /// </summary>
        public static string DefaultPath
        {
            get
            {
                var configured = ConfigurationManager.AppSettings["SettingsFile"];
                return string.IsNullOrWhiteSpace(configured)
                    ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PhotoJanitor", "Settings.txt")
                    : Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, Environment.ExpandEnvironmentVariables(configured)));
            }
        }

        /// <summary>
        /// A file that cannot be read gives empty settings: it must never stop the application from starting.
        /// </summary>
        public static UserSettings Load(string path)
        {
            var settings = new UserSettings(path);
            try
            {
                if (File.Exists(path))
                {
                    foreach (var line in File.ReadAllLines(path, Encoding.UTF8))
                    {
                        var separator = line.IndexOf('=');
                        if (separator > 0)
                        {
                            settings._values[line.Substring(0, separator)] = line.Substring(separator + 1);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Warn($"Could not read the settings of {path}: {ex.Message}");
            }
            return settings;
        }

        public string Get(string key)
        {
            return _values.TryGetValue(key, out var value) ? value : null;
        }

        public bool GetBool(string key, bool fallback)
        {
            return bool.TryParse(Get(key), out var value) ? value : fallback;
        }

        public int GetInt(string key, int fallback)
        {
            return int.TryParse(Get(key), NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) ? value : fallback;
        }

        public double GetDouble(string key, double fallback)
        {
            return double.TryParse(Get(key), NumberStyles.Float, CultureInfo.InvariantCulture, out var value) ? value : fallback;
        }

        public void Set(string key, object value)
        {
            _values[key] = Convert.ToString(value, CultureInfo.InvariantCulture);
        }

        public List<string> GetList(string key)
        {
            return Enumerable.Range(0, MaxRecent)
                .Select(i => Get($"{key}.{i}"))
                .Where(value => !string.IsNullOrEmpty(value))
                .ToList();
        }

        public void SetList(string key, IEnumerable<string> values)
        {
            var list = values.Take(MaxRecent).ToList();
            for (var i = 0; i < MaxRecent; i++)
            {
                if (i < list.Count)
                {
                    _values[$"{key}.{i}"] = list[i];
                }
                else
                {
                    _values.Remove($"{key}.{i}");
                }
            }
        }

        /// <summary>
        /// The most recently used goes first, without repetitions.
        /// </summary>
        public static List<string> AddRecent(IEnumerable<string> recent, string value)
        {
            return new[] { value }
                .Concat(recent.Where(r => !string.Equals(r, value, StringComparison.OrdinalIgnoreCase)))
                .Take(MaxRecent)
                .ToList();
        }

        public void Save()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_path));
            File.WriteAllLines(_path, _values.OrderBy(v => v.Key).Select(v => $"{v.Key}={v.Value}"), Encoding.UTF8);
        }
    }
}
