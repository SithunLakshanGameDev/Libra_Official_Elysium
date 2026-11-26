import { ApiError } from '../../api/apiError';

export type AuthErrorKind =
  | 'credentials'
  | 'locked'
  | 'rate-limited'
  | 'conflict'
  | 'validation'
  | 'forbidden'
  | 'network'
  | 'unknown';

export interface AuthErrorInfo {
  kind: AuthErrorKind;
  title: string;
  message: string;
  /** Server validation messages keyed by form field name. */
  fieldErrors?: Record<string, string>;
  /** Offer the support route (locked or disabled accounts). */
  showSupport?: boolean;
}

type Context = 'login' | 'signup' | 'recovery';

/** `Email` and `email` should both land on the `email` field. */
function toFieldName(key: string): string {
  return key.charAt(0).toLowerCase() + key.slice(1);
}

/**
 * Turns a failed identity call into safe wording. It never says whether an
 * email address has an account, never repeats a credential, and never explains
 * internal security settings such as lockout thresholds.
 */
export function describeAuthError(
  error: unknown,
  context: Context,
): AuthErrorInfo {
  if (!(error instanceof ApiError)) {
    return {
      kind: 'unknown',
      title: 'Something went wrong',
      message: 'We could not complete that. Please try again.',
    };
  }

  if (error.isNetworkError) {
    return {
      kind: 'network',
      title: 'We could not reach Elysium',
      message: 'Check your connection and try again.',
    };
  }

  switch (error.status) {
    case 401:
      return {
        kind: 'credentials',
        title: 'We could not sign you in',
        // The same sentence whether the address or the password was wrong.
        message: 'The email address or password is not correct. Please check both and try again.',
      };

    case 403:
    case 423:
      return {
        kind: 'locked',
        title: 'This account cannot be used right now',
        message:
          error.problem.detail ??
          'Please contact support so we can help you get back in.',
        showSupport: true,
      };

    case 429:
      return {
        kind: 'rate-limited',
        title: 'Too many attempts',
        message: 'Please wait a little while before trying again.',
      };

    case 409:
      return {
        kind: 'conflict',
        title: 'We could not create that account',
        // Deliberately does not confirm that the address is already registered.
        message:
          context === 'signup'
            ? 'We could not create an account with those details. If you already have one, try signing in.'
            : 'That could not be completed. Please try again.',
      };

    case 422: {
      const fieldErrors: Record<string, string> = {};

      for (const [key, messages] of Object.entries(error.problem.errors ?? {})) {
        if (messages[0]) {
          fieldErrors[toFieldName(key)] = messages[0];
        }
      }

      return {
        kind: 'validation',
        title: 'Please check your details',
        message: 'Some of the details need changing before we can continue.',
        fieldErrors,
      };
    }

    default:
      return {
        kind: 'unknown',
        title: 'Something went wrong',
        message: 'We could not complete that. Please try again in a moment.',
      };
  }
}
