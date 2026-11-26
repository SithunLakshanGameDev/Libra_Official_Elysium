import type { SessionUser } from '../../../auth/auth.types';

/**
 * TEMPORARY frontend contracts. The Identity Service owns the final shapes; do
 * not add fields to the HTTP adapter that the service has not confirmed.
 */
export interface LoginRequest {
  /** Email address or an approved identifier. */
  identifier: string;
  password: string;
}

export interface LoginResult {
  accessToken: string;
  expiresAt: string;
  user: SessionUser;
}

export interface CitizenSignupRequest {
  displayName: string;
  email: string;
  password: string;
  acceptedTerms: boolean;
}

export interface SignupResult {
  userId: string;
  requiresEmailVerification: boolean;
}

export interface PasswordResetRequest {
  email: string;
}

export interface RefreshResult {
  accessToken: string;
  expiresAt: string;
  user: SessionUser;
}
