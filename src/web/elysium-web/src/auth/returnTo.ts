/** Pages a person should never be sent "back" to, because they would loop. */
const authPaths = ['/login', '/signup', '/forgot-password', '/reset-password'];

const internalOrigin = 'http://elysium.internal.invalid';

/**
 * Accepts only an internal application path. Anything else (another site,
 * protocol-relative URLs, backslash tricks, control characters, auth pages)
 * falls back, so `returnTo` can never become an open redirect.
 */
export function sanitizeReturnTo(
  value: string | null | undefined,
  fallback: string,
): string {
  if (!value || value.length > 2048) {
    return fallback;
  }

  // Must be a single-slash path: rejects "//host", "/\host", "https://host", "javascript:".
  if (!value.startsWith('/') || value.startsWith('//') || value.includes('\\')) {
    return fallback;
  }

  // Reject control characters and encoded slashes/backslashes at the start.
  if (/[\u0000-\u001f\u007f]/.test(value) || /^\/(%2f|%5c)/i.test(value)) {
    return fallback;
  }

  let parsed: URL;

  try {
    parsed = new URL(value, internalOrigin);
  } catch {
    return fallback;
  }

  if (parsed.origin !== internalOrigin) {
    return fallback;
  }

  if (authPaths.includes(parsed.pathname)) {
    return fallback;
  }

  return `${parsed.pathname}${parsed.search}${parsed.hash}`;
}

export function loginPathFor(returnTo?: string, reason?: 'expired'): string {
  const params = new URLSearchParams();

  if (returnTo) {
    params.set('returnTo', returnTo);
  }

  if (reason) {
    params.set('reason', reason);
  }

  const query = params.toString();

  return query ? `/login?${query}` : '/login';
}
