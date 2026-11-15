export const routePaths = {
  root: '/',
  login: '/login',
  dashboard: '/dashboard',

  assistance: {
    root: '/assistance',
    create: '/assistance/new',
    details: '/assistance/:requestId',
    review: '/assistance/:requestId/review',
  },

  resources: '/resources',
  shelters: '/shelters',
  volunteers: '/volunteers',
  map: '/map',
  intelligence: '/intelligence',
  notifications: '/notifications',

  administration: {
    root: '/administration',
    audit: '/administration/audit',
  },

  forbidden: '/forbidden',
} as const;