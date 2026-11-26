# Identity contract notes (LEAD-007)

The Identity Service owns the final contract. Everything below is what the
frontend **assumed** so it could be built and tested against a mock. Nothing here
is a decision. Each row needs an answer before backend connectivity.

## How the frontend uses identity today

- `sub` = user id, `role` = broad workspace membership, `permission` = one operation.
- Access token: in memory only (`auth/authStorage.ts`). Never in storage, URLs or logs.
- Refresh token: expected in a Secure HttpOnly cookie. The frontend never reads it.
- The Gateway is the only host the API client talks to.
- Dynamic crisis, district and request assignments are NOT in the session. The
  Assistance Service decides those on each call.

## Endpoints (paths are placeholders in `api/apiEndpoints.ts`)

| Need | Assumed | Status |
|---|---|---|
| Login | `POST /identity/auth/login` body `{ identifier, password }` | **Unconfirmed** |
| Session | `GET /identity/auth/session` | **Unconfirmed** |
| Refresh | `POST /identity/auth/refresh` (cookie, empty body) | **Unconfirmed** |
| Logout | `POST /identity/auth/logout` | **Unconfirmed** |
| Signup | `POST /identity/auth/signup` body `{ displayName, email, password, acceptedTerms }` | **Not in the original endpoint list. Invented path.** |
| Password reset request | `POST /identity/auth/password-reset/request` body `{ email }` | **Not in the original endpoint list. Invented path.** |
| Password reset completion | none | **Open.** `/reset-password` is reserved and builds nothing. |
| Email verification | none | **Open.** Signup shows "check your email" when `requiresEmailVerification` is true. |
| Staff invitation | none | **Open.** Public signup can only create a citizen. |

## Data shapes

| Question | Assumed | Needs answer |
|---|---|---|
| Access-token DTO | `{ accessToken, expiresAt, user }` for login and refresh | Exact field names, and whether `user` is included or comes from `/session` |
| Token expiry | ISO 8601 `expiresAt`; the frontend renews reactively on 401, not on a timer | Lifetime; whether proactive renewal is wanted |
| Refresh cookie | name not needed by the frontend | Cookie name, `SameSite`, `Secure`, `Path`, domain; whether `withCredentials` is right for the Gateway |
| Refresh rotation | one refresh at a time, shared promise, never retried on failure | Does each refresh rotate the cookie? Is a replayed refresh rejected? |
| Role strings | `Citizen`, `Coordinator`, `ResourceManager`, `OperationsOfficer`, `IntelligenceAnalyst`, `Administrator` | Exact casing and spelling. Unknown roles are dropped. |
| Permission strings | the list in `auth/permissions.ts` (`assistance.requests.review`, `audit.read`, ...) | The real names. Unknown permissions are dropped. |
| Multiple roles | `roles` is an array; order is meaningful | Is order guaranteed? |
| Primary workspace | optional `primaryWorkspace`: `citizen`, `coordination`, `resources`, `operations`, `intelligence`, `administration` | Does the service send it? Same strings? |
| Fallback | no primary workspace -> the FIRST role in the order received. Never the most powerful. | Confirm this is acceptable |
| `sub` | a GUID string | Confirm |

## Failure responses

| Case | Frontend behaviour | Needs |
|---|---|---|
| 401 on login | one neutral message ("email address or password is not correct") | Confirm login failure is 401 and never distinguishes unknown email from wrong password |
| 401 on a protected call | one renewal, one retry (GET/HEAD/OPTIONS only), then session ends | Which mutations are idempotent and safe to replay (`idempotent: true` per call) |
| 403 | Access Denied; never retried | Confirm |
| Locked / disabled account | shows `detail` from the response if present, else a safe default, plus a support link | Status code (assumed 423 or 403) and a safe `detail` string |
| 429 | "too many attempts, wait" | Should `Retry-After` be sent so the frontend can show a time? Not read today. |
| 409 on signup | neutral "could not create an account with those details" | Confirm it must not reveal that the address exists |
| 422 | server `errors` map onto form fields (first letter lower-cased) | Field names |
| RFC 7807 extension fields | `errors` only | Any others (e.g. `retryAfterSeconds`, `traceId`) |
| Correlation header | read from `x-correlation-id` | Confirm name |

## Mock mode

`VITE_ENABLE_MOCKS=true` loads `mockIdentityService` (a separate chunk). It has
sample accounts for every role, listed on the sign-in page, and is never loaded
when mocks are off. Its "refresh cookie" is a user id in `sessionStorage` to
survive a reload; it is not a token and exists only in the mock.

## Packages this work uses

`react-hook-form`, `@hookform/resolvers` (runtime) and `@testing-library/user-event` (tests).
