# Resource Service Report Notes

## Allocation strategy

1. Reservations check **available** stock (`on hand − reserved`) before holding quantity.
2. Confirmed reservations allow proposed allocations up to the reserved quantity; cumulative allocations cannot exceed the reservation.
3. Approved allocations are required before dispatch; dispatch issues stock and reduces on-hand and reserved quantities.
4. When demand exceeds availability, a **Shortage** record is stored and the API returns **409 Conflict** with Problem Details.
5. Competing requests for the same single-unit stock leave **one reservation** and **one shortage** (covered by automated tests).

## How to run

```bash
dotnet run --project src/services/Resources/Elysium.Resources.Api --launch-profile http
dotnet test src/services/Resources/Elysium.Resources.Tests
```

JWT roles for write operations: `LogisticsManager` or `SystemAdministrator`.

## Limitations

- MassTransit uses an **in-memory** transport locally; live RabbitMQ evidence depends on Docker Compose (open lead issue).
- JWT validation uses local `appsettings` signing key until Identity service integration lands.
- OneDrive / screenshot evidence is **not** attached in this repository; use the index in [`evidence/README.md`](../../../evidence/README.md).
- `RowVersion` columns use concurrency tokens compatible with SQLite tests; SQL Server migrations should be reviewed before production deploy.

## Traceability

| Issue | Evidence |
|---|---|
| RES-002 | `InventoryServiceTests`, `AuthorizationTests` (403), Swagger inventory/stock routes |
| RES-003 | `WorkflowLifecycleTests` |
| RES-004 | `ConcurrentReservationTests` (Theory x2) |
| RES-005 | `ResourceAllocationEventTests` (idempotent inbox + correlation on outbox) |
| RES-006 | Full test suite green; this document |