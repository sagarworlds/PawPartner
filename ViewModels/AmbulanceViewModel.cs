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
    public partial class AmbulanceViewModel : ObservableObject
    {
        private readonly IDataService _dataService;

        [ObservableProperty]
        private ObservableCollection<Ambulance> _ambulances = new();

        [ObservableProperty]
        private ObservableCollection<EmergencyCall> _emergencyCalls = new();

        [ObservableProperty]
        private string _activeCity = "Pune";

        // Form fields
        [ObservableProperty]
        private string _reporterName = string.Empty;

        [ObservableProperty]
        private string _reporterContact = string.Empty;

        [ObservableProperty]
        private string _locationArea = string.Empty;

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
            SyncCityState();
        }

        private void SyncCityState()
        {
            ActiveCity = string.IsNullOrWhiteSpace(_dataService.CurrentCity)
                ? "Pune"
                : _dataService.CurrentCity;
            LocationArea = CityConfig.SyncCityAreas(CityAreas, ActiveCity, LocationArea);
        }

        private async Task RefreshAmbulanceDataInternalAsync()
        {
            SyncCityState();

            var ambulances = await _dataService.GetAmbulancesAsync();
            Ambulances = new ObservableCollection<Ambulance>(ambulances);

            var calls = await _dataService.GetEmergencyCallsAsync();
            EmergencyCalls = new ObservableCollection<EmergencyCall>(calls);
        }

        [RelayCommand]
        public async Task LoadAmbulanceDataAsync()
        {
            if (IsBusy) return;

            IsBusy = true;
            try
            {
                await RefreshAmbulanceDataInternalAsync();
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

        [RelayCommand(AllowConcurrentExecutions = false)]
        public async Task RequestAmbulanceAsync()
        {
            if (IsBusy) return;

            if (string.IsNullOrWhiteSpace(ReporterName) ||
                string.IsNullOrWhiteSpace(ReporterContact) ||
                string.IsNullOrWhiteSpace(LocationArea) ||
                string.IsNullOrWhiteSpace(InjuryDescription))
            {
                if (Shell.Current != null)
                {
                    await Shell.Current.DisplayAlertAsync("Validation Error", "Please fill in all the required details (Name, Contact, Area, and Injury Description).", "OK");
                }
                return;
            }

            string alertTitle;
            string alertMessage;

            IsBusy = true;
            try
            {
                var area = LocationArea.Trim();
                var formattedLocation = string.IsNullOrWhiteSpace(LocationDetails)
                    ? area
                    : $"{area} - {LocationDetails.Trim()}";

                var newCall = new EmergencyCall
                {
                    ReporterName = ReporterName.Trim(),
                    ReporterContact = ReporterContact.Trim(),
                    LocationDescription = formattedLocation,
                    UrgencyLevel = string.IsNullOrWhiteSpace(UrgencyLevel) ? "Moderate" : UrgencyLevel,
                    Description = InjuryDescription.Trim(),
                    ReportTime = DateTime.Now,
                    Status = "Reported"
                };

                // Dispatch Simulator logic:
                // Query latest fleet state and find an available ambulance, preferably in the same area.
                var currentAmbulances = (await _dataService.GetAmbulancesAsync()).ToList();
                var availableAmbulances = currentAmbulances
                    .Where(a => string.Equals(a.Status, "Available", StringComparison.OrdinalIgnoreCase))
                    .ToList();

                if (availableAmbulances.Any())
                {
                    var matchedAmbulance = availableAmbulances.FirstOrDefault(a =>
                                               string.Equals(a.CurrentArea, area, StringComparison.OrdinalIgnoreCase))
                                           ?? availableAmbulances.First();

                    newCall.Status = "Ambulance Dispatched";
                    newCall.AssignedAmbulanceId = matchedAmbulance.Id;
                    newCall.AssignedAmbulanceName = $"{matchedAmbulance.VehicleNumber} ({matchedAmbulance.DriverName})";

                    // Update ambulance status to Busy and persist before alerting user
                    matchedAmbulance.Status = "Busy";
                    await _dataService.UpdateAmbulanceAsync(matchedAmbulance);

                    alertTitle = "Ambulance Dispatched";
                    alertMessage = $"Rescue Dispatch Success!\n\nAmbulance: {matchedAmbulance.VehicleNumber}\nDriver: {matchedAmbulance.DriverName} ({matchedAmbulance.ContactNumber})\nis on the way to {area}.";
                }
                else
                {
                    alertTitle = "Alert";
                    alertMessage = "No available ambulances at the moment. Your report has been logged and the nearest NGO team will respond shortly.";
                }

                await _dataService.AddEmergencyCallAsync(newCall);

                // Reset form
                ReporterName = string.Empty;
                ReporterContact = string.Empty;
                LocationDetails = string.Empty;
                InjuryDescription = string.Empty;
                UrgencyLevel = "Moderate";

                await RefreshAmbulanceDataInternalAsync();
            }
            finally
            {
                IsBusy = false;
            }

            if (Shell.Current != null)
            {
                await Shell.Current.DisplayAlertAsync(alertTitle, alertMessage, "OK");
            }
        }

        [RelayCommand(AllowConcurrentExecutions = false)]
        public async Task CompleteRescueAsync(EmergencyCall? call)
        {
            if (call == null || IsBusy) return;
            if (string.Equals(call.Status, "Completed", StringComparison.OrdinalIgnoreCase)) return;

            IsBusy = true;
            try
            {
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

                await RefreshAmbulanceDataInternalAsync();
            }
            finally
            {
                IsBusy = false;
            }

            if (Shell.Current != null)
            {
                await Shell.Current.DisplayAlertAsync("Rescue Completed", "The emergency case has been closed successfully.", "OK");
            }
        }
    }
}
