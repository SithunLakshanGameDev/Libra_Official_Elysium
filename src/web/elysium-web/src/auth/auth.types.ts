import type { AppRole } from '../types/roles';
import type { AppPermission } from './permissions';

export type { AppRole, AppPermission };

/** Which role workspace a person is working in. Decorative accents never decide access. */
export type WorkspaceKey =
  | 'citizen'
  | 'coordination'
  | 'resources'
  | 'operations'
  | 'intelligence'
  | 'administration';

export type AuthStatus =
  | 'initializing'
  | 'anonymous'
  | 'authenticating'
  | 'authenticated'
  | 'refreshing'
  | 'expired'
  | 'error';

/**
 * Identity facts only. Crisis, district and request assignments are dynamic and
 * owned by the Assistance Service, so they are never copied into the session.
 */
export interface SessionUser {
  /** Authoritative GUID user identity (the token `sub` claim). */
  sub: string;
  displayName: string;
  email?: string;
  roles: AppRole[];
  permissions: AppPermission[];
  /** Chosen by the Identity Service when a person holds several roles. */
  primaryWorkspace?: WorkspaceKey;
}

export interface AuthSession {
  status: AuthStatus;
  user: SessionUser | null;
  /** Held in memory only. Never written to any storage. */
  accessToken: string | null;
}
