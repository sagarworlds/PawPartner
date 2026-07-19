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
        private string _newAnimalLocation = "Kothrud"; // Pune Area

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
        public List<string> SterilizationOptions { get; } = new() { "Sterilized", "Unsterilized", "In Progress" };
        public List<string> VaccinationOptions { get; } = new() { "Fully Vaccinated", "Partially Vaccinated", "Not Vaccinated" };

        public CensusViewModel(IDataService dataService)
        {
            _dataService = dataService;
        }

        [RelayCommand]
        public async Task LoadAnimalsAsync()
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

                if (!CityAreas.Contains(NewAnimalLocation))
                {
                    NewAnimalLocation = CityAreas.FirstOrDefault() ?? string.Empty;
                }

                var animals = await _dataService.GetAnimalsAsync();
                _allAnimals = animals.ToList();
                ApplyFilters();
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
                filtered = filtered.Where(a => 
                    a.Name.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase) || 
                    a.LastSightedLocation.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase) ||
                    a.Description.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase));
            }

            if (SelectedSpeciesFilter != "All")
            {
                filtered = filtered.Where(a => a.Species.Equals(SelectedSpeciesFilter, StringComparison.OrdinalIgnoreCase));
            }

            if (SelectedSterilizationFilter != "All")
            {
                filtered = filtered.Where(a => a.SterilizationStatus.Equals(SelectedSterilizationFilter, StringComparison.OrdinalIgnoreCase));
            }

            FilteredAnimals = new ObservableCollection<StrayAnimal>(filtered);
        }

        [RelayCommand]
        public async Task AddAnimalSightingAsync()
        {
            if (string.IsNullOrWhiteSpace(NewAnimalName))
            {
                await Shell.Current.DisplayAlertAsync("Validation Error", "Please provide a name or identification for the animal.", "OK");
                return;
            }

            var newAnimal = new StrayAnimal
            {
                Species = NewAnimalSpecies,
                Name = NewAnimalName,
                LastSightedLocation = NewAnimalLocation,
                Description = NewAnimalDescription,
                SterilizationStatus = NewAnimalSterilization,
                VaccinationStatus = NewAnimalVaccination,
                SightingDate = DateTime.Now
            };

            await _dataService.AddAnimalAsync(newAnimal);
            
            // Clear form
            NewAnimalName = string.Empty;
            NewAnimalDescription = string.Empty;
            NewAnimalSterilization = "Unsterilized";
            NewAnimalVaccination = "Not Vaccinated";

            // Reload and refresh
            await LoadAnimalsAsync();
            await Shell.Current.DisplayAlertAsync("Success", "Animal sighting recorded successfully!", "OK");
        }

        [RelayCommand]
        public async Task ToggleSterilizationAsync(StrayAnimal animal)
        {
            if (animal == null) return;

            string[] options = { "Sterilized", "Unsterilized", "In Progress" };
            string selected = await Shell.Current.DisplayActionSheetAsync($"Update Sterilization for {animal.Name}", "Cancel", null, options);
            
            if (selected != "Cancel" && !string.IsNullOrEmpty(selected))
            {
                animal.SterilizationStatus = selected;
                await _dataService.UpdateAnimalAsync(animal);
                await LoadAnimalsAsync();
            }
        }

        [RelayCommand]
        public async Task ToggleVaccinationAsync(StrayAnimal animal)
        {
            if (animal == null) return;

            string[] options = { "Fully Vaccinated", "Partially Vaccinated", "Not Vaccinated" };
            string selected = await Shell.Current.DisplayActionSheetAsync($"Update Vaccination for {animal.Name}", "Cancel", null, options);
            
            if (selected != "Cancel" && !string.IsNullOrEmpty(selected))
            {
                animal.VaccinationStatus = selected;
                await _dataService.UpdateAnimalAsync(animal);
                await LoadAnimalsAsync();
            }
        }
    }
}
