# Integration Event Standards

## Envelope

```json
{
  "messageId": "uuid",
  "eventType": "AssistanceRequestSubmitted",
  "eventVersion": 1,
  "occurredAtUtc": "2026-11-06T13:30:00Z",
  "correlationId": "uuid",
  "causationId": "uuid",
  "producer": "AssistanceService",
  "payload": {}
}
```

## Rules

- Event names describe completed facts in past tense.
- Events are immutable after publication.
- Breaking changes require a new event version.
- Consumers must be idempotent.
- A service publishes through an outbox when database state and event publication must be consistent.
- Repeated delivery must not repeat a business side effect.
- Failed messages must be retried and eventually moved to a dead-letter path.
