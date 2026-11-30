# GUEST_EMERGENCY_REQUEST_AUDIT

**Read-only.** Critical requirement: visitors must request assistance without creating an account first.

---

## Verdict

**Guest emergency requests are NOT IMPLEMENTED** end-to-end.

The SPA allows starting a request without sign-in, but **submission requires authentication** and persists only to a **browser local store**. The Assistance backend **requires a non-empty `RequesterUserId`** and authenticated submitter; production JWT is not configured.

---

## Capability checklist

| Capability | Status | Evidence |
|---|---|---|
| Guest request submission | No | `RequestSupportPage` opens sign-in if `!isSignedIn` on submit |
| Anonymous / limited-info record | No | Domain rejects empty requester Guid |
| Guest contact fields | Partial (form UI) | Details step collects phone; not stored as guest entity |
| Location / categories / people / urgency | Partial (UI) | Local form; categories multi-select in UI; Assistance API uses single `RequestType` |
| Reference generation | Local only | `createRequestId()` in `requestsStore.ts` — not Assistance `ReferenceNumber` |
| Guest tracking without account | No | My Requests requires auth; local store is device-scoped |
| Case Manager queue | No SPA; Assistance queue needs JWT/permissions | Backend lifecycle exists separately |
| Guest notifications | No | |
| Guest → citizen account linking | No | |
| Fake user account workaround | Must not be used | Not present (good) |

---

## Expected vs actual workflow

```
Expected: Public → Guest or Sign-in → Form → Submit → Reference → Guest record → Case queue → …
Actual:   Public → Form (draft in sessionStorage) → Sign-in required → Local store demo → (Assistance API unused by SPA)
```

Draft persistence (`elysium.requestDraft`) **does** survive navigation/sign-in for signed-in citizens — useful once live submit exists, but **does not** satisfy guest completion without account.

---

## Database support for guest requests

| Question | Finding |
|---|---|
| Can AssistanceRequest omit authenticated user? | **No** — `RequesterUserId` required |
| Alternate ownership (phone hash, tracking token)? | **Not found** |
| Secure tracking without predictable ID alone? | N/A — guest path absent; local IDs like `REQ-2026-####` are demo-only |

**GUEST-01 (CRITICAL product gap):** Schema and API cannot accept a true guest request without model/auth changes.

**GUEST-02 (HIGH security note for future):** When guest tracking is added, reference + secret token (or authenticated link) must be required; sequential public references alone are insufficient for confidential detail access.

---

## Case management integration

Assistance lifecycle (assign coordinator, transitions, history) can process **authenticated** requests once JWT/permissions are wired. Guest records would need explicit design (nullable requester + contact verification + link-on-register) before Case Managers can treat them as first-class cases.

---

## Recommendations (do not implement in this audit)

1. Extend Assistance domain for guest intake **or** introduce a dedicated guest intake aggregate that later links to `Citizen`.
2. Allow public submit with rate limiting and abuse controls (no Identity account required).
3. Return opaque tracking credential; Case Manager queue consumes guest + citizen requests uniformly.
4. Keep SPA draft persistence; after guest submit, show reference + tracking instructions without forcing registration (registration optional for “claim request”).
