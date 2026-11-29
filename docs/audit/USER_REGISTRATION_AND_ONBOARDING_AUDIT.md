# USER_REGISTRATION_AND_ONBOARDING_AUDIT

**Read-only.** Evidence: Identity controllers/seeder; Operations volunteer register; frontend SignIn dialog (no signup).

---

## 1. Existing signup / login

| Flow | Exists? | Evidence |
|---|---|---|
| Login (email/password) | Yes | Identity `AuthenticationController` + SPA `SignInDialogContext` |
| Refresh / logout | Yes | Identity auth endpoints + `IdentitySession` |
| Public registration API | **No** | Identity audit: no signup endpoints |
| SPA “Create account” | **No** | Sign-in dialog only |
| Demo accounts | Dev-only seeder | `{role}@example.test` from `IdentityRoles.All`; password from `DemoAccounts:Password` config (not documented here) |
| Admin role/status change | Yes | `PATCH /api/v1/users/{id}/roles|status` — SystemAdministrator |
| User directory list | **No** | Role/status need known userId |
| Email verification | **No** | Not found |
| Invitation workflow | **No** | Not found |
| 2FA | Flagged as blocking login if enabled | No MFA enrollment UI |

---

## 2. Expected public registration policy vs actual

| Role | Expected public registration | Actual |
|---|---|---|
| Citizen | Allowed | **Not allowed** (no public signup) |
| Emergency Coordinator | Not allowed | Not allowed (OK) |
| Case Manager | Not allowed | Not allowed (OK) |
| Logistics Manager | Not allowed | Not allowed (OK) |
| Shelter Administrator | Not allowed | Not allowed (OK) |
| Volunteer Coordinator | Not allowed | Not allowed (OK) |
| Partner Officer | Application-based | **Not implemented** (org create = SysAdmin) |
| System Administrator | Not allowed | Not allowed (OK) |

**Client cannot choose platform role on signup** — there is no signup. Role assignment is admin-only with whitelist `IdentityRoles.All` (positive).

---

## 3. Proposed onboarding workflows — support assessment

### A. Citizen public registration + verification

**Status:** NOT IMPLEMENTED.  
Requires new Identity registration endpoint(s), email verification (if required), default role `Citizen` forced server-side, SPA registration UI.

### B. Volunteer application → Volunteer Coordinator approval

**Status:** PARTIAL / BROKEN relative to Identity.

- Operations supports volunteer profile + Pending → Verify/Reject.
- Registration requires JWT role **`Volunteer`**, which Identity does **not** issue.
- Frontend treats any signed-in user as eligible to register → API Forbidden for Citizens.
- Coordinator verify/reject UI exists (`VolunteersPage`).

### C. Partner organization application → Partner Officer approval

**Status:** NOT IMPLEMENTED.

- Organisations created by SystemAdministrator.
- Membership manage = org Administrator or platform admin.
- No partnership application entity or Partner Officer approval queue.

### D. Operational staff invited by administrator

**Status:** PARTIAL.

- Role/status APIs exist for SysAdmin.
- No invite email, no user create API, no directory UI — accounts must be provisioned out-of-band or via demo seeder in Development.

---

## 4. Role assignment security

| Control | Assessment |
|---|---|
| Role names constrained to `IdentityRoles.All` | Verified |
| Cannot remove own SystemAdministrator | Verified |
| Stamp rotation on role/status change | Verified |
| Frontend cannot grant roles | Verified (no register UI; admin APIs JWT+role) |

---

## 5. Gaps (priority)

1. **HIGH** — Citizen public registration missing.  
2. **HIGH** — Volunteer Identity/Operations role mismatch (`Volunteer` claim).  
3. **MEDIUM** — Partner application workflow missing.  
4. **MEDIUM** — Staff invite/provisioning UX missing.  
5. **LOW** — Email verification / activation not present.
