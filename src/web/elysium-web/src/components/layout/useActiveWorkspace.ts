import { useEffect, useMemo, useState } from 'react';

import { useLocation } from 'react-router-dom';

import type { WorkspaceKey } from '../../auth/auth.types';
import { useAuth } from '../../auth/useAuth';
import {
  resolveWorkspace,
  workspaceForPath,
  workspacesForUser,
} from '../../auth/workspaces';
import { visibleNavigation } from './navigationItems';

/**
 * The workspace whose navigation is on screen.
 *
 * It follows the person: entering /coordination shows coordinator navigation,
 * and shared pages such as /map keep whichever workspace they were in. With no
 * workspace chosen yet it falls back to resolveWorkspace(), which prefers the
 * Identity Service's primary workspace. No re-authentication is involved.
 */
export function useActiveWorkspace() {
  const auth = useAuth();
  const { pathname } = useLocation();

  const fallback = resolveWorkspace(auth.user);
  const [chosen, setChosen] = useState<WorkspaceKey | null>(null);

  const held = useMemo(() => workspacesForUser(auth.user), [auth.user]);

  useEffect(() => {
    const fromPath = workspaceForPath(pathname);

    if (fromPath && held.includes(fromPath)) {
      setChosen(fromPath);
    } else if (!auth.user) {
      setChosen(null);
    }
  }, [pathname, held, auth.user]);

  // Only ever a workspace this person holds a role for.
  const active: WorkspaceKey =
    chosen && held.includes(chosen) ? chosen : fallback;

  const items = useMemo(
    () =>
      visibleNavigation(active, {
        isAuthenticated: auth.isAuthenticated,
        hasEveryPermission: auth.hasEveryPermission,
      }),
    [active, auth.isAuthenticated, auth.hasEveryPermission],
  );

  return { active, held, items };
}
