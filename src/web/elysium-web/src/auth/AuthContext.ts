import { createContext } from 'react';

import type {
  AppPermission,
  AppRole,
  AuthStatus,
  SessionUser,
} from './auth.types';
import type { LoginRequest } from '../features/authentication/api/identityContracts';

export interface AuthContextValue {
  status: AuthStatus;
  user: SessionUser | null;
  /** In-memory only. Exposed for the API client's benefit, never for display or logging. */
  accessToken: string | null;
  isAuthenticated: boolean;
  login: (request: LoginRequest) => Promise<void>;
  logout: () => Promise<void>;
  /** One controlled renewal attempt. Resolves false when the session cannot be renewed. */
  refreshSession: () => Promise<boolean>;
  hasRole: (role: AppRole) => boolean;
  hasPermission: (permission: AppPermission) => boolean;
  hasEveryPermission: (permissions: AppPermission[]) => boolean;
  hasAnyPermission: (permissions: AppPermission[]) => boolean;
}

export const AuthContext = createContext<AuthContextValue | null>(null);
