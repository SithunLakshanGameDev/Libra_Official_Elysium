import { Button } from '@mui/material';
import { Link as RouterLink, Navigate, Outlet, useLocation } from 'react-router-dom';

import { AccessDenied } from '../auth/PermissionGuard';
import type { AppPermission, AppRole } from '../auth/auth.types';
import { loginPathFor } from '../auth/returnTo';
import { useAuth } from '../auth/useAuth';
import { LoadingState } from '../components/feedback/LoadingState';
import { ResultState } from '../components/feedback/ResultState';

interface ProtectedRouteProps {
  /** Broad workspace membership: any one of these roles is enough. */
  roles?: AppRole[];
  /** Every one of these permissions is needed. */
  permissions?: AppPermission[];
}

/**
 * Layout route for everything behind sign-in. Public routes are never wrapped.
 *
 *  initializing  -> loading
 *  anonymous     -> sign in, remembering where the person was going
 *  expired       -> session-expired message with a sign-in action
 *  error         -> recoverable error with a retry
 *  authenticated -> the page, unless a required role or permission is missing
 */
export function ProtectedRoute({ roles, permissions }: ProtectedRouteProps) {
  const auth = useAuth();
  const location = useLocation();

  const here = `${location.pathname}${location.search}${location.hash}`;

  switch (auth.status) {
    case 'initializing':
      return <LoadingState message="Checking your session..." />;

    case 'anonymous':
      return <Navigate to={loginPathFor(here)} replace />;

    case 'expired':
      return (
        <ResultState
          kind="unauthorized"
          headingLevel="h1"
          title="Your session has ended"
          message="For your safety you were signed out. Sign in again to carry on where you left off."
          actions={
            <Button
              component={RouterLink}
              to={loginPathFor(here, 'expired')}
              variant="contained"
            >
              Sign in
            </Button>
          }
        />
      );

    case 'error':
      return (
        <ResultState
          kind="error"
          headingLevel="h1"
          title="We could not check your session"
          message="This is usually a connection problem. Please try again."
          actions={
            <Button
              type="button"
              variant="contained"
              onClick={() => void auth.refreshSession()}
            >
              Try again
            </Button>
          }
        />
      );

    default: {
      // authenticating / authenticated / refreshing: signed in, or about to be.
      if (!auth.isAuthenticated) {
        return <LoadingState message="Signing you in..." />;
      }

      const hasRole = !roles || roles.some((role) => auth.hasRole(role));
      const hasPermissions =
        !permissions || auth.hasEveryPermission(permissions);

      return hasRole && hasPermissions ? <Outlet /> : <AccessDenied />;
    }
  }
}
