# ADR-003: Use RabbitMQ and MassTransit

- **Status:** Accepted
- **Date:** 2026-11-06

## Context

Recommendation, allocation, notification and audit workflows require durable asynchronous processing and duplicate protection.

## Decision

Use RabbitMQ with MassTransit for integration events. Use an outbox for reliable publication and idempotent consumers for redelivery.

## Consequences

The team must operate a broker and define event contracts. Workflows gain retry, buffering and failure isolation.
