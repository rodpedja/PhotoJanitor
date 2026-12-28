using System;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PhotoJanitor.Tests
{
    [TestClass]
    public class FavoriteLocationsTests
    {
        private string _folder;
        private string _path;

        [TestInitialize]
        public void Setup()
        {
            _folder = Path.Combine(Path.GetTempPath(), "PhotoJanitorTests", Guid.NewGuid().ToString("N"));
            _path = Path.Combine(_folder, "Favorites", "FavoriteLocations.txt");
        }

        [TestCleanup]
        public void Cleanup()
        {
            if (Directory.Exists(_folder))
            {
                Directory.Delete(_folder, true);
            }
        }

        [TestMethod]
        public void Favorites_of_media_manager_are_copied_to_the_new_file()
        {
            var oldPath = Path.Combine(_folder, "MediaManager", "FavoriteLocations.txt");
            Directory.CreateDirectory(Path.GetDirectoryName(oldPath));
            File.WriteAllText(oldPath, "Casa=40.41680, -3.70380");

            Assert.IsTrue(FavoriteLocations.MigrateOldFile(oldPath, _path));

            Assert.AreEqual("Casa", FavoriteLocations.Load(_path).Items.Single().Name);
            // The previous version keeps its favorites
            Assert.IsTrue(File.Exists(oldPath));
        }

        [TestMethod]
        public void Existing_favorites_are_not_replaced_by_the_old_ones()
        {
            var oldPath = Path.Combine(_folder, "MediaManager", "FavoriteLocations.txt");
            Directory.CreateDirectory(Path.GetDirectoryName(oldPath));
            File.WriteAllText(oldPath, "Old=1, 1");
            var favorites = FavoriteLocations.Load(_path);
            favorites.Set("New", 2, 2);
            favorites.Save();

            Assert.IsFalse(FavoriteLocations.MigrateOldFile(oldPath, _path));

            Assert.AreEqual("New", FavoriteLocations.Load(_path).Items.Single().Name);
        }

        [TestMethod]
        public void Without_file_there_are_no_favorites()
        {
            Assert.AreEqual(0, FavoriteLocations.Load(_path).Items.Count);
        }

        [TestMethod]
        public void Favorites_are_saved_and_loaded_sorted_by_name()
        {
            var favorites = FavoriteLocations.Load(_path);
            favorites.Set("Pueblo", 41.65606, -0.87734);
            favorites.Set("Casa", 40.416775, -3.703790);
            favorites.Save();

            var loaded = FavoriteLocations.Load(_path).Items;

            CollectionAssert.AreEqual(new[] { "Casa", "Pueblo" }, loaded.Select(f => f.Name).ToArray());
            Assert.AreEqual(40.41678, loaded[0].Latitude, 0.00001);
            Assert.AreEqual(-3.70379, loaded[0].Longitude, 0.00001);
        }

        [TestMethod]
        public void The_file_can_be_read_and_edited_by_hand()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_path));
            File.WriteAllLines(_path, new[]
            {
                "# comment",
                "",
                "Playa de Las Américas = 28.0583, -16.7314",
                "Casa=Abuela=40.4168,-3.7038",
                "invalid line",
                "Nowhere=200, 10"
            }, Encoding.UTF8);

            var favorites = FavoriteLocations.Load(_path).Items;

            CollectionAssert.AreEqual(new[] { "Casa=Abuela", "Playa de Las Américas" }, favorites.Select(f => f.Name).ToArray());
            Assert.AreEqual(28.0583, favorites[1].Latitude, 0.00001);
        }

        [TestMethod]
        public void Saving_a_name_that_exists_replaces_its_coordinates()
        {
            var favorites = FavoriteLocations.Load(_path);
            favorites.Set("Casa", 1, 1);

            favorites.Set("casa ", 2, 2);

            Assert.AreEqual(1, favorites.Items.Count);
            Assert.AreEqual("Casa", favorites.Items[0].Name);
            Assert.AreEqual(2, favorites.Find("CASA").Latitude);
        }

        [TestMethod]
        public void Removed_favorites_are_not_saved()
        {
            var favorites = FavoriteLocations.Load(_path);
            favorites.Set("Casa", 1, 1);
            favorites.Set("Pueblo", 2, 2);

            Assert.IsTrue(favorites.Remove("casa"));
            Assert.IsFalse(favorites.Remove("Nowhere"));
            favorites.Save();

            CollectionAssert.AreEqual(new[] { "Pueblo" }, FavoriteLocations.Load(_path).Items.Select(f => f.Name).ToArray());
        }

        [TestMethod]
        public void Coordinates_are_saved_with_dot_in_any_language()
        {
            var culture = System.Threading.Thread.CurrentThread.CurrentCulture;
            try
            {
                // Spanish writes decimals with comma
                System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("es-ES");
                var favorites = FavoriteLocations.Load(_path);
                favorites.Set("Casa", 40.416775, -3.703790);
                favorites.Save();
            }
            finally
            {
                System.Threading.Thread.CurrentThread.CurrentCulture = culture;
            }

            StringAssert.Contains(File.ReadAllText(_path), "Casa=40.41678, -3.70379");
        }
    }
}
