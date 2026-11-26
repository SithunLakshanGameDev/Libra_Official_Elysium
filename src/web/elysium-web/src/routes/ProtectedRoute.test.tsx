import { fireEvent, screen, waitFor } from '@testing-library/react';
import { useLocation } from 'react-router-dom';
import { describe, expect, it, vi } from 'vitest';

import { useAuth } from '../auth/useAuth';
import {
  citizenUser,
  deferred,
  fakeIdentity,
  renderRoutes,
  signedInAs,
  tokenFor,
  unauthorised,
} from '../test/authTestUtils';
import { ProtectedRoute } from './ProtectedRoute';
import type { RouteObject } from 'react-router-dom';

function Private() {
  const { refreshSession } = useAuth();

  return (
    <div>
      <h1>Private page</h1>
      <button type="button" onClick={() => void refreshSession()}>
        Renew
      </button>
    </div>
  );
}

function LoginProbe() {
  const location = useLocation();

  return (
    <div>
      <h1>Sign in page</h1>
      <p data-testid="search">{location.search}</p>
    </div>
  );
}

function routes(roles?: React.ComponentProps<typeof ProtectedRoute>['roles']): RouteObject[] {
  return [
    { path: '/login', element: <LoginProbe /> },
    {
      element: <ProtectedRoute roles={roles} />,
      children: [{ path: '/private', element: <Private /> }],
    },
  ];
}

describe('ProtectedRoute', () => {
  it('shows a loading state while the session is being checked', async () => {
    const pending = deferred<ReturnType<typeof tokenFor>>();
    renderRoutes(routes(), '/private', fakeIdentity({ refresh: vi.fn().mockReturnValue(pending.promise) }));

    expect(screen.getByText(/checking your session/i)).toBeInTheDocument();
    expect(screen.queryByRole('heading', { name: 'Private page' })).not.toBeInTheDocument();

    pending.resolve(tokenFor(citizenUser));
    expect(await screen.findByRole('heading', { name: 'Private page' })).toBeInTheDocument();
  });

  it('renders the page for an authenticated person', async () => {
    renderRoutes(routes(), '/private', signedInAs(citizenUser));

    expect(await screen.findByRole('heading', { name: 'Private page' })).toBeInTheDocument();
  });

  it('sends an anonymous visitor to sign in and remembers where they were going', async () => {
    const router = renderRoutes(routes(), '/private?tab=2', fakeIdentity());

    expect(await screen.findByRole('heading', { name: 'Sign in page' })).toBeInTheDocument();
    expect(router.state.location.pathname).toBe('/login');
    expect(new URLSearchParams(screen.getByTestId('search').textContent ?? '').get('returnTo')).toBe(
      '/private?tab=2',
    );
  });

  it('shows a session-ended message with a sign-in action once a session expires', async () => {
    const refresh = vi
      .fn()
      .mockResolvedValueOnce(tokenFor(citizenUser))
      .mockRejectedValueOnce(unauthorised());
    renderRoutes(routes(), '/private', fakeIdentity({ refresh }));

    fireEvent.click(await screen.findByRole('button', { name: 'Renew' }));

    expect(await screen.findByText(/your session has ended/i)).toBeInTheDocument();

    const signIn = screen.getByRole('link', { name: 'Sign in' });
    expect(signIn.getAttribute('href')).toContain('/login?returnTo=%2Fprivate');
    expect(signIn.getAttribute('href')).toContain('reason=expired');
  });

  it('offers a retry when the session cannot be checked', async () => {
    const { ApiError } = await import('../api/apiError');
    const refresh = vi
      .fn()
      .mockRejectedValueOnce(new ApiError({ status: 0, problem: { title: 'offline', status: 0 }, isNetworkError: true }))
      .mockResolvedValue(tokenFor(citizenUser));
    renderRoutes(routes(), '/private', fakeIdentity({ refresh }));

    expect(await screen.findByText(/could not check your session/i)).toBeInTheDocument();

    fireEvent.click(screen.getByRole('button', { name: 'Try again' }));

    await waitFor(() => expect(screen.getByRole('heading', { name: 'Private page' })).toBeInTheDocument());
  });

  it('shows Access Denied, without leaving the page, when a required role is missing', async () => {
    const router = renderRoutes(routes(['Administrator']), '/private', signedInAs(citizenUser));

    expect(await screen.findByRole('alert')).toHaveTextContent(/access denied/i);
    expect(router.state.location.pathname).toBe('/private');
    expect(screen.queryByRole('heading', { name: 'Private page' })).not.toBeInTheDocument();
  });
});
