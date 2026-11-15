# Elysium Resources Service

Local foundation for inventory, stock movements, reservations, allocations, dispatches and shortages.

## Prerequisites

- .NET 10 SDK
- SQL Server (optional until you apply migrations)

## Run the API

```bash
dotnet run --project src/services/Resources/Elysium.Resources.Api
```

- Swagger UI (Development): `https://localhost:7xxx/swagger` (see launch profile port in `Properties/launchSettings.json`)
- Health check: `GET /health` (does not require SQL Server)

## Database

Connection string key: `ConnectionStrings:Resources` in `Elysium.Resources.Api/appsettings.json` (database `Elysium_Resources`).

When SQL Server is available:

```bash
dotnet ef database update \
  --project src/services/Resources/Elysium.Resources.Infrastructure \
  --startup-project src/services/Resources/Elysium.Resources.Api
```

## Tests

```bash
dotnet test src/services/Resources/Elysium.Resources.Tests
```

## API (RES-002)

Authenticated routes under `/api/v1/` for resource items, inventory locations, stock transactions, inventory balances, reservations, allocations, and dispatches. JWT roles: `LogisticsManager` or `SystemAdministrator` for write operations.
