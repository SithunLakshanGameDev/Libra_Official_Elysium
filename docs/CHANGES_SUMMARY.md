# Elysium — Changes Summary

**Branch:** `Integrated-full-system`  
**Base commit:** `0ed290e` — Settings Phase 1 (profile, preferences, password, sessions)  
**Status:** Local uncommitted work  
**Date:** 2026-11-30

This document summarizes all work done after Settings Phase 1: architecture audit, security/auth wiring, guest/public access, emergency ops, volunteer opportunities, shelter scoping, notifications, SPA role workflows, and Docker deploy.

---

## Overview

Elysium moved from a partially integrated platform into a role-driven emergency operations system:

- Public / guest emergency access
- Staff JWT across Assistance and Intelligence inbox APIs
- Volunteer opportunity lifecycle
- Incidents, alerts, and affected zones
- Shelter Administrator facility scoping
- In-app notifications
- Richer role-gated SPA
- Full architecture audit + Compose deploy stack

Rough scale: ~146 modified tracked files, plus many new source, migration, test, frontend, deploy, and docs files (excluding build `bin`/`obj` artifacts).

---

## 1. Documentation & audit

### New: `docs/audit/`

| Document | Purpose |
|---|---|
| `README.md` | Audit index |
| `CURRENT_SYSTEM_ARCHITECTURE.md` | Stack, services, auth, data, gateway |
| `ROLE_PERMISSION_MATRIX.md` | Eight roles, identifiers, gaps |
| `PUBLIC_ACCESS_SPECIFICATION.md` | Public vs private routes/APIs |
| `USER_REGISTRATION_AND_ONBOARDING_AUDIT.md` | Signup, staff, volunteer, partner |
| `GUEST_EMERGENCY_REQUEST_AUDIT.md` | Guest request gap analysis |
| `REQUEST_LIFECYCLE_AUDIT.md` | Statuses, priority, SPA vs API |
| `DATABASE_RELATIONSHIP_AUDIT.md` | Entities and coordination model |
| `FRONTEND_NAVIGATION_AND_DASHBOARD_AUDIT.md` | Routes, dashboards, UX |
| `SECURITY_AND_AUTHORIZATION_AUDIT.md` | RBAC scenarios and findings |
| `IMPLEMENTATION_GAP_ANALYSIS.md` | Feature state matrix |
| `RECOMMENDED_IMPLEMENTATION_ROADMAP.md` | Phased recommendations |
| `SLICE1_ROLE_WORKFLOWS_REPORT.md` | What Slice 1 built and smoke-tested |

### Also

- `docs/frontend/FRONTEND_AUDIT.md` — frontend-focused audit notes

---

## 2. Assistance service

### Auth & security

- Wired **Identity JWT** validation (`Jwt:Key`, issuer, audience)
- Dev “Smart” scheme kept for local development only
- `RolePermissionClaimsTransformation` maps roles → permissions
- Rate limiting on public guest endpoints

### Guest emergency requests

- Guest submit + track-by-code flow (tracking code hashed at rest)
- Domain support on `AssistanceRequest` for guest contact fields
- Migration: `AddGuestEmergencyRequests`
- Endpoints: `PublicEmergencyRequestEndpoints`

### Emergency ops

- **Incidents** (Crisis extended with category/severity/status history)
- **Operational areas** as circular zones (radius in metres; public/private)
- **Alerts** + alert revisions; publish writes `AlertPublished` outbox event
- Staff endpoints: incidents, alerts
- Public endpoints: alerts, affected areas
- Migration: `AddEmergencyOps`
- Permissions such as `incidents.manage`, `alerts.publish`

### Packaging

- `Dockerfile`, `.dockerignore`
- Tests for emergency ops and operational-area geography

---

## 3. Identity service

### Registration & onboarding

- Public **Citizen registration** (`POST register`)
- **Staff invitations** — create / accept (`InvitationsController`, contracts)
- Organisation application contracts and related domain/persistence support
- Migration: `AddRegistrationInvitationsAndOrgApplications`

### User directory

- `IUserDirectoryService` + `GET /api/v1/users?role=&page=`
- Available to SysAdmin and Emergency Coordinator

### Other

- Email claim included on JWT (login + refresh)
- Docker packaging
- Registration and user-directory tests

---

## 4. Intelligence service

### Notifications

- `UserNotification` / `NotificationRead` inbox model
- JWT endpoints: list mine, mark read, read-all
- Migration: `AddUserNotificationInbox`
- Inbox rows created from integration events (idempotent source message id)

### Mapping & weather

- Location search API (`GET /locations/search`) via Nominatim (cached)
- Weather / risk providers: Open-Meteo, rule-based, Gemini with fallback
- Expanded integration-event dispatcher and payloads for new event types
- Assignment-confirmed email template updates

### Packaging / config

- Dockerfile / appsettings updates for JWT and new features
- Notification and weather tests

---

## 5. Operations service

### Volunteer opportunity system

- Extended volunteer application fields; `UnderReview` status
- Opportunities with capacity / held count, publish lifecycle
- Self-accept with concurrency protection
- Assignment confirm / reject / cancel / attendance / complete
- Integration events: participation requested, confirmed, cancelled
- Migration: `VolunteerOpportunitySystem`
- `OpportunitiesController` + `OpportunityService`

### Shelter Administrator scoping

- `ShelterAdministratorAssignment` entity
- Policies split: catalog (EC/SysAdmin) vs operational (assigned SA)
- `GET /shelters/mine` and administrator assignment APIs
- Migration: `ShelterAdministratorScoping`

### Other

- Public shelters controller
- Domain extensions for shelters, volunteers, tasks, assignments
- Docker packaging and Operations tests

---

## 6. Resources service

- Minor Program / appsettings updates
- Dockerfile added
- Stock-balance migration cleanup/adjustment

---

## 7. Frontend (`src/web/elysium-web`)

### Auth & public access

| Route / area | What changed |
|---|---|
| `/sign-in`, `/sign-up`, `/accept-invitation` | Dedicated auth pages + layout |
| Public home | Public landing content |
| `/emergency`, `/track` | Guest emergency submit + track |
| `RequireAuth` / `RequireRole` | Route guards |

### Staff / role workflows

| Route | Purpose |
|---|---|
| `/operations` (+ shelters, inventory, stock, volunteers, tasks, organisations) | Operations hub |
| `/shelters/mine` | Shelter Admin assigned facilities |
| `/incidents` | Incident management |
| `/alerts/manage` | Alert management |
| `/affected-areas` | Zone drawing / management |
| `/opportunities`, `/assignments` | Volunteer flows |
| `/notifications` | In-app inbox |
| `/volunteering` | Extended volunteering registration |

### Map & UX

- Location picker, affected-area editor (metre-radius circles)
- Weather risk overlay, layer toggles, public zones on map
- Role-specific dashboard panels (EC, VC, Shelter Admin, SysAdmin)
- Header notification badge wired to Intelligence inbox
- Theme / shell / navigation overhaul; brand assets converted to WebP
- Shared UI: StatCard, DataTable, StatusBadge, SectionHeader, ComingSoonPage, etc.
- Expanded Vitest coverage for nav, pages, notifications, volunteer, map

### Still partial / mock

- Signed-in citizen Assistance submit / list / detail still largely local store (live API cutover remaining)

---

## 8. Deploy & infrastructure

| Item | Purpose |
|---|---|
| `deploy/docker-compose.yml` | Multi-service Compose stack |
| `deploy/gateway/nginx.conf` | API gateway routing |
| `deploy/.env.example` | Env template (JWT, demo accounts, etc.) |
| `deploy/CREDENTIALS.md` | Demo logins |
| Service Dockerfiles | Assistance, Identity, Operations, Resources, Intelligence |

**JWT note:** Assistance validates `Jwt:Key` (Compose: `Jwt__Key`). Identity/Intelligence use signing-key env names — keep issuer/audience/key aligned across services so staff Assistance routes do not return 401.

---

## 9. Database migrations added

| Service | Migration |
|---|---|
| Assistance | `AddGuestEmergencyRequests`, `AddEmergencyOps` |
| Identity | `AddRegistrationInvitationsAndOrgApplications` |
| Intelligence | `AddUserNotificationInbox` |
| Operations | `VolunteerOpportunitySystem`, `ShelterAdministratorScoping` |

Apply via Development auto-migrate on startup or `dotnet ef database update` per service.

---

## 10. API surface (high level)

### Identity

- `POST` register, accept-invitation
- Invitation management endpoints
- `GET /users?role=`

### Assistance

- Public guest request submit + status by reference/code
- `api/v1/incidents/*`, `api/v1/alerts/*`
- `api/v1/public/alerts`, `api/v1/public/affected-areas`

### Intelligence

- `GET/POST` notifications (`/me`, read, read-all)
- `GET /locations/search`

### Operations

- `api/opportunities/*`
- Assignment confirm / cancel / attendance
- `shelters/mine`, shelter administrator assignment CRUD
- Public shelter summary endpoints

---

## 11. Role & permission highlights

| Role | Notable capabilities added |
|---|---|
| Emergency Coordinator / SysAdmin | Incidents, alerts, shelter catalog, assign Shelter Admins, list users by role |
| Shelter Administrator | Only assigned shelters for operational mutations |
| Volunteer Coordinator | Opportunity lifecycle + application review |
| Verified volunteers | Accept / cancel own assignments |
| Public / guest | Guest emergency submit/track; published alerts; public Active zones |

Backend policies enforce these; SPA navigation mirrors them.

---

## 12. Testing / smoke (from Slice 1 report)

| Suite | Result (reported) |
|---|---|
| Operations.Tests | 11 passed |
| Assistance.Tests | 253 passed |
| Intelligence.Tests | 87 passed |
| Identity.Tests (non-SQL) | 86 passed |
| elysium-web Vitest | 127 passed |

Compose smoke against gateway covered login, public alerts/zones, EC incident→zone→alert publish, notifications, opportunities, users-by-role, and `shelters/mine` authz.

---

## 13. Known limitations / remaining work

- Live Assistance SPA cutover for citizens / case managers
- Logistics dispatch lifecycle, shortages, partner contributions
- Remaining Intelligence header-auth endpoints → full JWT
- SysAdmin users UI polish
- Fuller cross-service authz matrix E2E
- Nominatim needs outbound network; opportunity listing is anonymous (accept still authenticated)
- Demo account passwords are not rotated after first seed when env password changes

---

## 14. Demo access

See `deploy/CREDENTIALS.md`. Shared demo password (as documented): `DemoPassw0rd!`.

---

## Quick file map (new major areas)

```
docs/audit/                          # Full architecture audit + Slice 1 report
docs/frontend/                       # Frontend audit
deploy/                              # Compose, gateway, credentials
src/services/Assistance/.../EmergencyOps, Alerts, Public*Endpoints
src/services/Identity/.../Invitations, Register, UserDirectory
src/services/Intelligence/.../Notifications, Weather, LocationSearch
src/services/operations/.../Opportunities, ShelterAdministratorAssignment
src/web/elysium-web/src/features/
  alerts/, emergency/, incidents/, notifications/,
  operations/, public/, volunteer/, identity/pages/
```
