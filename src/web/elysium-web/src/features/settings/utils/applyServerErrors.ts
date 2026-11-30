import type { FieldValues, Path, UseFormSetError } from 'react-hook-form';

import { ApiError } from '../../../api/apiError';

/** Readable message for a failed settings request, without exposing internals. */
export function describeSettingsError(error: unknown): string {
  if (error instanceof ApiError) {
    if (error.isNetworkError) return 'Could not reach Elysium. Check your connection and try again.';
    if (error.status === 401) return 'Your session has ended. Sign in again to continue.';
    if (error.status === 403) return 'Your account cannot change these settings.';
    return error.problem.detail ?? error.problem.title;
  }

  return 'Something went wrong. Try again.';
}

/**
 * Copies server-side field errors (RFC 7807 `errors`) onto the matching form fields.
 * Returns true when at least one field error was applied.
 */
export function applyServerFieldErrors<T extends FieldValues>(
  error: unknown,
  fields: readonly Path<T>[],
  setError: UseFormSetError<T>,
): boolean {
  if (!(error instanceof ApiError) || error.status !== 400 || !error.problem.errors) return false;

  let applied = false;

  for (const [key, messages] of Object.entries(error.problem.errors)) {
    const field = fields.find((name) => name.toLowerCase() === key.toLowerCase());
    if (field && messages.length > 0) {
      setError(field, { type: 'server', message: messages[0] });
      applied = true;
    }
  }

  return applied;
}
