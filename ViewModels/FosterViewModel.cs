using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PuneStrayCare.Helpers;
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

        [ObservableProperty]
        private string _activeCity = "Pune";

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
        private string _locationArea = string.Empty;

        [ObservableProperty]
        private string _capacityInput = "2";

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
            SyncCityState();
        }

        partial void OnSelectedAreaFilterChanged(string value)
        {
            ApplyFilters();
        }

        partial void OnSelectedAnimalFilterChanged(string value)
        {
            ApplyFilters();
        }

        private void SyncCityState()
        {
            ActiveCity = string.IsNullOrWhiteSpace(_dataService.CurrentCity)
                ? "Pune"
                : _dataService.CurrentCity;

            LocationArea = CityConfig.SyncCityAreas(CityAreas, ActiveCity, LocationArea);
            SelectedAreaFilter = CityConfig.SyncCityAreas(CityAreaFilterOptions, ActiveCity, SelectedAreaFilter, includeAllOption: true);
        }

        private async Task RefreshFostersInternalAsync()
        {
            SyncCityState();
            var fosters = await _dataService.GetFosterHomesAsync();
            _allFosters = fosters.ToList();
            ApplyFilters();
        }

        [RelayCommand]
        public async Task LoadFostersAsync()
        {
            if (IsBusy) return;

            IsBusy = true;
            try
            {
                await RefreshFostersInternalAsync();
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

            if (!string.IsNullOrEmpty(SelectedAreaFilter) &&
                !string.Equals(SelectedAreaFilter, "All", StringComparison.OrdinalIgnoreCase))
            {
                filtered = filtered.Where(f =>
                    string.Equals(f.Location, SelectedAreaFilter, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrEmpty(SelectedAnimalFilter) &&
                !string.Equals(SelectedAnimalFilter, "All", StringComparison.OrdinalIgnoreCase))
            {
                filtered = filtered.Where(f =>
                    string.Equals(f.AllowedAnimals, SelectedAnimalFilter, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(f.AllowedAnimals, "Both", StringComparison.OrdinalIgnoreCase));
            }

            FilteredFosters = new ObservableCollection<FosterHome>(filtered);
        }

        [RelayCommand(AllowConcurrentExecutions = false)]
        public async Task RegisterFosterAsync()
        {
            if (IsBusy) return;

            if (string.IsNullOrWhiteSpace(HostName) || string.IsNullOrWhiteSpace(ContactNumber))
            {
                if (Shell.Current != null)
                {
                    await Shell.Current.DisplayAlertAsync("Validation Error", "Please provide a name and contact number.", "OK");
                }
                return;
            }

            if (string.IsNullOrWhiteSpace(LocationArea))
            {
                if (Shell.Current != null)
                {
                    await Shell.Current.DisplayAlertAsync("Validation Error", "Please select a foster area/location.", "OK");
                }
                return;
            }

            if (!int.TryParse(CapacityInput?.Trim(), out int parsedCapacity) || parsedCapacity <= 0)
            {
                if (Shell.Current != null)
                {
                    await Shell.Current.DisplayAlertAsync("Validation Error", "Please enter a valid positive whole number for host capacity.", "OK");
                }
                return;
            }

            IsBusy = true;
            try
            {
                var newFoster = new FosterHome
                {
                    Id = Guid.NewGuid().ToString(),
                    HostName = HostName.Trim(),
                    ContactNumber = ContactNumber.Trim(),
                    Location = LocationArea.Trim(),
                    Capacity = parsedCapacity,
                    CurrentCount = 0,
                    AllowedAnimals = string.IsNullOrWhiteSpace(AllowedAnimals) ? "Both" : AllowedAnimals,
                    Description = Description?.Trim() ?? string.Empty,
                    IsAvailable = true
                };

                await _dataService.AddFosterHomeAsync(newFoster);

                // Clear form
                HostName = string.Empty;
                ContactNumber = string.Empty;
                Description = string.Empty;
                CapacityInput = "2";
                AllowedAnimals = "Both";

                await RefreshFostersInternalAsync();
            }
            finally
            {
                IsBusy = false;
            }

            if (Shell.Current != null)
            {
                await Shell.Current.DisplayAlertAsync("Success", "You have registered successfully as a temporary foster host!", "OK");
            }
        }

        [RelayCommand]
        public async Task ContactFosterAsync(FosterHome? foster)
        {
            if (foster == null || Shell.Current == null) return;

            // Simulates calling/texting the foster host
            await Shell.Current.DisplayAlertAsync("Contact Host",
                $"Host: {foster.HostName}\nContact: {foster.ContactNumber}\nLocation: {foster.LocationDisplay}\n\nPlease reach out directly to coordinate temporary shelter.", "OK");
        }
    }
}
