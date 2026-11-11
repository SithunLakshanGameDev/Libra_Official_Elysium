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

## Local SQL Server password

SQL Server rejects the shared placeholder `CHANGE_ME_LOCALLY` in the repository `.env.example` because it is not complex enough. This service uses a local development password instead:

`Aa1!J3xzCLmYiijA45TtePMBLPcg`

That password is set in:

- `docker-compose.yml`, used when `SQL_SERVER_PASSWORD` is not already set
- `src/services/Intelligence/.env.example`
- `Elysium.Intelligence.Api/appsettings.json` (`ConnectionStrings:Intelligence`)
- `IntelligenceDbContextFactory`, unless `ConnectionStrings__Intelligence` is set

Do not pass the repository root `.env.example` to this Compose stack. Its `SQL_SERVER_PASSWORD` is still `CHANGE_ME_LOCALLY`.

## Docker Desktop

The repository does not yet include the platform Compose file. This service-local stack starts SQL Server and the Intelligence API only:

```bash
docker compose -f src/services/Intelligence/docker-compose.yml up --build
```

From the Windows host:

- Health: `http://127.0.0.1:8080/health`
- Swagger UI: `http://127.0.0.1:8080/swagger`
- OpenAPI document: `http://127.0.0.1:8080/openapi/v1.json`

```powershell
Invoke-WebRequest http://127.0.0.1:8080/health
```

SQL Server is published on host port `1433`. The password is documented in [Local SQL Server password](#local-sql-server-password). The API is published on host port `8080` and does not apply migrations at startup. The design-time factory uses the same local password unless `ConnectionStrings__Intelligence` is set.

Stop the stack:

```bash
docker compose -f src/services/Intelligence/docker-compose.yml down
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

## Deterministic priority recommendation

`POST /api/v1/recommendations` asks the rule-based provider for advice and stores the recommendation with its audit record. `GET /api/v1/recommendations/{id}` returns that stored advice. Priority recommendations stay `AwaitingReview`. The caller supplies `actorId` until the Identity service issues tokens.

Priority score uses two inputs. A missing factor is dropped and the remaining weight is renormalized. The score is rounded to 4 decimal places.

| Input | Range | Weight |
|---|---|---|
| Urgency | 0–100 | 0.70 |
| People affected | 0 or more, capped at 500 | 0.30 |

`score = (urgency / 100) * 0.70 + (min(peopleAffected, 500) / 500) * 0.30`

| Score | Priority |
|---|---|
| 0.80 or more | Critical |
| 0.55 or more, below 0.80 | High |
| 0.30 or more, below 0.55 | Medium |
| below 0.30 | Low |

Confidence is separate from the score and stays inside 0–1:

| Inputs supplied | Confidence |
|---|---|
| Urgency and people affected | 0.9000 |
| One of those factors | 0.5500 |
| Neither factor | 0.2500 |

The explanation names each supplied factor, its value and weight, any omitted factor, the priority, the score and the confidence. Provider metadata is `rule-based` version `2`. Values outside the ranges above are rejected. Omitting a priority factor still returns a recommendation.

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
