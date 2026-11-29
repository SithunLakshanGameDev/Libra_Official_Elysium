# Elysium Slice 1 — Role Workflow Implementation Report

**Date:** 2026-11-30  
**Scope:** Foundation (Identity email claim, users-by-role, Intelligence inbox + JWT), Volunteer opportunity system, Emergency ops (incidents, alerts, circular zones), Shelter Administrator scoping, map tools, role dashboards and navigation.

---

## 1. Existing functionality discovered

| Area | State before this slice |
|------|-------------------------|
| Identity 8 roles + demo accounts | Fully implemented |
| Citizen signup / guest emergency | Implemented (prior work) |
| Operations Volunteer + TaskAssignment | Coordinator-push only; no capacity/self-accept |
| Shelters | Global ShelterAdministrator access; no per-shelter assignment |
| Assistance Crisis / OperationalArea | Domain only; no HTTP API; news static |
| Resources logistics | Reserve/allocate/dispatch present; out of this slice |
| Intelligence email | Sandbox email; InApp channel audit-only |
| Map | react-leaflet; weather risk overlay; no drawing/search UI |

---

## 2. Functionality improved

- JWT access tokens now include an `email` claim (login + refresh).
- Shelter policies split into catalog (EC/SysAdmin) vs operational (assigned SA).
- News and public home can display live `/public/alerts` alongside static content.
- Header notification badge uses the Intelligence inbox API instead of fake news unread counts.
- Role-specific dashboard panels for EC, VC, Shelter Admin, SysAdmin.

---

## 3. New functionality implemented

### Foundation
- `GET /api/v1/users?role=&page=` (SysAdmin, EmergencyCoordinator).
- Intelligence `UserNotification` / `NotificationRead` inbox with JWT endpoints.
- Location search: `GET /api/v1/locations/search?q=` (Nominatim, cached).
- Web `/notifications` page + bell.

### Volunteer system (Operations)
- Extended volunteer application fields; `UnderReview` status.
- Opportunities with capacity/`HeldCount`, publish lifecycle, self-accept with concurrency protection.
- Assignment confirm / reject / cancel / attendance / complete + references `VA-…`.
- Integration events for participation, confirmation, cancellation.
- Web: Opportunities, Assignments, VC tools, extended Volunteering registration.

### Emergency ops (Assistance)
- Crisis extended as Incident with status history.
- OperationalArea as public/private affected circular zones (radius in metres).
- Alert + AlertRevision; publish writes `AlertPublished` outbox.
- Staff and public APIs; web Incidents / Alerts manage / Affected areas pages.

### Shelters
- `ShelterAdministratorAssignment`; `GET /api/shelters/mine`.
- Web My Shelters, create shelter with LocationPicker, admin assignment panel.

### Map
- LocationPicker, AffectedAreaEditor (metre-radius Circles), layer toggles, fullscreen, public zones on MapPage.

---

## 4. Backend changes

| Service | Changes |
|---------|---------|
| Identity | Email claim; `IUserDirectoryService`; UsersController GET |
| Intelligence | JWT for notifications + location search; inbox entities; event handlers; assignment-confirmed email template; docker Jwt__* |
| Operations | OpportunityService; OpportunitiesController; volunteer/task/assignment extensions; shelter admin scoping + policies |
| Assistance | Incidents, zones, alerts endpoints; permissions `incidents.manage`, `alerts.publish`; public alerts/areas |

---

## 5. Database changes (EF migrations)

| Service | Migration |
|---------|-----------|
| Intelligence | `AddUserNotificationInbox` |
| Operations | `VolunteerOpportunitySystem`, `ShelterAdministratorScoping` |
| Assistance | `AddEmergencyOps` (status remap, radius km→m, Alerts tables) |

Apply via service startup migrate (Development) or `dotnet ef database update`.

---

## 6. API changes (high level)

- Identity: `GET /users?role=`
- Intelligence: `GET/POST /notifications/me|…/read|read-all`, `GET /locations/search`
- Operations: `api/opportunities/*`, assignment confirm/cancel/attendance, `shelters/mine`, shelter administrators CRUD
- Assistance: `api/v1/incidents/*`, `api/v1/alerts/*`, `api/v1/public/alerts`, `api/v1/public/affected-areas`

---

## 7. Frontend changes

- Routes: `/notifications`, `/opportunities`, `/assignments`, `/incidents`, `/alerts/manage`, `/affected-areas`, `/shelters/mine`
- Navigation groups updated for role gates
- APIs under `apiEndpoints.ts`; volunteer and emergency ops client modules
- Map components exported from `features/map`

---

## 8. Role and permission changes

- EC + SysAdmin: incidents, alerts, shelter catalog, assign SAs, list users by role
- ShelterAdministrator: only assigned shelters for operational mutations
- VolunteerCoordinator: opportunities lifecycle + application review
- Verified volunteers: accept/cancel own assignments
- Public: published alerts; Active+IsPublic zones only

Backend policies enforce these; UI mirrors them.

---

## 9. Email and notifications

- Inbox rows created from integration events (idempotent `SourceMessageId`).
- Confirmation email (`assignment-confirmed`) only on `VolunteerAssignmentConfirmed`.
- Sandbox sender remains default; configure real SMTP later.
- Remaining Intelligence header-auth endpoints deferred to Phase 8.

---

## 10. Map integration

- Staff location search via Intelligence/Nominatim.
- Affected zones as true geographic Circles (metres).
- Public map loads public zones; layer control for shelters / zones / weather risk.

---

## 11. Tests performed

| Suite | Result |
|-------|--------|
| Operations.Tests | 11 passed |
| Assistance.Tests | 253 passed |
| Intelligence.Tests | 87 passed |
| Identity.Tests (non-SQL) | 86 passed (+ directory tests; SQL facts need `IDENTITY_TEST_SQL`) |
| elysium-web Vitest | 127 passed |

### Compose smoke (gateway `http://localhost:5000`, demo password `DemoPassw0rd!`)

| Check | Result |
|-------|--------|
| Login EC / VC / SA (`*@example.test`) | 200 |
| `GET /api/public/alerts`, `/api/public/affected-areas` | 200 |
| `GET /api/assistance/incidents`, `/api/assistance/alerts` (EC JWT) | 200 |
| `POST` incident → affected-area → alert → publish | 201 / 201 / 201 / 200 |
| Public alerts/zones include published public data | 200 with payloads |
| `GET /api/intelligence/notifications/me` | 200 |
| `GET /api/operations/opportunities`, volunteers queue (VC) | 200 |
| `GET /api/identity/users?role=ShelterAdministrator` (EC) | 200 |
| `GET /api/operations/shelters/mine` | 403 EC / 200 SA |
| Theme palette | Existing CSS-var blues/alerts from Phase A; no new palette drift |

Compose recreate of identity, operations, assistance, intelligence after JWT wiring.

**JWT fix:** Assistance validates `Jwt:Key` (not `Jwt:SigningKey`). `deploy/docker-compose.yml` now passes `Jwt__Key` (plus Issuer/Audience) into the assistance service so Identity-issued tokens validate. Without that, staff Assistance routes returned 401 (`signature key was not found`).

---

## 12. Known limitations

- Signed-in Assistance citizen/case UI still uses in-memory mock (Phase 7).
- Logistics dispatch lifecycle, shortages API, partner contributions (Phases 5–7) not in this slice.
- Intelligence recommendation/audit APIs still header-auth (Phase 8).
- Nominatim requires outbound network and polite User-Agent; rate-limited.
- Demo account passwords are not rotated when `DEMO_ACCOUNTS_PASSWORD` changes after first seed.
- Opportunity Search is `[AllowAnonymous]` for listing; accept still requires auth — tighten if product requires verified-only listing.
- Host-shell `JWT_ISSUER` / `JWT_AUDIENCE` / `JWT_SIGNING_KEY` override `deploy/.env` during Compose interpolation; keep them aligned across Identity and all API services.

---

## 13. External configuration

- `GEMINI_API_KEY` — weather risk AI (optional; rules fallback).
- SMTP / email provider — replace `SandboxEmailSender` for production mail.
- `JWT_*` / `DemoAccounts_*` in `deploy/.env` (Assistance/Operations use `Jwt__Key`; Identity/Intelligence use `Jwt__SigningKey`).
- Ensure RabbitMQ credentials match MassTransit publishers for volunteer events → Intelligence.

---

## 14. Remaining implementation tasks (roadmap)

- **Phase 5:** Shelter condition updates, arrivals/departures guards, shortage reports → Logistics.
- **Phase 6:** Dispatch/delivery lifecycle, partner assistance, logistics→VC volunteer requests, Resources outbox publisher.
- **Phase 7:** Live Assistance SPA cutover, case notes, priority, duplicates, partner contributions.
- **Phase 8:** SysAdmin users UI, JWT everywhere in Intelligence, notification preferences, full authz matrix E2E.

---

## Demo logins (staff)

See `deploy/CREDENTIALS.md`. Shared password `DemoPassw0rd!`.
