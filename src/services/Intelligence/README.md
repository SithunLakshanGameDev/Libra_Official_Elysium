# Elysium Intelligence Service

Local foundation for AI recommendations, human-review records, notification attempts, audit history and provider adapters.

Recommendations are advisory. The default provider is deterministic and rule-based, so the service can be demonstrated without an external AI provider. Priority and allocation recommendations stay `AwaitingReview` until an authorised human review accepts or rejects them. The external AI adapter is registered in front of that provider and falls back to it when the external provider is not configured or fails.

## Prerequisites

- .NET 10 SDK
- Docker Desktop, when running the SQL Server and API stack below
- SQL Server, when applying migrations outside Docker

## Run the API

```bash
dotnet run --project src/services/Intelligence/Elysium.Intelligence.Api
```

Use the `http` launch profile when SQL Server is not required.

- Swagger UI (Development): `http://localhost:5312/swagger`
- OpenAPI document: `http://localhost:5312/openapi/v1.json`
- Health check: `GET /health` (does not require SQL Server)

## Docker Desktop

The repository does not yet include the platform Compose file. This service-local stack starts SQL Server and the Intelligence API only:

```bash
docker compose --env-file .env.example -f src/services/Intelligence/docker-compose.yml up --build
```

From the Windows host:

- Health: `http://127.0.0.1:8080/health`
- Swagger UI: `http://127.0.0.1:8080/swagger`
- OpenAPI document: `http://127.0.0.1:8080/openapi/v1.json`

```powershell
Invoke-WebRequest http://127.0.0.1:8080/health
```

Compose interpolates `SQL_SERVER_PASSWORD`. A shell value overrides `--env-file`. SQL Server rejects passwords that are not complex enough (uppercase, lowercase, a digit and a symbol). The shared placeholder in `.env.example` does not meet that policy, so set a local password before starting the stack and do not commit it.

```powershell
$env:SQL_SERVER_PASSWORD = "<complex local password>"
docker compose --env-file .env.example -f src/services/Intelligence/docker-compose.yml up --build
```

SQL Server is published on host port `1433`. The API is published on host port `8080` and does not apply migrations at startup. When the design-time factory should target this container, set `ConnectionStrings__Intelligence` to the same local password.

Stop the stack:

```bash
docker compose --env-file .env.example -f src/services/Intelligence/docker-compose.yml down
```

## Database

Connection string key: `ConnectionStrings:Intelligence` in `Elysium.Intelligence.Api/appsettings.json` (database `Elysium_Intelligence`).

The design-time factory uses that same local connection string unless `ConnectionStrings__Intelligence` is set.

When SQL Server is available:

```bash
dotnet ef database update \
  --project src/services/Intelligence/Elysium.Intelligence.Infrastructure \
  --startup-project src/services/Intelligence/Elysium.Intelligence.Api
```

## Tests

```bash
dotnet test src/services/Intelligence/Elysium.Intelligence.Tests
```

## Known limitations

- The local notification adapter records an in-process attempt. Email and SMS gateways are not called.
- The mapping adapter normalizes WGS84 coordinates for a later OpenStreetMap integration. It does not call the network.
- Retry of the external AI adapter is immediate and limited to two attempts. Timeout and backoff policies stay behind that adapter until a shared resilience package is approved.
- Account authentication is owned by the Identity service. This foundation records whether a human review was authorised; it does not issue JWTs.
- RabbitMQ subscription for `NotificationRequested` is not wired in this foundation.
