using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PuneStrayCare.Services;

namespace PuneStrayCare.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly IDataService _dataService;
        private readonly SemaphoreSlim _loadLock = new(1, 1);
        private int _loadGeneration;

        [ObservableProperty]
        private int _totalSightings;

        [ObservableProperty]
        private int _sterilizedCount;

        [ObservableProperty]
        private int _unsterilizedCount;

        [ObservableProperty]
        private double _sterilizationRate; // In percentage

        [ObservableProperty]
        private int _availableAmbulances;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasActiveEmergencies))]
        private int _activeEmergencies;

        [ObservableProperty]
        private int _totalFostersAvailable;

        [ObservableProperty]
        private bool _isBusy;

        [ObservableProperty]
        private string _selectedCity;

        public bool HasActiveEmergencies => ActiveEmergencies > 0;

        public List<string> Cities => PuneStrayCare.Helpers.CityConfig.Cities;

        public MainViewModel(IDataService dataService)
        {
            _dataService = dataService;
            _selectedCity = string.IsNullOrWhiteSpace(_dataService.CurrentCity)
                ? "Pune"
                : _dataService.CurrentCity;
        }

        partial void OnSelectedCityChanged(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return;
            _dataService.CurrentCity = value;
            _ = LoadDashboardStatsAsync();
        }

        [RelayCommand]
        public async Task LoadDashboardStatsAsync()
        {
            var generation = Interlocked.Increment(ref _loadGeneration);
            IsBusy = true;

            await _loadLock.WaitAsync();
            try
            {
                if (generation != Volatile.Read(ref _loadGeneration))
                {
                    return;
                }

                var animals = (await _dataService.GetAnimalsAsync()).ToList();
                var ambulances = (await _dataService.GetAmbulancesAsync()).ToList();
                var fosters = (await _dataService.GetFosterHomesAsync()).ToList();
                var emergencies = (await _dataService.GetEmergencyCallsAsync()).ToList();

                // Discard stale reads if a newer city change arrived while fetching
                if (generation != Volatile.Read(ref _loadGeneration))
                {
                    return;
                }

                TotalSightings = animals.Count;
                SterilizedCount = animals.Count(a => string.Equals(a.SterilizationStatus, "Sterilized", StringComparison.OrdinalIgnoreCase));
                UnsterilizedCount = TotalSightings - SterilizedCount;
                SterilizationRate = TotalSightings > 0
                    ? Math.Round((double)SterilizedCount / TotalSightings * 100, 1)
                    : 0;

                AvailableAmbulances = ambulances.Count(a => string.Equals(a.Status, "Available", StringComparison.OrdinalIgnoreCase));
                ActiveEmergencies = emergencies.Count(e => !string.Equals(e.Status, "Completed", StringComparison.OrdinalIgnoreCase));
                TotalFostersAvailable = fosters.Count(f => f.IsAvailable && (f.Capacity - f.CurrentCount) > 0);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Dashboard Load Error: {ex.Message}");
            }
            finally
            {
                if (generation == Volatile.Read(ref _loadGeneration))
                {
                    IsBusy = false;
                }
                _loadLock.Release();
            }
        }

        [RelayCommand]
        public async Task GoToCensusAsync()
        {
            if (Shell.Current == null) return;
            await Shell.Current.GoToAsync("//CensusPage");
        }

        [RelayCommand]
        public async Task ChangeThemeAsync()
        {
            if (Shell.Current == null || Application.Current == null) return;

            var action = await Shell.Current.DisplayActionSheetAsync(
                "Select Theme",
                "Cancel",
                null,
                "System Default",
                "Light ☀️",
                "Dark 🌙");

            var app = Application.Current;
            if (app == null) return;

            if (action == "System Default")
            {
                app.UserAppTheme = AppTheme.Unspecified;
            }
            else if (action == "Light ☀️")
            {
                app.UserAppTheme = AppTheme.Light;
            }
            else if (action == "Dark 🌙")
            {
                app.UserAppTheme = AppTheme.Dark;
            }
        }
    }
}
