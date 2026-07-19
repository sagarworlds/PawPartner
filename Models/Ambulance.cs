namespace PuneStrayCare.Models
{
    public class Ambulance
    {
        public string Id { get; set; } = string.Empty;
        public string VehicleNumber { get; set; } = string.Empty;
        public string DriverName { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;
        public string Status { get; set; } = "Available"; // "Available", "Busy", "Offline"
        public string City { get; set; } = "Pune";
        public string CurrentArea { get; set; } = string.Empty; // e.g., "Kothrud", "Koregaon Park"
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public string StatusColor => Status switch
        {
            "Available" => "#10B981", // Emerald/Green
            "Busy" => "#EF4444",      // Red
            _ => "#6B7280"            // Gray
        };
    }
}
