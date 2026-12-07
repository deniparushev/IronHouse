# IronHouse — Fitness & Workout Tracking Platform

![.NET 8.0](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat-square&logo=dotnet)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-0078D4?style=flat-square)
![EF Core](https://img.shields.io/badge/Entity%20Framework%20Core-SQL%20Server-CC2927?style=flat-square)
![Bootstrap 5](https://img.shields.io/badge/Bootstrap-5-7952B3?style=flat-square&logo=bootstrap)
![NUnit](https://img.shields.io/badge/Tests-24%20Passing%20(NUnit)-22B14C?style=flat-square)

**IronHouse** is a full-stack ASP.NET Core MVC web application built with .NET 8.0 for logging workouts, tracking progressive overload across individual sets, monitoring body measurements, and browsing a role-managed Exercise Library.

---

## Core Functionality & Access Matrix

| Module | Route | Access Level | Capabilities |
| :--- | :--- | :--- | :--- |
| **Home & Error Handling** | `/`, `/Home/StatusCodeError/{code}` | Public | Landing page and custom layout-integrated **404** and **500** error pages |
| **Exercise Library** | `/Exercises` | Public (Read) / **Administrator** (Write) | Real-time keyword search, muscle-group filtering, SQL-backed pagination, and Admin-only CRUD |
| **Workout Logs** | `/WorkoutLogs` | Authenticated User (Owner-Scoped) | Create, search, paginate, edit, and delete personal training sessions |
| **Set Logs** | `/SetLogs` | Authenticated User (Owner-Scoped) | Log weight (kg), repetitions, and exercise pairings directly inside a workout session |
| **Body Measurements** | `/BodyMeasurements` | Authenticated User (Owner-Scoped) | Track bodyweight and body metrics over time with full CRUD support |

---

## Database Schema & Entity Relationships

IronHouse uses **Entity Framework Core** (Code-First) with SQL Server and ASP.NET Core Identity (`ApplicationUser`):

```mermaid
erDiagram
    ApplicationUser ||--o{ WorkoutLog : "owns"
    ApplicationUser ||--o{ BodyMeasurement : "tracks"
    WorkoutLog ||--o{ SetLog : "contains"
    Exercise ||--o{ SetLog : "referenced in"

    ApplicationUser {
        string Id PK
        string UserName
        string Email
    }

    Exercise {
        int Id PK
        string Name
        string MuscleGroup
        string Description
    }

    WorkoutLog {
        int Id PK
        string UserId FK
        datetime Date
        string WorkoutType
        int Duration
        int CaloriesBurned
        string Notes
    }

    SetLog {
        int Id PK
        int WorkoutLogId FK
        int ExerciseId FK
        double WeightKg
        int Reps
    }

    BodyMeasurement {
        int Id PK
        string UserId FK
        datetime Date
        double WeightKg
        double WaistCm
    }
```

---

## Architecture & Security

The solution follows a clean **N-Tier / Service-Oriented MVC architecture** separating data access, business rules, form binding, and presentation:

- **Service Layer (`IronHouse.Services`):** Controllers depend strictly on interfaces (`IExerciseService`, `IWorkoutService`, `ISetLogService`, `IBodyMeasurementService`), keeping EF Core queries and business logic decoupled from HTTP handling.
- **Database-Side Pagination (`PaginatedList<T>`):** Executes `CountAsync()`, `Skip()`, and `Take()` directly in SQL rather than loading entire tables into memory.
- **Over-Posting Protection:** All create and edit forms bind to dedicated ViewModels (`ExerciseFormViewModel`, `WorkoutLogFormViewModel`, `SetLogFormViewModel`, `BodyMeasurementFormViewModel`) rather than domain entities.
- **Strict Data Isolation (IDOR Prevention):** Every query and mutation on `WorkoutLog`, `SetLog`, and `BodyMeasurement` verifies `UserId` ownership in the service layer.
- **CSRF & XSS Mitigation:** State-changing `POST` endpoints enforce `[ValidateAntiForgeryToken]`, and Razor views automatically HTML-encode user input.

---

## Solution Structure

```text
IronHouse/                          # Repository Root
├── IronHouse/                      # Solution Directory
│   ├── IronHouse/                  # Main ASP.NET Core MVC Web Application
│   │   ├── Controllers/            # MVC Controllers (Exercises, WorkoutLogs, SetLogs, BodyMeasurements, Home)
│   │   ├── Data/                   # ApplicationDbContext, DbSeeder, EntityValidationConstants, Migrations
│   │   ├── Helpers/                # PaginatedList<T> query pagination helper
│   │   ├── Models/                 # Domain entities (ApplicationUser, Exercise, WorkoutLog, SetLog, BodyMeasurement)
│   │   ├── Services/                   # Business logic & EF Core data access + Contracts/ interfaces
│   │   ├── ViewModels/             # Input/validation ViewModels & ErrorViewModel
│   │   ├── Views/                  # Razor views & custom 404/500 error pages
│   │   └── Program.cs              # DI container, Identity configuration, middleware & status code routing
│   ├── IronHouse.Tests/            # NUnit Unit Test Project (EF Core InMemory)
│   │   ├── ExerciseServiceTests.cs
│   │   ├── WorkoutServiceTests.cs
│   │   ├── SetLogServiceTests.cs
│   │   └── BodyMeasurementServiceTests.cs
│   └── IronHouse.sln
└── README.md
```

---

## Getting Started

### Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server / SQL Server Express / LocalDB

### Installation & Local Setup
1. **Clone the repository:**
   ```bash
   git clone [https://github.com/deniparushev/IronHouse.git](https://github.com/deniparushev/IronHouse.git)
   cd IronHouse
   ```
2. **Verify the connection string:**
   Check `DefaultConnection` in `IronHouse/IronHouse/appsettings.json` to ensure it matches your local SQL Server instance.
3. **Apply Entity Framework Core migrations:**
   ```bash
   dotnet ef database update --project IronHouse/IronHouse
   ```
   *(Alternatively, open `IronHouse/IronHouse.sln` in Visual Studio and run `Update-Database` in the Package Manager Console.)*
4. **Launch the application:**
   ```bash
   dotnet run --project IronHouse/IronHouse
   ```
   *(The `Administrator` role and default admin account are seeded automatically on startup via `DbSeeder`.)*

---

## Running Unit Tests

The `IronHouse.Tests` project includes **24 NUnit unit tests** using `Microsoft.EntityFrameworkCore.InMemory` covering CRUD operations, search/pagination filtering, and per-user data isolation across all four services:

```bash
dotnet test IronHouse/IronHouse.sln
```

---

## Seeded Administrator Credentials

Use the account below to test **Administrator** capabilities (adding, editing, and deleting exercises in `/Exercises`):

- **Email:** `admin@ironhouse.com`
- **Password:** `Admin123!`
