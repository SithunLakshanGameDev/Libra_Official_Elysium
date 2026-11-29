import { useSyncExternalStore } from 'react';

import { identitySession } from '../api/apiClient';
import { resolveAppRole, type AppRole } from '../types/roles';

export function useAccount() {
  const account = useSyncExternalStore(
    identitySession.subscribe,
    identitySession.getSnapshot,
  );

  const primaryRole: AppRole = resolveAppRole(account?.roles);
  const isSignedIn = account !== null;

  return {
    account,
    isSignedIn,
    displayName: account?.displayName ?? null,
    roles: account?.roles ?? [],
    primaryRole,
    userId: account?.userId ?? null,
  };
}
