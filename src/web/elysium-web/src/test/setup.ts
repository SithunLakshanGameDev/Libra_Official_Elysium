import '@testing-library/jest-dom/vitest';
import { afterEach, beforeEach, vi } from 'vitest';
import { queryClient } from '../app/queryClient';
import { apiClient, identitySession } from '../api/apiClient';
import { apiEndpoints } from '../api/apiEndpoints';

/**
 * jsdom has no layout, so media queries are answered from a width the test
 * chooses. Tests default to a wide desktop; call `setViewportWidth` to change it.
 */
let viewportWidth = 1600;

export function setViewportWidth(width: number) {
  viewportWidth = width;
}

function evaluate(query: string) {
  const min = /min-width:\s*(\d+)px/.exec(query);
  const max = /max-width:\s*(\d+)px/.exec(query);

  return (
    (!min || viewportWidth >= Number(min[1])) &&
    (!max || viewportWidth <= Number(max[1]))
  );
}

Object.defineProperty(window, 'matchMedia', {
  writable: true,
  value: (query: string) => ({
    matches: evaluate(query),
    media: query,
    onchange: null,
    addEventListener: () => {},
    removeEventListener: () => {},
    addListener: () => {},
    removeListener: () => {},
    dispatchEvent: () => false,
  }),
});

// jsdom does not implement scrolling; ScrollRestoration calls it on every navigation.
window.scrollTo = () => {};

const deniedGeolocation: Geolocation = {
  watchPosition: (
    _success: PositionCallback,
    error?: PositionErrorCallback | null,
  ) => {
    error?.({
      code: 1,
      PERMISSION_DENIED: 1,
      POSITION_UNAVAILABLE: 2,
      TIMEOUT: 3,
      message: 'User denied geolocation',
    } as GeolocationPositionError);
    return 0;
  },
  clearWatch: () => {},
  getCurrentPosition: (
    _success: PositionCallback,
    error?: PositionErrorCallback | null,
  ) => {
    error?.({
      code: 1,
      PERMISSION_DENIED: 1,
      POSITION_UNAVAILABLE: 2,
      TIMEOUT: 3,
      message: 'User denied geolocation',
    } as GeolocationPositionError);
  },
};

// jsdom has no Geolocation API; provide a stable denied stub so map pages render.
Object.defineProperty(navigator, 'geolocation', {
  configurable: true,
  writable: true,
  value: deniedGeolocation,
});

beforeEach(() => {
  viewportWidth = 1600;
  window.localStorage.clear();
  Object.defineProperty(navigator, 'geolocation', {
    configurable: true,
    writable: true,
    value: deniedGeolocation,
  });
});

afterEach(async () => {
  // Clean up any signed-in state between tests
  try {
    await identitySession.signOut();
  } catch {
    // Ignore signout errors in cleanup
  }
  vi.restoreAllMocks();
});

/**
 * Helper to mock a signed-in user state for tests that require authentication.
 * Call this at the start of a test to simulate a logged-in user.
 */
export async function mockSignedInUser(options?: {
  userId?: string;
  displayName?: string;
  roles?: string[];
  notifications?: Array<{
    id: string;
    type: string;
    title: string;
    body: string;
    link: string | null;
    createdAtUtc: string;
    isRead: boolean;
  }>;
}) {
  const auth = apiEndpoints.identity;
  const userId = options?.userId ?? 'test-user-id';
  const displayName = options?.displayName ?? 'Test User';
  const roles = options?.roles ?? ['Citizen'];
  const notifications = options?.notifications ?? [];

  queryClient.clear();

  vi.spyOn(apiClient, 'post').mockImplementation(async (path) => {
    if (path === auth.logout) return undefined;
    if (String(path).startsWith('/notifications/')) return undefined;
    return {
      accessToken: 'test-access-token',
      refreshToken: 'test-refresh-token',
      accessTokenExpiresAtUtc: new Date(Date.now() + 300_000).toISOString(),
      refreshTokenExpiresAtUtc: new Date(Date.now() + 86_400_000).toISOString(),
    };
  });

  vi.spyOn(apiClient, 'get').mockImplementation(async (path) => {
    if (path === auth.session) {
      return { userId, displayName, roles };
    }
    if (path === apiEndpoints.notifications.me) {
      return notifications;
    }
    if (String(path).startsWith(auth.organisations)) {
      return { pageNumber: 1, pageSize: 10, total: 0, items: [] };
    }
    if (String(path).startsWith('/operations/')) {
      return { pageNumber: 1, pageSize: 10, total: 0, items: [] };
    }
    return { pageNumber: 1, pageSize: 10, total: 0, items: [] };
  });

  await identitySession.signIn('test@example.com', 'test-password');
}