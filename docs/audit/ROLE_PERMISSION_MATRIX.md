# ROLE_PERMISSION_MATRIX

**Read-only audit.** Evidence: `IdentityRoles.cs`, Operations `Roles.cs` / controllers, Resources `ResourcesAuth.cs`, Assistance authorization, frontend `types/roles.ts` + `navigationItems.tsx` + `AppRouter.tsx`.

---

## 1. Role mapping

| Display Role | Actual Role Identifier | Implemented (Identity) | Dashboard | Protected Routes (UI) |
|---|---|---|---|---|
| Citizen | `Citizen` | Yes | `/dashboard` (shared) | My Requests, Volunteering, Request details (any auth) |
| Emergency Coordinator | `EmergencyCoordinator` | Yes | `/operations` + Overview | Operations, Shelters, Inventory (UI) |
| Case Manager | `CaseManager` | Yes | `/operations` + Overview | Same as EC in UI; **no Assistance queue UI** |
| Logistics Manager | `LogisticsManager` | Yes | `/operations` | Inventory, Stock (UI); Resources writes (API) |
| Shelter Administrator | `ShelterAdministrator` | Yes | `/operations` | Shelters + manage actions (UI/API) |
| Volunteer Coordinator | `VolunteerCoordinator` | Yes | `/operations` | Volunteers, Tasks (UI/API) |
| Partner Officer | `PartnerOfficer` | Yes | `/operations` | Organisations, Inventory (UI) |
| System Administrator | `SystemAdministrator` | Yes | `/operations` + Identity admin APIs | Broad staff UI + user status/roles APIs |

**Extra identifier (Operations only, not Identity):** `Volunteer` in `operations/.../Security/Roles.cs`. Identity never issues this claim. Volunteer profile registration requires it (`VolunteerService.RegisterAsync`) → **frontend “register as volunteer” for Citizen JWT will be forbidden by Operations**.

**Org-local (non-platform):** `Administrator` / `Member` on organisations — no platform permissions.

---

## 2. Current vs expected permissions (summary)

### Citizen

| Capability | Expected | Current | Gap |
|---|---|---|---|
| Public info / map / news | Yes | Sample/static frontend | Live public crisis APIs missing |
| Submit assistance | Yes | Frontend local store; Assistance API not JWT-wired | HIGH |
| Track own requests | Yes | Local store only; no ownership API | HIGH |
| Notifications | Yes | Client unread over static news | HIGH |
| Profile/settings | Yes | Live Identity settings | OK |
| Staff dashboards | No | UI gated; APIs JWT-gated | OK if API holds |

### Emergency Coordinator

| Capability | Expected | Current | Gap |
|---|---|---|---|
| Ops overview | Yes | `/operations` live stats | Partial (no incidents UI) |
| Requests in jurisdiction | Yes | No Assistance frontend; Assistance scopes exist but JWT unset | CRITICAL gap |
| Shelters monitor | Yes | List/read shelters | OK (global, not geo-scoped) |
| Publish announcements | Yes | Not implemented (static news) | HIGH |
| Reports | Yes | Not implemented | MEDIUM |

### Case Manager

| Capability | Expected | Current | Gap |
|---|---|---|---|
| Request queues / verify / notes | Yes | Assistance lifecycle APIs exist (permission-based); **no SPA**; no JWT | CRITICAL |
| Scoped queues | Yes | Assistance has crisis/ops-area claims in Dev handler | Unverified in prod JWT |

### Logistics Manager

| Capability | Expected | Current | Gap |
|---|---|---|---|
| Inventory / stock / allocate / dispatch | Yes | Resources APIs (write policy) | Frontend inventory/stock **read-only**; no reservation/dispatch UI |
| Citizen medical/PII | No | Resources APIs don’t expose medical cases | OK |

### Shelter Administrator

| Capability | Expected | Current | Gap |
|---|---|---|---|
| Manage shelters | Yes | Open/close/capacity/facilities | **Not facility-assigned** — any ShelterAdmin can mutate any shelter (HIGH) |
| Occupants | Individual registry | Group `ShelterAllocation` only | PARTIAL |
| Resource requests from shelter | Yes | Not in Operations UI | MISSING |

### Volunteer Coordinator

| Capability | Expected | Current | Gap |
|---|---|---|---|
| Verify/reject/assign tasks | Yes | APIs + UI | OK for core |
| Attendance | Yes | Not modeled | MISSING |

### Partner Officer

| Capability | Expected | Current | Gap |
|---|---|---|---|
| Org list / memberships | Partial | Identity orgs (create = SysAdmin only) | Partner application workflow MISSING |
| Donations | Yes | No donations entity | MISSING |
| Citizen requests | No | No Assistance UI; Partner not Assistance-permissioned by default | Verify when JWT lands |

### System Administrator

| Capability | Expected | Current | Gap |
|---|---|---|---|
| User status / roles | Yes | PATCH users APIs (SysAdmin) | No user directory list UI |
| Audit logs | Yes | Identity outbox local; Intelligence audit header-auth | No SPA audit page |
| Config / health | Partial | Compose health endpoints | Limited UI |

---

## 3. Resource / geographic / org scope

| Restriction type | Implemented? | Evidence |
|---|---|---|
| Role-based API auth | Yes (Identity/Ops/Resources) | Controllers + policies |
| Permission-based (Assistance) | Yes (Dev) | `AssistanceAuthorization.cs` |
| Resource ownership (requests) | Designed (requester/scopes) | Assistance services — **not used by SPA** |
| Geographic / jurisdiction | Partial design in Assistance claims | Ops shelters **not** geo-restricted |
| Facility assignment | **No** | Any ShelterAdmin → any shelter |
| Org membership | Yes | Organisation policies |
| Assignment-based (volunteer tasks) | Yes | Assignee accept/decline/complete |

---

## 4. Privilege / consistency risks

| ID | Issue | Severity |
|---|---|---|
| ROLE-01 | Operations requires JWT role `Volunteer` which Identity never issues | HIGH |
| ROLE-02 | Frontend can show Volunteering register to any Citizen | MEDIUM (API blocks) |
| ROLE-03 | ShelterAdministrator is global, not shelter-scoped | HIGH |
| ROLE-04 | CaseManager has no connected Assistance UI | HIGH (capability gap) |
| ROLE-05 | Intelligence trusts spoofable `X-Actor-Role` | CRITICAL |
| ROLE-06 | Assistance non-Dev JWT missing | CRITICAL |
| ROLE-07 | Frontend role checks are UX-only (correct) — ensure APIs stay authoritative | INFORMATIONAL |
