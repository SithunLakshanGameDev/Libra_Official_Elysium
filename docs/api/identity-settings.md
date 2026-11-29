# Identity Service — Settings API (Phase 1)

Self-service settings for every signed-in account (citizens, coordinators, administrators).
Owned by the Identity Service. Design decision: [ADR-006](../adr/ADR-006-feature-scoped-settings-dbcontext.md).
Acceptance criteria: [settings-phase1 issue draft](../management/issues/settings-phase1.md).

## Authorization

All endpoints require a bearer access token and the `Settings.Self` policy: the token must carry at
least one approved Elysium `role` claim (`IdentityRoles.All`). Every endpoint acts only on the caller
(`sub` claim); there is no way to read or change another user's settings.

| Situation | Status |
|---|---|
| No or invalid token, or a session ended by password change / sign-out everywhere | 401 |
| Valid token without an approved role | 403 |

Errors use RFC 7807 `application/problem+json` with `instance` and `correlationId`
(echoed in the `X-Correlation-ID` response header). Validation errors are `ValidationProblemDetails`
with camelCase field keys, e.g. `errors.fullName`.

## Endpoints

Paths are on the Identity service. Through the web dev proxy they are reachable as
`/api/identity/...` (rewritten to `/api/v1/...`).

### `GET /api/v1/user-profiles/me` → 200 `UserProfileResponse`

```json
{
  "userId": "3f0c…",
  "fullName": "Demo Coordinator",
  "loginEmail": "coordinator@example.test",
  "contactEmail": null,
  "phoneNumber": null,
  "preferredLanguage": "en",
  "updatedAtUtc": null
}
```

`loginEmail` is read-only. `updatedAtUtc` is `null` until settings are first saved.

### `PUT /api/v1/user-profiles/me` → 200 `UserProfileResponse` | 400 | 404

```json
{ "fullName": "Coordinator Silva", "contactEmail": "duty@example.test", "phoneNumber": "+94 11 234 5678", "preferredLanguage": "si" }
```

| Field | Rule |
|---|---|
| `fullName` | required, 2–200 characters after trimming |
| `contactEmail` | optional, valid email, ≤ 256 |
| `phoneNumber` | optional, `^\+?[0-9][0-9 ()-]{6,19}$`, ≤ 20; changing it clears `PhoneNumberConfirmed` |
| `preferredLanguage` | `en`, `si` or `ta` |

A profile update does **not** rotate the security stamp, so existing sessions keep working.

### `GET /api/v1/user-preferences/me` → 200 `DisplayPreferencesResponse`

Defaults when nothing is saved: `{ "theme": "system", "timeZone": "Asia/Colombo", "dateFormat": "d MMM yyyy", "updatedAtUtc": null }`.

### `PUT /api/v1/user-preferences/me` → 200 | 400 | 404

| Field | Rule |
|---|---|
| `theme` | `light`, `dark`, `system` |
| `timeZone` | `UTC` or an IANA zone known to the server (e.g. `Asia/Colombo`), ≤ 64 |
| `dateFormat` | `d MMM yyyy`, `yyyy-MM-dd`, `dd/MM/yyyy`, `MM/dd/yyyy` |

### `POST /api/v1/password-changes` → 204 | 400 | 404 | 422

```json
{ "currentPassword": "…", "newPassword": "…" }
```

- 400: new password fails the rules (≥ 12 characters, upper, lower, digit, symbol, different from current)
  or the ASP.NET Identity password policy.
- 422: the current password is wrong (counts towards lockout), or the account is locked out.
- 204: password changed; the security stamp rotates and every refresh token is revoked, so **every
  session including the caller's ends**. The client must sign in again.

### `GET /api/v1/user-sessions` → 200 `UserSessionResponse[]`

```json
[{ "sessionId": "…", "startedAtUtc": "…", "lastRefreshedAtUtc": "…", "expiresAtUtc": "…", "isCurrent": true }]
```

A session is a refresh-token family that still has an unrevoked, unexpired token issued under the
current security stamp. `sessionId` is the family id (`sid` claim). No token material is returned.

### `POST /api/v1/session-revocations` → 204 | 404 | 422

Signs out everywhere: revokes all refresh tokens and rotates the security stamp. The caller's own
access token stops working immediately.

## Data

Two new tables in `Elysium_Identity`, created by migration `AddUserSettings` of `SettingsDbContext`
(history table `__EFMigrationsHistory_Settings`):

| Table | Columns |
|---|---|
| `UserProfileSettings` | `UserId` PK/FK → `AspNetUsers` (cascade), `ContactEmail`, `PreferredLanguage`, `UpdatedAtUtc` |
| `UserDisplayPreferences` | `UserId` PK/FK → `AspNetUsers` (cascade), `Theme`, `TimeZone`, `DateFormat`, `UpdatedAtUtc` |

`FullName` and `PhoneNumber` stay on `AspNetUsers` and are updated through `UserManager`.

## Events

Phase 1 publishes and consumes no integration events.

## Logging

Services log the user id and outcome only (e.g. "Password changed for user {UserId}"). Passwords,
tokens, email addresses and phone numbers are never logged. Request logs carry the correlation id.
