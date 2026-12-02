using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using PuneStrayCare.Models;

namespace PuneStrayCare.Services
{
    public class DataService : IDataService
    {
        private readonly string _animalsFilePath = Path.Combine(FileSystem.AppDataDirectory, "animals.json");
        private readonly string _ambulancesFilePath = Path.Combine(FileSystem.AppDataDirectory, "ambulances.json");
        private readonly string _fostersFilePath = Path.Combine(FileSystem.AppDataDirectory, "fosters.json");
        private readonly string _emergenciesFilePath = Path.Combine(FileSystem.AppDataDirectory, "emergencies.json");

        private readonly SemaphoreSlim _lock = new(1, 1);

        private List<StrayAnimal> _animals = new();
        private List<Ambulance> _ambulances = new();
        private List<FosterHome> _fosters = new();
        private List<EmergencyCall> _emergencies = new();

        private string _currentCity = "Pune";
        public string CurrentCity
        {
            get => _currentCity;
            set => _currentCity = string.IsNullOrWhiteSpace(value) ? "Pune" : value.Trim();
        }

        public DataService()
        {
            InitializeData();
        }

        private void InitializeData()
        {
            _animals = LoadOrSeed(_animalsFilePath, GetMockAnimals);
            _ambulances = LoadOrSeed(_ambulancesFilePath, GetMockAmbulances);
            _fosters = LoadOrSeed(_fostersFilePath, GetMockFosters);
            _emergencies = LoadOrSeed(_emergenciesFilePath, GetMockEmergencies);
        }

        private static List<T> LoadOrSeed<T>(string filePath, Func<List<T>> mockFactory)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    var json = File.ReadAllText(filePath);
                    var deserialized = JsonSerializer.Deserialize<List<T>>(json);
                    if (deserialized != null)
                    {
                        return deserialized;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Data Service Load Error ({Path.GetFileName(filePath)}): {ex.Message}");
            }

            var fallbackData = mockFactory();
            try
            {
                SaveAtomic(filePath, fallbackData);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Data Service Seed Error ({Path.GetFileName(filePath)}): {ex.Message}");
            }
            return fallbackData;
        }

        private static void SaveAtomic<T>(string filePath, List<T> items)
        {
            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var tempPath = $"{filePath}.{Guid.NewGuid():N}.tmp";
            try
            {
                var json = JsonSerializer.Serialize(items);
                File.WriteAllText(tempPath, json);
                File.Move(tempPath, filePath, overwrite: true);
            }
            catch
            {
                try
                {
                    if (File.Exists(tempPath))
                    {
                        File.Delete(tempPath);
                    }
                }
                catch
                {
                    // Best-effort temp cleanup
                }
                throw;
            }
        }

        private async Task<List<T>> GetFilteredCopyAsync<T>(
            List<T> source,
            Func<T, string, bool> cityPredicate,
            Func<IEnumerable<T>, IEnumerable<T>>? transform = null)
        {
            await _lock.WaitAsync();
            try
            {
                var activeCity = CurrentCity;
                IEnumerable<T> query = source.Where(item => item != null && cityPredicate(item, activeCity));
                if (transform != null)
                {
                    query = transform(query);
                }
                return query.ToList();
            }
            finally
            {
                _lock.Release();
            }
        }

        private async Task AddItemAsync<T>(List<T> list, string filePath, T item, Action<T, string> assignCity)
        {
            if (item == null) return;

            await _lock.WaitAsync();
            try
            {
                assignCity(item, CurrentCity);
                list.Add(item);
                SaveAtomic(filePath, list);
            }
            finally
            {
                _lock.Release();
            }
        }

        private async Task UpdateItemAsync<T>(List<T> list, string filePath, T item, Func<T, string?> getId)
        {
            if (item == null) return;
            var targetId = getId(item);
            if (string.IsNullOrEmpty(targetId)) return;

            await _lock.WaitAsync();
            try
            {
                var index = list.FindIndex(existing =>
                    existing != null && string.Equals(getId(existing), targetId, StringComparison.Ordinal));
                if (index >= 0)
                {
                    list[index] = item;
                    SaveAtomic(filePath, list);
                }
            }
            finally
            {
                _lock.Release();
            }
        }

        // --- Stray Animals ---
        public async Task<IEnumerable<StrayAnimal>> GetAnimalsAsync()
        {
            return await GetFilteredCopyAsync(
                _animals,
                (a, city) => string.Equals(a.City, city, StringComparison.OrdinalIgnoreCase),
                items => items.OrderByDescending(a => a.SightingDate));
        }

        public Task AddAnimalAsync(StrayAnimal animal)
            => AddItemAsync(_animals, _animalsFilePath, animal, (a, city) => a.City = city);

        public Task UpdateAnimalAsync(StrayAnimal animal)
            => UpdateItemAsync(_animals, _animalsFilePath, animal, a => a.Id);

        // --- Ambulances ---
        public async Task<IEnumerable<Ambulance>> GetAmbulancesAsync()
        {
            return await GetFilteredCopyAsync(
                _ambulances,
                (a, city) => string.Equals(a.City, city, StringComparison.OrdinalIgnoreCase));
        }

        public Task UpdateAmbulanceAsync(Ambulance ambulance)
            => UpdateItemAsync(_ambulances, _ambulancesFilePath, ambulance, a => a.Id);

        // --- Foster Homes ---
        public async Task<IEnumerable<FosterHome>> GetFosterHomesAsync()
        {
            return await GetFilteredCopyAsync(
                _fosters,
                (f, city) => string.Equals(f.City, city, StringComparison.OrdinalIgnoreCase));
        }

        public Task AddFosterHomeAsync(FosterHome home)
            => AddItemAsync(_fosters, _fostersFilePath, home, (h, city) => h.City = city);

        public Task UpdateFosterHomeAsync(FosterHome home)
            => UpdateItemAsync(_fosters, _fostersFilePath, home, h => h.Id);

        // --- Emergencies ---
        public async Task<IEnumerable<EmergencyCall>> GetEmergencyCallsAsync()
        {
            return await GetFilteredCopyAsync(
                _emergencies,
                (e, city) => string.Equals(e.City, city, StringComparison.OrdinalIgnoreCase),
                items => items.OrderByDescending(e => e.ReportTime));
        }

        public Task AddEmergencyCallAsync(EmergencyCall call)
            => AddItemAsync(_emergencies, _emergenciesFilePath, call, (c, city) => c.City = city);

        public Task UpdateEmergencyCallAsync(EmergencyCall call)
            => UpdateItemAsync(_emergencies, _emergenciesFilePath, call, c => c.Id);

        // --- Mock Data Providers ---
        private List<StrayAnimal> GetMockAnimals() => new()
        {
            // Pune
            new StrayAnimal { Id = "1", Species = "Dog", City = "Pune", Name = "Sheru", LastSightedLocation = "Kothrud Depot", Description = "Friendly black-and-tan street dog. Feeds near the chai tapri.", SterilizationStatus = "Sterilized", VaccinationStatus = "Fully Vaccinated", SightingDate = DateTime.Now.AddDays(-5) },
            new StrayAnimal { Id = "2", Species = "Cat", City = "Pune", Name = "Bella", LastSightedLocation = "Viman Nagar (Near Phoenix)", Description = "White & ginger kitten spotted around residential sector.", SterilizationStatus = "Unsterilized", VaccinationStatus = "Not Vaccinated", SightingDate = DateTime.Now.AddDays(-2) },
            new StrayAnimal { Id = "3", Species = "Dog", City = "Pune", Name = "Brownie", LastSightedLocation = "Koregaon Park Lane 7", Description = "Golden colored male street dog. Active near local cafes.", SterilizationStatus = "In Progress", VaccinationStatus = "Partially Vaccinated", SightingDate = DateTime.Now.AddDays(-1) },
            
            // Mumbai
            new StrayAnimal { Id = "4", Species = "Dog", City = "Mumbai", Name = "Rocky", LastSightedLocation = "Bandra Bandstand", Description = "Active street dog, fed by morning walkers.", SterilizationStatus = "Sterilized", VaccinationStatus = "Fully Vaccinated", SightingDate = DateTime.Now.AddDays(-3) },
            new StrayAnimal { Id = "5", Species = "Cat", City = "Mumbai", Name = "Luna", LastSightedLocation = "Andheri West", Description = "Sleek black cat, seen near metro station staircase.", SterilizationStatus = "Unsterilized", VaccinationStatus = "Not Vaccinated", SightingDate = DateTime.Now.AddHours(-12) },

            // Bangalore
            new StrayAnimal { Id = "6", Species = "Dog", City = "Bangalore", Name = "Kaalu", LastSightedLocation = "Indiranagar 100ft Rd", Description = "Big black dog, friendly to shopkeepers.", SterilizationStatus = "Sterilized", VaccinationStatus = "Partially Vaccinated", SightingDate = DateTime.Now.AddDays(-4) }
        };

        private List<Ambulance> GetMockAmbulances() => new()
        {
            // Pune
            new Ambulance { Id = "A1", VehicleNumber = "MH-12-QW-5678", City = "Pune", DriverName = "Ramesh Shinde", ContactNumber = "+91 98765 43210", Status = "Busy", CurrentArea = "Kothrud" },
            new Ambulance { Id = "A2", VehicleNumber = "MH-12-ER-1234", City = "Pune", DriverName = "Sanjay Patil", ContactNumber = "+91 98234 56789", Status = "Available", CurrentArea = "Koregaon Park" },
            
            // Mumbai
            new Ambulance { Id = "A3", VehicleNumber = "MH-02-XY-9012", City = "Mumbai", DriverName = "Karan Singh", ContactNumber = "+91 91234 56780", Status = "Available", CurrentArea = "Bandra" },
            new Ambulance { Id = "A4", VehicleNumber = "MH-03-AB-4567", City = "Mumbai", DriverName = "Dilip Gowda", ContactNumber = "+91 95456 78901", Status = "Available", CurrentArea = "Andheri" },

            // Bangalore
            new Ambulance { Id = "A5", VehicleNumber = "KA-03-MN-3456", City = "Bangalore", DriverName = "Manjunath K.", ContactNumber = "+91 99000 88776", Status = "Available", CurrentArea = "Indiranagar" }
        };

        private List<FosterHome> GetMockFosters() => new()
        {
            // Pune
            new FosterHome { Id = "F1", HostName = "Priya Deshmukh", City = "Pune", ContactNumber = "+91 90112 23344", Location = "Kothrud", Capacity = 4, CurrentCount = 1, AllowedAnimals = "Both", Description = "Spacious apartment with closed balcony, loves cats and puppies.", IsAvailable = true },
            new FosterHome { Id = "F2", HostName = "Rahul Mehta", City = "Pune", ContactNumber = "+91 98223 34455", Location = "Viman Nagar", Capacity = 2, CurrentCount = 2, AllowedAnimals = "Dogs", Description = "Small rowhouse with a fenced lawn. Only dogs allowed.", IsAvailable = true },
            
            // Mumbai
            new FosterHome { Id = "F3", HostName = "Nisha Sharma", City = "Mumbai", ContactNumber = "+91 94225 56677", Location = "Bandra", Capacity = 3, CurrentCount = 0, AllowedAnimals = "Cats", Description = "Cat lover. Dedicated silent room for foster cats.", IsAvailable = true },

            // Bangalore
            new FosterHome { Id = "F4", HostName = "Sandesh R.", City = "Bangalore", ContactNumber = "+91 95112 23399", Location = "Indiranagar", Capacity = 5, CurrentCount = 2, AllowedAnimals = "Both", Description = "Experienced in post-operative care.", IsAvailable = true }
        };

        private List<EmergencyCall> GetMockEmergencies() => new()
        {
            // Pune
            new EmergencyCall { Id = "E1", ReporterName = "Sneha G.", City = "Pune", ReporterContact = "+91 88888 77777", LocationDescription = "Kothrud Depot", UrgencyLevel = "Critical", Description = "Puppy hit by a vehicle, bleeding from left paw.", Status = "Ambulance Dispatched", AssignedAmbulanceId = "A1", AssignedAmbulanceName = "MH-12-QW-5678 (Ramesh Shinde)", ReportTime = DateTime.Now.AddMinutes(-30) },
            
            // Mumbai
            new EmergencyCall { Id = "E2", ReporterName = "Vikram S.", City = "Mumbai", ReporterContact = "+91 77777 66666", LocationDescription = "Andheri Subway", UrgencyLevel = "Moderate", Description = "Cat stuck in gutter.", Status = "Reported", ReportTime = DateTime.Now.AddMinutes(-10) }
        };
    }
}
