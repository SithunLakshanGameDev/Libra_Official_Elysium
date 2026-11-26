import { createContext, useContext } from 'react';

import { identityService } from '../features/authentication/api/identityService';
import type { IdentityService } from '../features/authentication/api/identityService';

/**
 * The identity service in use. The AuthProvider supplies it, so sign-in, sign-up
 * and password recovery all talk to the same adapter (and tests can swap it).
 */
export const IdentityServiceContext = createContext<IdentityService>(identityService);

export function useIdentityService(): IdentityService {
  return useContext(IdentityServiceContext);
}
