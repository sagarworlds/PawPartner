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
    public partial class AmbulanceViewModel : ObservableObject
    {
        private readonly IDataService _dataService;

        [ObservableProperty]
        private ObservableCollection<Ambulance> _ambulances = new();

        [ObservableProperty]
        private ObservableCollection<EmergencyCall> _emergencyCalls = new();

        // Form fields
        [ObservableProperty]
        private string _reporterName = string.Empty;

        [ObservableProperty]
        private string _reporterContact = string.Empty;

        [ObservableProperty]
        private string _locationArea = "Kothrud";

        [ObservableProperty]
        private string _locationDetails = string.Empty;

        [ObservableProperty]
        private string _urgencyLevel = "Moderate"; // "Critical", "Moderate", "Minor"

        [ObservableProperty]
        private string _injuryDescription = string.Empty;

        [ObservableProperty]
        private bool _isBusy;

        // Dynamic Areas for picker based on current city
        [ObservableProperty]
        private ObservableCollection<string> _cityAreas = new();

        public List<string> UrgencyLevels { get; } = new() { "Critical", "Moderate", "Minor" };

        public AmbulanceViewModel(IDataService dataService)
        {
            _dataService = dataService;
        }

        [RelayCommand]
        public async Task LoadAmbulanceDataAsync()
        {
            IsBusy = true;
            try
            {
                // Update City Areas
                CityAreas.Clear();
                var areas = PuneStrayCare.Helpers.CityConfig.GetAreasForCity(_dataService.CurrentCity);
                foreach (var area in areas)
                {
                    CityAreas.Add(area);
                }

                if (!CityAreas.Contains(LocationArea))
                {
                    LocationArea = CityAreas.FirstOrDefault() ?? string.Empty;
                }

                var ambulances = await _dataService.GetAmbulancesAsync();
                Ambulances = new ObservableCollection<Ambulance>(ambulances);

                var calls = await _dataService.GetEmergencyCallsAsync();
                EmergencyCalls = new ObservableCollection<EmergencyCall>(calls);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Load Ambulance Data Error: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public async Task RequestAmbulanceAsync()
        {
            if (string.IsNullOrWhiteSpace(ReporterName) || string.IsNullOrWhiteSpace(ReporterContact) || string.IsNullOrWhiteSpace(InjuryDescription))
            {
                await Shell.Current.DisplayAlertAsync("Validation Error", "Please fill in all the required details (Name, Contact, and Description).", "OK");
                return;
            }

            IsBusy = true;

            var newCall = new EmergencyCall
            {
                ReporterName = ReporterName,
                ReporterContact = ReporterContact,
                LocationDescription = $"{LocationArea} - {LocationDetails}",
                UrgencyLevel = UrgencyLevel,
                Description = InjuryDescription,
                ReportTime = DateTime.Now,
                Status = "Reported"
            };

            // Dispatch Simulator logic:
            // Find an available ambulance. Preferably in the same area.
            var availableAmbulances = Ambulances.Where(a => a.Status == "Available").ToList();
            
            if (availableAmbulances.Any())
            {
                // Try matching exact area
                var matchedAmbulance = availableAmbulances.FirstOrDefault(a => a.CurrentArea.Equals(LocationArea, StringComparison.OrdinalIgnoreCase)) 
                                       ?? availableAmbulances.First();

                newCall.Status = "Ambulance Dispatched";
                newCall.AssignedAmbulanceId = matchedAmbulance.Id;
                newCall.AssignedAmbulanceName = $"{matchedAmbulance.VehicleNumber} ({matchedAmbulance.DriverName})";

                // Update ambulance status to Busy
                matchedAmbulance.Status = "Busy";
                await _dataService.UpdateAmbulanceAsync(matchedAmbulance);
                
                await Shell.Current.DisplayAlertAsync("Ambulance Dispatched", 
                    $"Rescue Dispatch Success!\n\nAmbulance: {matchedAmbulance.VehicleNumber}\nDriver: {matchedAmbulance.DriverName} ({matchedAmbulance.ContactNumber})\nis on the way to {LocationArea}.", "OK");
            }
            else
            {
                await Shell.Current.DisplayAlertAsync("Alert", 
                    "No available ambulances at the moment. Your report has been logged and the nearest NGO team will respond shortly.", "OK");
            }

            await _dataService.AddEmergencyCallAsync(newCall);

            // Reset form
            ReporterName = string.Empty;
            ReporterContact = string.Empty;
            LocationDetails = string.Empty;
            InjuryDescription = string.Empty;
            UrgencyLevel = "Moderate";

            // Reload data
            await LoadAmbulanceDataAsync();
        }

        [RelayCommand]
        public async Task CompleteRescueAsync(EmergencyCall call)
        {
            if (call == null) return;

            call.Status = "Completed";
            await _dataService.UpdateEmergencyCallAsync(call);

            // Free up the ambulance if one was assigned
            if (!string.IsNullOrEmpty(call.AssignedAmbulanceId))
            {
                var ambulances = await _dataService.GetAmbulancesAsync();
                var ambulance = ambulances.FirstOrDefault(a => a.Id == call.AssignedAmbulanceId);
                if (ambulance != null)
                {
                    ambulance.Status = "Available";
                    await _dataService.UpdateAmbulanceAsync(ambulance);
                }
            }

            await LoadAmbulanceDataAsync();
            await Shell.Current.DisplayAlertAsync("Rescue Completed", "The emergency case has been closed successfully.", "OK");
        }
    }
}
