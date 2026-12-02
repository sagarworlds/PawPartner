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
    public partial class CensusViewModel : ObservableObject
    {
        private readonly IDataService _dataService;

        [ObservableProperty]
        private ObservableCollection<StrayAnimal> _filteredAnimals = new();

        private List<StrayAnimal> _allAnimals = new();

        [ObservableProperty]
        private string _searchQuery = string.Empty;

        [ObservableProperty]
        private string _selectedSpeciesFilter = "All"; // "All", "Dog", "Cat"

        [ObservableProperty]
        private string _selectedSterilizationFilter = "All"; // "All", "Sterilized", "Unsterilized", "In Progress"

        // Form properties for new sighting
        [ObservableProperty]
        private string _newAnimalName = string.Empty;

        [ObservableProperty]
        private string _newAnimalSpecies = "Dog"; // "Dog", "Cat"

        [ObservableProperty]
        private string _newAnimalLocation = string.Empty;

        [ObservableProperty]
        private string _newAnimalDescription = string.Empty;

        [ObservableProperty]
        private string _newAnimalSterilization = "Unsterilized";

        [ObservableProperty]
        private string _newAnimalVaccination = "Not Vaccinated";

        [ObservableProperty]
        private bool _isBusy;

        // Dynamic Areas for picker based on current city
        [ObservableProperty]
        private ObservableCollection<string> _cityAreas = new();

        public List<string> SpeciesOptions { get; } = new() { "Dog", "Cat" };
        public List<string> SpeciesFilterOptions { get; } = new() { "All", "Dog", "Cat" };
        public List<string> SterilizationOptions { get; } = new() { "Sterilized", "Unsterilized", "In Progress" };
        public List<string> SterilizationFilterOptions { get; } = new() { "All", "Sterilized", "Unsterilized", "In Progress" };
        public List<string> VaccinationOptions { get; } = new() { "Fully Vaccinated", "Partially Vaccinated", "Not Vaccinated" };

        public CensusViewModel(IDataService dataService)
        {
            _dataService = dataService;
            SyncCityState();
        }

        partial void OnSearchQueryChanged(string value)
        {
            ApplyFilters();
        }

        partial void OnSelectedSpeciesFilterChanged(string value)
        {
            ApplyFilters();
        }

        partial void OnSelectedSterilizationFilterChanged(string value)
        {
            ApplyFilters();
        }

        private void SyncCityState()
        {
            NewAnimalLocation = CityConfig.SyncCityAreas(CityAreas, _dataService.CurrentCity, NewAnimalLocation);
        }

        private async Task RefreshAnimalsInternalAsync()
        {
            SyncCityState();
            var animals = await _dataService.GetAnimalsAsync();
            _allAnimals = animals.ToList();
            ApplyFilters();
        }

        [RelayCommand]
        public async Task LoadAnimalsAsync()
        {
            if (IsBusy) return;

            IsBusy = true;
            try
            {
                await RefreshAnimalsInternalAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Load Animals Error: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        public void ApplyFilters()
        {
            var filtered = _allAnimals.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchQuery))
            {
                var query = SearchQuery.Trim();
                filtered = filtered.Where(a =>
                    a.Name?.Contains(query, StringComparison.OrdinalIgnoreCase) == true ||
                    a.LastSightedLocation?.Contains(query, StringComparison.OrdinalIgnoreCase) == true ||
                    a.Description?.Contains(query, StringComparison.OrdinalIgnoreCase) == true);
            }

            if (!string.IsNullOrEmpty(SelectedSpeciesFilter) &&
                !string.Equals(SelectedSpeciesFilter, "All", StringComparison.OrdinalIgnoreCase))
            {
                filtered = filtered.Where(a =>
                    string.Equals(a.Species, SelectedSpeciesFilter, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrEmpty(SelectedSterilizationFilter) &&
                !string.Equals(SelectedSterilizationFilter, "All", StringComparison.OrdinalIgnoreCase))
            {
                filtered = filtered.Where(a =>
                    string.Equals(a.SterilizationStatus, SelectedSterilizationFilter, StringComparison.OrdinalIgnoreCase));
            }

            FilteredAnimals = new ObservableCollection<StrayAnimal>(filtered);
        }

        [RelayCommand(AllowConcurrentExecutions = false)]
        public async Task AddAnimalSightingAsync()
        {
            if (IsBusy) return;

            if (string.IsNullOrWhiteSpace(NewAnimalName))
            {
                if (Shell.Current != null)
                {
                    await Shell.Current.DisplayAlertAsync("Validation Error", "Please provide a name or identification for the animal.", "OK");
                }
                return;
            }

            if (string.IsNullOrWhiteSpace(NewAnimalLocation))
            {
                if (Shell.Current != null)
                {
                    await Shell.Current.DisplayAlertAsync("Validation Error", "Please select a sighting area/location.", "OK");
                }
                return;
            }

            IsBusy = true;
            try
            {
                var newAnimal = new StrayAnimal
                {
                    Species = string.IsNullOrWhiteSpace(NewAnimalSpecies) ? "Dog" : NewAnimalSpecies,
                    Name = NewAnimalName.Trim(),
                    LastSightedLocation = NewAnimalLocation.Trim(),
                    Description = NewAnimalDescription?.Trim() ?? string.Empty,
                    SterilizationStatus = string.IsNullOrWhiteSpace(NewAnimalSterilization) ? "Unsterilized" : NewAnimalSterilization,
                    VaccinationStatus = string.IsNullOrWhiteSpace(NewAnimalVaccination) ? "Not Vaccinated" : NewAnimalVaccination,
                    SightingDate = DateTime.Now
                };

                await _dataService.AddAnimalAsync(newAnimal);

                // Clear form
                NewAnimalSpecies = "Dog";
                NewAnimalName = string.Empty;
                NewAnimalDescription = string.Empty;
                NewAnimalSterilization = "Unsterilized";
                NewAnimalVaccination = "Not Vaccinated";

                await RefreshAnimalsInternalAsync();
            }
            finally
            {
                IsBusy = false;
            }

            if (Shell.Current != null)
            {
                await Shell.Current.DisplayAlertAsync("Success", "Animal sighting recorded successfully!", "OK");
            }
        }

        [RelayCommand(AllowConcurrentExecutions = false)]
        public async Task ToggleSterilizationAsync(StrayAnimal? animal)
        {
            if (animal == null || IsBusy || Shell.Current == null) return;

            string[] options = { "Sterilized", "Unsterilized", "In Progress" };
            string selected = await Shell.Current.DisplayActionSheetAsync($"Update Sterilization for {animal.Name}", "Cancel", null, options);

            if (!string.IsNullOrEmpty(selected) && selected != "Cancel")
            {
                IsBusy = true;
                try
                {
                    animal.SterilizationStatus = selected;
                    await _dataService.UpdateAnimalAsync(animal);
                    await RefreshAnimalsInternalAsync();
                }
                finally
                {
                    IsBusy = false;
                }
            }
        }

        [RelayCommand(AllowConcurrentExecutions = false)]
        public async Task ToggleVaccinationAsync(StrayAnimal? animal)
        {
            if (animal == null || IsBusy || Shell.Current == null) return;

            string[] options = { "Fully Vaccinated", "Partially Vaccinated", "Not Vaccinated" };
            string selected = await Shell.Current.DisplayActionSheetAsync($"Update Vaccination for {animal.Name}", "Cancel", null, options);

            if (!string.IsNullOrEmpty(selected) && selected != "Cancel")
            {
                IsBusy = true;
                try
                {
                    animal.VaccinationStatus = selected;
                    await _dataService.UpdateAnimalAsync(animal);
                    await RefreshAnimalsInternalAsync();
                }
                finally
                {
                    IsBusy = false;
                }
            }
        }
    }
}
