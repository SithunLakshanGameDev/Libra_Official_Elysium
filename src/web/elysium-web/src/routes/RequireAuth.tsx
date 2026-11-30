import type { PropsWithChildren } from 'react';

import { Navigate, useLocation } from 'react-router-dom';

import { useAccount } from '../hooks/useAccount';
import { routePaths } from './routePaths';

/**
 * Simple auth guard that redirects guests to the sign-in page.
 * Pass the current path as returnTo so they can return after signing in.
 */
export function RequireAuth({ children }: PropsWithChildren) {
  const { isSignedIn } = useAccount();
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

  return children;
}
