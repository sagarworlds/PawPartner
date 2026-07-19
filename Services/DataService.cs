using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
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

        private List<StrayAnimal> _animals = new();
        private List<Ambulance> _ambulances = new();
        private List<FosterHome> _fosters = new();
        private List<EmergencyCall> _emergencies = new();

        public string CurrentCity { get; set; } = "Pune";

        public DataService()
        {
            InitializeData();
        }

        private void InitializeData()
        {
            try
            {
                // Animals Loading / Mocking
                if (File.Exists(_animalsFilePath))
                {
                    var json = File.ReadAllText(_animalsFilePath);
                    _animals = JsonSerializer.Deserialize<List<StrayAnimal>>(json) ?? new();
                }
                else
                {
                    _animals = GetMockAnimals();
                    SaveAnimals();
                }

                // Ambulances Loading / Mocking
                if (File.Exists(_ambulancesFilePath))
                {
                    var json = File.ReadAllText(_ambulancesFilePath);
                    _ambulances = JsonSerializer.Deserialize<List<Ambulance>>(json) ?? new();
                }
                else
                {
                    _ambulances = GetMockAmbulances();
                    SaveAmbulances();
                }

                // Fosters Loading / Mocking
                if (File.Exists(_fostersFilePath))
                {
                    var json = File.ReadAllText(_fostersFilePath);
                    _fosters = JsonSerializer.Deserialize<List<FosterHome>>(json) ?? new();
                }
                else
                {
                    _fosters = GetMockFosters();
                    SaveFosters();
                }

                // Emergencies Loading / Mocking
                if (File.Exists(_emergenciesFilePath))
                {
                    var json = File.ReadAllText(_emergenciesFilePath);
                    _emergencies = JsonSerializer.Deserialize<List<EmergencyCall>>(json) ?? new();
                }
                else
                {
                    _emergencies = GetMockEmergencies();
                    SaveEmergencies();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Data Service Init Error: {ex.Message}");
            }
        }

        // --- Save Helpers ---
        private void SaveAnimals() => File.WriteAllText(_animalsFilePath, JsonSerializer.Serialize(_animals));
        private void SaveAmbulances() => File.WriteAllText(_ambulancesFilePath, JsonSerializer.Serialize(_ambulances));
        private void SaveFosters() => File.WriteAllText(_fostersFilePath, JsonSerializer.Serialize(_fosters));
        private void SaveEmergencies() => File.WriteAllText(_emergenciesFilePath, JsonSerializer.Serialize(_emergencies));

        // --- Stray Animals ---
        public Task<IEnumerable<StrayAnimal>> GetAnimalsAsync()
        {
            var filtered = _animals.Where(a => a.City.Equals(CurrentCity, StringComparison.OrdinalIgnoreCase))
                                   .OrderByDescending(a => a.SightingDate);
            return Task.FromResult<IEnumerable<StrayAnimal>>(filtered);
        }

        public Task AddAnimalAsync(StrayAnimal animal)
        {
            animal.City = CurrentCity; // Ensure aligned with selected city
            _animals.Add(animal);
            SaveAnimals();
            return Task.CompletedTask;
        }

        public Task UpdateAnimalAsync(StrayAnimal animal)
        {
            var existing = _animals.FirstOrDefault(a => a.Id == animal.Id);
            if (existing != null)
            {
                _animals.Remove(existing);
                _animals.Add(animal);
                SaveAnimals();
            }
            return Task.CompletedTask;
        }

        // --- Ambulances ---
        public Task<IEnumerable<Ambulance>> GetAmbulancesAsync()
        {
            var filtered = _ambulances.Where(a => a.City.Equals(CurrentCity, StringComparison.OrdinalIgnoreCase));
            return Task.FromResult<IEnumerable<Ambulance>>(filtered);
        }

        public Task UpdateAmbulanceAsync(Ambulance ambulance)
        {
            var existing = _ambulances.FirstOrDefault(a => a.Id == ambulance.Id);
            if (existing != null)
            {
                _ambulances.Remove(existing);
                _ambulances.Add(ambulance);
                SaveAmbulances();
            }
            return Task.CompletedTask;
        }

        // --- Foster Homes ---
        public Task<IEnumerable<FosterHome>> GetFosterHomesAsync()
        {
            var filtered = _fosters.Where(f => f.City.Equals(CurrentCity, StringComparison.OrdinalIgnoreCase));
            return Task.FromResult<IEnumerable<FosterHome>>(filtered);
        }

        public Task AddFosterHomeAsync(FosterHome home)
        {
            home.City = CurrentCity; // Ensure aligned with selected city
            _fosters.Add(home);
            SaveFosters();
            return Task.CompletedTask;
        }

        public Task UpdateFosterHomeAsync(FosterHome home)
        {
            var existing = _fosters.FirstOrDefault(h => h.Id == home.Id);
            if (existing != null)
            {
                _fosters.Remove(existing);
                _fosters.Add(home);
                SaveFosters();
            }
            return Task.CompletedTask;
        }

        // --- Emergencies ---
        public Task<IEnumerable<EmergencyCall>> GetEmergencyCallsAsync()
        {
            var filtered = _emergencies.Where(e => e.City.Equals(CurrentCity, StringComparison.OrdinalIgnoreCase))
                                       .OrderByDescending(e => e.ReportTime);
            return Task.FromResult<IEnumerable<EmergencyCall>>(filtered);
        }

        public Task AddEmergencyCallAsync(EmergencyCall call)
        {
            call.City = CurrentCity; // Ensure aligned
            _emergencies.Add(call);
            SaveEmergencies();
            return Task.CompletedTask;
        }

        public Task UpdateEmergencyCallAsync(EmergencyCall call)
        {
            var existing = _emergencies.FirstOrDefault(e => e.Id == call.Id);
            if (existing != null)
            {
                _emergencies.Remove(existing);
                _emergencies.Add(call);
                SaveEmergencies();
            }
            return Task.CompletedTask;
        }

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
            new Ambulance { Id = "A1", VehicleNumber = "MH-12-QW-5678", City = "Pune", DriverName = "Ramesh Shinde", ContactNumber = "+91 98765 43210", Status = "Available", CurrentArea = "Kothrud" },
            new Ambulance { Id = "A2", VehicleNumber = "MH-12-ER-1234", City = "Pune", DriverName = "Sanjay Patil", ContactNumber = "+91 98234 56789", Status = "Busy", CurrentArea = "Koregaon Park" },
            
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
