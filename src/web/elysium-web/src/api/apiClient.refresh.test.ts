import { http, HttpResponse } from 'msw';
import { setupServer } from 'msw/node';
import { afterAll, afterEach, beforeAll, beforeEach, describe, expect, it, vi } from 'vitest';

import { authStorage } from '../auth/authStorage';
import { citizenUser, tokenFor, unauthorised } from '../test/authTestUtils';
import { configureSessionRefresh } from '../auth/sessionRefresh';
import { ApiError } from './apiError';
import { apiClient } from './apiClient';

const server = setupServer();

beforeAll(() => server.listen({ onUnhandledFrame: 'error' }));
afterAll(() => server.close());

let seen: Array<{ method: string; auth: string | null }>;
let refreshCalls: number;
let failed: unknown[];

/** Starts signed in with `old`; a successful renewal swaps in `new`. */
function arrangeSession(options: { renewal: 'succeeds' | 'fails' } = { renewal: 'succeeds' }) {
  authStorage.setAccessToken('old');

  configureSessionRefresh({
    refresh: async () => {
      refreshCalls += 1;
      await new Promise((resolve) => setTimeout(resolve, 5));

      if (options.renewal === 'fails') {
        throw unauthorised();
      }

      return tokenFor(citizenUser, 'new');
    },
    onRefreshed: (outcome) => authStorage.setAccessToken(outcome.accessToken),
    onFailed: (error) => {
      failed.push(error);
      authStorage.clear();
    },
  });
}

function track(method: 'get' | 'post', path: string, respond: (auth: string | null) => Response) {
  server.use(
    http[method](`*/api${path}`, ({ request }) => {
      const auth = request.headers.get('authorization');
      seen.push({ method: request.method, auth });

      return respond(auth);
    }),
  );
}

const ok = () => HttpResponse.json({ ok: true });
const status = (code: number) => HttpResponse.json({ title: 'x', status: code }, { status: code });

beforeEach(() => {
  seen = [];
  refreshCalls = 0;
  failed = [];
});

afterEach(() => {
  server.resetHandlers();
  configureSessionRefresh(null);
  authStorage.clear();
});

describe('apiClient session renewal', () => {
  it('sends the in-memory token as a bearer header, and nothing when signed out', async () => {
    track('get', '/things', ok);

    await apiClient.get('/things');
    authStorage.setAccessToken('abc');
    await apiClient.get('/things');

    expect(seen.map((entry) => entry.auth)).toEqual([null, 'Bearer abc']);
  });

  it('renews once on a 401 and retries the original request once', async () => {
    arrangeSession();
    track('get', '/things', (auth) => (auth === 'Bearer new' ? ok() : status(401)));

    await expect(apiClient.get('/things')).resolves.toEqual({ ok: true });

    expect(refreshCalls).toBe(1);
    expect(seen.map((entry) => entry.auth)).toEqual(['Bearer old', 'Bearer new']);
  });

  it('does not loop when the retry is also rejected', async () => {
    arrangeSession();
    track('get', '/things', () => status(401));

    await expect(apiClient.get('/things')).rejects.toMatchObject({ status: 401 });

    expect(refreshCalls).toBe(1);
    expect(seen).toHaveLength(2);
  });

  it('gives up cleanly, without retrying, when renewal fails', async () => {
    arrangeSession({ renewal: 'fails' });
    track('get', '/things', () => status(401));

    await expect(apiClient.get('/things')).rejects.toBeInstanceOf(ApiError);

    expect(refreshCalls).toBe(1);
    expect(seen).toHaveLength(1);
    expect(failed).toHaveLength(1);
    expect(authStorage.getAccessToken()).toBeNull();
  });

  it('shares one renewal between parallel requests', async () => {
    arrangeSession();
    track('get', '/things', (auth) => (auth === 'Bearer new' ? ok() : status(401)));

    const results = await Promise.all([apiClient.get('/things'), apiClient.get('/things'), apiClient.get('/things')]);

    expect(results).toHaveLength(3);
    expect(refreshCalls).toBe(1);
  });

  it.each([403, 409, 422])('never renews or retries after a %i', async (code) => {
    arrangeSession();
    track('get', '/things', () => status(code));

    await expect(apiClient.get('/things')).rejects.toMatchObject({ status: code });

    expect(refreshCalls).toBe(0);
    expect(seen).toHaveLength(1);
  });

  it('renews after a failed mutation but does not replay it', async () => {
    arrangeSession();
    track('post', '/things', () => status(401));

    await expect(apiClient.post('/things', { name: 'x' })).rejects.toMatchObject({ status: 401 });

    expect(refreshCalls).toBe(1);
    expect(seen).toHaveLength(1);
  });

  it('replays a mutation only when the endpoint is marked idempotent', async () => {
    arrangeSession();
    track('post', '/things', (auth) => (auth === 'Bearer new' ? ok() : status(401)));

    await expect(apiClient.post('/things', { name: 'x' }, { idempotent: true })).resolves.toEqual({ ok: true });

    expect(refreshCalls).toBe(1);
    expect(seen).toHaveLength(2);
  });

  it('never renews for the identity calls themselves', async () => {
    arrangeSession();
    track('post', '/login', () => status(401));

    await expect(apiClient.post('/login', {}, { skipAuthRefresh: true })).rejects.toMatchObject({ status: 401 });

    expect(refreshCalls).toBe(0);
    // The old token is not attached to identity calls either.
    expect(seen[0].auth).toBeNull();
  });

  it('does not log tokens', async () => {
    const spies = [vi.spyOn(console, 'log'), vi.spyOn(console, 'error'), vi.spyOn(console, 'warn')];
    arrangeSession();
    track('get', '/things', (auth) => (auth === 'Bearer new' ? ok() : status(401)));

    await apiClient.get('/things');

    for (const spy of spies) {
      expect(JSON.stringify(spy.mock.calls)).not.toMatch(/old|new|Bearer/);
      spy.mockRestore();
    }
  });
});
