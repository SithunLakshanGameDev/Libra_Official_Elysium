# ADR-002: Use database ownership per service

- **Status:** Accepted
- **Date:** 2026-11-06

## Context

Shared database writes would couple services and bypass business rules.

## Decision

Each service owns a logical SQL Server database or schema. Services exchange data through APIs and events, not direct cross-service table access.

## Consequences

Cross-service reporting may require read models or API aggregation. Data duplication is acceptable when explicitly synchronized by events.
