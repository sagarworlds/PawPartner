using System.Collections.Generic;

namespace PuneStrayCare.Helpers
{
    public static class CityConfig
    {
        public static List<string> Cities { get; } = new()
        {
            "Pune",
            "Mumbai",
            "Bangalore",
            "Delhi",
            "Hyderabad"
        };

        private static readonly Dictionary<string, List<string>> CityAreas = new()
        {
            { "Pune", new() { "Kothrud", "Viman Nagar", "Koregaon Park", "Baner", "Hadapsar", "Hinjawadi", "Katraj", "Shivaji Nagar", "Kalyani Nagar" } },
            { "Mumbai", new() { "Andheri", "Bandra", "Colaba", "Borivali", "Dadar", "Thane", "Navi Mumbai", "Kurla" } },
            { "Bangalore", new() { "Indiranagar", "Koramangala", "Whitefield", "HSR Layout", "Jayanagar", "Electronic City", "Yelahanka" } },
            { "Delhi", new() { "Connaught Place", "Dwarka", "Saket", "Karol Bagh", "Vasant Kunj", "Rohini", "South Ext" } },
            { "Hyderabad", new() { "Gachibowli", "Jubilee Hills", "Banjara Hills", "Madhapur", "Secunderabad", "Ameerpet", "Hitech City" } }
        };

        public static List<string> GetAreasForCity(string city)
        {
            if (CityAreas.TryGetValue(city, out var areas))
            {
                return areas;
            }
            return new List<string> { "Central Area" }; // fallback
        }
    }
}
