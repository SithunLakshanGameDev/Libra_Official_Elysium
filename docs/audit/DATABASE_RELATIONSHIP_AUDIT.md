# DATABASE_RELATIONSHIP_AUDIT

**Read-only.** Per-service SQL Server + EF Core. No shared physical schema across services (ADR-002). Cross-service links are Guids + messaging.

---

## Coverage matrix

| Entity | Existing Model/Table | Relationships | Missing Requirements |
|---|---|---|---|
| Users | Identity `ApplicationUser` | Roles via Identity | Public registration fields/verification |
| Roles | Identity roles (`IdentityRoles`) | Many-to-many users | Ops-only `Volunteer` claim mismatch |
| Permissions | Assistance permission claims (runtime) | Not a shared permission DB | Unified permission catalogue optional |
| Incidents / crises | Assistance crisis entities (service-owned) | Requests → CrisisId | Public crisis catalogue API |
| Affected areas | Ops-area on requests; sample map frontend | OperationalAreaId optional | Authoritative public geo layers |
| Assistance requests | `AssistanceRequest` | RequesterUserId, CrisisId, AssignedCoordinatorUserId | Guest nullable ownership |
| Assistance categories | Single `RequestType` | — | Multi-category / requirement lines |
| Cases | Same aggregate as request | Coordinator assignment | Separate case vs request if product requires |
| Case assignments | `AssignedCoordinatorUserId` | User Guid | Multi-assignee / team |
| Status history | `AssistanceRequestStatusHistory` | Request FK | Exception state catalogue |
| Shelters | `Shelter` | Facilities, change logs, allocations | Admin↔shelter assignment |
| Shelter occupants | `ShelterAllocation` (group People) | Optional AssistanceRequestId | Individual occupant PII model |
| Medical facilities | Not a first-class Ops/Resources table | Sample map only | Directory entity or Assistance partners |
| Resources / items | `ResourceItem` | Stock balances | Public distribution catalogue distinct from stock |
| Inventory / warehouses | `InventoryLocation` + `StockBalance` | Transactions | Explicit warehouse type optional |
| Resource allocations | Resources `Allocation` / `Reservation` | AssistanceRequestId | SPA management |
| Deliveries | `Dispatch` | Allocation | Tracking UI |
| Donations | **None** | — | Partner donations |
| Volunteers | `Volunteer` | UserId, skills, availability | Align with Identity roles |
| Volunteer assignments | `TaskAssignment` + `VolunteerTask` | Optional ShelterId | Attendance |
| Partner organizations | Identity `Organisation` | Memberships | Application/approval workflow |
| Notifications | Intelligence `NotificationAttempt` | Actor headers | User inbox / ownership |
| Attachments | Assistance evidence metadata | — | Blob storage |
| Audit logs | Identity outbox; Intelligence `AuditRecord`; Ops shelter change logs | Vary by service | Unified query UI |
| Guest requests | **None** | — | Guest intake model |

---

## Integrity observations

| Topic | Finding |
|---|---|
| FK within service | Generally present via EF configurations |
| Cross-service FK | Soft (Guid) — by design |
| Nullable ownership for guests | Not supported on AssistanceRequest |
| Unique constraints | e.g. volunteer one profile per user; resource codes |
| Concurrency | RowVersion on Assistance transitions; Resources stock |
| Soft delete | Not consistently universal |
| Historical records | Status history, shelter change logs, stock transactions — good patterns |
| Disaster event vs individual case | CrisisId on request distinguishes event vs case-ish request; no multi-requirement case tree |

---

## Department coordination data model

**Expected:** one case → multiple requirements (food/shelter/medical) → department owners.

**Actual:**

- One request → one `RequestType`.
- Resources reservation can reference `AssistanceRequestId` (supply side).
- Shelter allocation can reference `AssistanceRequestId` (housing side).
- Volunteer tasks optionally reference `ShelterId`.
- **No** first-class “requirement” child collection coordinating all three under one Case Manager plan.

**Gap:** coordination is event-/id-linked, not a unified case graph. Duplicate Assistance requests per need would be a workaround, not a designed multi-department case.

---

## Guest request schema options (recommendation only)

Do **not** invent fake users. Prefer either:

1. Nullable `RequesterUserId` + required verified contact + tracking secret, or  
2. `GuestAssistanceRequest` table that links to `AssistanceRequest` / Citizen on claim.

Either requires migrations — out of scope for this audit.
