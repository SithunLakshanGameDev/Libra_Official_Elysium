import type { SessionUser } from './auth.types';

export interface RefreshOutcome {
  accessToken: string;
  expiresAt: string;
  user: SessionUser;
}

interface RefreshHandlers {
  refresh: () => Promise<RefreshOutcome>;
  onRefreshed: (outcome: RefreshOutcome) => void;
  onFailed: (error: unknown) => void;
}

let handlers: RefreshHandlers | null = null;
let inFlight: Promise<boolean> | null = null;

/** Called by the AuthProvider so the API client can renew a session without importing React. */
export function configureSessionRefresh(next: RefreshHandlers | null) {
  handlers = next;
}

/**
 * Renews the session at most once at a time. Every caller that arrives while a
 * renewal is running receives the same promise, so parallel 401s cause ONE
 * refresh request, never a loop and never a stampede.
 */
export function refreshSessionOnce(): Promise<boolean> {
  if (!handlers) {
    return Promise.resolve(false);
  }

  if (inFlight) {
    return inFlight;
  }

  const active = handlers;

  inFlight = active
    .refresh()
    .then((outcome) => {
      active.onRefreshed(outcome);

      return true;
    })
    .catch((error: unknown) => {
      active.onFailed(error);

      return false;
    })
    .finally(() => {
      inFlight = null;
    });

  return inFlight;
}
