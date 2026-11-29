# PUBLIC_ACCESS_SPECIFICATION

**Read-only audit.** Routes: `routePaths.ts`, `AppRouter.tsx`, `navigationItems.tsx`. Data: sample modules under `features/{map,news,resources,community,help,dashboard}`.

---

## Section table

| Section | Existing Route | Public Access | Current Functionality | Recommendation |
|---|---|---|---|---|
| Home / Overview | `/`, `/dashboard` | Yes | Hero, sample map/updates, emergency guidance; no personal greeting when signed out | Keep; replace sample situation data with verified public APIs when available |
| Emergency Alerts | `/news?type=alert` (header bell) | Yes | Static articles + client unread dots | Live verified announcements API; do not expose PII |
| Situation Map | `/map` | Yes | Sample Leaflet markers + geolocation | Live public shelters/medical/resources only |
| Get Assistance | `/assistance/new` | Yes (wizard) | Local draft; submit requires sign-in; **no guest submit** | Add guest path (see Guest audit) without fake accounts |
| Public Shelter Directory | Sample on map/dashboard; ops shelters need auth | Partial | Public: sample. Live shelters: JWT | Public read-only shelter directory endpoint |
| Public Medical Facilities | Sample map category | Partial | Static/sample | Dedicated public medical directory |
| Public Resources | `/resources` | Yes | Static catalogue (not Resources inventory API) | Separate public distribution points from confidential stock |
| News and Updates | `/news` | Yes | Static `newsArticles` | Live CMS/announcements |
| Safety / Help | `/help` | Yes | Static FAQ/safety tabs | Keep; expand official guidance |
| Contact | Part of Help | Partial | Static content | Explicit contact page if required |
| Sign In | Header dialog | Yes | Identity login | Keep |
| Citizen Registration | **None** | No | Accounts seeded/admin only | Public Citizen registration (see onboarding audit) |
| Community | `/community` | Yes | Static storytelling | Label sample; avoid implying live signup |
| Search | `/search` | Yes | Client search over sample | Scope to public content |
| My Requests | `/assistance` | Auth required | Local store | Live Assistance JWT + ownership |
| Operations pages | `/operations/*` | Auth + role | Live Ops/Resources/Identity | Keep gated |
| Settings | `/settings` | Route public; account tabs need session | Theme works signed out | OK |

---

## Public information that should be available

| Expected | Current |
|---|---|
| Verified emergency announcements | Sample news only |
| Affected areas | Sample map polygons/markers |
| Public shelter locations / availability | Sample; live availability needs JWT |
| Medical facilities | Sample |
| Resource distribution points | Static resources page |
| Preparedness guidance | Help page |

---

## Private information that must never be public

Verified protections / risks:

| Data | Public exposure risk |
|---|---|
| Citizen contact / private addresses | Not in public static content; Assistance SPA is local — backend must enforce ownership when JWT lands |
| Shelter occupant lists | Ops allocations require JWT + ManageShelters — OK |
| Medical case info | No public medical case API found |
| Warehouse stock levels | Inventory requires JWT — OK; do not reuse for public “resources” page |
| Volunteer phone | Masked on coordinator list; full on owner/manager get — OK |
| Staff internal reports | No public report APIs |

**Frontend-only hiding is insufficient:** when Assistance JWT is enabled, confirm list/get endpoints never return other users’ requests to Citizens (`read-own` / scopes).

---

## Public APIs

| API | Unauthenticated? |
|---|---|
| Identity login | Yes |
| Identity session/settings/orgs | No |
| Operations shelters | No (`[Authorize]`) |
| Resources inventory | No |
| Assistance endpoints | Dev headers required (not public) |
| Intelligence recommendations | No JWT; some endpoints lack role headers — **not** intended as public citizen API |

**Finding PUB-01 (MEDIUM):** No dedicated anonymous public content APIs; public UX relies on SPA static assets.
