/**
 * Every route the citizen application serves. Routes for services that do not
 * exist yet (coordinator, administration, intelligence) are added with those
 * services rather than reserved here.
 */
export const routePaths = {
  root: '/',
  dashboard: '/dashboard',

  assistance: {
    root: '/assistance',
    create: '/assistance/new',
    details: '/assistance/:requestId',
  },

  map: '/map',

  news: '/news',
  resources: '/resources',

  community: '/community',
  help: '/help',
  search: '/search',
  settings: '/settings',
  settingsProfile: '/settings/profile',

  login: '/login',
  signup: '/signup',
  forgotPassword: '/forgot-password',
  resetPassword: '/reset-password',

  forbidden: '/forbidden',
} as const;

export function assistanceDetailsPath(requestId: string) {
  return `${routePaths.assistance.root}/${encodeURIComponent(requestId)}`;
}

export function resourceDetailsPath(resourceId: string) {
  return `${routePaths.resources}/${encodeURIComponent(resourceId)}`;
}

export function newsDetailsPath(articleId: string) {
  return `${routePaths.news}/${encodeURIComponent(articleId)}`;
}
