/**
 * Application routes. Citizen paths stay as before; staff paths are gated by role.
 */
export const routePaths = {
  root: '/',
  home: '/home',
  dashboard: '/dashboard',

  // Auth pages (outside AppShell)
  signIn: '/sign-in',
  signUp: '/sign-up',
  acceptInvitation: '/accept-invitation',

  // Public emergency pages
  emergency: '/emergency',
  track: '/track',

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

  volunteering: '/volunteering',
  notifications: '/notifications',
  opportunities: '/opportunities',
  assignments: '/assignments',
  incidents: '/incidents',
  alertsManage: '/alerts/manage',
  affectedAreas: '/affected-areas',
  sheltersMine: '/shelters/mine',

  operations: {
    dashboard: '/operations',
    shelters: '/operations/shelters',
    shelterDetails: '/operations/shelters/:shelterId',
    inventory: '/operations/inventory',
    stock: '/operations/stock',
    volunteers: '/operations/volunteers',
    tasks: '/operations/tasks',
    organisations: '/operations/organisations',
  },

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

export function shelterDetailsPath(shelterId: string) {
  return `${routePaths.operations.shelters}/${encodeURIComponent(shelterId)}`;
}
