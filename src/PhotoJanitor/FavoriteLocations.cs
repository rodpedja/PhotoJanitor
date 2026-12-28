using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using log4net;

namespace PhotoJanitor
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
                    ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PhotoJanitor", "FavoriteLocations.txt")
                    : Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, Environment.ExpandEnvironmentVariables(configured)));
            }
        }

        /// <summary>
        /// Sorted by name.
        /// </summary>
        public List<FavoriteLocation> Items { get; } = new List<FavoriteLocation>();

        /// <summary>
        /// Favorites of the default file, including the ones saved when the application was called Media Manager.
        /// </summary>
        public static FavoriteLocations LoadDefault()
        {
            var path = DefaultPath;
            var oldPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MediaManager", "FavoriteLocations.txt");
            if (MigrateOldFile(oldPath, path))
            {
                Log.Info($"Favorite locations copied from {oldPath} to {path}");
            }
            return Load(path);
        }

        /// <summary>
        /// Copies the file of the previous version if the new one does not exist yet. It is copied and not moved,
        /// so the previous version keeps its favorites.
        /// </summary>
        public static bool MigrateOldFile(string oldPath, string newPath)
        {
            if (File.Exists(newPath) || !File.Exists(oldPath))
            {
                return false;
            }
            Directory.CreateDirectory(Path.GetDirectoryName(newPath));
            File.Copy(oldPath, newPath);
            return true;
        }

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
            var lines = new List<string> { "# PhotoJanitor favorite locations: name=latitude, longitude" };
            lines.AddRange(Items.Select(f => $"{f.Name}={ExifEditor.FormatCoordinates(f.Latitude, f.Longitude)}"));
            File.WriteAllLines(_path, lines, Encoding.UTF8);
        }
    }
}
