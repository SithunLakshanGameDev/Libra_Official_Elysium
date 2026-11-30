# CURRENT_SYSTEM_ARCHITECTURE

**Audit type:** Read-only. **Date:** 2026-11-30.  
**Evidence base:** Source under `src/`, `deploy/`, `docs/architecture/`. No application code was modified.

---

## 1. Technology stack (verified)

| Layer | Technology | Evidence |
|---|---|---|
| Frontend | React 19.3, TypeScript ~7, Vite 8 | `src/web/elysium-web/package.json` |
| UI | MUI 9 + Emotion, lucide-react | same |
| Routing | React Router 7 (lazy routes) | `src/web/elysium-web/src/routes/AppRouter.tsx` |
| Client data | TanStack Query 5, axios | `src/web/elysium-web/src/api/apiClient.ts` |
| Forms | React Hook Form + Zod | package.json; assistance schemas |
| Maps | Leaflet + react-leaflet | Map feature under `features/map/` |
| Backend | .NET 10 ASP.NET Core APIs (5 services) | service `*.csproj` / Dockerfiles |
| Auth (Identity) | ASP.NET Core Identity + JWT (HS256) + refresh families | `Elysium.Identity.Api` |
| Messaging | MassTransit + RabbitMQ (outbox patterns) | Assistance/Intelligence/Operations |
| Data | SQL Server per service (EF Core) | ADR-002; docker-compose SQL |
| Gateway | nginx reverse proxy | `deploy/gateway/nginx.conf` |
| Deploy | Docker Compose | `deploy/docker-compose.yml` |
| Frontend tests | Vitest + Testing Library + MSW | package.json |
| Backend tests | xUnit (per service `*.Tests`) | service trees |

---

## 2. Monorepo structure

```
Libra_Official_Elysium/
  deploy/                 # compose, gateway, env examples
  docs/                   # ADRs, architecture, api, frontend, audit/
  src/services/
    Identity/             # JWT issuer, users, orgs, settings
    Assistance/           # requests, AI review, lifecycle
    Resources/            # inventory, reservations, dispatches
    operations/           # shelters, volunteers, tasks
    Intelligence/         # recommendations, email attempts, audit rows
  src/web/elysium-web/    # SPA
```

---

## 3. Frontend architecture

| Concern | Implementation | Path |
|---|---|---|
| App shell | Sticky sidebar / mobile drawer, header | `components/layout/AppShell.tsx` |
| Providers | Theme, Query, Snackbar, SignIn dialog | `app/AppProviders.tsx` |
| Session | In-memory tokens via `IdentitySession` | `features/identity/IdentitySession.ts` |
| Account hook | `useAccount` + `resolveAppRole` | `hooks/useAccount.ts`, `types/roles.ts` |
| Role gates | `RequireRole` on lazy routes | `routes/RequireRole.tsx` |
| Theme | Dark default `#0B1120` / primary `#00B4D8` | `index.html`, `theme/createAppTheme.ts` |
| API base | `/api` through gateway | `app/config/environment.ts`, `api/apiClient.ts` |

---

## 4. Backend architecture

Coarse-grained microservices (ADR-001). Each owns its database (ADR-002).

| Service | Auth model | Primary responsibility |
|---|---|---|
| Identity | Issues JWT; validates sessions | Login, roles, orgs, settings |
| Assistance | Dev: `X-Test-*` headers; **prod JWT not configured** | Assistance requests + AI review |
| Resources | JWT; write policy Logistics/SysAdmin | Stock, reservations, dispatches |
| Operations | JWT; role policies | Shelters, volunteers, tasks |
| Intelligence | **Header** `X-Actor-Role` / `X-Actor-Id` (not JWT) | Recommendations, email attempts, audit list |

Gateway rewrites (`deploy/gateway/nginx.conf`):

- `/api/identity/*` → Identity `/api/v1/*`
- `/api/assistance/*` → Assistance `/api/v1/*`
- `/api/resources/*` → Resources `/api/v1/*`
- `/api/operations/*` → Operations `/api/*`
- `/api/intelligence/*` → Intelligence `/api/v1/*`
- `/api/notifications/*` → Intelligence notifications

---

## 5. Authentication architecture

1. Client `POST /api/identity/auth/login` with email/password.
2. Identity returns access + refresh tokens; session stored in memory on the SPA.
3. Axios attaches Bearer access token; refresh rotation on expiry.
4. `GET /api/identity/auth/session` returns `userId`, `displayName`, `roles`.
5. JWT validation on Identity and consuming services that share the signing configuration.

**Assistance** does not consume this JWT in Development; it uses `DevelopmentAuthenticationHandler` (`X-Test-User-Id`, permission/scope headers). Non-Development startup currently fails closed until JWT is wired.

---

## 6. Authorization architecture

| Mechanism | Where |
|---|---|
| Platform roles (8) | `IdentityRoles.cs` |
| Org-local roles | `OrganisationRoles` Administrator/Member (no platform rights) |
| ASP.NET `[Authorize(Roles=…)]` / policies | Identity admin APIs; Operations; Resources |
| Permission policies | Assistance (`assistance.requests.*`) |
| Header actor roles | Intelligence |
| Frontend nav/route gates | UX only — server remains authoritative |

---

## 7. Database architecture

Separate SQL databases per service (compose). Notable aggregates:

- **Identity:** users, roles, refresh families, organisations, memberships, settings, outbox
- **Assistance:** requests, status history, evidence metadata, AI recommendation/review, escalations, crisis entities (service-owned)
- **Resources:** items, locations, balances, stock transactions, reservations, allocations, dispatches, shortages
- **Operations:** shelters, facilities, change logs, group allocations, volunteers, skills, tasks, assignments
- **Intelligence:** recommendations, human reviews, notification attempts, audit records, inbox/outbox

---

## 8. Integrations

| Integration | Status |
|---|---|
| RabbitMQ / MassTransit | Present for Assistance/Intelligence/Operations events |
| Email notifications | Intelligence `POST …/notifications/email` (header-auth) |
| Map tiles | Client OSM via Leaflet (public sample markers) |
| File/object storage | Not connected for request evidence uploads |
| Public registration provider | None |

---

## 9. What must not be rebuilt

- Identity JWT login/refresh/session + stamp-based revocation
- Eight platform role constants in Identity
- Resources inventory/stock JWT model
- Operations shelters/volunteers/tasks domain cores
- SPA shell, theme, role-aware navigation scaffolding
- Gateway routing pattern
