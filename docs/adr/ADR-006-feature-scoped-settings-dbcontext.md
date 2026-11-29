# ADR-006: Feature-scoped settings DbContext inside the owning service database

- **Status:** Proposed
- **Date:** 2026-11-29
- **Decision owners:** Lead developer, Identity owner

## Context

Settings (profile extras, display preferences, notification preferences, coordinator
defaults, thresholds) must be added to several services without modifying existing
behaviour. Project rules forbid renaming, refactoring or altering existing tables,
and require every schema change to be a new EF Core migration with a rollback.

Adding settings entities to an existing DbContext would regenerate that context's
model snapshot (an existing file) and couple new settings migrations to the
service's core migration chain.

## Decision

Each service that owns settings gets a new `SettingsDbContext` that:

- connects to the **same database** as the owning service (ADR-002 still holds:
  no service reads another service's database);
- keeps its own migrations history table, `__EFMigrationsHistory_Settings`;
- owns only new tables (for Identity: `UserProfileSettings`,
  `UserDisplayPreferences`);
- maps any existing table it needs (for Identity: `AspNetUsers` and
  `RefreshTokens`) with `ExcludeFromMigrations()`, so those tables are read or
  updated through normal EF change tracking but never created, altered or dropped
  by settings migrations;
- ships a `Down()` method that drops only the new tables.

The existing service DbContext, its snapshot and its migrations are untouched.

## Alternatives considered

1. Add the entities to the existing service DbContext. Rejected: modifies an
   existing file and its model snapshot, and mixes settings rollbacks with core
   schema history.
2. A separate settings database per service. Rejected: adds operational cost and
   prevents a foreign key to the owning user record.
3. A shared cross-service settings service. Rejected: violates "one service owns
   each capability" and would require cross-service reads.

## Consequences

### Positive

- Existing code, snapshots and migrations are unchanged.
- Settings can be rolled back independently (`dotnet ef database update 0
  --context SettingsDbContext`).
- Ownership stays inside the service that owns the user or domain record.

### Negative

- Two migration chains per service must both be applied on deployment.
- The foreign key to `AspNetUsers` is declared in the settings model against an
  excluded table, so the core migration chain must run first.

## Risks and mitigations

| Risk | Mitigation |
|---|---|
| Settings migration applied before the core schema exists | Deployment and README order: core context first, then `SettingsDbContext`. |
| Concurrent writes to `RefreshTokens` from both contexts | Settings code only sets `RevokedAtUtc` with `ExecuteUpdateAsync`, the same pattern the core logout path uses. |
| Accidental schema drift on excluded tables | Excluded tables are never part of settings migrations; a test asserts the settings migration only creates the new tables. |
