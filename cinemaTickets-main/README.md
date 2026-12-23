# cinemaTickets

[![CI](https://github.com/KostadinZh/cinemaTickets/actions/workflows/ci.yml/badge.svg)](https://github.com/KostadinZh/cinemaTickets/actions/workflows/ci.yml)

An ASP.NET Core MVC cinema catalogue for movies, cinemas, actors, and producers.

## Refactoring status

The baseline was moved from .NET 7 to .NET 10. The first regression fixes cover the producer deletion bug, missing movie service registration, unawaited database writes, and movie detail requests for missing records. The project now has SQLite-backed regression and endpoint tests plus a GitHub Actions build and test workflow.

The current refactor adds async service APIs with cancellation support, safe handling for missing entities, a database-side movie search, antiforgery validation for MVC forms, EF Core migrations at startup, and development-only seed data.

Authentication is not part of this catalogue’s current workflow, so the unused ASP.NET Identity model and tables are removed by the `RefactorSchema` migration. It drops the `AspNet*` tables; back up or export any Identity records before deploying that migration if the database contains accounts.

## Requirements

- .NET SDK 10.0.401 (see `global.json`)
- SQL Server LocalDB for the default local development connection, or set `ConnectionStrings__DefaultConnection` to another SQL Server connection string

## Run locally

Set a local connection string with user secrets if needed:

```powershell
dotnet user-secrets init --project src/cinemaTickets.csproj
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your SQL Server connection string>" --project src/cinemaTickets.csproj
dotnet run --project src/cinemaTickets.csproj
```

Database migrations run during startup. Sample records are seeded only in the Development environment. Keep real credentials out of tracked settings files; CI and production can provide `ConnectionStrings__DefaultConnection` as an environment variable or secret.

## Test

Tests use SQLite in-memory and do not require SQL Server:

```powershell
dotnet test --configuration Release
```

Check formatting and build:

```powershell
dotnet format --verify-no-changes
dotnet build --configuration Release
```

## Known baseline issues addressed

- Producer deletion previously queried and removed an actor.
- The movie service was not registered with dependency injection and its class name did not match the interface.
- Several service writes were not awaited, and update methods trusted the submitted entity ID.
- Missing entity lookups returned a view name that did not exist.
- Movie filtering previously loaded all rows before filtering in memory.
- Startup used `EnsureCreated`, preventing normal migration-based schema evolution.
