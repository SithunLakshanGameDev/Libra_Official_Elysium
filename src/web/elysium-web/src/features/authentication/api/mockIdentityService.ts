import { ApiError } from '../../../api/apiError';
import { permissions as p } from '../../../auth/permissions';
import type {
  AppPermission,
  AppRole,
  SessionUser,
  WorkspaceKey,
} from '../../../auth/auth.types';
import type { IdentityService } from './identityService';
import type {
  CitizenSignupRequest,
  LoginRequest,
  LoginResult,
  PasswordResetRequest,
  RefreshResult,
  SignupResult,
} from './identityContracts';

/**
 * MOCK ONLY. Sample accounts so every role can be walked through before the
 * Identity Service exists. Never ships to production: this module is only
 * loaded when VITE_ENABLE_MOCKS is true. Nothing here is a real credential.
 */

/** Simulates the Secure HttpOnly refresh cookie. Holds a user id, never a token. */
export const mockRefreshMarkerKey = 'elysium.mock.refresh';

const latencyMs = import.meta.env.MODE === 'test' ? 0 : 450;
const accessTokenMinutes = 15;
const maxFailedAttempts = 5;

interface MockAccount {
  user: SessionUser;
  password: string;
  locked?: boolean;
}

const citizenPermissions: AppPermission[] = [p.assistanceCreate, p.assistanceReadOwn];

function account(
  key: string,
  displayName: string,
  password: string,
  roles: AppRole[],
  permissions: AppPermission[],
  extra: { primaryWorkspace?: WorkspaceKey; locked?: boolean } = {},
): MockAccount {
  return {
    password,
    locked: extra.locked,
    user: {
      sub: `00000000-0000-4000-8000-${key.padStart(12, '0')}`,
      displayName,
      email: `${displayName.split(' ')[0].toLowerCase()}@elysium.test`,
      roles,
      permissions,
      primaryWorkspace: extra.primaryWorkspace,
    },
  };
}

export const mockAccounts = {
  citizen: account('1', 'Jayasinghe Perera', 'Citizen#2026', ['Citizen'], citizenPermissions),
  coordinator: account('2', 'Nadeesha Fernando', 'Coordinator#2026', ['Coordinator'], [
    p.assistanceReadQueue,
    p.assistanceReview,
    p.assistanceAssign,
    p.intelligenceRecommendationsRead,
    p.auditRead,
  ]),
  resourceManager: account('3', 'Kasun Wijeratne', 'Resources#2026', ['ResourceManager'], [
    p.resourcesInventoryRead,
    p.resourcesInventoryManage,
    p.resourcesAllocationsReview,
    p.resourcesShortagesManage,
    p.auditRead,
  ]),
  operations: account('4', 'Ishara Gunawardena', 'Operations#2026', ['OperationsOfficer'], [
    p.operationsSheltersManage,
    p.operationsVolunteersManage,
    p.operationsAssignmentsManage,
    p.operationsUpdatesPublish,
    p.auditRead,
  ]),
  analyst: account('5', 'Tharindu Senanayake', 'Analyst#2026', ['IntelligenceAnalyst'], [
    p.intelligenceRecommendationsRead,
    p.intelligenceInsightsRead,
    p.intelligenceNotificationsRead,
    p.auditRead,
  ]),
  administrator: account('6', 'Amaya Rathnayake', 'Admin#2026', ['Administrator'], [
    p.adminUsersManage,
    p.adminRolesManage,
    p.adminContentGovern,
    p.adminSystemConfigure,
    p.newsManage,
    p.auditRead,
  ]),
  // Two roles and no primary workspace: shows the documented fallback (first role).
  multiRole: account(
    '7',
    'Dilani Jayawardena',
    'Multi#2026',
    ['Citizen', 'Coordinator'],
    [...citizenPermissions, p.assistanceReadQueue, p.assistanceReview],
  ),
  // Two roles with a primary workspace chosen by the Identity Service.
  multiRolePrimary: account(
    '8',
    'Ruwan Abeysekara',
    'Primary#2026',
    ['Citizen', 'Coordinator'],
    [...citizenPermissions, p.assistanceReadQueue, p.assistanceReview],
    { primaryWorkspace: 'coordination' },
  ),
  locked: account('9', 'Locked Account', 'Locked#2026', ['Citizen'], citizenPermissions, {
    locked: true,
  }),
} satisfies Record<string, MockAccount>;

export type MockAccountKey = keyof typeof mockAccounts;

/** Shown only in mock mode, so people can try each role. */
export const demoAccountList: Array<{ key: MockAccountKey; label: string }> = [
  { key: 'citizen', label: 'Citizen' },
  { key: 'coordinator', label: 'Coordinator' },
  { key: 'resourceManager', label: 'Resource Manager' },
  { key: 'operations', label: 'Operations Officer' },
  { key: 'analyst', label: 'Intelligence Analyst' },
  { key: 'administrator', label: 'Administrator' },
  { key: 'multiRole', label: 'Citizen + Coordinator (no primary)' },
  { key: 'multiRolePrimary', label: 'Citizen + Coordinator (primary: coordination)' },
];

const registered = new Map<string, MockAccount>();
const failedAttempts = new Map<string, number>();

function allAccounts(): MockAccount[] {
  return [...Object.values(mockAccounts), ...registered.values()];
}

function wait(): Promise<void> {
  return latencyMs === 0
    ? Promise.resolve()
    : new Promise((resolve) => setTimeout(resolve, latencyMs));
}

function problem(status: number, title: string, detail?: string): ApiError {
  return new ApiError({ status, problem: { title, status, detail } });
}

function readMarker(): string | null {
  try {
    return window.sessionStorage.getItem(mockRefreshMarkerKey);
  } catch {
    return null;
  }
}

function writeMarker(userId: string | null) {
  try {
    if (userId) {
      window.sessionStorage.setItem(mockRefreshMarkerKey, userId);
    } else {
      window.sessionStorage.removeItem(mockRefreshMarkerKey);
    }
  } catch {
    // Without storage the mock session simply will not survive a reload.
  }
}

function issue(user: SessionUser): LoginResult {
  return {
    accessToken: `mock-access-${crypto.randomUUID()}`,
    expiresAt: new Date(Date.now() + accessTokenMinutes * 60_000).toISOString(),
    user,
  };
}

function findByIdentifier(identifier: string): MockAccount | undefined {
  const needle = identifier.trim().toLowerCase();

  return allAccounts().find((item) => item.user.email?.toLowerCase() === needle);
}

export const mockIdentityService: IdentityService = {
  async login(request: LoginRequest): Promise<LoginResult> {
    await wait();

    const key = request.identifier.trim().toLowerCase();

    if ((failedAttempts.get(key) ?? 0) >= maxFailedAttempts) {
      throw problem(
        429,
        'Too many attempts',
        'Too many sign-in attempts. Please wait a few minutes and try again.',
      );
    }

    const found = findByIdentifier(request.identifier);

    // Same answer for "no such account" and "wrong password": never reveal which.
    if (!found || found.password !== request.password) {
      failedAttempts.set(key, (failedAttempts.get(key) ?? 0) + 1);

      throw problem(401, 'Sign-in failed');
    }

    if (found.locked) {
      throw problem(
        423,
        'Account unavailable',
        'This account cannot be used right now. Please contact support.',
      );
    }

    failedAttempts.delete(key);
    writeMarker(found.user.sub);

    return issue(found.user);
  },

  async signup(request: CitizenSignupRequest): Promise<SignupResult> {
    await wait();

    if (findByIdentifier(request.email)) {
      throw problem(
        409,
        'Account could not be created',
        'We could not create an account with those details. If you already have one, try signing in.',
      );
    }

    // Public signup can only ever create a citizen. There is no role input at all.
    const created = account(
      String(100 + registered.size),
      request.displayName,
      request.password,
      ['Citizen'],
      citizenPermissions,
    );
    created.user.email = request.email.trim().toLowerCase();
    registered.set(created.user.sub, created);

    return { userId: created.user.sub, requiresEmailVerification: true };
  },

  async getSession(): Promise<SessionUser> {
    await wait();

    const found = allAccounts().find((item) => item.user.sub === readMarker());

    if (!found) {
      throw problem(401, 'No active session');
    }

    return found.user;
  },

  async refresh(): Promise<RefreshResult> {
    await wait();

    const found = allAccounts().find((item) => item.user.sub === readMarker());

    if (!found || found.locked) {
      throw problem(401, 'No active session');
    }

    return issue(found.user);
  },

  async logout(): Promise<void> {
    await wait();
    writeMarker(null);
  },

  // Always resolves: the answer never depends on whether the account exists.
  async requestPasswordReset(request: PasswordResetRequest): Promise<void> {
    void request;
    await wait();
  },
};

/** Test and demo helper: pretend a refresh cookie exists for this account. */
export function seedMockSession(key: MockAccountKey) {
  writeMarker(mockAccounts[key].user.sub);
}

export function clearMockSession() {
  writeMarker(null);
}
