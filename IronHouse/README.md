# IronHouse — Fitness & Workout Tracking Web Application

**IronHouse** is an ASP.NET Core MVC web application for tracking workouts, exercise sets, and body measurements, paired with a searchable, role-managed Exercise Library.

---

## Key Features

- **Authentication & Role-Based Authorization (ASP.NET Core Identity):**
  - User registration, login, and logout.
  - **Administrator** role with full CRUD access to manage the shared Exercise Library.
  - **Standard Users** can browse/filter exercises and manage their own personal fitness records.
- **Per-User Data Isolation:**
  - All workout logs, set logs, and body measurements are strictly scoped to the authenticated user (`UserId`), preventing unauthorized access or modification across accounts.
- **Exercise Library (`/Exercises`):**
  - Browse all exercises ordered by muscle group and name.
  - Real-time search by exercise name or description, filtering by muscle group, and SQL-backed pagination (`PaginatedList<T>`).
- **Workout & Set Logging (`/WorkoutLogs` & `/SetLogs`):**
  - Log workout sessions with date, workout type, duration, calories burned, and notes.
  - Search workout logs by workout type or notes with paginated results.
  - Add and manage individual sets (`WeightKg`, `Reps`, linked `Exercise`) directly within each workout's details view.
- **Body Measurements Tracking (`/BodyMeasurements`):**
  - Track weight and body measurements over time with full CRUD support.
- **Custom Error Handling:**
  - Dedicated user-friendly **404 (Page Not Found)** and **500 (Server Error)** views integrated into the application layout.

---

## Architecture & Tech Stack

- **Framework:** ASP.NET Core MVC (.NET 8.0)
- **ORM & Database:** Entity Framework Core with SQL Server / LocalDB (`ApplicationDbContext`)
- **Frontend:** Razor Views, Bootstrap 5, client-side & server-side DataAnnotations validation
- **Architecture:**
  - **Models (`IronHouse.Models`):** `ApplicationUser`, `Exercise`, `WorkoutLog`, `SetLog`, `BodyMeasurement`
  - **ViewModels (`IronHouse.ViewModels`):** Dedicated form ViewModels (`ExerciseFormViewModel`, `WorkoutLogFormViewModel`, `SetLogFormViewModel`, `BodyMeasurementFormViewModel`) preventing over-posting
  - **Service Layer (`IronHouse.Services`):** Interface-backed services (`IExerciseService`, `IWorkoutService`, `ISetLogService`, `IBodyMeasurementService`) isolating business logic and EF Core queries from controllers
  - **Unit Tests (`IronHouse.Tests`):** NUnit test suite using `Microsoft.EntityFrameworkCore.InMemory` covering all application services

---

## Getting Started

### Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server / SQL Server LocalDB (included with Visual Studio 2022)

### Setup & Run
1. Clone the repository:
   ```bash
   git clone [https://github.com/](https://github.com/)deniparushev/IronHouse.git
   cd IronHouse
   ```
2. Verify the `DefaultConnection` string in `IronHouse/appsettings.json` matches your local SQL Server instance.
3. Apply Entity Framework Core migrations (or run `Update-Database` in Visual Studio's Package Manager Console):
   ```bash
   dotnet ef database update --project IronHouse
   ```
4. Run the application (the Administrator role and seeded admin account are created automatically on startup):
   ```bash
   dotnet run --project IronHouse
   ```
5. Run the unit test suite:
   ```bash
   dotnet test
   ```

---

## Seeded Administrator Account

> **Note:** Use the credentials below to test Administrator features (creating, editing, and deleting exercises in the Exercise Library):
- **Email:** `admin@ironhouse.com`
- **Password:** `Admin123!`