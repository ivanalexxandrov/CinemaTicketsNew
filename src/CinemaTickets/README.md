# cinemaTickets

## Configuration

Connection strings are intentionally not committed to `appsettings.json`.

For local development:

```bash
cd src/CinemaTickets
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\\mssqllocaldb;Database=CinemaTickets;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

For CI/production, provide the environment variable:

```text
ConnectionStrings__DefaultConnection
```

## Database

The application applies EF Core migrations at startup with `Database.MigrateAsync()`.

A new migration converts `Movies.Price` to `decimal(10,2)` and replaces legacy remote image URLs with the local placeholder. Back up an existing database before applying migrations.

## Seed data

Seed data runs automatically in Development. To enable it in another environment, set:

```text
SeedData__Enabled=true
```

## Authentication

The project currently has no login or role-based authorization flow, so authentication middleware and `[Authorize]` are not enabled. The old Identity-backed context is retained temporarily to preserve compatibility with the repository's existing migration history; the unused `ApplicationUser` model and Identity registration are removed. A future cleanup can replace the context and squash/recreate migrations to remove legacy Identity schema as well.
