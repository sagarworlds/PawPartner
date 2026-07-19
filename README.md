# Paw Partner: Stray Animal Management & Medical Care App

[![.NET MAUI](https://img.shields.io/badge/.NET_MAUI-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/en-us/apps/maui)
[![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/csharp/)

Stray Care is a cross-platform mobile application developed with **.NET 10 MAUI**, designed to help citizens, animal lovers, and non-governmental organizations (NGOs) log, track, and coordinate stray animal welfare operations across Indian cities.

The application addresses critical urban issues such as human-animal conflicts and delayed medical responses to injured or sick animals by streamlining tracking and medical dispatch efforts.

---

## 🌟 Key Features

### 1. Stray Census & Animal Birth Control (ABC) Tracker
* **Sighting Logging**: Record new stray animal sightings with identifiers, species, location, and description.
* **ABC Status Tracking**: Easily view and update sterilization status (`Sterilized`, `Unsterilized`, `In Progress`) and vaccination status (`Fully Vaccinated`, `Partially Vaccinated`, `Not Vaccinated`).
* **Search & Filters**: Find specific animals or filter list views by species and sterilization status.

### 2. On-Demand Ambulance & Rescue Dispatch Simulator
* **Emergency Dispatch**: Citizen-facing form to report injured or sick animals.
* **Automatic Matching**: The dispatcher simulator matches emergency reports with the nearest available rescue vehicle/driver in the active city.
* **Rescue Lifecycle Management**: View active operations and mark cases as complete once resolved, releasing vehicles back to the available fleet.

### 3. Foster Finder
* **Host Directory**: Browse temporary foster homes accepting dogs, cats, or both, with clear capacity slot tracking.
* **Host Registration**: Enable animal lovers to register their homes as foster shelters directly through the app.

### 4. Dynamic Multi-City Support
* Set default city to **Pune**, with option to switch active city to other major Indian cities (e.g. Mumbai, Bangalore, Delhi, Hyderabad).
* Location picker drop-downs automatically adjust area list based on selected city (e.g., Kothrud/Viman Nagar for Pune, Andheri/Bandra for Mumbai).

---

## 🛠️ Architecture & Tech Stack

* **Framework**: .NET 10.0 MAUI (Multi-platform App UI)
* **Design Pattern**: MVVM (Model-View-ViewModel) using `CommunityToolkit.Mvvm`
* **UI Controls & Converters**: `CommunityToolkit.Maui`
* **Local Storage**: Stateful JSON file-based database service (`DataService.cs`) persisting state locally in the platform-specific AppData directory.

---

## 🚀 Running the Application

### Prerequisites
* [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
* MAUI workload installed (`maui-windows`, `android`, or `ios` depending on target platform)
* [IDE] Visual Studio 2022 (with .NET MAUI Workload) or VS Code with MAUI extensions.

### Command Line Execution (Windows)
```powershell
# Navigate to the project root directory
cd PuneStrayCare

# Restore dependencies
dotnet restore

# Run on Windows Desktop
dotnet run -f net10.0-windows10.0.19041.0
```

---

## 📁 Directory Structure
```text
PuneStrayCare/
├── Models/             # Data models (StrayAnimal, Ambulance, FosterHome, EmergencyCall)
├── Services/           # Services (IDataService, DataService local JSON repository)
├── ViewModels/         # MVVM ViewModels coordinating views and services
├── Views/              # XAML Views (MainPage, CensusPage, AmbulancePage, FosterPage)
├── Platforms/          # Platform-specific configurations (Android, iOS, Windows, Mac)
└── Resources/          # Fonts, Icons, Styles, and Images assets
```

---

## ⭐ Support & Issues

If you find this project useful, please consider giving it a ⭐ star! 

If you encounter any bugs or have feature requests, please [open an issue](../../issues) on the repository. We appreciate your feedback!
