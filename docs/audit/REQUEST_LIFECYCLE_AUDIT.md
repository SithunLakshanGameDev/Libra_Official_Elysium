# REQUEST_LIFECYCLE_AUDIT

**Read-only.** Backend: `AssistanceRequestStatus.cs`, `AssistanceRequestLifecycle.cs`, lifecycle services/endpoints. Frontend: `features/assistance/types.ts`, `statusMeta.tsx`, local `requestsStore`.

---

## 1. Actual backend statuses

| Code | Name |
|---|---|
| 1 | Submitted |
| 2 | UnderReview |
| 3 | AwaitingHumanDecision |
| 4 | Approved |
| 5 | Rejected |
| 6 | Assigned |
| 7 | InProgress |
| 8 | Fulfilled |
| 9 | Closed |
| 10 | Cancelled |

Terminal: Rejected, Closed, Cancelled. Close only from Fulfilled via dedicated API. Assign only from Approved.

---

## 2. Expected vs actual comparison

| Actual Status | Expected Status | Implemented | Gap |
|---|---|---|---|
| Submitted | Received | Yes | Naming |
| UnderReview | Triage / Under Verification (partial) | Yes (manual) | No auto triage |
| AwaitingHumanDecision | Under Verification (AI path) | Yes | Narrow (AI review gate) |
| Approved | Verified | Yes | Naming |
| *(none)* | Awaiting Allocation | No | Missing discrete state; stays Approved |
| Assigned | Assigned | Yes | |
| InProgress | In Progress | Yes | |
| Fulfilled | Completed | Yes | Naming |
| Closed | Closed | Yes | |
| Rejected | Rejected | Yes | |
| Cancelled | Cancelled | Yes | |
| *(escalation entity)* | Exception workflows | Partial | Escalations parallel, not statuses |
| *(none)* | Requires More Information / Unable to Contact / Duplicate / Referred | No dedicated statuses | Gap |

---

## 3. Frontend display mapping (local store)

SPA maps backend-like keys for demo UI (`statusMeta.tsx`): e.g. Approved → “Verified”, Fulfilled/Closed → “Completed”. Data remains **FRONTEND ONLY** (in-memory), not Assistance API.

---

## 4. Priority vs status

| Concept | Backend |
|---|---|
| Workflow status | `AssistanceRequest.Status` |
| Request priority field | **Absent** on request aggregate |
| AI recommended / modified priority | On AI recommendation/review |
| Escalation priority | High/Critical on escalation entity |
| Allocation event priority | Integration event payload |

**Verified:** priority and status are separated where priority exists; core request has status only.

---

## 5. Lifecycle controls

| Check | Result |
|---|---|
| Transition validation | Yes — `AssistanceRequestLifecycle.Evaluate` |
| Unauthorized status change | Policies `ChangeStatus` / Assign / Close (Dev header permissions) |
| Status history | Yes — `AssistanceRequestStatusHistory` + GET history |
| Multi-category on one request | **No** — single `RequestType` string |
| Multiple departments on one request | **No** first-class requirement lines |
| Assigned Case Manager | `AssignedCoordinatorUserId` (coordinator naming) |
| Resource assignment tracking | Event `ResourceAllocationRequested`; Resources reservations link `AssistanceRequestId` |
| Completion verification | Fulfilled → Close with reason |
| Rejection reasons | History/reason fields; AI reject path |
| User updates / notifications | Events only; no citizen notification fan-out in Assistance |

---

## 6. SPA vs backend

| Feature | Backend | Frontend |
|---|---|---|
| Submit | Yes (CrisisId required) | Local store; requires sign-in; no CrisisId |
| List/track | Scoped read policies | Local store for signed-in user |
| Transition/assign/close | Yes | Not wired |
| History timeline | Yes | Demo timeline in local objects |

**Classification:** Assistance operational workflow is **BACKEND ONLY** relative to the SPA. SPA Request Support is **FRONTEND ONLY** relative to Assistance.
