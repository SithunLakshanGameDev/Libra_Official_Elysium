import type { ReactNode } from 'react';

import { Button } from '@mui/material';
import { Link as RouterLink } from 'react-router-dom';

import { ResultState } from '../components/feedback/ResultState';
import type { AppPermission } from './auth.types';
import { useAuth } from './useAuth';

interface PermissionGuardProps {
  /** One permission that is required. */
  require?: AppPermission;
  /** Allowed when ANY of these is held. */
  requireAny?: AppPermission[];
  /** Allowed only when EVERY one of these is held. */
  requireAll?: AppPermission[];
  /** Shown instead of the children. Defaults to the Access Denied state. */
  fallback?: ReactNode;
  /**
   * For small, non-consequential pieces of UI (a button, a link): render
   * nothing instead of an Access Denied message.
   */
  hideWhenDenied?: boolean;
  children: ReactNode;
}

/**
 * Decides what the interface SHOWS. It is not security: the backend must still
 * authorise every operation, whatever this component renders.
 */
export function PermissionGuard({
  require,
  requireAny,
  requireAll,
  fallback,
  hideWhenDenied = false,
  children,
}: PermissionGuardProps) {
  const { hasPermission, hasAnyPermission, hasEveryPermission } = useAuth();

  const allowed =
    (require === undefined || hasPermission(require)) &&
    (requireAny === undefined || hasAnyPermission(requireAny)) &&
    (requireAll === undefined || hasEveryPermission(requireAll));

  if (allowed) {
    return <>{children}</>;
  }

  if (fallback !== undefined) {
    return <>{fallback}</>;
  }

  if (hideWhenDenied) {
    return null;
  }

  return <AccessDenied />;
}

/** Shared recovery for any place access is refused. */
export function AccessDenied() {
  return (
    <ResultState
      kind="forbidden"
      headingLevel="h1"
      actions={
        <Button component={RouterLink} to="/dashboard" variant="contained">
          Back to Home
        </Button>
      }
    />
  );
}
