# Technology Standards

## Approved stack

| Area | Standard |
|---|---|
| Frontend | React, TypeScript and Vite |
| UI | Material UI |
| Client data | TanStack Query |
| Forms | React Hook Form and Zod |
| Backend | ASP.NET Core Web API |
| Persistence | Entity Framework Core and SQL Server |
| Gateway | YARP |
| Messaging | RabbitMQ and MassTransit |
| Authentication | ASP.NET Core Identity and JWT |
| Validation | FluentValidation |
| Resilience | Polly |
| Logging | Serilog with correlation IDs |
| API documentation | Swagger/OpenAPI |
| Testing | xUnit, FluentAssertions and NSubstitute |
| Containers | Docker and Docker Compose |
| CI | GitHub Actions |
| Mapping | Leaflet and OpenStreetMap |

## Backend rules

- Controllers contain transport concerns only.
- Business rules belong in Domain or Application projects.
- API entities and EF entities are not exposed directly where contracts are required.
- Every asynchronous handler must tolerate redelivery.
- Database changes require an EF Core migration.
- Errors use RFC 7807 Problem Details.

## Frontend rules

- Organise code primarily by business feature.
- Route components do not perform raw HTTP calls.
- API calls use the shared API client and TanStack Query.
- Forms use React Hook Form with Zod schemas.
- Protected routes check authentication and permissions.
- Vite variables beginning with `VITE_` are public and must never contain secrets.

## Package changes

New packages or version changes require lead approval and must be justified in the pull request.
