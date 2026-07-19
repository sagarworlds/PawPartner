using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PuneStrayCare.Models;
using PuneStrayCare.Services;

namespace PuneStrayCare.ViewModels
{
    public partial class FosterViewModel : ObservableObject
    {
        private readonly IDataService _dataService;

        [ObservableProperty]
        private ObservableCollection<FosterHome> _filteredFosters = new();

        private List<FosterHome> _allFosters = new();

        // Filters
        [ObservableProperty]
        private string _selectedAreaFilter = "All";

        [ObservableProperty]
        private string _selectedAnimalFilter = "All"; // "All", "Dogs", "Cats", "Both"

        // Form Fields
        [ObservableProperty]
        private string _hostName = string.Empty;

        [ObservableProperty]
        private string _contactNumber = string.Empty;

        [ObservableProperty]
        private string _locationArea = "Kothrud";

        [ObservableProperty]
        private int _capacity = 2;

        [ObservableProperty]
        private string _allowedAnimals = "Both"; // "Dogs", "Cats", "Both"

        [ObservableProperty]
        private string _description = string.Empty;

        [ObservableProperty]
        private bool _isBusy;

        // Dynamic Areas based on current city
        [ObservableProperty]
        private ObservableCollection<string> _cityAreas = new();

        [ObservableProperty]
        private ObservableCollection<string> _cityAreaFilterOptions = new();

        public List<string> AnimalFilterOptions { get; } = new() { "All", "Dogs", "Cats", "Both" };
        public List<string> AllowedAnimalsOptions { get; } = new() { "Dogs", "Cats", "Both" };

        public FosterViewModel(IDataService dataService)
        {
            _dataService = dataService;
        }

        [RelayCommand]
        public async Task LoadFostersAsync()
        {
            IsBusy = true;
            try
            {
                // Update areas
                CityAreas.Clear();
                CityAreaFilterOptions.Clear();
                CityAreaFilterOptions.Add("All");

                var areas = PuneStrayCare.Helpers.CityConfig.GetAreasForCity(_dataService.CurrentCity);
                foreach (var area in areas)
                {
                    CityAreas.Add(area);
                    CityAreaFilterOptions.Add(area);
                }

                if (!CityAreas.Contains(LocationArea))
                {
                    LocationArea = CityAreas.FirstOrDefault() ?? string.Empty;
                }

                if (!CityAreaFilterOptions.Contains(SelectedAreaFilter))
                {
                    SelectedAreaFilter = "All";
                }

                var fosters = await _dataService.GetFosterHomesAsync();
                _allFosters = fosters.ToList();
                ApplyFilters();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Load Fosters Error: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public void ApplyFilters()
        {
            var filtered = _allFosters.AsEnumerable();

            if (SelectedAreaFilter != "All")
            {
                filtered = filtered.Where(f => f.Location.Equals(SelectedAreaFilter, StringComparison.OrdinalIgnoreCase));
            }

            if (SelectedAnimalFilter != "All")
            {
                filtered = filtered.Where(f => 
                    f.AllowedAnimals.Equals(SelectedAnimalFilter, StringComparison.OrdinalIgnoreCase) || 
                    f.AllowedAnimals == "Both");
            }

            FilteredFosters = new ObservableCollection<FosterHome>(filtered);
        }

        [RelayCommand]
        public async Task RegisterFosterAsync()
        {
            if (string.IsNullOrWhiteSpace(HostName) || string.IsNullOrWhiteSpace(ContactNumber))
            {
                await Shell.Current.DisplayAlertAsync("Validation Error", "Please provide a name and contact number.", "OK");
                return;
            }

            var newFoster = new FosterHome
            {
                Id = Guid.NewGuid().ToString(),
                HostName = HostName,
                ContactNumber = ContactNumber,
                Location = LocationArea,
                Capacity = Capacity,
                CurrentCount = 0,
                AllowedAnimals = AllowedAnimals,
                Description = Description,
                IsAvailable = true
            };

            await _dataService.AddFosterHomeAsync(newFoster);

            // Clear form
            HostName = string.Empty;
            ContactNumber = string.Empty;
            Description = string.Empty;
            Capacity = 2;
            AllowedAnimals = "Both";

            await LoadFostersAsync();
            await Shell.Current.DisplayAlertAsync("Success", "You have registered successfully as a temporary foster host!", "OK");
        }

        [RelayCommand]
        public async Task ContactFosterAsync(FosterHome foster)
        {
            if (foster == null) return;
            
            // Simulates calling/texting the foster host
            await Shell.Current.DisplayAlertAsync("Contact Host", 
                $"Host: {foster.HostName}\nContact: {foster.ContactNumber}\nLocation: {foster.Location}\n\nPlease reach out directly to coordinate temporary shelter.", "OK");
        }
    }
}
