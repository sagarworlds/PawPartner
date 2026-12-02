using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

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

        private static readonly Dictionary<string, List<string>> CityAreas = new(StringComparer.OrdinalIgnoreCase)
        {
            { "Pune", new() { "Kothrud", "Viman Nagar", "Koregaon Park", "Baner", "Hadapsar", "Hinjawadi", "Katraj", "Shivaji Nagar", "Kalyani Nagar" } },
            { "Mumbai", new() { "Andheri", "Bandra", "Colaba", "Borivali", "Dadar", "Thane", "Navi Mumbai", "Kurla" } },
            { "Bangalore", new() { "Indiranagar", "Koramangala", "Whitefield", "HSR Layout", "Jayanagar", "Electronic City", "Yelahanka" } },
            { "Delhi", new() { "Connaught Place", "Dwarka", "Saket", "Karol Bagh", "Vasant Kunj", "Rohini", "South Ext" } },
            { "Hyderabad", new() { "Gachibowli", "Jubilee Hills", "Banjara Hills", "Madhapur", "Secunderabad", "Ameerpet", "Hitech City" } }
        };

        public static List<string> GetAreasForCity(string? city)
        {
            if (!string.IsNullOrWhiteSpace(city) && CityAreas.TryGetValue(city.Trim(), out var areas))
            {
                return new List<string>(areas);
            }
            return new List<string> { "Central Area" }; // fallback
        }

        /// <summary>
        /// Synchronizes a Picker's ObservableCollection only when the underlying city areas actually change,
        /// preventing TwoWay Picker.SelectedItem bindings from resetting to null during routine reloads.
        /// </summary>
        public static string SyncCityAreas(
            ObservableCollection<string> target,
            string? city,
            string? currentSelection,
            bool includeAllOption = false)
        {
            var areas = GetAreasForCity(city);
            var desired = new List<string>(areas.Count + (includeAllOption ? 1 : 0));
            if (includeAllOption)
            {
                desired.Add("All");
            }
            desired.AddRange(areas);

            var preserved = currentSelection;
            if (!target.SequenceEqual(desired))
            {
                target.Clear();
                foreach (var item in desired)
                {
                    target.Add(item);
                }
            }

            if (!string.IsNullOrEmpty(preserved) && desired.Contains(preserved))
            {
                return preserved;
            }

            return includeAllOption ? "All" : desired.FirstOrDefault() ?? string.Empty;
        }
    }
}
