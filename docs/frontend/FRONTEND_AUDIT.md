# Elysium Frontend Audit

Audit date: 2026-04-30. Stack and routes as found before the redesign.

## Technology stack (preserved)

| Layer | Choice |
|---|---|
| Framework | React 19 + TypeScript |
| Build | Vite 8 |
| UI | MUI 9 + Emotion |
| Routing | React Router 7 (lazy routes) |
| Data | TanStack Query 5 + axios |
| Forms | React Hook Form + Zod |
| Maps | Leaflet + react-leaflet |
| Icons | lucide-react |

## Routes (citizen only before redesign)

| Path | Page | Data source |
|---|---|---|
| `/dashboard` | DashboardPage | Sample map / news / updates; hardcoded greeting |
| `/assistance/new` | RequestSupportPage | Local in-memory store |
| `/assistance` | MyRequestsPage | Seed + local store |
| `/assistance/:requestId` | RequestDetailsPage | Local store |
| `/map` | MapPage | Sample map locations |
| `/news` | NewsPage | Static articles |
| `/resources` | ResourcesPage | Static catalogue |
| `/community` | CommunityPage | Static content |
| `/help` | HelpPage | Static content |
| `/search` | SearchPage | Client search over sample |
| `/settings` | SettingsPage | **Live** Identity Settings API |

## Live vs sample

**Live today**

- Identity login, refresh, logout, session
- Organisations list (signed-in)
- Settings (profile, preferences, password, sessions)

**Sample / local only**

- Assistance request submit and tracking (`requestsStore` + `mockRequests`)
- News, community, help content
- Public map points and dashboard recent updates
- Resources catalogue page (static; Resources API exists separately)

## Role mismatch

Frontend `types/roles.ts` listed invented roles (`Coordinator`, `ResourceManager`, …).

Backend Identity roles (source of truth):

- Citizen
- EmergencyCoordinator
- CaseManager
- LogisticsManager
- ShelterAdministrator
- VolunteerCoordinator
- PartnerOfficer
- SystemAdministrator

Every staff demo account previously resolved to Citizen in the UI.

## Backend gaps (do not fake)

1. **Assistance API** uses Development auth (`X-Test-*` headers), not Identity JWT. Submit also requires `CrisisId` with no public crisis catalogue. Request Support stays on a labelled local store until Assistance accepts JWT.
2. **No user directory endpoint** — status/role changes need a known user id.
3. **No resource-items list** — inventory is `GET /api/v1/inventory`.
4. **Intelligence** trusts `X-Actor-Role` header — no live audit log or notification feed in the UI.
5. **No Volunteer / Field Officer / Resource Provider roles** — volunteering is a profile via `/api/volunteers/me` for any signed-in user.

## Live APIs usable after redesign (JWT)

- Resources: `GET /resources/inventory`, `GET /resources/stock-transactions`
- Operations: shelters, volunteers, tasks, assignments, skills
- Identity: session, organisations, settings
