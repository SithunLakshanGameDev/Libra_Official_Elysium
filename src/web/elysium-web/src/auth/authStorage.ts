/**
 * The access token lives in this module-level variable, in memory only.
 * It is deliberately NOT written to localStorage, sessionStorage, cookies, the
 * URL or any log. A page reload clears it; the session is then restored from the
 * Secure HttpOnly refresh cookie, which JavaScript cannot read.
 */
let accessToken: string | null = null;

export const authStorage = {
  getAccessToken(): string | null {
    return accessToken;
  },

  setAccessToken(token: string | null) {
    accessToken = token;
  },

  clear() {
    accessToken = null;
  },
};
