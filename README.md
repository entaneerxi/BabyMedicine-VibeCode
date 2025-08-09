# Baby Medicine Tracker

A comprehensive web application for tracking baby temperature readings and medicine administrations. This application helps parents maintain accurate health records for their babies, with visual indicators for fever and active medicine tracking.

![Baby Medicine Tracker](https://img.shields.io/badge/Baby%20Medicine%20Tracker-1.0.0-blue)
![.NET 8](https://img.shields.io/badge/.NET-8.0-purple)
![Bootstrap 5](https://img.shields.io/badge/Bootstrap-5.3-purple)
![EF Core](https://img.shields.io/badge/EF%20Core-8.0-purple)

## ? Features

- **Temperature Tracking**
  - Record temperature readings with timestamps
  - Visual indicators for normal, elevated, and fever temperatures
  - Temperature trend charts for monitoring health patterns
  - Thai date format support (dd/MM/yyyy HH:mm)

- **Medicine Administration**
  - Track medicine name, dosage, and duration of effect
  - Calculate when medicines will become inactive
  - View currently active medications
  - Medicine timeline visualization
  
- **Dashboard Overview**
  - See latest temperature reading with status indicators
  - View recently administered medicines
  - Monitor active medicines in real-time
  - Quick access to record new data

## ??? Technology Stack

- **Backend**
  - ASP.NET Core MVC (.NET 8)
  - Entity Framework Core 8
  - SQL Server

- **Frontend**
  - Bootstrap 5 for responsive design
  - Chart.js for data visualization
  - jQuery for enhanced interactivity
  - Font Awesome icons
  
## ?? Requirements

- .NET 8 SDK
- SQL Server (Express, LocalDB, or standard edition)
- Modern web browser

## ?? Getting Started

### Database Setup

The application uses Entity Framework Core migrations to set up the database:

1. Update the connection string in `appsettings.json` if needed
2. Run database migrations:

```
dotnet ef database update
```

### Running the Application

```
dotnet run
```

Or open the solution in Visual Studio and run the project from there.

## ?? Mobile Responsive

The application is fully responsive and works seamlessly on:
- Desktop computers
- Tablets
- Mobile phones

## ?? Data Visualization

- Temperature charts provide visual trends over time
- Color coding for temperature ranges:
  - Green: Normal temperature
  - Yellow: Elevated temperature
  - Red: Fever

## ?? Project Structure

```
BabyMedicine/
??? Controllers/
?   ??? HomeController.cs      # Dashboard view
?   ??? MedicineController.cs  # Medicine record management
?   ??? TemperatureController.cs # Temperature record management
??? Models/
?   ??? TemperatureRecord.cs   # Temperature data model
?   ??? MedicineRecord.cs      # Medicine data model
?   ??? DashboardViewModel.cs  # Combined view model for dashboard
??? Data/
?   ??? BabyMedicineContext.cs # EF Core database context
??? Views/
?   ??? Home/                  # Dashboard views
?   ??? Medicine/              # Medicine record views
?   ??? Temperature/           # Temperature record views
??? wwwroot/                   # Static assets
```

## ?? License

This project is licensed under the MIT License - see the LICENSE file for details.

## ?? Acknowledgements

- [Bootstrap](https://getbootstrap.com/) - Frontend framework
- [Chart.js](https://www.chartjs.org/) - JavaScript charting library
- [Font Awesome](https://fontawesome.com/) - Icon library

## ?? Contact

For questions, feedback, or support, please open an issue on the repository.