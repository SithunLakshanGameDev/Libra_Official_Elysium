# IMPLEMENTATION_GAP_ANALYSIS

**Most important audit deliverable.** States are evidence-based.

Legend: FULLY IMPLEMENTED | PARTIALLY IMPLEMENTED | FRONTEND ONLY | BACKEND ONLY | NOT IMPLEMENTED | NEEDS VERIFICATION

---

## Gap table

| Feature | Current State | Expected State | Gap | Priority | Affected Files |
|---|---|---|---|---|---|
| Platform 8 roles in Identity | FULLY IMPLEMENTED | Same | — | — | `IdentityRoles.cs` |
| Frontend role alignment | FULLY IMPLEMENTED | Same | Prior mismatch fixed | — | `types/roles.ts` |
| JWT login/session | FULLY IMPLEMENTED | Same | — | — | Identity auth + `IdentitySession` |
| Public Citizen registration | NOT IMPLEMENTED | Public signup → Citizen | Missing API+UI | P0 | Identity API; new SPA page |
| Staff invite provisioning | PARTIALLY IMPLEMENTED | Admin invite | Role APIs only; no create/list UI | P1 | Users controllers; Settings/admin UI |
| Guest emergency request | NOT IMPLEMENTED | Guest submit + track | Schema+API+UI | P0 | Assistance domain; RequestSupport |
| Assistance JWT integration | NOT IMPLEMENTED (prod) | Identity JWT | Dev headers only | P0 | Assistance `Program.cs` |
| SPA ↔ Assistance submit/track | FRONTEND ONLY | Live Assistance | Local `requestsStore` | P0 | `features/assistance/**` |
| Assistance lifecycle APIs | BACKEND ONLY | Case Manager UI | No SPA queue | P0 | Assistance endpoints; new CM pages |
| Multi-category requirements | PARTIALLY (UI multi) / BACKEND single type | One case, many needs | Model gap | P1 | Assistance domain; categories.tsx |
| Department coordination graph | NOT IMPLEMENTED | Tasks per dept under case | Missing relationships | P1 | Assistance + Resources + Ops |
| Priority on request | PARTIALLY (AI only) | Explicit priority + status | No request.Priority | P2 | Assistance entity |
| Exception statuses (info required, duplicate, …) | NOT IMPLEMENTED | Exception catalogue | Missing | P2 | Status enum/lifecycle |
| Public map/news/resources | FRONTEND ONLY | Verified public APIs | Static/sample | P1 | map/news/resources features |
| Live shelters public directory | BACKEND ONLY (auth) | Public read subset | Auth required today | P1 | SheltersController |
| Shelter facility scoping | NOT IMPLEMENTED | Assigned shelters only | Global ShelterAdmin | P0 | Ops security + schema |
| Individual occupants | PARTIALLY (group allocation) | Occupant registry | Missing entity | P2 | Ops allocations |
| Inventory read UI | PARTIALLY IMPLEMENTED | Full logistics console | Read-only SPA | P1 | Inventory/Stock pages |
| Reservations/dispatches UI | BACKEND ONLY | Logistics workflows | No SPA | P1 | Resources controllers |
| Donations / partner apps | NOT IMPLEMENTED | Partner Officer flows | Missing | P2 | Identity/Resources |
| Volunteer profile for Citizens | PARTIALLY / BROKEN | Any signed-in or Volunteer app | Requires non-existent `Volunteer` role | P0 | `VolunteerService.cs`; Identity |
| Volunteer verify/tasks UI | PARTIALLY IMPLEMENTED | Full VC console | Core OK; attendance missing | P2 | Volunteers/Tasks pages |
| Notifications (in-app) | FRONTEND ONLY | Event-driven inbox | News unread fake | P1 | unreadState; Intelligence email |
| Intelligence JWT | NOT IMPLEMENTED | Identity JWT | Header spoofing | P0 | Intelligence endpoints |
| Audit log UI | BACKEND ONLY | SysAdmin audit | Header-auth list | P1 | Intelligence; Identity outbox |
| User directory UI | NOT IMPLEMENTED | SysAdmin users | No list endpoint/UI | P1 | Identity |
| Role-specific dashboards | PARTIALLY IMPLEMENTED | Distinct dashboards | Shared `/operations` | P2 | operations pages |
| File uploads | FRONTEND ONLY (names) | Secure evidence store | No blob pipeline | P2 | requestSteps; Assistance evidence |
| RBAC geo scope (EC/CM) | PARTIALLY (Assistance claims design) | Jurisdiction enforcement | Ops global; JWT scopes unverified | P1 | Assistance + Ops |
| Email verification | NOT IMPLEMENTED | Onboarding | Missing | P2 | Identity |
| Automated authz tests (cross-service) | PARTIALLY | Full matrix | Per-service tests exist; E2E guest/CM gaps | P1 | `*.Tests` |

---

## Classification reminders

- **Do not** treat a rendered page as FULLY IMPLEMENTED without live API proof.
- Assistance lifecycle is real on the server but invisible to citizens/case managers in the SPA.
- SPA Request Support is intentional interim (labelled) — still a product gap vs expected live workflow.
