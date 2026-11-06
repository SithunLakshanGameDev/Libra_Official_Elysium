# ADR-001: Use coarse-grained microservices

- **Status:** Accepted
- **Date:** 2026-11-06
- **Decision owners:** Project team

## Context

The six-member team requires parallel development and independently owned business capabilities within a maximum three-week delivery window.

## Decision

Use five coarse-grained backend services, one API Gateway and one React frontend. Avoid one service per entity or table.

## Alternatives considered

1. Modular monolith: simpler deployment but less direct service ownership for the required architecture exercise.
2. Fine-grained microservices: rejected because operational and integration overhead is too high for the schedule.

## Consequences

Service boundaries and contracts must be defined early. Local Docker deployment is more complex than a monolith, but parallel ownership and failure isolation improve.
