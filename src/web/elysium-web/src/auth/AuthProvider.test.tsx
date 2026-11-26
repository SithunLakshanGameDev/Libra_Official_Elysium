import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { act, renderHook, waitFor } from '@testing-library/react';
import type { PropsWithChildren } from 'react';
import { describe, expect, it, vi } from 'vitest';

import {
  deferred,
  fakeIdentity,
  citizenUser,
  signedInAs,
  tokenFor,
  unauthorised,
} from '../test/authTestUtils';
import { AuthProvider } from './AuthProvider';
import { authStorage } from './authStorage';
import { registerPrivateStateCleanup } from './privateState';
import { useAuth } from './useAuth';
import type { IdentityService } from '../features/authentication/api/identityService';

function setup(service: IdentityService) {
  const queryClient = new QueryClient();

  const wrapper = ({ children }: PropsWithChildren) => (
    <QueryClientProvider client={queryClient}>
      <AuthProvider service={service}>{children}</AuthProvider>
    </QueryClientProvider>
  );

  return { queryClient, ...renderHook(() => useAuth(), { wrapper }) };
}

describe('AuthProvider', () => {
  it('starts in the initializing state and renders without waiting', async () => {
    const pending = deferred<ReturnType<typeof tokenFor>>();
    const { result } = setup(fakeIdentity({ refresh: vi.fn().mockReturnValue(pending.promise) }));

    expect(result.current.status).toBe('initializing');
    expect(result.current.isAuthenticated).toBe(false);

    await act(async () => pending.resolve(tokenFor(citizenUser)));
    await waitFor(() => expect(result.current.status).toBe('authenticated'));
  });

  it('restores a valid session and keeps the token in memory only', async () => {
    const { result } = setup(signedInAs(citizenUser));

    await waitFor(() => expect(result.current.status).toBe('authenticated'));

    expect(result.current.user?.displayName).toBe('Test Citizen');
    expect(result.current.accessToken).toBe('token-1');
    expect(authStorage.getAccessToken()).toBe('token-1');
    expect(JSON.stringify({ ...window.localStorage })).not.toContain('token-1');
    expect(JSON.stringify({ ...window.sessionStorage })).not.toContain('token-1');
  });

  it('resolves to anonymous when there is no session', async () => {
    const { result } = setup(fakeIdentity());

    await waitFor(() => expect(result.current.status).toBe('anonymous'));

    expect(result.current.user).toBeNull();
    expect(result.current.accessToken).toBeNull();
  });

  it('shows an error, not anonymous, when the session check cannot reach the server', async () => {
    const network = new (await import('../api/apiError')).ApiError({
      status: 0,
      problem: { title: 'offline', status: 0 },
      isNetworkError: true,
    });
    const { result } = setup(fakeIdentity({ refresh: vi.fn().mockRejectedValue(network) }));

    await waitFor(() => expect(result.current.status).toBe('error'));
  });

  it('updates the session on login', async () => {
    const service = fakeIdentity();
    const { result } = setup(service);

    await waitFor(() => expect(result.current.status).toBe('anonymous'));
    await act(async () => result.current.login({ identifier: 'a@b.test', password: 'pw' }));

    expect(service.login).toHaveBeenCalledWith({ identifier: 'a@b.test', password: 'pw' });
    expect(result.current.status).toBe('authenticated');
    expect(result.current.isAuthenticated).toBe(true);
  });

  it('returns to anonymous and rethrows when login fails', async () => {
    const { result } = setup(fakeIdentity({ login: vi.fn().mockRejectedValue(unauthorised()) }));

    await waitFor(() => expect(result.current.status).toBe('anonymous'));

    await act(async () => {
      await expect(result.current.login({ identifier: 'a@b.test', password: 'x' })).rejects.toThrow();
    });

    expect(result.current.status).toBe('anonymous');
  });

  it('clears the session, the token and private data on logout', async () => {
    const cleanup = vi.fn();
    const unregister = registerPrivateStateCleanup(cleanup);
    const { result, queryClient } = setup(signedInAs(citizenUser));

    await waitFor(() => expect(result.current.status).toBe('authenticated'));
    queryClient.setQueryData(['private', 'requests'], [{ id: 1 }]);

    await act(async () => result.current.logout());

    expect(result.current.status).toBe('anonymous');
    expect(result.current.user).toBeNull();
    expect(authStorage.getAccessToken()).toBeNull();
    expect(queryClient.getQueryData(['private', 'requests'])).toBeUndefined();
    expect(cleanup).toHaveBeenCalled();

    unregister();
  });

  it('signs out locally even when the server cannot be reached', async () => {
    const { result } = setup(
      signedInAs(citizenUser, { logout: vi.fn().mockRejectedValue(new Error('offline')) }),
    );

    await waitFor(() => expect(result.current.status).toBe('authenticated'));
    await act(async () => result.current.logout());

    expect(result.current.status).toBe('anonymous');
  });

  it('updates the access token when a refresh succeeds', async () => {
    const refresh = vi
      .fn()
      .mockResolvedValueOnce(tokenFor(citizenUser, 'token-1'))
      .mockResolvedValueOnce(tokenFor(citizenUser, 'token-2'));
    const { result } = setup(fakeIdentity({ refresh }));

    await waitFor(() => expect(result.current.accessToken).toBe('token-1'));

    let renewed = false;
    await act(async () => {
      renewed = await result.current.refreshSession();
    });

    expect(renewed).toBe(true);
    expect(result.current.accessToken).toBe('token-2');
    expect(result.current.status).toBe('authenticated');
  });

  it('ends the session when a refresh is rejected', async () => {
    const refresh = vi
      .fn()
      .mockResolvedValueOnce(tokenFor(citizenUser))
      .mockRejectedValueOnce(unauthorised());
    const { result } = setup(fakeIdentity({ refresh }));

    await waitFor(() => expect(result.current.status).toBe('authenticated'));

    let renewed = true;
    await act(async () => {
      renewed = await result.current.refreshSession();
    });

    expect(renewed).toBe(false);
    expect(result.current.status).toBe('expired');
    expect(result.current.user).toBeNull();
    expect(authStorage.getAccessToken()).toBeNull();
  });

  it('keeps the person signed in when a refresh fails only because of a network fault', async () => {
    const { ApiError } = await import('../api/apiError');
    const refresh = vi
      .fn()
      .mockResolvedValueOnce(tokenFor(citizenUser))
      .mockRejectedValueOnce(
        new ApiError({ status: 0, problem: { title: 'offline', status: 0 }, isNetworkError: true }),
      );
    const { result } = setup(fakeIdentity({ refresh }));

    await waitFor(() => expect(result.current.status).toBe('authenticated'));
    await act(async () => {
      await result.current.refreshSession();
    });

    expect(result.current.status).toBe('authenticated');
    expect(result.current.user).not.toBeNull();
  });

  it('shares one request between parallel refresh calls', async () => {
    const gate = deferred<ReturnType<typeof tokenFor>>();
    const refresh = vi
      .fn()
      .mockResolvedValueOnce(tokenFor(citizenUser))
      .mockReturnValue(gate.promise);
    const { result } = setup(fakeIdentity({ refresh }));

    await waitFor(() => expect(result.current.status).toBe('authenticated'));
    refresh.mockClear();

    let outcomes: boolean[] = [];
    await act(async () => {
      const calls = [
        result.current.refreshSession(),
        result.current.refreshSession(),
        result.current.refreshSession(),
      ];
      gate.resolve(tokenFor(citizenUser, 'token-shared'));
      outcomes = await Promise.all(calls);
    });

    expect(refresh).toHaveBeenCalledTimes(1);
    expect(outcomes).toEqual([true, true, true]);
    expect(result.current.accessToken).toBe('token-shared');
  });

  it('answers role and permission questions from the session', async () => {
    const { result } = setup(
      signedInAs({ ...citizenUser, roles: ['Citizen', 'Coordinator'], permissions: ['assistance.requests.create', 'assistance.requests.review'] }),
    );

    await waitFor(() => expect(result.current.isAuthenticated).toBe(true));

    expect(result.current.hasRole('Coordinator')).toBe(true);
    expect(result.current.hasRole('Administrator')).toBe(false);
    expect(result.current.hasPermission('assistance.requests.review')).toBe(true);
    expect(result.current.hasPermission('audit.read')).toBe(false);
    expect(result.current.hasAnyPermission(['audit.read', 'assistance.requests.create'])).toBe(true);
    expect(result.current.hasEveryPermission(['audit.read', 'assistance.requests.create'])).toBe(false);
  });
});
