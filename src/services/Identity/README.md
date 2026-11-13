# Elysium Identity Service

The Identity service is responsible for users, roles, authentication
and organization membership.

## Current implementation

- API, Application, Domain, Infrastructure, Contracts and Tests projects
- ASP.NET Core Identity user model and SQL Server database context
- Initial migration creating the Identity tables
- Swagger UI in Development
- Health endpoint and an automated health-endpoint test

Registration, login, JWTs, refresh tokens and organization management
are not implemented yet.

## Requirements

- .NET 10 SDK
- Docker Desktop for the local SQL Server database
- SQL Server container named `elysium-identity-sql`
- Local database endpoint: `127.0.0.1,14330`
- Database name: `Elysium_Identity`

Run the following commands from `src/services/Identity`.

## Local configuration

The API requires the configuration key:

`ConnectionStrings:IdentityDatabase`

Store its value using .NET User Secrets or an environment variable.
Do not commit database passwords or connection strings.

Each developer must configure their own local connection setting.
The repository does not include the password.

The local container uses SQL Server 2022 Developer edition and the
Docker volume `elysium-identity-sql-data` for persistent storage.

## Restore and build

```powershell
dotnet tool restore
dotnet restore Elysium.Identity.sln
dotnet build Elysium.Identity.sln
```

## Start the existing local database

Open Docker Desktop, then run:

```powershell
docker start elysium-identity-sql
```

This command assumes the local SQL Server container has already been created.

## Apply database migrations

After configuring the connection setting:

```powershell
dotnet ef database update --project Elysium.Identity.Infrastructure --startup-project Elysium.Identity.Api --context IdentityDbContext -- --environment Development
```

## Run the API

Trust the development certificate once:

```powershell
dotnet dev-certs https --trust
```

Start the API:

```powershell
dotnet run --project Elysium.Identity.Api --launch-profile https
```

- Swagger: https://localhost:7007/swagger
- Health: https://localhost:7007/health

Use Ctrl+C to stop the API.

## Run tests

```powershell
dotnet test Elysium.Identity.Tests/Elysium.Identity.Tests.csproj
```

The current health test runs without Docker or real database credentials.
It checks the API response, not database connectivity or TLS certificates.

## Current limitations

- WeatherForecast is a starter endpoint, not an Identity feature.
- The health endpoint checks application availability only.
- Authentication and authorization tests will be added with those features.