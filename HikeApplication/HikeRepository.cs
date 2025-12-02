using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace HikeApplication
{
    public class HikeRepository
    {
        private SQLiteAsyncConnection _database;

        public HikeRepository()
        {
            InitializeDatabase();
        }

        private async void InitializeDatabase()
        {
            try
            {
                if (_database == null)
                {
                    string dbPath = Path.Combine(FileSystem.AppDataDirectory, "mhike.db3");
                    _database = new SQLiteAsyncConnection(dbPath);
                    await _database.CreateTableAsync<Hike>();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Database initialization failed: {ex.Message}");
            }
        }

        public async Task<int> AddHikeAsync(Hike hike)
        {
            try
            {
                return await _database.InsertAsync(hike);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Add hike failed: {ex.Message}");
                return -1;
            }
        }

        public async Task<List<Hike>> GetAllHikesAsync()
        {
            try
            {
                return await _database.Table<Hike>().OrderByDescending(h => h.CreatedAt).ToListAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Get all hikes failed: {ex.Message}");
                return new List<Hike>();
            }
        }

        public async Task<Hike> GetHikeByIdAsync(int id)
        {
            try
            {
                return await _database.Table<Hike>().Where(h => h.Id == id).FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Get hike by ID failed: {ex.Message}");
                return null;
            }
        }

        public async Task<int> UpdateHikeAsync(Hike hike)
        {
            try
            {
                return await _database.UpdateAsync(hike);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Update hike failed: {ex.Message}");
                return -1;
            }
        }

        public async Task<int> DeleteHikeAsync(int id)
        {
            try
            {
                var hike = await GetHikeByIdAsync(id);
                if (hike != null)
                {
                    return await _database.DeleteAsync(hike);
                }
                return -1;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Delete hike failed: {ex.Message}");
                return -1;
            }
        }

        public async Task<int> DeleteAllHikesAsync()
        {
            try
            {
                return await _database.DeleteAllAsync<Hike>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Delete all hikes failed: {ex.Message}");
                return -1;
            }
        }

        public async Task<List<Hike>> SearchHikesAsync(SearchPreferences preferences)
        {
            try
            {
                var allHikes = await GetAllHikesAsync();

                // Apply filters
                var filteredHikes = allHikes.AsEnumerable();

                // Text search across multiple fields
                if (!string.IsNullOrWhiteSpace(preferences.SearchText))
                {
                    filteredHikes = filteredHikes.Where(h =>
                        (h.Name?.Contains(preferences.SearchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
                        (h.Location?.Contains(preferences.SearchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
                        (h.Description?.Contains(preferences.SearchText, StringComparison.OrdinalIgnoreCase) ?? false));
                }

                // Filter by difficulty
                if (!string.IsNullOrWhiteSpace(preferences.Difficulty))
                {
                    filteredHikes = filteredHikes.Where(h => h.Difficulty == preferences.Difficulty);
                }

                // Filter by weather
                if (!string.IsNullOrWhiteSpace(preferences.Weather))
                {
                    filteredHikes = filteredHikes.Where(h => h.Weather == preferences.Weather);
                }

                // Filter by parking
                if (!string.IsNullOrWhiteSpace(preferences.Parking))
                {
                    filteredHikes = filteredHikes.Where(h => h.Parking == preferences.Parking);
                }

                // Filter by length range
                if (preferences.MinLength.HasValue)
                {
                    filteredHikes = filteredHikes.Where(h => h.Length >= preferences.MinLength.Value);
                }
                if (preferences.MaxLength.HasValue)
                {
                    filteredHikes = filteredHikes.Where(h => h.Length <= preferences.MaxLength.Value);
                }

                // Filter by number of hikers
                if (preferences.MinHikers.HasValue)
                {
                    filteredHikes = filteredHikes.Where(h => h.Hikers.HasValue && h.Hikers >= preferences.MinHikers.Value);
                }

                // Filter by date range
                if (preferences.StartDate.HasValue)
                {
                    filteredHikes = filteredHikes.Where(h => h.Date >= preferences.StartDate.Value.Date);
                }
                if (preferences.EndDate.HasValue)
                {
                    filteredHikes = filteredHikes.Where(h => h.Date <= preferences.EndDate.Value.Date);
                }

                return filteredHikes.OrderByDescending(h => h.CreatedAt).ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Search hikes failed: {ex.Message}");
                return new List<Hike>();
            }
        }

        // Save and load search preferences
        public async Task SaveSearchPreferencesAsync(SearchPreferences preferences)
        {
            try
            {
                var json = JsonSerializer.Serialize(preferences);
                await SecureStorage.SetAsync("saved_search_preferences", json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving preferences: {ex.Message}");
            }
        }

        public async Task<SearchPreferences> LoadSearchPreferencesAsync()
        {
            try
            {
                var json = await SecureStorage.GetAsync("saved_search_preferences");
                if (!string.IsNullOrEmpty(json))
                {
                    return JsonSerializer.Deserialize<SearchPreferences>(json);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading preferences: {ex.Message}");
            }
            return new SearchPreferences();
        }
    }
}