import { ApiError } from '../../api/apiError';

export function describeSignInFailure(error: unknown): string {
  if (error instanceof ApiError) {
    if (error.isNetworkError || error.status === 0) {
      return 'Cannot reach the Identity service. Start it on http://localhost:5101 and try again.';
    }

    if (error.status === 401) {
      return 'Sign-in failed. Check your email and password.';
    }

    if (error.status === 400) {
      return 'Sign-in details are incomplete or invalid.';
    }

    return 'Could not complete sign-in. Try again in a moment.';
  }

  return 'Could not complete sign-in. Try again in a moment.';
}
