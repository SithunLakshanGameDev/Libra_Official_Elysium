# ADR-005: Use a monorepo

- **Status:** Accepted
- **Date:** 2026-11-06

## Context

Frontend, gateway, services, contracts, tests and deployment configuration must be coordinated by a six-member team during a short delivery window.

## Decision

Store the complete platform in one GitHub repository with folder ownership and pull-request review.

## Consequences

Cross-cutting changes are easier to coordinate and submit. CI must avoid unnecessary work as the repository grows.
