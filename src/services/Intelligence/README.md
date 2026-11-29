# Elysium Intelligence Service

Local foundation for AI recommendations, human-review records, notification attempts, audit history and provider adapters.

Recommendations are advisory. The default provider is deterministic and rule-based, so the service can be demonstrated without an external AI provider. Priority and allocation recommendations stay `AwaitingReview` until an authorised human review accepts or rejects them. The external AI adapter is registered in front of that provider and falls back to it when the external provider is not configured or fails.

## Prerequisites

- .NET 10 SDK
- Docker Desktop, when running the SQL Server and API stack below
- SQL Server, when applying migrations outside Docker

## Run the API

```bash
dotnet run --project src/services/Intelligence/Elysium.Intelligence.Api
```

Use the `http` launch profile when SQL Server is not required.

- Swagger UI (Development): `http://localhost:5312/swagger`
- OpenAPI document: `http://localhost:5312/openapi/v1.json`
- Health check: `GET /health` (does not require SQL Server)

## Local SQL Server password

SQL Server rejects the shared placeholder `CHANGE_ME_LOCALLY` in the repository `.env.example` because it is not complex enough. This service uses a local development password instead:

`Aa1!J3xzCLmYiijA45TtePMBLPcg`

That password is set in:

- `docker-compose.yml`, used when `SQL_SERVER_PASSWORD` is not already set
- `src/services/Intelligence/.env.example`
- `Elysium.Intelligence.Api/appsettings.json` (`ConnectionStrings:Intelligence`)
- `IntelligenceDbContextFactory`, unless `ConnectionStrings__Intelligence` is set

Do not pass the repository root `.env.example` to this Compose stack. Its `SQL_SERVER_PASSWORD` is still `CHANGE_ME_LOCALLY`.

## Docker Desktop

The repository does not yet include the platform Compose file. This service-local stack starts SQL Server and the Intelligence API only:

```bash
docker compose -f src/services/Intelligence/docker-compose.yml up --build
```

From the Windows host:

- Health: `http://127.0.0.1:8080/health`
- Swagger UI: `http://127.0.0.1:8080/swagger`
- OpenAPI document: `http://127.0.0.1:8080/openapi/v1.json`

```powershell
Invoke-WebRequest http://127.0.0.1:8080/health
```

SQL Server is published on host port `1433`. The password is documented in [Local SQL Server password](#local-sql-server-password). The API is published on host port `8080` and does not apply migrations at startup. The design-time factory uses the same local password unless `ConnectionStrings__Intelligence` is set.

Stop the stack:

```bash
docker compose -f src/services/Intelligence/docker-compose.yml down
```

## Database

Connection string key: `ConnectionStrings:Intelligence` in `Elysium.Intelligence.Api/appsettings.json` (database `Elysium_Intelligence`).

The design-time factory uses that same local connection string unless `ConnectionStrings__Intelligence` is set.

When SQL Server is available:

```bash
dotnet ef database update \
  --project src/services/Intelligence/Elysium.Intelligence.Infrastructure \
  --startup-project src/services/Intelligence/Elysium.Intelligence.Api
```

## Deterministic priority recommendation

`POST /api/v1/recommendations` asks the rule-based provider for advice and stores the recommendation with its audit record. `GET /api/v1/recommendations/{id}` returns that stored advice. Priority recommendations stay `AwaitingReview`. The caller supplies `actorId` until the Identity service issues tokens.

Priority score uses two inputs. A missing factor is dropped and the remaining weight is renormalized. The score is rounded to 4 decimal places.

| Input | Range | Weight |
|---|---|---|
| Urgency | 0–100 | 0.70 |
| People affected | 0 or more, capped at 500 | 0.30 |

`score = (urgency / 100) * 0.70 + (min(peopleAffected, 500) / 500) * 0.30`

| Score | Priority |
|---|---|
| 0.80 or more | Critical |
| 0.55 or more, below 0.80 | High |
| 0.30 or more, below 0.55 | Medium |
| below 0.30 | Low |

Confidence is separate from the score and stays inside 0–1:

| Inputs supplied | Confidence |
|---|---|
| Urgency and people affected | 0.9000 |
| One of those factors | 0.5500 |
| Neither factor | 0.2500 |

The explanation names each supplied factor, its value and weight, any omitted factor, the priority, the score and the confidence. Provider metadata is `rule-based` version `2`. Values outside the ranges above are rejected. Omitting a priority factor still returns a recommendation.

## Human review and audit

`POST /api/v1/recommendations/{id}/reviews` records a human decision. Send header `X-Actor-Role` as `Reviewer` or `Coordinator`. A rejection needs an override reason. The response keeps both the original status and the final status. A second review of the same recommendation is rejected.

`GET /api/v1/audit-records?subjectType=AssistanceRequest&subjectId={id}` returns the append-only history. Send header `X-Actor-Role` as `Auditor` or `Coordinator`. Anyone else receives 403. Audit rows and human reviews cannot be edited or deleted by the application. The payload records the action, reviewer, and decision. It does not record passwords or email addresses.

These role headers stand in until the Identity service issues tokens.

## Email notifications

`POST /api/v1/notifications/email` sends one sandbox email and stores the attempt. Send header `X-Actor-Id` with the caller's GUID.

The same `idempotencyKey` is a promise that this exact email is only sent once. A repeat of the same key, recipient, template, and subject returns the original attempt and does not send again. Using that key for a different recipient returns 409.

The sandbox does not call a real inbox and has no secret.

| Recipient prefix | What happens |
|---|---|
| any normal address | Sent on the first try |
| `flaky@` | One temporary failure, then a successful retry |
| `transient@` | Three temporary failures, then a visible terminal failure |
| `permanent@` | Rejected once and marked as a terminal failure |

Templates are `recommendation-recorded`, `review-decided`, and `workflow-notice`. Only `priority`, `decision`, and `subjectType` are filled in. `workflow-notice` is the template used when a workflow event is consumed.

## Mapping

`POST /api/v1/locations/lookup` accepts `latitude` and `longitude`. The response is provider-neutral: `source` is `provider` or `stored`, plus the coordinates. It never returns an API key.

Coordinates outside the WGS84 range are rejected even if stored coordinates were sent. If the provider throws or times out, valid `storedLatitude` and `storedLongitude` are returned with `source` set to `stored`. If there is no usable stored point, the response is 503.

Successful lookups are cached for five minutes. OpenStreetMap data is © OpenStreetMap contributors and is licensed under the Open Database License. This service does not call the public Nominatim API by default, so demos do not depend on that network. The local adapter still validates and normalizes coordinates.

## Integration events

Intelligence consumes version 1 of the event catalogue. The same `messageId` is stored once. A second delivery does not create another recommendation, review, or email.

`AssistanceRequestSubmitted` creates one priority recommendation and writes `AIRecommendationGenerated` to the outbox in the same transaction. The Assistance event includes people affected and does not include urgency, so the score uses people affected only and confidence is 0.5500. The provider remains `rule-based` version `2`. The outbox payload is the same camelCase envelope Assistance already stores, including a base64 recommendation row version. On SQL Server the recommendation and the outbox row commit together. Automatic recommendations are audited as actor `8f0b1c2d-3e4f-4a6b-8c8d-9e0f1a2b3c4d`.

`AIRecommendationReviewed` records the Assistance decision on that recommendation. Approved and Modified move it to Accepted. Modified and Rejected require an override reason, and the original score and explanation stay as they were. Deferred leaves it `AwaitingReview` and writes an audit row. A later terminal decision can still be recorded. Once the recommendation is Accepted or Rejected, another review event is acknowledged and does not add a second human review. If the recommendation is not stored yet, the message fails so the broker can retry it.

`ResourceAllocated`, `ShelterAssigned`, `VolunteerAssigned`, and `NotificationRequested` each send one sandbox email to `Notifications:WorkflowRecipient` (`coordinator@elysium.local` when unset). The template is `workflow-notice`. SMS and in-app requests are audited as not sent. The direct email endpoint still accepts `recommendation-recorded` and `review-decided`.

The review HTTP endpoint still accepts only Approved and Rejected. Modified and Deferred arrive on `AIRecommendationReviewed`.

Set `Messaging:RabbitMq:Host` to join the broker. Leave it empty and the API starts without RabbitMQ; the handlers and the outbox still work. When the host is set, Intelligence listens on `intelligence-integration-events` for Assistance's `PublishedOutboxMessage` and on `intelligence-volunteer-assigned` for Operations' `VolunteerAssignedEvent`. A permanent payload is not retried. Any other failure is retried twice and then moved to the broker error queue. The outbox publisher retries five times and then marks the row dead-lettered.

Assistance's own consumer listens for `IntegrationEventEnvelope<AIRecommendationGenerated>` on `assistance-ai-recommendations`. Intelligence publishes the outbox document Assistance already uses (`PublishedOutboxMessage`). Resources writes `ResourceAllocated` to its own outbox and does not publish it to RabbitMQ yet. Those two hops stay with their owners.

## Traceability

| Issue | What was added | Proof |
|---|---|---|
| INT-003 | Review endpoint, authorised audit query, append-only history | `IntelligenceWorkflowTests` review and audit tests |
| INT-004 | Sandbox email, retry, idempotency key | `IntelligenceWorkflowTests.Email_SendsOnce_RetriesATransientFailure_AndStopsAPermanentFailure` |
| INT-005 | Mapping lookup, validation, timeout, cache, stored fallback | `IntelligenceWorkflowTests` mapping tests |
| INT-006 | The tests and these notes | `dotnet test src/services/Intelligence/Elysium.Intelligence.Tests` |
| INT-007 | Consume `AssistanceRequestSubmitted` and write `AIRecommendationGenerated` | `IntegrationEventWorkflowTests.SubmittedRequest_StoresOneRecommendation_AndAnOutboxEvent` |
| INT-008 | Consume `AIRecommendationReviewed` and record the human decision | `IntegrationEventWorkflowTests.ReviewedRecommendation_RecordsEachHumanDecisionOnce` |
| INT-009 | Consume workflow events and send one sandbox email | `IntegrationEventWorkflowTests.WorkflowEvents_SendOneSandboxEmail_AndIgnoreRedelivery` |

## Tests

```bash
dotnet test src/services/Intelligence/Elysium.Intelligence.Tests
```

## Known limitations

- Email is a sandbox. It does not open an SMTP connection, and SMS is not sent.
- The mapping adapter does not call the public OpenStreetMap network unless that integration is turned on later. Fallback uses stored coordinates.
- Retry of the external AI adapter is immediate and limited to two attempts.
- Account authentication is owned by the Identity service. Review and audit checks use the `X-Actor-Role` header until JWTs exist.
- RabbitMQ is off until `Messaging:RabbitMq:Host` is set. Assistance still consumes a typed recommendation envelope, and Resources does not publish `ResourceAllocated` to the broker yet.
