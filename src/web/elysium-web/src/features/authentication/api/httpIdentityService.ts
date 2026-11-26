import { z } from 'zod';

import { apiClient } from '../../../api/apiClient';
import { apiEndpoints } from '../../../api/apiEndpoints';
import { appRoles } from '../../../types/roles';
import { isAppPermission } from '../../../auth/permissions';
import { workspaceKeys } from '../../../auth/workspaces';
import type { SessionUser, WorkspaceKey } from '../../../auth/auth.types';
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
 * Unknown roles or permissions from the service are dropped rather than
 * trusted, so a new backend value can never widen what the interface shows.
 */
const sessionUserSchema = z.object({
  sub: z.string().min(1),
  displayName: z.string().min(1),
  email: z.string().optional(),
  roles: z.array(z.string()).default([]),
  permissions: z.array(z.string()).default([]),
  primaryWorkspace: z.string().optional(),
});

const tokenResultSchema = z.object({
  accessToken: z.string().min(1),
  expiresAt: z.string(),
  user: sessionUserSchema,
});

const signupResultSchema = z.object({
  userId: z.string(),
  requiresEmailVerification: z.boolean(),
});

function toSessionUser(raw: z.infer<typeof sessionUserSchema>): SessionUser {
  const roles = raw.roles.filter((role): role is SessionUser['roles'][number] =>
    (appRoles as readonly string[]).includes(role),
  );

  return {
    sub: raw.sub,
    displayName: raw.displayName,
    email: raw.email,
    roles,
    permissions: raw.permissions.filter(isAppPermission),
    primaryWorkspace: (workspaceKeys as string[]).includes(
      raw.primaryWorkspace ?? '',
    )
      ? (raw.primaryWorkspace as WorkspaceKey)
      : undefined,
  };
}

function toTokenResult(data: unknown): LoginResult & RefreshResult {
  const parsed = tokenResultSchema.parse(data);

  return {
    accessToken: parsed.accessToken,
    expiresAt: parsed.expiresAt,
    user: toSessionUser(parsed.user),
  };
}

export const httpIdentityService: IdentityService = {
  async login(request: LoginRequest) {
    const data = await apiClient.post<LoginRequest, unknown>(
      apiEndpoints.identity.login,
      request,
      { skipAuthRefresh: true },
    );

    return toTokenResult(data);
  },

  async signup(request: CitizenSignupRequest) {
    const data = await apiClient.post<CitizenSignupRequest, unknown>(
      apiEndpoints.identity.signup,
      request,
      { skipAuthRefresh: true },
    );

    return signupResultSchema.parse(data) satisfies SignupResult;
  },

  async getSession(signal) {
    const data = await apiClient.get<unknown>(apiEndpoints.identity.session, {
      signal,
    });

    return toSessionUser(sessionUserSchema.parse(data));
  },

  // The refresh token travels in a Secure HttpOnly cookie; no body is sent.
  async refresh() {
    const data = await apiClient.post<Record<string, never>, unknown>(
      apiEndpoints.identity.refresh,
      {},
      { skipAuthRefresh: true },
    );

    return toTokenResult(data);
  },

  async logout() {
    await apiClient.post<Record<string, never>, void>(
      apiEndpoints.identity.logout,
      {},
      { skipAuthRefresh: true },
    );
  },

  async requestPasswordReset(request: PasswordResetRequest) {
    await apiClient.post<PasswordResetRequest, void>(
      apiEndpoints.identity.passwordResetRequest,
      request,
      { skipAuthRefresh: true },
    );
  },
};
