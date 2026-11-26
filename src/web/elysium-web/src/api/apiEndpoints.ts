export const apiEndpoints = {
  health: '/health',

  identity: {
    login: '/identity/auth/login',
    refresh: '/identity/auth/refresh',
    logout: '/identity/auth/logout',
    session: '/identity/auth/session',
    // Not yet confirmed by the Identity Service. See auth/CONTRACT_NOTES.md.
    signup: '/identity/auth/signup',
    passwordResetRequest: '/identity/auth/password-reset/request',
  },

  assistance: {
    root: '/assistance/requests',
    byId: (requestId: string) =>
      `/assistance/requests/${encodeURIComponent(requestId)}`,
    review: (requestId: string) =>
      `/assistance/requests/${encodeURIComponent(requestId)}/review`,
  },

  resources: {
    root: '/resources',
  },

  operations: {
    shelters: '/operations/shelters',
    volunteers: '/operations/volunteers',
  },

  intelligence: {
    recommendations: '/intelligence/recommendations',
  },

  notifications: {
    root: '/notifications',
  },
} as const;