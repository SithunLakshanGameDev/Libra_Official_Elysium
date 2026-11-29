# Settings Phase 1 — evidence list

Capture each item with demo or fictional accounts only (no real personal data, no tokens visible —
blur the `Authorization` header and any token in responses). Save next to this file using
`{requirement-id}_{short-description}_{YYYYMMDD}.png`.

| Requirement | What to capture | File name |
|---|---|---|
| SET-01 | Swagger: `GET /api/v1/user-profiles/me` returning 200 with `loginEmail` | `SET-01_profile-get-swagger_YYYYMMDD.png` |
| SET-02 | Settings → Profile tab saved (snackbar "Profile saved.") | `SET-02_profile-update-ui_YYYYMMDD.png` |
| SET-02 | Postman "Update my profile - invalid (400)" with `errors.fullName` and `correlationId` | `SET-02_profile-validation-400_YYYYMMDD.png` |
| SET-03 | Settings → Display tab with dark theme and `yyyy-MM-dd` preview | `SET-03_display-preferences-ui_YYYYMMDD.png` |
| SET-04 | Postman "Change password - wrong current (422)" | `SET-04_password-wrong-current-422_YYYYMMDD.png` |
| SET-05 | After a password change: old token gets 401; UI shows signed out | `SET-05_password-change-signs-out_YYYYMMDD.png` |
| SET-06 | Settings → Sessions tab with two sessions and "This device" | `SET-06_sessions-list-ui_YYYYMMDD.png` |
| SET-07 | Sign out everywhere dialog, then 401 on the second browser | `SET-07_session-revocation_YYYYMMDD.png` |
| SET-08 | Postman "Get my profile - no token (401)" and a no-role token 403 (from test output) | `SET-08_settings-401-403_YYYYMMDD.png` |
| SET-09 | SSMS / Azure Data Studio: `UserProfileSettings`, `UserDisplayPreferences` and `__EFMigrationsHistory_Settings` rows | `SET-09_settings-tables-db_YYYYMMDD.png` |
| SET-10 | Settings page showing the Profile, Security, Sessions and Display tabs (light and dark) | `SET-10_settings-page-tabs_YYYYMMDD.png` |
| SET-11 | `dotnet test` summary (Identity) and `npm test` summary (web) | `SET-11_automated-tests_YYYYMMDD.png` |
| SET-11 | GitHub Actions "Settings CI" run green on the PR | `SET-11_settings-ci_YYYYMMDD.png` |

Automated proof already in the repository:

- `Elysium.Identity.Tests/Features/Settings/*` — validators, services (SQLite), endpoint 401/403/400/404/422, SQL Server integration incl. migration `Down`.
- `src/web/elysium-web/src/features/settings/**/*.test.ts(x)` — Zod rules, date formatting, Settings page flows.
