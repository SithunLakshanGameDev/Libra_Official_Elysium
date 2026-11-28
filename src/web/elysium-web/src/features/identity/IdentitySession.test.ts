import { describe, expect, it, vi } from 'vitest';
import { IdentitySession, type SessionTokens } from './IdentitySession';

function tokens(value: string, expiresInMs = 300_000): SessionTokens {
  return { accessToken: value, refreshToken: value + '-refresh',
    accessTokenExpiresAtUtc: new Date(Date.now() + expiresInMs).toISOString(),
    refreshTokenExpiresAtUtc: new Date(Date.now() + 86_400_000).toISOString() };
}
const account = { userId: 'u1', displayName: 'Demo User', roles: ['PartnerOfficer'] };

function setup() {
  const api = {
    login: vi.fn(async (_email: string, _password: string) => tokens('first')),
    profile: vi.fn(async (_access: string) => account),
    refresh: vi.fn(async (_refresh: string) => tokens('second')),
    logout: vi.fn(async (_refresh: string) => {}),
  };
  return { api, session: new IdentitySession(api) };
}

describe('Identity session', () => {
  it('publishes only the verified profile, then revokes the refresh token on sign-out', async () => {
    const { api, session } = setup();
    await session.signIn(' user@example.test ', 'fictional');
    expect(api.login).toHaveBeenCalledWith('user@example.test', 'fictional');
    expect(api.profile).toHaveBeenCalledWith('first');
    expect(session.getSnapshot()).toEqual(account);
    await session.signOut();
    expect(api.logout).toHaveBeenCalledWith('first-refresh');
    expect(await session.accessToken()).toBeNull();
    expect(session.getSnapshot()).toBeNull();
  });

  it('shares a single rotation between concurrent requests', async () => {
    const { api, session } = setup();
    api.login.mockResolvedValue(tokens('first', -1));
    await session.signIn('user@example.test', 'fictional');
    expect(await Promise.all([session.accessToken(), session.accessToken()])).toEqual(['second', 'second']);
    expect(api.refresh).toHaveBeenCalledTimes(1);
    session.rejectAccessToken('first');
    expect(session.getSnapshot()).toEqual(account);
    await session.signOut();
    expect(api.logout).toHaveBeenCalledWith('second-refresh');
  });

  it('clears the account after a rejected refresh', async () => {
    const { api, session } = setup();
    api.login.mockResolvedValue(tokens('first', -1));
    api.refresh.mockRejectedValue(new Error('expired'));
    await session.signIn('user@example.test', 'fictional');
    await expect(session.accessToken()).rejects.toThrow('expired');
    expect(session.getSnapshot()).toBeNull();
  });

  it('does not restore a signed-out account when a pending refresh returns', async () => {
    const { api, session } = setup();
    api.login.mockResolvedValue(tokens('first', -1));
    let complete!: (result: SessionTokens) => void;
    api.refresh.mockImplementation(() => new Promise((resolve) => { complete = resolve; }));
    await session.signIn('user@example.test', 'fictional');
    const pending = session.accessToken();
    await session.signOut();
    complete(tokens('second'));
    await expect(pending).rejects.toThrow();
    expect(await session.accessToken()).toBeNull();
  });

  it('revokes the issued session if the protected profile cannot be loaded', async () => {
    const { api, session } = setup();
    api.profile.mockRejectedValue(new Error('unavailable'));
    await expect(session.signIn('user@example.test', 'fictional')).rejects.toThrow('unavailable');
    expect(api.logout).toHaveBeenCalledWith('first-refresh');
    expect(session.getSnapshot()).toBeNull();
  });
});
