# MVCDemo

Small ASP.NET Core MVC demo app for CRUD operations on a `Student` model.

## Prerequisites
- .NET runtime required by the project: .NET 8.0 (install if you built with net8.0). Run:
  `dotnet --list-runtimes`
- SQL Server LocalDB (for development) or any SQL Server instance you prefer.
- Optional: `sqlcmd` for running the provided SQL script from the command line.

## Build & Run
Using Visual Studio
- Open the solution `MVCDemo.sln` in Visual Studio
- Set `MVCDemo` as the startup project and run (F5 or Ctrl+F5)

Using the CLI (PowerShell)
- From the repository root:
  `dotnet restore`
  `dotnet build`
  `dotnet run --project MVCDemo\MVCDemo.csproj`

If you see a message about a missing runtime, either install the required runtime (recommended) or change the project's `TargetFramework` in `MVCDemo\MVCDemo.csproj` to match an installed SDK/runtime.

## Database setup
The app expects a LocalDB database named `LabDB` with a `dbo.Student` table and a stored procedure `dbo.AddRecord`.

Scripts provided:
- `create_labdb.sql` (commented inside project to avoid build/validation issues)
- `Database/create_labdb.sql.txt` (copy of the SQL you can run)

Recommended (sqlcmd)
1. Start LocalDB if necessary:
   `sqllocaldb start MSSQLLocalDB`
2. Run the script (from repo root):
   `sqlcmd -S "(localdb)\MSSQLLocalDB" -i .\Database\create_labdb.sql.txt`

If you don't have `sqlcmd`:
- Use Visual Studio → SQL Server Object Explorer → connect to `(localdb)\MSSQLLocalDB` → New Query → open the SQL file contents and Execute.

Note: `Database/create_labdb.sql.txt` is intentionally plain text; remove the surrounding comment markers if you copy from `create_labdb.sql` which is commented to avoid build issues.

## Logger
- Source: `MVCDemo\Logger\FileLogger.cs`
- Runtime log file location: `Logs\Log.txt` under the application base directory. Example debug path:
  `MVCDemo\bin\Debug\net8.0\Logs\Log.txt`

The logger implementation was made resilient (creates a local `Logs` folder and swallows exceptions) and the original `C:\Log\Log.txt` code was kept commented in the source for reference.

## Code changes / notes
- `MVCDemo\Models\StudentViewModel.cs` was refactored to use parameterized queries, `using` blocks for `SqlConnection`/`SqlCommand`, schema-qualified names and safer handling when the stored procedure is missing (falls back to an INSERT).
- SQL creation script is included in `Database/create_labdb.sql.txt` (see Database setup above).

## Testing the app
1. Ensure the database is created and LocalDB is running.
2. Run the app (see Build & Run).
3. Use the UI to Create / Read / Update / Delete students.

## Suggestions (optional)
- For a resume-ready project, consider adding EF Core with migrations so the schema can be managed from code and created via `dotnet ef database update`.
- Add a `README` section describing endpoints and screenshots if you plan to publish to GitHub.

If you want, I can add an automated README badge, or add EF Core migrations and a small `Make`/PowerShell script to initialize the database automatically.
