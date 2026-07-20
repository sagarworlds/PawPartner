using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PuneStrayCare.Services;

namespace PuneStrayCare.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly IDataService _dataService;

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
        private int _activeEmergencies;

        [ObservableProperty]
        private int _totalFostersAvailable;

        [ObservableProperty]
        private bool _isBusy;

        [ObservableProperty]
        private string _selectedCity;

        public List<string> Cities => PuneStrayCare.Helpers.CityConfig.Cities;

        public MainViewModel(IDataService dataService)
        {
            _dataService = dataService;
            _selectedCity = _dataService.CurrentCity;
        }

        partial void OnSelectedCityChanged(string value)
        {
            _dataService.CurrentCity = value;
            _ = LoadDashboardStatsAsync();
        }

        [RelayCommand]
        public async Task LoadDashboardStatsAsync()
        {
            IsBusy = true;
            try
            {
                var animals = (await _dataService.GetAnimalsAsync()).ToList();
                var ambulances = (await _dataService.GetAmbulancesAsync()).ToList();
                var fosters = (await _dataService.GetFosterHomesAsync()).ToList();
                var emergencies = (await _dataService.GetEmergencyCallsAsync()).ToList();

                TotalSightings = animals.Count;
                SterilizedCount = animals.Count(a => a.SterilizationStatus == "Sterilized");
                UnsterilizedCount = TotalSightings - SterilizedCount;
                SterilizationRate = TotalSightings > 0 
                    ? Math.Round((double)SterilizedCount / TotalSightings * 100, 1) 
                    : 0;

                AvailableAmbulances = ambulances.Count(a => a.Status == "Available");
                ActiveEmergencies = emergencies.Count(e => e.Status != "Completed");
                TotalFostersAvailable = fosters.Count(f => f.IsAvailable && (f.Capacity - f.CurrentCount) > 0);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Dashboard Load Error: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public async Task ChangeThemeAsync()
        {
            var action = await Application.Current.MainPage.DisplayActionSheet(
                "Select Theme", 
                "Cancel", 
                null, 
                "System Default", 
                "Light ☀️", 
                "Dark 🌙");
            
            if (action == "System Default")
            {
                Application.Current.UserAppTheme = AppTheme.Unspecified;
            }
            else if (action == "Light ☀️")
            {
                Application.Current.UserAppTheme = AppTheme.Light;
            }
            else if (action == "Dark 🌙")
            {
                Application.Current.UserAppTheme = AppTheme.Dark;
            }
        }
    }
}
