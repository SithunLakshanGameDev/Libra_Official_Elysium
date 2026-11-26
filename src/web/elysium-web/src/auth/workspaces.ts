import type { AppRole, SessionUser, WorkspaceKey } from './auth.types';

export interface WorkspaceDefinition {
  key: WorkspaceKey;
  role: AppRole;
  label: string;
  /** Home route of the workspace. */
  path: string;
}

export const workspaces: Record<WorkspaceKey, WorkspaceDefinition> = {
  citizen: { key: 'citizen', role: 'Citizen', label: 'Citizen', path: '/dashboard' },
  coordination: {
    key: 'coordination',
    role: 'Coordinator',
    label: 'Coordination',
    path: '/coordination',
  },
  resources: {
    key: 'resources',
    role: 'ResourceManager',
    label: 'Resource management',
    path: '/resources/workspace',
  },
  operations: {
    key: 'operations',
    role: 'OperationsOfficer',
    label: 'Operations',
    path: '/operations',
  },
  intelligence: {
    key: 'intelligence',
    role: 'IntelligenceAnalyst',
    label: 'Intelligence',
    path: '/intelligence',
  },
  administration: {
    key: 'administration',
    role: 'Administrator',
    label: 'Administration',
    path: '/administration',
  },
};

export const workspaceKeys = Object.keys(workspaces) as WorkspaceKey[];

export const workspaceForRole: Record<AppRole, WorkspaceKey> = {
  Citizen: 'citizen',
  Coordinator: 'coordination',
  ResourceManager: 'resources',
  OperationsOfficer: 'operations',
  IntelligenceAnalyst: 'intelligence',
  Administrator: 'administration',
};

/** Workspaces this person holds a role for, in the order the Identity Service listed the roles. */
export function workspacesForUser(user: SessionUser | null): WorkspaceKey[] {
  if (!user) {
    return [];
  }

  return [...new Set(user.roles.map((role) => workspaceForRole[role]))];
}

/**
 * Which workspace a person lands in.
 *
 *  1. The Identity Service's `primaryWorkspace`, when it is one they hold.
 *  2. FALLBACK (documented): the FIRST role in the order the Identity Service
 *     returned. Roles are never ranked by power, so a person with Citizen and
 *     Administrator roles is not silently placed in Administration.
 *  3. Signed out, or no roles: the public citizen workspace.
 */
export function resolveWorkspace(user: SessionUser | null): WorkspaceKey {
  const held = workspacesForUser(user);

  if (user?.primaryWorkspace && held.includes(user.primaryWorkspace)) {
    return user.primaryWorkspace;
  }

  return held[0] ?? 'citizen';
}

export function defaultPathFor(user: SessionUser | null): string {
  return workspaces[resolveWorkspace(user)].path;
}

/** The workspace a path belongs to, or null for shared public pages such as /map. */
export function workspaceForPath(pathname: string): WorkspaceKey | null {
  // Longest path first so /resources/workspace wins over any /resources prefix.
  const ordered = workspaceKeys
    .filter((key) => key !== 'citizen')
    .sort((a, b) => workspaces[b].path.length - workspaces[a].path.length);

  const match = ordered.find((key) => {
    const base = workspaces[key].path;

    return pathname === base || pathname.startsWith(`${base}/`);
  });

  return match ?? null;
}
