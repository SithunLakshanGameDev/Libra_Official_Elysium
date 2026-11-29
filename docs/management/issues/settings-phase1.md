# [Feature]: Settings Phase 1 - common user settings

**Service area:** Identity, Frontend
**Branch:** `feature/settings-phase1`
**Design:** [ADR-006](../../adr/ADR-006-feature-scoped-settings-dbcontext.md),
[Identity settings API](../../api/identity-settings.md)

## Objective

Every signed-in user (any platform role) can manage their own profile, password,
active sessions and display preferences, without changing the behaviour of any
existing Identity endpoint or table.

## Scope

Included:

- Profile: full name, contact email, phone, preferred language.
- Change password.
- List active sessions; sign out of all devices (existing refresh-token families).
- Display: theme (light, dark, system), IANA time zone and date format. The API
  stays UTC/ISO 8601; conversion is UI-only.
- React Settings page replacing the `/settings` placeholder.

Excluded (deferred or later phases): SMS, payments, mobile apps, offline sync,
forecasting, notification preferences (Phase 2), admin user management (Phase 3).

## Acceptance criteria

- [ ] SET-01 `GET /api/v1/user-profiles/me` returns the caller's full name, login
      email, contact email, phone and preferred language.
- [ ] SET-02 `PUT /api/v1/user-profiles/me` updates those fields; the login email is
      never changed; invalid input returns 400 ProblemDetails with field errors.
- [ ] SET-03 `GET`/`PUT /api/v1/user-preferences/me` read and save theme, time zone
      and date format; an unknown time zone or format returns 400.
- [ ] SET-04 `POST /api/v1/password-changes` changes the password and returns 204;
      a wrong current password returns 422; weak passwords return 400.
- [ ] SET-05 After a password change, every session stops working, including the one
      that made the change (security stamp rotation through the existing session
      validator plus refresh-token revocation); the user signs in again.
- [ ] SET-06 `GET /api/v1/user-sessions` lists the caller's active sessions with
      created/expiry times and marks the current one; no token material is returned.
- [ ] SET-07 `POST /api/v1/session-revocations` signs the caller out of every device
      and returns 204.
- [ ] SET-08 Every settings endpoint returns 401 without a token and 403 for a token
      without a platform role, as `application/problem+json` with `correlationId`.
- [ ] SET-09 Settings tables are created only by a new `SettingsDbContext` migration
      with a working `Down()`; no existing table is altered.
- [ ] SET-10 The Settings page (Profile, Security, Sessions, Display tabs) uses
      TanStack Query hooks and React Hook Form with Zod rules matching the server.
- [ ] SET-11 All existing Identity and web tests pass unchanged.

## Required evidence

- [ ] Swagger or UI evidence (see `evidence/identity/README-settings-phase1.md`)
- [ ] Automated test evidence
- [ ] Database evidence (new tables, migration history row)
