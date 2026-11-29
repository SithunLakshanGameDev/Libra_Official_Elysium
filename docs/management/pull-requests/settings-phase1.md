## Summary

Settings Phase 1: every signed-in user can manage their profile, password, sessions and display
preferences. All code is additive (new folders under `Features/Settings` and `features/settings`);
existing endpoints, tables and behaviour are unchanged.

## Related issue

Closes # (draft: `docs/management/issues/settings-phase1.md`, SET-01 to SET-11)

## Changes

- Identity: `SettingsDbContext` (ADR-006), migration `AddUserSettings`, FluentValidation validators,
  four services, five controllers under `/api/v1`, `Settings.Self` policy, one line in `Program.cs`.
- Web: `/settings` page with Profile, Security, Sessions and Display tabs (TanStack Query, React Hook
  Form, Zod); router placeholder replaced with a lazy route.
- Docs: API reference, service catalogue entry, ADR-006, Postman folder "Phase 1 - Identity",
  `Settings CI` workflow, evidence list.

## Testing performed

- [x] Project builds (Identity API; web `npm run build`)
- [x] Unit tests pass (validators, services on SQLite, Zod schemas, date formatting)
- [x] Integration tests pass where relevant (`[SqlFact]` against SQL Server, incl. migration `Down`)
- [ ] Swagger endpoint tested (manual, see evidence list)
- [x] Authorization tested (401 and 403 on all seven routes)
- [x] Validation tested (400 field errors, 422 wrong current password)

## Database changes

- [ ] No database change
- [x] Migration included

Migration name: `20261129154231_AddUserSettings` (`SettingsDbContext`, history table `__EFMigrationsHistory_Settings`)

## API or event changes

- [ ] No contract change
- [ ] Contract change approved by lead (new endpoints only; no integration events) — awaiting approval

## Evidence

See `evidence/identity/README-settings-phase1.md`.

## Documentation

- [x] Report notes updated (`docs/api/identity-settings.md`)
- [x] Swagger updated (endpoint summaries and response codes)
- [x] Relevant diagram or ADR updated (ADR-006)
