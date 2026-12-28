using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using log4net;

namespace MediaManager
{
    public class FavoriteLocation
    {
        public string Name { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public override string ToString()
        {
            return Name;
        }
    }

    /// <summary>
    /// Locations saved with a name, because many pictures are taken in the same places. They are stored in a text
    /// file that can also be edited by hand, one location per line: Home=40.41680, -3.70380
    /// </summary>
    public class FavoriteLocations
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(FavoriteLocations));

        private readonly string _path;

        private FavoriteLocations(string path)
        {
            _path = path;
        }

        /// <summary>
        /// The FavoriteLocationsFile setting (relative to the folder of the application), or by default the folder of
        /// the user, so the favorites are kept when a new version is unzipped somewhere else.
        /// </summary>
        public static string DefaultPath
        {
            get
            {
                var configured = ConfigurationManager.AppSettings["FavoriteLocationsFile"];
                return string.IsNullOrWhiteSpace(configured)
                    ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MediaManager", "FavoriteLocations.txt")
                    : Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, Environment.ExpandEnvironmentVariables(configured)));
            }
        }

        /// <summary>
        /// Sorted by name.
        /// </summary>
        public List<FavoriteLocation> Items { get; } = new List<FavoriteLocation>();

        public static FavoriteLocations Load(string path)
        {
            var favorites = new FavoriteLocations(path);
            if (!File.Exists(path))
            {
                return favorites;
            }

            foreach (var line in File.ReadAllLines(path, Encoding.UTF8).Select(l => l.Trim()))
            {
                if (line.Length == 0 || line.StartsWith("#"))
                {
                    continue;
                }
                // The name can have "=", the coordinates cannot
                var separator = line.LastIndexOf('=');
                if (separator <= 0 || !ExifEditor.TryParseCoordinates(line.Substring(separator + 1), out var latitude, out var longitude))
                {
                    Log.Warn($"Invalid line in {path} ignored: {line}");
                    continue;
                }
                favorites.Set(line.Substring(0, separator).Trim(), latitude, longitude);
            }
            return favorites;
        }

        public FavoriteLocation Find(string name)
        {
            return Items.FirstOrDefault(f => string.Equals(f.Name, name?.Trim(), StringComparison.CurrentCultureIgnoreCase));
        }

        /// <summary>
        /// Adds the location, or changes its coordinates if there is already one with that name.
        /// </summary>
        public FavoriteLocation Set(string name, double latitude, double longitude)
        {
            var favorite = Find(name);
            if (favorite == null)
            {
                favorite = new FavoriteLocation { Name = name.Trim() };
                Items.Add(favorite);
                Items.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.CurrentCultureIgnoreCase));
            }
            favorite.Latitude = latitude;
            favorite.Longitude = longitude;
            return favorite;
        }

        public bool Remove(string name)
        {
            var favorite = Find(name);
            return favorite != null && Items.Remove(favorite);
        }

        public void Save()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_path));
            var lines = new List<string> { "# Media Manager favorite locations: name=latitude, longitude" };
            lines.AddRange(Items.Select(f => $"{f.Name}={ExifEditor.FormatCoordinates(f.Latitude, f.Longitude)}"));
            File.WriteAllLines(_path, lines, Encoding.UTF8);
        }
    }
}
