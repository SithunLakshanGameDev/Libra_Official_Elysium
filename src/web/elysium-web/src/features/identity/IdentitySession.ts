export interface SessionTokens {
  accessToken: string;
  accessTokenExpiresAtUtc: string;
  refreshToken: string;
  refreshTokenExpiresAtUtc: string;
}

export interface AccountProfile {
  userId: string;
  displayName: string;
  roles: string[];
}

interface IdentityApi {
  login(email: string, password: string): Promise<SessionTokens>;
  profile(accessToken: string): Promise<AccountProfile>;
  refresh(refreshToken: string): Promise<SessionTokens>;
  logout(refreshToken: string): Promise<void>;
}

// Tokens belong to this tab's in-memory session. A reload requires signing in again.
export class IdentitySession {
  private readonly api: IdentityApi;
  private tokens: SessionTokens | null = null;
  private account: AccountProfile | null = null;
  private refreshRequest: Promise<string | null> | null = null;
  private generation = 0;
  private readonly listeners = new Set<() => void>();

  constructor(api: IdentityApi) {
    this.api = api;
  }

  getSnapshot = () => this.account;

  subscribe = (listener: () => void) => {
    this.listeners.add(listener);
    return () => { this.listeners.delete(listener); };
  };

  private publish(account: AccountProfile | null) {
    this.account = account;
    for (const listener of this.listeners) listener();
  }

  async signIn(email: string, password: string) {
    const generation = ++this.generation;
    const tokens = await this.api.login(email.trim(), password);
    try {
      const account = await this.api.profile(tokens.accessToken);
      if (generation !== this.generation) throw new Error('Sign-in was cancelled.');
      this.tokens = tokens;
      this.publish(account);
    } catch (error) {
      await this.api.logout(tokens.refreshToken).catch(() => {});
      throw error;
    }
  }

  private clear() {
    this.generation++;
    this.refreshRequest = null;
    this.tokens = null;
    this.publish(null);
  }

  rejectAccessToken(token: string) {
    if (this.tokens?.accessToken === token) this.clear();
  }

  async accessToken(): Promise<string | null> {
    const current = this.tokens;
    if (!current) return null;
    if (Date.parse(current.accessTokenExpiresAtUtc) > Date.now() + 30_000) {
      return current.accessToken;
    }
    if (this.refreshRequest) return this.refreshRequest;
    // Concurrent requests must share a rotation. Reusing an old refresh token revokes its family.
    this.refreshRequest = this.rotate(current);
    return this.refreshRequest;
  }

  private async rotate(current: SessionTokens) {
    const generation = this.generation;
    try {
      const next = await this.api.refresh(current.refreshToken);
      if (generation !== this.generation) throw new Error('Session has ended.');
      this.tokens = next;
      return next.accessToken;
    } catch (error) {
      if (generation === this.generation) this.clear();
      throw error;
    } finally {
      if (generation === this.generation) this.refreshRequest = null;
    }
  }

  async signOut() {
    const current = this.tokens;
    this.clear();
    if (current) await this.api.logout(current.refreshToken);
  }
}
