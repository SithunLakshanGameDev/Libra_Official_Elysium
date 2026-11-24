# Elysium Identity Service

The Identity service is responsible for users, roles, authentication
and organization membership.

## Current implementation

- API, Application, Domain, Infrastructure, Contracts and Tests projects
- ASP.NET Core Identity user model and SQL Server database context
- Initial migration creating the Identity tables
- Swagger UI in Development
- Health endpoint and an automated health-endpoint test
- Development startup seeds eight roles without duplicating existing roles
- Optional fictional demo accounts, with passwords supplied through User Secrets

- JWT login, hashed refresh tokens, rotation, replay protection and logout
- Database validation of active sessions and security stamps
- Protected account-status and platform-role changes with durable audit records
- Organisations, membership policies, pagination and transactional membership audit
- Real SQL Server security/integration tests and Swagger bearer documentation

Public registration is not implemented; the supplied Identity issues use seeded demonstration accounts.
See [backend report](docs/IDENTITY_BACKEND_REPORT.md) for implementation, policy, evidence and limitations.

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

## Development roles and demo accounts

In Development mode, startup creates any missing roles:

- Citizen
- EmergencyCoordinator
- CaseManager
- LogisticsManager
- ShelterAdministrator
- VolunteerCoordinator
- PartnerOfficer
- SystemAdministrator

Demo-account creation is disabled by default. To enable it locally,
configure DemoAccounts:Enabled and DemoAccounts:Password in User Secrets.

Run this in PowerShell to enter the password privately:

```powershell
$demoSecurePassword = Read-Host "Choose a demo password" -AsSecureString
$demoCredential = [System.Management.Automation.PSCredential]::new(
    "demo",
    $demoSecurePassword
)

try {
    @{
        'DemoAccounts:Enabled' = 'true'
        'DemoAccounts:Password' = $demoCredential.GetNetworkCredential().Password
    } | ConvertTo-Json -Compress |
        dotnet user-secrets set --project Elysium.Identity.Api
}
finally {
    Remove-Variable demoSecurePassword, demoCredential
}
```

Choose a demo-only password with at least 12 characters, including
uppercase and lowercase letters, a number and a symbol.
Never commit or include the password in screenshots.

Apply database migrations before starting the API. On Development
startup, the seeder creates one fictional account per role, using
the lowercase role name followed by @example.test. For example:

- citizen@example.test
- systemadministrator@example.test

New demo accounts receive the configured password, which ASP.NET Core
Identity hashes before storage.

Repeated startup does not duplicate existing accounts or role assignments.
It does not reset existing passwords. Changing DemoAccounts:Password
only affects accounts created afterward.

To disable demo-account seeding:

```powershell
dotnet user-secrets set "DemoAccounts:Enabled" "false" --project Elysium.Identity.Api
```

Restart the API after changing settings. Disabling seeding does not
delete existing accounts. Neither seeder runs in Testing or Production
under the current startup configuration.

These accounts are for local demonstrations. Login endpoints are
not implemented yet.

## Run tests

```powershell
dotnet test Elysium.Identity.Tests/Elysium.Identity.Tests.csproj
```

The current health test runs without Docker or real database credentials.
It checks the API response, not database connectivity or TLS certificates.

## Current limitations

- WeatherForecast is a starter endpoint, not an Identity feature.
- The health endpoint checks application availability only.
- SQL security/integration tests run with `scripts/Verify.ps1`; ordinary tests skip those checks when `IDENTITY_TEST_SQL` is absent.
- Central audit-event delivery requires Intelligence-team transport integration; records currently remain in the local outbox.

## Complete backend verification

With Docker Desktop and the existing SQL container running, from this Identity folder:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\Verify.ps1
```

The runner reads the existing database User Secret without printing it, creates a separate GUID-named verification database, applies all migrations, tests the real SQL/HTTP paths and deletes only that temporary database. Evidence is saved under `evidence/`. The implementation's development database is preserved. Passing isolated tests with SQL tests skipped is not full integration evidence.

After installing the completion changes, apply the included `AddOrganisationsAndMemberships` migration using the migration command above. Do not create another migration for the same change.

JWT settings are `Jwt:Issuer`, `Jwt:Audience`, `Jwt:SigningKey` (Base64 of at least 32 random bytes) and `Jwt:AccessTokenMinutes` (1-30, currently 15). Use local secrets or deployment configuration. Session lifetime is seven days and refresh rotation does not extend it. Agree shared issuer/audience with the team.

POST `/api/v1/auth/logout` takes the same refresh-token request shape as refresh and returns 204. It ends only that token family; subsequent requests with that family's access token receive 401. Role/account-state changes invalidate existing credentials through security-stamp checks.

Organisation endpoints use organisation-local `Administrator` and `Member` roles. They do not grant platform roles. A system administrator creates organisations with an existing active user as the first administrator. Membership changes require an organisation administrator for that specific organisation or a system administrator. See [report](docs/IDENTITY_BACKEND_REPORT.md) and [event contracts](docs/IDENTITY_EVENT_CONTRACTS.md).
