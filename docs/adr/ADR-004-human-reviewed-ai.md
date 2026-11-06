# ADR-004: Keep AI advisory and human reviewed

- **Status:** Accepted
- **Date:** 2026-11-06

## Context

Priority and allocation decisions can materially affect assistance. External AI may be unavailable, inconsistent or difficult to explain.

## Decision

Begin with a deterministic rule-based recommendation provider. Record confidence and explanation. Require authorised human review for important priority or allocation decisions. Keep external AI behind an adapter and fallback.

## Consequences

The system remains demonstrable without an external AI provider and retains an auditable decision trail.
