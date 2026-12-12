# Smart Terminal

A lightweight **C#/.NET 8 console application** for managing users and tasks. The project demonstrates object-oriented programming, service-oriented design, dependency injection, asynchronous operations, LINQ queries, input validation, and JSON-based local persistence.

## Features

### User management
- Create users with a name, email address, and age.
- List users alphabetically by name.
- View a user by their `Guid` identifier.
- Update user details.
- Delete users with a confirmation prompt.
- Search users by name or email (case-insensitive).
- Validate required names, email format, and age (1–120).
- Prevent duplicate email addresses (case-insensitive).

### Task management
- Create tasks with a title, optional description, and optional due date.
- List tasks with their status, due date, description, and ID.
- Mark a task as completed or reopen it.
- Delete tasks with a confirmation prompt.
- Display open tasks before completed tasks, then sort by due date.

### Dashboard
The dashboard displays:
- Total users.
- Total tasks.
- Completed tasks.
- Pending tasks.
- Average user age.

### Technical characteristics
- .NET 8 and C#.
- Built-in asynchronous programming with `Task` and async/await.
- Dependency injection using `Microsoft.Extensions.DependencyInjection`.
- JSON file persistence through `System.Text.Json`.
- LINQ for filtering, searching, sorting, counting, and averages.
- Interfaces separating service contracts from implementations.
- `SemaphoreSlim` guards the initial asynchronous data load in the user and task services.
- Temporary-file writes followed by replacement are used when saving JSON data.

## Technology stack

| Technology | Purpose |
|---|---|
| C# | Application language |
| .NET 8 | Runtime and SDK target |
| Microsoft.Extensions.DependencyInjection 8.0.1 | Dependency injection container |
| System.Text.Json | JSON serialization and deserialization |
| LINQ | Searching, sorting, and statistics |

No database server, ORM, web server, or external API is configured in the supplied project. Data is stored locally in JSON files.

## Requirements

- Windows, macOS, or Linux.
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).
- A terminal or IDE such as Visual Studio or Visual Studio Code.

Check the installed SDK:

```bash
dotnet --version
```

## Getting started

1. Clone or download the repository.
2. Open a terminal in the directory containing `SmartTerminal.csproj`.
3. Restore dependencies:

   ```bash
   dotnet restore
   ```

4. Build the application:

   ```bash
   dotnet build
   ```

5. Run it:

   ```bash
   dotnet run
   ```

The application opens the **SMART TERMINAL – MANAGEMENT SYSTEM** console menu.

## Application menu

```text
MAIN MENU
  1. User management
  2. Task management
  3. Search users
  4. Dashboard / statistics
  0. Exit
```

### User management

```text
USER MANAGEMENT
  1. Add user
  2. List users
  3. View user by ID
  4. Update user
  5. Delete user
  0. Back
```

### Task management

```text
TASK MANAGEMENT
  1. Add task
  2. List tasks
  3. Complete / reopen task
  4. Delete task
  0. Back
```

For an optional task due date, enter the date in `yyyy-MM-dd` format, for example `2026-12-31`. Leave the field empty if the task has no due date.

## Project structure

```text
SmartTerminal/
├── Models/
│   ├── TaskItem.cs
│   └── User.cs
├── Services/
│   ├── DashboardService.cs
│   ├── IJsonStorageService.cs
│   ├── ITaskService.cs
│   ├── IUserService.cs
│   ├── JsonStorageService.cs
│   ├── TaskService.cs
│   └── UserService.cs
├── UI/
│   ├── ConsoleApp.cs
│   └── ConsoleUi.cs
├── Program.cs
└── SmartTerminal.csproj
```

### Responsibilities

- **Models** – `User` and `TaskItem` represent the application's data.
- **Services** – service interfaces and implementations contain user/task operations, dashboard calculations, and JSON persistence.
- **UI** – `ConsoleApp` coordinates menus and user interactions; `ConsoleUi` provides shared console formatting and input helpers.
- **Program.cs** – configures dependency injection and starts the console application.
- **SmartTerminal.csproj** – defines the .NET target and NuGet dependency.

## Data storage

The `JsonStorageService` creates a `Data` directory under the application's runtime base directory (`AppContext.BaseDirectory`). The services use these files:

- `Data/users.json` – user records.
- `Data/tasks.json` – task records.

The files are created when data is first saved. If a file does not exist, the storage service returns an empty collection. JSON is written in an indented, human-readable format.

> **Important:** The data directory is relative to the executable's runtime location. When running a Debug build, it is typically under `bin/Debug/net8.0/Data`; for a Release build, it is typically under `bin/Release/net8.0/Data`. Keep a backup of these JSON files if the records are important.

## Architecture and data flow

The application uses a small layered structure:

```text
Console UI
   │
   ▼
UserService / TaskService / DashboardService
   │
   ▼
IJsonStorageService
   │
   ▼
JSON files (Data/users.json, Data/tasks.json)
```

`Program.cs` registers the JSON storage service, user service, task service, dashboard service, and console application with the dependency injection container. The services are registered as singletons.

## Validation and behavior

- User name and email are required.
- Email validation uses a basic regular-expression check; it is not a complete standards-based email verification process.
- User age must be between 1 and 120.
- Email uniqueness is checked without regard to letter casing.
- User search checks both name and email without regard to letter casing.
- User and task records receive a `Guid` identifier and a UTC creation timestamp by default.
- Invalid GUID input and invalid integer input are handled by the console input helpers.
- Task due dates are optional and the console expects `yyyy-MM-dd`.

## Current scope and limitations

This README describes the implementation present in the supplied source archive. The project is a local, single-process console application. The archive does not contain:

- A graphical desktop or web interface.
- User authentication, login, or role-based authorization.
- SQL Server or another relational database integration.
- Automated unit or integration test projects.
- Logging or configuration files for environment-specific settings.

The services load their JSON data into in-memory lists and save changes to disk. The `SemaphoreSlim` in each data service protects the lazy-load operation; it should not be interpreted as full thread-safe synchronization of every subsequent list mutation if the services are later used concurrently.

## Possible future improvements

These are ideas for future development, not features currently included:

- Add automated unit tests for validation and service behavior.
- Introduce full synchronization around concurrent reads and writes.
- Add structured logging and configurable data-file locations.
- Add task editing, filtering, and priority support.
- Add export/import and backup functionality.
- Add a database-backed persistence implementation behind `IJsonStorageService` or a new repository abstraction.

## License

No license file was included in the supplied project archive. Add a `LICENSE` file before distributing the project under an open-source license.
