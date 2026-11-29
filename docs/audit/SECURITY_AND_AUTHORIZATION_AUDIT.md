# SECURITY_AND_AUTHORIZATION_AUDIT

**Read-only.** Findings require code evidence. Frontend gates are UX-only.

---

## Authentication security

| Topic | Assessment |
|---|---|
| Password hashing | ASP.NET Core Identity |
| JWT + refresh rotation + family revoke | Identity authentication service |
| Disabled user | Login/refresh/JWT session validation require `IsActive` |
| SPA token storage | In-memory (reduced XSS persistence vs localStorage) — reload clears session |
| Demo accounts | Development seeding only — **must not** ship enabled |

---

## Scenario evaluation

| # | Scenario | Result | Severity | Evidence |
|---|---|---|---|---|
| 1 | Citizen access another citizen’s request by ID | **SPA:** local store shares demo data in-tab (not multi-tenant safe). **API:** designed `read-own`/scopes — **unverified via SPA**; when JWT lands, must enforce. | HIGH (SPA demo); verify API | `requestsStore`; Assistance authorization |
| 2 | Case Manager access another’s case | Assistance assign/read policies exist; **no SPA**. Scope claims in Dev handler. | NEEDS VERIFICATION in JWT mode | Assistance identity/scopes |
| 3 | Logistics Manager access private medical info | Resources APIs are inventory/dispatch — no medical case endpoints found | INFORMATIONAL (OK) | Resources controllers |
| 4 | Shelter Admin access another shelter’s occupants | **Yes possible** — no shelter assignment scope; any ShelterAdmin manages any shelter/allocations | HIGH | `ShelterService` / policies global |
| 5 | Volunteer Coordinator manage user roles | **No** — user role APIs require SystemAdministrator | OK | `UserRolesController` |
| 6 | Partner Officer access confidential citizen requests | No Assistance SPA; Partner not in Ops Assistance. When Assistance JWT added, ensure Partner lacks read-all | MEDIUM (future) | Role matrices |
| 7 | Emergency Coordinator unauthorized geography | Assistance scopes designed; Ops shelters **not** geo-filtered | HIGH (ops global) | Shelter search |
| 8 | Disabled user continues API access | Stamp + session validator should fail subsequent calls | LOW (positive) | `AccessSessionValidator` |
| 9 | Manipulate frontend role to gain privileges | UI only; APIs need JWT roles | OK if APIs hold | `RequireRole` docs |
| 10 | Unauthenticated protected endpoints | Ops/Resources/Identity settings require auth; Assistance Dev requires headers | OK / Assistance special | Controllers |
| 11 | SysAdmin modify ops without auditing | Shelter change logs + Identity outbox; not all Resources writes have unified audit UI | MEDIUM | Mixed audit |
| 12 | Sensitive ops record identity/timestamps | Stock transactions record user; status history records actor; shelter logs | PARTIAL | Domain entities |

---

## Critical / high findings

### SEC-01 — Intelligence header authentication
- **Issue:** `X-Actor-Role` / `X-Actor-Id` trusted without JWT.
- **Impact:** Anyone who can reach the service can impersonate Coordinator/Auditor/Reviewer for reviews, audit list, email send.
- **Severity:** CRITICAL
- **Files:** `Intelligence/.../IntelligenceEndpoints.cs`, README notes temporary design

### SEC-02 — Assistance production JWT missing
- **Issue:** Non-Development throws; Dev uses spoofable test headers.
- **Impact:** Assistance cannot safely join Identity RBAC in production as-is.
- **Severity:** CRITICAL
- **Files:** `Assistance/.../Program.cs`, `DevelopmentAuthenticationHandler.cs`

### SEC-03 — Operations `Volunteer` role not issued by Identity
- **Issue:** Register volunteer requires role `Volunteer`.
- **Impact:** Citizens cannot complete volunteering; temptation to widen auth incorrectly.
- **Severity:** HIGH
- **Files:** `VolunteerService.cs`, `IdentityRoles.cs`

### SEC-04 — ShelterAdministrator not facility-scoped
- **Severity:** HIGH
- **Files:** Operations shelter policies/services

### SEC-05 — SPA assistance store is not a security boundary
- **Issue:** Demo requests visible to whoever uses the browser profile; IDs predictable.
- **Severity:** HIGH for any mistaken “production” use of local store
- **Files:** `features/assistance/state/requestsStore.ts`

### SEC-06 — Dev token endpoint on Operations
- **Issue:** `GET /dev/token` mints JWT (if exposed).
- **Severity:** CRITICAL if reachable outside local/dev
- **Files:** Operations `Program.cs`

### SEC-07 — No in-service login rate limiting
- **Severity:** MEDIUM
- **Mitigation:** Gateway/WAF

### SEC-08 — File upload
- **Issue:** Names only in UI; Assistance evidence metadata exists server-side — ensure future uploads validate type/size/malware and authz
- **Severity:** MEDIUM (future)

---

## Audit logging

| Source | Content | Gap |
|---|---|---|
| Identity outbox | Role/status/org events | Not published externally |
| Assistance history | Status changes | Good |
| Ops shelter logs | Shelter mutations | Good |
| Intelligence AuditRecord | Append-style | Header-auth to read |
| SPA | None for local requests | Expected until API |

---

## Positive controls (do not rebuild)

- Identity role whitelist on assign
- Refresh token reuse detection / family revoke
- Resources write role restriction
- Frontend does not replace server auth
- Disabled account + security stamp invalidation
