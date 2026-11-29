import type { PropsWithChildren } from 'react';

import { Navigate, useLocation } from 'react-router-dom';

import { useAccount } from '../hooks/useAccount';
import { hasAnyRole, type AppRole } from '../types/roles';
import { ForbiddenPage } from './pages/ForbiddenPage';
import { routePaths } from './routePaths';

interface RequireRoleProps extends PropsWithChildren {
  roles: readonly AppRole[];
  /** When true, any signed-in user may pass (e.g. volunteering). */
  anyAuthenticated?: boolean;
}

export function RequireRole({
  roles,
  anyAuthenticated = false,
  children,
}: RequireRoleProps) {
  const { isSignedIn, roles: accountRoles } = useAccount();
  const location = useLocation();

  if (!isSignedIn) {
    const returnTo = `${location.pathname}${location.search}`;
    return (
      <Navigate
        to={`${routePaths.signIn}?returnTo=${encodeURIComponent(returnTo)}`}
        replace
      />
    );
  }

  if (anyAuthenticated || hasAnyRole(accountRoles, roles)) {
    return children;
  }

  return <ForbiddenPage />;
}
