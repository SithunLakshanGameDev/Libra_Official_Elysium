# Identity backend implementation and verification

Prepared 21 November 2026 for ID-002, ID-003, ID-004 and ID-005.
The completion kit was built against the owner's existing Identity source.
The owner must install it, apply the new migration and complete the evidence/review checklist before claiming issue closure.

## Implementation

| Area | Main classes | Database tables | API |
|---|---|---|---|
| Accounts and roles | ApplicationUser, IdentityRoles, IdentitySeeder, AccountStatusService, UserRoleService | AspNetUsers, AspNetRoles, AspNetUserRoles and remaining ASP.NET Identity tables | PATCH /api/v1/users/{userId}/status; PATCH /api/v1/users/{userId}/roles |
| Login and sessions | IdentityAuthenticationService, JwtOptions, RefreshToken, AccessSessionValidator, JwtAuthenticationExtensions | RefreshTokens | POST /api/v1/auth/login; POST /api/v1/auth/refresh; POST /api/v1/auth/logout |
| Organisations | Organisation, Membership, OrganisationService, OrganisationAuthorizationHandler | Organisations, Memberships | POST/GET /api/v1/organisations; GET /api/v1/organisations/{organisationId}; GET /api/v1/organisations/{organisationId}/memberships; PUT/DELETE /api/v1/organisations/{organisationId}/memberships/{userId} |
| Audit and errors | OutboxMessage, CorrelationIdMiddleware, standard Problem Details | OutboxMessages | Safe error responses with X-Correlation-ID and correlationId |
| Documentation | BearerDocumentTransformer | None | Development /swagger and /openapi/v1.json |

## Security design

ASP.NET Core Identity hashes passwords. Demo accounts use example.test addresses and a locally supplied password; initialization is repeatable. Demo seeding executes only in Development. Existing demo passwords are not silently reset.

Login rejects unknown, inactive, locked-out and two-factor-enabled accounts (there is no MFA challenge implementation). Incorrect passwords increment Identity's failed-access count when lockout is enabled. Login uses an intentionally generic 401 error.

Access tokens have a configurable 1-30 minute lifetime, currently 15 minutes. Validation requires the configured issuer/audience, HS256 signature, expiry and a maximum 30-second clock skew. Claims include sub, role, jti, sid and security_stamp. The key is at least 32 random bytes, supplied as Base64 via local secrets or deployment configuration.

Each refresh token contains 64 cryptographically random bytes. Only its SHA-256 hash is stored. A session has an absolute seven-day refresh lifetime. Rotation does not extend that lifetime. A SQL Server transaction-owned application lock serializes rotation, replay handling and logout within one token family. Reusing or submitting an expired token revokes the entire family.

Logout takes the refresh token and returns 204, including repeated or unknown-token requests, to avoid disclosing session existence. It does not require an access token because the refresh token is the session credential and logout must remain possible when access expires.

Every authenticated API request checks the database for an active session, active account and matching security stamp. Logout/replay therefore invalidates access tokens on subsequent requests. Account-status and platform-role changes replace the security stamp, making existing access/refresh credentials unusable. Already-authorized requests in progress can still finish; revocation is enforced at subsequent request validation.

## Organisation policy

The issue does not prescribe organisation role names. This implementation uses Administrator and Member as organisation-local roles; they do not grant platform-wide roles. Confirm this naming with the team during integration.

- SystemAdministrator can create organisations and manage all organisations.
- Creation requires an existing active user as initial organisation administrator.
- Organisation Administrator can read and manage memberships only in that organisation.
- Organisation Member can read their organisation and its membership list.
- Non-members receive 403 for organisation access. Unauthenticated callers receive 401.
- Lists contain only accessible organisations and support page/pageSize; size is limited to 100.
- Duplicate organisation names and duplicate memberships are prevented by unique keys.
- Membership roles, active target accounts and change reasons are validated.
- Membership changes are serialized per organisation. Removing/demoting the last active organisation administrator is blocked with 409.
- Global account suspension remains available to SystemAdministrator, including suspension of an organisation administrator; another system administrator can appoint a replacement.

## Audit

Platform role changes, account status changes, organisation creation and membership changes create an OutboxMessages record in the same database transaction as the change. A failed save does not leave a successful change without its audit record. No-op membership requests create no additional audit record.

The records are durable local audit evidence. They have NOT been delivered to the Intelligence service. No broker destination, receiver or delivery contract was supplied. PublishedAtUtc remains null until a real publisher is integrated. Do not describe a saved outbox record as a delivered event. Central delivery, retry/dead-letter processing and consumer idempotency require team integration if included in the final release scope.

## Verification

Run scripts/Verify.ps1 with the local SQL Server available. It reads the connection setting without printing it and uses a separate GUID-named Elysium_Identity_Verification_* database. It applies all migrations and removes only that temporary database afterward. It never tests by deleting the existing Elysium_Identity database.

The suite includes existing health, seeding, correlation ID, status and role tests, plus real SQL/HTTP tests for password/refresh hashing, approved claims, invalid login, rotation, replay, expiry, logout, disabled accounts, role-change revocation, malformed JWT trust fields, simultaneous refresh/logout, organisation policies, cross-organisation denial, audited membership changes, duplicate/no-op handling and simultaneous last-administrator demotions. Swagger tests check bearer declarations and protected-operation responses. Existing isolated endpoint tests substitute only the session checker within their own test host; SQL integration tests use the actual checker.

Without IDENTITY_TEST_SQL, the SQL tests are explicitly skipped. A passing count with skipped SQL tests does not satisfy the integration requirement. Use Verify.ps1 for evidence.

The completion-kit verification passed 37 tests with zero failures and zero skips. Re-run after installation and retain your own output for the submitted commit.

## Scope and limitations

- The work addresses the supplied Identity issues, not a frontend or the other services.
- Public registration, account invitations, email verification, forgotten-password UI and MFA are not implemented and were not listed in ID-002 through ID-005.
- Authentication is SQL Server dependent; database unavailability prevents validating sessions. /health checks application availability only, not database readiness.
- The gateway and other services must agree on issuer/audience and validation. Other services that validate JWTs offline will not automatically observe immediate Identity database revocation. HS256 key sharing and deployment trust require team agreement; an asymmetric issuer is a possible later design.
- Gateway/distributed rate limits, production key rotation, deployment secret management and operational monitoring remain platform integration concerns. Local lockout is not a replacement for distributed abuse protection.
- Development demo initialization re-adds approved demo roles; do not use it for real accounts or production.
- Organisation rename, archive/delete and invitations are not implemented. Membership creation requires an existing account.
- Starter WeatherForecast remains unrelated to Identity.
- PR review and lead acceptance have not been performed by this kit.

## Evidence and traceability checklist

| Issue | Implementation evidence | Tests/evidence | Closure still required |
|---|---|---|---|
| ID-001 | Existing foundation, health, Swagger and migration work | Previously captured evidence; current build | Confirm foundation PR review/merge with lead |
| ID-002 | Users/roles/seeder/status/role management | Seeder repeatability and password checks; role/status tests; safe DB and Swagger captures | Evidence links, PR review and lead acceptance |
| ID-003 | Login, JWT, refresh rotation and logout | SQL login/refresh/replay/concurrency/logout tests; OpenAPI export | Evidence links, token contract approval and PR review |
| ID-004 | Organisation/membership models, policies and audit | SQL positive/negative/cross-organisation/concurrent-admin tests; migration; OpenAPI | Evidence links, policy naming review and PR review |
| ID-005 | This report, event contract and verification scripts | evidence/test-output.txt, identity-tests.trx, http-status-evidence.jsonl, openapi-v1.json | Upload evidence, add actual links on issues and obtain final review |

The Identity owner shares the OneDrive evidence folder directly with the team leader.

Do not invent PR links or mark unperformed checks complete. The team leader owns PR creation/review. Supply the commit ID and evidence links to the leader.
