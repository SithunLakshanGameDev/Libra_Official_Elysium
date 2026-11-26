import { render } from '@testing-library/react';
import type { ReactNode } from 'react';
import { createMemoryRouter, RouterProvider } from 'react-router-dom';
import type { RouteObject } from 'react-router-dom';
import { vi } from 'vitest';

import { ApiError } from '../api/apiError';
import { AppProviders } from '../app/AppProviders';
import { permissions as p } from '../auth/permissions';
import type { SessionUser } from '../auth/auth.types';
import type { IdentityService } from '../features/authentication/api/identityService';
import { appRoutes } from '../routes/AppRouter';

export const citizenUser: SessionUser = {
  sub: '11111111-1111-4111-8111-111111111111',
  displayName: 'Test Citizen',
  email: 'citizen@example.test',
  roles: ['Citizen'],
  permissions: [p.assistanceCreate, p.assistanceReadOwn],
};

export function tokenFor(user: SessionUser, token = 'token-1') {
  return {
    accessToken: token,
    expiresAt: new Date(Date.now() + 900_000).toISOString(),
    user,
  };
}

export function unauthorised() {
  return new ApiError({ status: 401, problem: { title: 'No session', status: 401 } });
}

/** An identity service double. Anything not overridden is a harmless mock. */
export function fakeIdentity(overrides: Partial<IdentityService> = {}): IdentityService {
  return {
    login: vi.fn().mockResolvedValue(tokenFor(citizenUser)),
    signup: vi.fn().mockResolvedValue({ userId: 'new', requiresEmailVerification: true }),
    getSession: vi.fn().mockResolvedValue(citizenUser),
    refresh: vi.fn().mockRejectedValue(unauthorised()),
    logout: vi.fn().mockResolvedValue(undefined),
    requestPasswordReset: vi.fn().mockResolvedValue(undefined),
    ...overrides,
  };
}

/** A fake that restores a session on startup as the given user. */
export function signedInAs(user: SessionUser, overrides: Partial<IdentityService> = {}) {
  return fakeIdentity({ refresh: vi.fn().mockResolvedValue(tokenFor(user)), ...overrides });
}

export function deferred<T>() {
  let resolve!: (value: T) => void;
  let reject!: (reason: unknown) => void;
  const promise = new Promise<T>((res, rej) => {
    resolve = res;
    reject = rej;
  });

  return { promise, resolve, reject };
}

/** Mounts the real application routes. */
export function renderApp(path: string, identityService?: IdentityService) {
  const router = createMemoryRouter(appRoutes, { initialEntries: [path] });

  render(
    <AppProviders identityService={identityService}>
      <RouterProvider router={router} />
    </AppProviders>,
  );

  return router;
}

/** Mounts a few custom routes inside the real providers. */
export function renderRoutes(
  routes: RouteObject[],
  path: string,
  identityService?: IdentityService,
) {
  const router = createMemoryRouter(routes, { initialEntries: [path] });

  render(
    <AppProviders identityService={identityService}>
      <RouterProvider router={router} />
    </AppProviders>,
  );

  return router;
}

export function Probe({ children }: { children: ReactNode }) {
  return <div>{children}</div>;
}
