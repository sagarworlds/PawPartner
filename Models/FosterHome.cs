namespace PuneStrayCare.Models
{
    public class FosterHome
    {
        public string Id { get; set; } = string.Empty;
        public string HostName { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;
        public string City { get; set; } = "Pune";
        public string Location { get; set; } = string.Empty; // Area in City
        public int Capacity { get; set; }
        public int CurrentCount { get; set; }
        public string AllowedAnimals { get; set; } = "Both"; // "Dogs", "Cats", "Both"
        public string Description { get; set; } = string.Empty;
        public bool IsAvailable { get; set; } = true;

        public int AvailableSlots => Capacity - CurrentCount;
        public string AvailabilityText => IsAvailable && AvailableSlots > 0 ? $"{AvailableSlots} slots available" : "No slots / Unavailable";
        public string AvailabilityColor => IsAvailable && AvailableSlots > 0 ? "#10B981" : "#EF4444";
        public string LocationDisplay
        {
            get
            {
                var hasLocation = !string.IsNullOrWhiteSpace(Location);
                var hasCity = !string.IsNullOrWhiteSpace(City);
                if (hasLocation && hasCity) return $"{Location}, {City}";
                if (hasLocation) return Location;
                if (hasCity) return City;
                return "Location not specified";
            }
        }
        public string AnimalPreferenceIcon => AllowedAnimals switch
        {
            "Dogs" => "🐶 Only",
            "Cats" => "🐱 Only",
            _ => "🐶 & 🐱"
        };
    }
}
