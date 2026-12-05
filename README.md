# Fairway Notes – A Golf Hobby Website (ASP.NET Core MVC)

For my final project, I built Fairway Notes, an ASP.NET Core 8 MVC website about my favorite hobby, golf. It explains the basics of the game, lists the famous courses on my bucket list, and tracks the teams and players in my golf league. All of the course, team, and player data is stored in a SQL Server LocalDB database through Entity Framework Core.

## Pages

| Page | Route | Controller |
|---|---|---|
| Home | `/` | `HomeController` |
| About Golf | `/Home/AboutGolf` | `HomeController` |
| About Me | `/Home/AboutMe` | `HomeController` |
| Bucket List Courses (database table) | `/Courses` | `CoursesController` |
| League Teams (with create/edit/delete/details) | `/Teams` | `TeamsController` |
| Players (with create/edit/delete and a team filter) | `/Players` | `PlayersController` |
| Privacy | `/Home/Privacy` | `HomeController` |

## How I structured the project

- `Controllers/` – four controllers: Home, Courses, Teams, and Players
- `Models/` – the `Course`, `Team`, and `Player` models, with data annotations for validation
- `Data/GolfContext.cs` – my Entity Framework Core `DbContext`, which seeds sample data
- `Migrations/` – the `InitialCreate` migration that creates the `Courses`, `Teams`, and `Players` tables
- `Views/` – a folder of Razor views for each controller, plus `Shared/_Layout.cshtml`, `_ViewStart.cshtml`, and `_ViewImports.cshtml`
- `wwwroot/` – CSS, JavaScript, Bootstrap, and jQuery

## Database

The connection string is in `appsettings.json` and points to my local SQL Server LocalDB instance:

```
Server=(localdb)\MSSQLLocalDB;Database=GolfHobbyDb;Trusted_Connection=True;MultipleActiveResultSets=true
```

In `Program.cs`, I register `GolfContext` with `AddDbContext`, and the controllers receive it through constructor dependency injection. The app applies the migration automatically when it starts. You can also create the database yourself from the Package Manager Console:

```
Update-Database
```

## Running it

You need Visual Studio 2022 (which includes SQL Server LocalDB) or the [.NET 8 SDK](https://dotnet.microsoft.com/download). Open the project and press F5, or run this from the project folder:

```bash
dotnet run
```

## Branches

- `main` – my stable code
- `feature/players` – the branch where I built the Players feature before merging it into `main`
