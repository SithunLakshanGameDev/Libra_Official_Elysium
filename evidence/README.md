# Evidence Index

Store only non-sensitive demonstration evidence.

## Naming

```text
{service}/{requirement-id}_{description}_{YYYYMMDD}.png
```

Example:

```text
resources/FR-21_shortage-conflict_20261115.png
```

## Required evidence categories

- User interface.
- Swagger or Postman.
- Database state.
- Automated tests.
- AI recommendation and human override.
- Message or notification processing.
- GitHub Issues, pull requests and contributions.

Large evidence files may be stored in SharePoint. Add a Markdown index here with stable links and descriptions. Never include credentials or real personal data.

## Resources (local proof)

| Requirement | Local evidence | OneDrive / screenshot |
|---|---|---|
| RES-002 inventory & stock | `dotnet test` → `InventoryServiceTests`, `AuthorizationTests` | *(not attached)* |
| RES-003 reservation workflow | `WorkflowLifecycleTests` | *(not attached)* |
| RES-004 shortage / concurrency | `ConcurrentReservationTests` (runs twice via Theory) | *(not attached)* |
| RES-005 allocation events | `ResourceAllocationEventTests` | *(not attached)* |
| RES-006 report | [`src/services/Resources/REPORT_NOTES.md`](../src/services/Resources/REPORT_NOTES.md) | *(not attached)* |
