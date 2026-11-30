/** Identity Settings endpoints. The `/identity` prefix is rewritten to Identity `/api/v1` by the gateway/proxy. */
export const settingsEndpoints = {
  profile: '/identity/user-profiles/me',
  preferences: '/identity/user-preferences/me',
  passwordChanges: '/identity/password-changes',
  sessions: '/identity/user-sessions',
  sessionRevocations: '/identity/session-revocations',
} as const;
