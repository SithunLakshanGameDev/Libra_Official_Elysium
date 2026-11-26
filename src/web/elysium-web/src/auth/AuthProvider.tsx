import {
  useCallback,
  useEffect,
  useMemo,
  useReducer,
  useRef,
} from 'react';
import type { PropsWithChildren } from 'react';

import { useQueryClient } from '@tanstack/react-query';

import { ApiError } from '../api/apiError';
import { identityService } from '../features/authentication/api/identityService';
import type { IdentityService } from '../features/authentication/api/identityService';
import type { LoginRequest } from '../features/authentication/api/identityContracts';
import { AuthContext } from './AuthContext';
import { IdentityServiceContext } from './IdentityServiceContext';
import type { AuthContextValue } from './AuthContext';
import type {
  AppPermission,
  AppRole,
  AuthSession,
  SessionUser,
} from './auth.types';
import { authStorage } from './authStorage';
import { clearRegisteredPrivateState } from './privateState';
import {
  configureSessionRefresh,
  refreshSessionOnce,
} from './sessionRefresh';
import type { RefreshOutcome } from './sessionRefresh';

type Action =
  | { type: 'authenticating' }
  | { type: 'refreshing' }
  | { type: 'refreshInterrupted' }
  | { type: 'authenticated'; user: SessionUser; accessToken: string }
  | { type: 'anonymous' }
  | { type: 'expired' }
  | { type: 'error' };

const initialSession: AuthSession = {
  status: 'initializing',
  user: null,
  accessToken: null,
};

function reducer(state: AuthSession, action: Action): AuthSession {
  switch (action.type) {
    case 'authenticating':
      return { ...state, status: 'authenticating' };
    case 'refreshing':
      // Keep the user on screen while the token is being renewed.
      return { ...state, status: 'refreshing' };
    case 'refreshInterrupted':
      // The renewal could not run (network or server fault). The session itself
      // was not rejected, so the person stays signed in.
      return { ...state, status: 'authenticated' };
    case 'authenticated':
      return {
        status: 'authenticated',
        user: action.user,
        accessToken: action.accessToken,
      };
    case 'anonymous':
      return { status: 'anonymous', user: null, accessToken: null };
    case 'expired':
      return { status: 'expired', user: null, accessToken: null };
    case 'error':
      return { status: 'error', user: null, accessToken: null };
  }
}

/** A network failure or a server fault says nothing about whether the session is valid. */
function isTransientFailure(error: unknown): boolean {
  return (
    error instanceof ApiError && (error.isNetworkError || error.status >= 500)
  );
}

interface AuthProviderProps extends PropsWithChildren {
  /** Replaced in tests. Normally the mock or HTTP adapter chosen by configuration. */
  service?: IdentityService;
}

/**
 * Owns sign-in state only. It does not wait for session restoration before
 * rendering, so public pages such as Home are never blocked.
 */
export function AuthProvider({
  children,
  service = identityService,
}: AuthProviderProps) {
  const queryClient = useQueryClient();
  const [session, dispatch] = useReducer(reducer, initialSession);

  // The refresh callbacks run outside React, so they read the latest status here.
  const statusRef = useRef(session.status);
  statusRef.current = session.status;

  const clearPrivateState = useCallback(() => {
    authStorage.clear();
    // Everything cached so far belongs to the person who is leaving.
    queryClient.clear();
    clearRegisteredPrivateState();
  }, [queryClient]);

  const applyOutcome = useCallback((outcome: RefreshOutcome) => {
    authStorage.setAccessToken(outcome.accessToken);
    dispatch({
      type: 'authenticated',
      user: outcome.user,
      accessToken: outcome.accessToken,
    });
  }, []);

  useEffect(() => {
    configureSessionRefresh({
      refresh: () => service.refresh(),
      onRefreshed: applyOutcome,
      onFailed: (error) => {
        const current = statusRef.current;
        const wasSignedIn =
          current === 'authenticated' || current === 'refreshing';

        if (wasSignedIn && isTransientFailure(error)) {
          // A blip must not sign anyone out. Go back to normal; the next 401 tries again.
          dispatch({ type: 'refreshInterrupted' });
          return;
        }

        clearPrivateState();

        if (wasSignedIn) {
          dispatch({ type: 'expired' });
        } else if (isTransientFailure(error)) {
          dispatch({ type: 'error' });
        } else {
          // Nobody was signed in: this is the ordinary "no session" answer.
          dispatch({ type: 'anonymous' });
        }
      },
    });

    return () => configureSessionRefresh(null);
  }, [service, applyOutcome, clearPrivateState]);

  // Restore the session once at startup. StrictMode runs effects twice in
  // development, and the shared promise makes that a single request.
  useEffect(() => {
    void refreshSessionOnce();
  }, []);

  const login = useCallback(
    async (request: LoginRequest) => {
      dispatch({ type: 'authenticating' });

      try {
        const result = await service.login(request);

        applyOutcome(result);
      } catch (error) {
        dispatch({ type: 'anonymous' });

        throw error;
      }
    },
    [service, applyOutcome],
  );

  const logout = useCallback(async () => {
    try {
      await service.logout();
    } catch {
      // Signing out locally must always succeed, even if the server is unreachable.
    } finally {
      clearPrivateState();
      dispatch({ type: 'anonymous' });
    }
  }, [service, clearPrivateState]);

  const refreshSession = useCallback(async () => {
    if (statusRef.current === 'authenticated') {
      dispatch({ type: 'refreshing' });
    }

    return refreshSessionOnce();
  }, []);

  const value = useMemo<AuthContextValue>(() => {
    const user = session.user;

    const hasPermission = (permission: AppPermission) =>
      Boolean(user?.permissions.includes(permission));

    return {
      status: session.status,
      user,
      accessToken: session.accessToken,
      isAuthenticated:
        user !== null &&
        (session.status === 'authenticated' ||
          session.status === 'refreshing'),
      login,
      logout,
      refreshSession,
      hasRole: (role: AppRole) => Boolean(user?.roles.includes(role)),
      hasPermission,
      hasEveryPermission: (list) => list.every(hasPermission),
      hasAnyPermission: (list) => list.some(hasPermission),
    };
  }, [session, login, logout, refreshSession]);

  return (
    <IdentityServiceContext.Provider value={service}>
      <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
    </IdentityServiceContext.Provider>
  );
}
