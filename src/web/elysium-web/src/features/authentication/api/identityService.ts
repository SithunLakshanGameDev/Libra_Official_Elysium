import { environment } from '../../../app/config/environment';
import type { SessionUser } from '../../../auth/auth.types';
import type {
  CitizenSignupRequest,
  LoginRequest,
  LoginResult,
  PasswordResetRequest,
  RefreshResult,
  SignupResult,
} from './identityContracts';

/**
 * The only way the interface talks to identity.
 *
 *   page or component -> hook -> IdentityService -> mock or HTTP adapter
 *                                                    -> central API client -> Gateway
 */
export interface IdentityService {
  login(request: LoginRequest): Promise<LoginResult>;
  signup(request: CitizenSignupRequest): Promise<SignupResult>;
  getSession(signal?: AbortSignal): Promise<SessionUser>;
  refresh(): Promise<RefreshResult>;
  logout(): Promise<void>;
  requestPasswordReset(request: PasswordResetRequest): Promise<void>;
}

let adapterPromise: Promise<IdentityService> | null = null;

/**
 * The adapter is loaded on first use. The mock (with its sample accounts) is a
 * separate chunk that is only ever downloaded when mocks are enabled.
 */
function loadAdapter(): Promise<IdentityService> {
  adapterPromise ??= environment.enableMocks
    ? import('./mockIdentityService').then((m) => m.mockIdentityService)
    : import('./httpIdentityService').then((m) => m.httpIdentityService);

  return adapterPromise;
}

export const identityService: IdentityService = {
  login: async (request) => (await loadAdapter()).login(request),
  signup: async (request) => (await loadAdapter()).signup(request),
  getSession: async (signal) => (await loadAdapter()).getSession(signal),
  refresh: async () => (await loadAdapter()).refresh(),
  logout: async () => (await loadAdapter()).logout(),
  requestPasswordReset: async (request) =>
    (await loadAdapter()).requestPasswordReset(request),
};
