# Identity local audit event contracts

Status: persisted transactionally in OutboxMessages; transport/Intelligence consumer agreement pending.

Each record contains messageId (GUID), eventType, eventVersion (1), occurredAtUtc (UTC), correlationId (GUID), causationId (nullable), producer (IdentityService), and a JSON payload. PublishedAtUtc and PublishAttempts are delivery bookkeeping, not payload fields. JSON payload property names are camelCase.

| Event | Payload fields |
|---|---|
| UserAccountStatusChanged | userId, changedByUserId, previousIsActive, newIsActive, reason |
| UserRoleChanged | userId, changedByUserId, roleName, assigned, reason |
| OrganisationCreated | organisationId, name, administratorUserId, changedByUserId, reason |
| OrganisationMembershipChanged | organisationId, userId, previousRole, newRole, changedByUserId, reason |

For membership events, previousRole=null means an addition; newRole=null means removal. Neither means changing a platform role. Payloads exclude passwords, password hashes, signing keys, access tokens and refresh tokens. Use fictional data in demonstrations and avoid entering sensitive personal details in free-text reasons.

When the team wires up publication, preserve messageId across retries, require an idempotent consumer, retry transient failures, and establish a dead-letter path. Do not set PublishedAtUtc until the configured receiver/broker has actually accepted delivery. A publisher must be coordinated with the Intelligence owner and integrated with the shared event catalogue.
