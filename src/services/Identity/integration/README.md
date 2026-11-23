# Connect the citizen frontend to Identity

Member 1's account control works with the lead's React shell at `7342498` on `feature/lead-006-react-shell-theme-routing-api`. Visitors can use the existing public pages, sign in from the header, open their account to see their organisations, and sign out. The header and dashboard use the display name returned by Identity. Tokens stay in memory for the current tab. Reloading the page requires signing in again.

## Run both apps locally

Start the existing Identity SQL container in Docker Desktop. Use the development database and User Secrets already configured for the Identity service. From the repository root, start the API in PowerShell.

```powershell
dotnet run --project src/services/Identity/Elysium.Identity.Api --launch-profile http
```

In a second PowerShell window at the repository root, prepare a separate copy of the approved shell and start Vite.

```powershell
$web = powershell -NoProfile -ExecutionPolicy Bypass -File .\src\services\Identity\integration\Prepare-IdentityWeb.ps1
Set-Location -LiteralPath $web
npm.cmd ci
npm.cmd run dev
```

Open **http://localhost:5173**. Choose **Sign in**, use an existing demo account, and open the account button to see its roles and organisations. Use **Sign out** to end that session. The original Identity installation and these frontend changes use the same database schema.

## Gateway routes

The React client uses its existing `VITE_GATEWAY_BASE_URL`, which defaults to `/api`. For local Vite development, the Identity routes below are forwarded to `http://localhost:5101`. If the local Identity API uses a different address, set `IDENTITY_DEV_ORIGIN` in the terminal that starts Vite. For a shared deployment, configure the gateway to forward these paths, including the Authorization header.

| Method | Browser path with the default base | Identity service path |
| --- | --- | --- |
| POST | /api/identity/auth/login | /api/v1/auth/login |
| GET | /api/identity/auth/session | /api/v1/auth/session |
| POST | /api/identity/auth/refresh | /api/v1/auth/refresh |
| GET | /api/identity/organisations | /api/v1/organisations |
| POST | /api/identity/auth/logout | /api/v1/auth/logout |

Login returns the token pair. The protected session endpoint returns `userId`, `displayName`, and `roles` for the signed-in account. The client rotates a nearly expired access token before a protected request. Concurrent requests share one refresh operation. The organisation list uses server-side pagination and authorisation.

## Apply to the shared frontend

The new components and tests live in `src/web/elysium-web/src/features/identity/`. On a checkout containing both the lead's React shell and these Member 1 files, the lead can apply the changes to the seven existing shell files from the repository root.

```powershell
git apply --check --ignore-space-change src/services/Identity/integration/identity-shell.patch
git apply --ignore-space-change src/services/Identity/integration/identity-shell.patch
```

If the check reports a conflict after the shell has been updated, review the affected lines against the new shell before applying. The preparation script already applies this patch to its local preview.
