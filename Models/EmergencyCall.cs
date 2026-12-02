using System;

namespace PuneStrayCare.Models
{
    public class EmergencyCall
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string ReporterName { get; set; } = string.Empty;
        public string ReporterContact { get; set; } = string.Empty;
        public string City { get; set; } = "Pune";
        public string LocationDescription { get; set; } = string.Empty; // Area / Landmark in City
        public string UrgencyLevel { get; set; } = "Moderate"; // "Critical", "Moderate", "Minor"
        public string Description { get; set; } = string.Empty;
        public string? AssignedAmbulanceId { get; set; }
        public string? AssignedAmbulanceName { get; set; }
        public string Status { get; set; } = "Reported"; // "Reported", "Ambulance Dispatched", "Completed"
        public DateTime ReportTime { get; set; } = DateTime.Now;

        public string UrgencyColor => UrgencyLevel switch
        {
            "Critical" => "#EF4444",  // Red
            "Moderate" => "#F59E0B",  // Orange
            _ => "#3B82F6"            // Blue
        };

        public string ReportTimeDisplay => ReportTime.ToString("hh:mm tt, dd MMM");

        public string AssignedUnitDisplay => string.IsNullOrWhiteSpace(AssignedAmbulanceName)
            ? "Pending NGO assignment"
            : $"Rescue Unit: {AssignedAmbulanceName}";
    }
}
