# FRONTEND_NAVIGATION_AND_DASHBOARD_AUDIT

**Read-only.** Evidence: `AppRouter.tsx`, `navigationItems.tsx`, feature pages under `src/web/elysium-web/src/features/`.

---

## 1. Route inventory

See `routePaths.ts`. Notable: no `/register`, no `/notifications` page (retired), operations suite under `/operations/*`.

---

## 2. Navigation

| Audience | Items |
|---|---|
| Signed out | Overview, Request Support, Map, News, Resources, Help |
| Citizen (+ signed in) | + My Requests, Volunteering, Settings |
| Staff | + Operations group (role-filtered) |

Header: search, theme toggle, alert bell → news, profile/sign-in.

---

## 3. Role dashboard table

| Role | Dashboard Exists | Navigation Exists | Real API Data | Missing Features |
|---|---|---|---|---|
| Citizen | Shared `/dashboard` | Yes | Settings live; requests/map/news sample/local | Live Assistance, notifications, registration |
| Emergency Coordinator | `/operations` shared staff | Yes | Shelters/inventory stats | Incidents, request queues, announcements, reports |
| Case Manager | Same `/operations` | Yes (shelters/inventory) | Same | **Entire case queue UI** |
| Logistics Manager | Same + Inventory/Stock pages | Yes | Inventory/stock reads | Write UIs: receipts, reservations, dispatches, warehouses |
| Shelter Administrator | Shelters list/detail | Yes | Live shelters + mutations | Occupant registry, facility-scoped assignment, shelter reports |
| Volunteer Coordinator | Volunteers + Tasks | Yes | Live | Attendance, richer eligibility UX |
| Partner Officer | Organisations + Inventory | Yes | Orgs list | Applications, donations, contributions |
| System Administrator | Staff views + Identity admin APIs | Orgs + all staff nav | Partial | User directory UI, audit UI, system health UI |

**Important:** There is **no automatic role→dashboard redirect**. Staff still land on citizen Overview unless they open Operations.

---

## 4. Component / data notes per major surface

| Page | Components / actions | Data |
|---|---|---|
| Dashboard | CitizenHero, SituationMap, SituationBrief, YourSupport | Sample + local requests when signed in |
| Request Support | 4-step wizard, danger notice, draft | Local store; sign-in gate |
| My Requests | Tabs, search, sort | Local store |
| Request Details | Timeline, status chip, sample notice | Local store |
| Map / News / Resources / Community / Help | Content pages | Static/sample |
| Settings | Profile, prefs, password, sessions | Live Identity |
| Operations dashboard | StatCards, occupancy bar | Live queries |
| Shelters / Inventory / Stock / Volunteers / Tasks / Orgs / Volunteering | DataTables + mutations where allowed | Live |

Loading/empty/error: DataTable and query pages generally handle these; citizen sample pages less so.

---

## 5. UI/UX vs design direction (`#00B4D8` dark)

| Check | Assessment |
|---|---|
| Dark default + primary cyan | Verified in `index.html` / theme |
| Flat shell (no ambient orbs) | Verified post-redesign AppShell |
| Status badges / StatCard / Sample notices | Present |
| Request wizard steps 1–4 | Present; categories include clothing |
| Draft survives auth interruption | Yes (`sessionStorage`) |
| Submit → real backend reference | **No** — local ID |
| Responsive drawer | Present via `useNavigationMode` |
| Accessibility | Focus rings in theme; skip link in shell — deeper a11y audit not exhaustive |

---

## 6. Inconsistencies

1. Citizen “Resources” page ≠ Operations “Inventory” (different data).  
2. Community “Sign up” is local UI, not Identity.  
3. Volunteering register UI vs Operations `Volunteer` role requirement.  
4. Single Operations dashboard for all staff roles (not specialized per role beyond nav filters).
