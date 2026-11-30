# RECOMMENDED_IMPLEMENTATION_ROADMAP

Prioritized from audit evidence. **Do not replace** Identity JWT, SQL-per-service, gateway, or SPA stack unless a phase proves impossibility (none identified).

Each item: Problem → Solution → Reuse → Likely changes → Impacts → Dependencies → Tests → Risk.

---

## Phase 1 — Security and permission corrections

1. **Wire Assistance to Identity JWT** (retire Dev-only prod path).  
   - Reuse: Identity token validation patterns from Operations/Resources.  
   - Files: Assistance `Program.cs`, auth handlers, gateway headers.  
   - Risk: HIGH if delayed.

2. **Replace Intelligence `X-Actor-Role` with JWT + real roles.**  
   - Map Reviewer/Auditor concepts onto platform roles or scoped permissions.  
   - Risk: CRITICAL exposure until fixed.

3. **Remove or hard-disable Operations `/dev/token` outside Development.**  
   - Risk: CRITICAL if exposed.

4. **Fix Volunteer registration authz** — accept `Citizen` (or add explicit Identity role / permission) consistently with product policy; update `VolunteerService` + docs.  
   - Risk: HIGH functional break today.

5. **ShelterAdministrator facility scope** — assignment table + service filters.  
   - DB impact: yes. Risk: HIGH privacy/integrity.

---

## Phase 2 — Public access and guest emergency requests

1. Public Citizen registration (server forces `Citizen`).  
2. Guest assistance intake (schema + API + SPA path without fake users).  
3. Secure guest tracking token; optional claim-to-account.  
4. Anonymous public content APIs (announcements, shelter summary, medical points) — no stock PII.  
   - Reuse: existing map/news UI shells.  
   - Risk: HIGH product + abuse (rate limit).

---

## Phase 3 — Request and case management workflow

1. Connect SPA submit/list/detail to Assistance JWT APIs (replace local store gradually; keep labels until cutover).  
2. Case Manager queue UI (list, verify, transition, history, notes if added).  
3. Align status vocabulary / exception states with product.  
4. Crisis catalogue for submit `CrisisId`.  
   - Dependencies: Phase 1 Assistance JWT.  
   - Risk: HIGH.

---

## Phase 4 — Department coordination

1. Multi-requirement model under one request/case.  
2. Link Logistics reservations/dispatches and shelter allocations as child work items.  
3. EC oversight views across departments.  
   - DB impact: moderate. Risk: MEDIUM–HIGH complexity.

---

## Phase 5 — Role-specific dashboards

1. Specialize `/operations` (or role home routes) per EC / CM / Logistics / Shelter / VC / Partner / SysAdmin.  
2. Optional post-login redirect by primary role.  
   - Reuse: StatCard, DataTable, operationsQueries.  
   - Risk: LOW–MEDIUM.

---

## Phase 6 — Resource, shelter, volunteer operations

1. Logistics write UIs (stock receipt/issue, reservations, dispatches).  
2. Shelter occupant UX beyond group allocation (if required).  
3. Volunteer attendance / richer eligibility.  
   - Reuse: Resources controllers; Ops services.  
   - Risk: MEDIUM.

---

## Phase 7 — Partner management and notifications

1. Partner application workflow; donations if required.  
2. In-app notification inbox driven by outbox events; keep Intelligence email as channel.  
3. SysAdmin audit viewer (JWT).  
   - Risk: MEDIUM.

---

## Phase 8 — UI/UX and responsive polish

1. Consistency pass on forms/tables after live data lands.  
2. Empty/error states for every live query.  
3. Accessibility follow-up (focus, contrast, drawer).  
   - Risk: LOW.

---

## Phase 9 — Integration and quality testing

1. Cross-service authz matrix tests (Citizen IDOR, Shelter scope, CM scopes).  
2. Guest tracking security tests.  
3. Gateway E2E against compose.  
4. Expand Vitest for role nav; keep Assistance contract tests.  
   - Risk: LOW; do not skip.

---

## Suggested order (executive)

P0 security (Phase 1) → Guest + public registration (Phase 2) → Live Assistance + CM (Phase 3) → Coordination (Phase 4) → Dashboards/ops depth (5–6) → Partners/notifications (7) → UX/tests (8–9).
