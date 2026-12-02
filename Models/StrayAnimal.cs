using System;

namespace PuneStrayCare.Models
{
    public class StrayAnimal
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Species { get; set; } = "Dog"; // "Dog" or "Cat"
        public string Name { get; set; } = string.Empty; // e.g. "Brownie", "Moti" or "Sighted near Kothrud Depot"
        public string City { get; set; } = "Pune";
        public string LastSightedLocation { get; set; } = string.Empty; // Area in City
        public string Description { get; set; } = string.Empty;
        public string SterilizationStatus { get; set; } = "Unsterilized"; // "Sterilized", "Unsterilized", "In Progress"
        public string VaccinationStatus { get; set; } = "Not Vaccinated"; // "Fully Vaccinated", "Partially Vaccinated", "Not Vaccinated"
        public DateTime SightingDate { get; set; } = DateTime.Now;
        public string PhotoUrl { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        // Helper displays
        public string StatusSummary => $"{SterilizationStatus} | {VaccinationStatus}";
        public string SightingDateDisplay => SightingDate.ToString("dd MMM yyyy");
        public string SpeciesIcon => string.Equals(Species, "cat", StringComparison.OrdinalIgnoreCase) ? "🐱" : "🐶";
    }
}
