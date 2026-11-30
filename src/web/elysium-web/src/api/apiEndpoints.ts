export const apiEndpoints = {
  health: '/health',

  identity: {
    login: '/identity/auth/login',
    refresh: '/identity/auth/refresh',
    logout: '/identity/auth/logout',
    session: '/identity/auth/session',
    register: '/identity/auth/register',
    acceptInvitation: '/identity/auth/accept-invitation',
    organisations: '/identity/organisations',
    organisationApplications: '/identity/organisations/applications',
    users: '/identity/users',
  },

  public: {
    emergencyRequests: '/public/emergency-requests',
    emergencyRequest: (ref: string) =>
      `/public/emergency-requests/${encodeURIComponent(ref)}`,
    shelters: '/public/shelters',
    weather: '/public/weather',
    weatherRisk: '/public/weather/risk',
    alerts: '/public/alerts',
    affectedAreas: '/public/affected-areas',
  },

  assistance: {
    root: '/assistance/requests',
    byId: (requestId: string) =>
      `/assistance/requests/${encodeURIComponent(requestId)}`,
    review: (requestId: string) =>
      `/assistance/requests/${encodeURIComponent(requestId)}/review`,
    incidents: '/assistance/incidents',
    incident: (incidentId: string) =>
      `/assistance/incidents/${encodeURIComponent(incidentId)}`,
    incidentStatus: (incidentId: string) =>
      `/assistance/incidents/${encodeURIComponent(incidentId)}/status`,
    incidentAffectedAreas: (incidentId: string) =>
      `/assistance/incidents/${encodeURIComponent(incidentId)}/affected-areas`,
    incidentAffectedArea: (incidentId: string, areaId: string) =>
      `/assistance/incidents/${encodeURIComponent(incidentId)}/affected-areas/${encodeURIComponent(areaId)}`,
    alerts: '/assistance/alerts',
    alert: (alertId: string) =>
      `/assistance/alerts/${encodeURIComponent(alertId)}`,
    alertPublish: (alertId: string) =>
      `/assistance/alerts/${encodeURIComponent(alertId)}/publish`,
    alertArchive: (alertId: string) =>
      `/assistance/alerts/${encodeURIComponent(alertId)}/archive`,
  },

  resources: {
    inventory: '/resources/inventory',
    stockTransactions: '/resources/stock-transactions',
  },

  operations: {
    shelters: '/operations/shelters',
    sheltersMine: '/operations/shelters/mine',
    shelter: (id: string) =>
      `/operations/shelters/${encodeURIComponent(id)}`,
    shelterCapacity: (id: string) =>
      `/operations/shelters/${encodeURIComponent(id)}/capacity`,
    shelterOpen: (id: string) =>
      `/operations/shelters/${encodeURIComponent(id)}/open`,
    shelterClose: (id: string) =>
      `/operations/shelters/${encodeURIComponent(id)}/close`,
    volunteers: '/operations/volunteers',
    volunteerMe: '/operations/volunteers/me',
    volunteerMeStatus: '/operations/volunteers/me/status',
    volunteerAssignments: '/operations/volunteers/me/assignments',
    volunteerVerify: (id: string) =>
      `/operations/volunteers/${encodeURIComponent(id)}/verify`,
    volunteerReview: (id: string) =>
      `/operations/volunteers/${encodeURIComponent(id)}/review`,
    volunteerReject: (id: string) =>
      `/operations/volunteers/${encodeURIComponent(id)}/reject`,
    volunteerSuspend: (id: string) =>
      `/operations/volunteers/${encodeURIComponent(id)}/suspend`,
    volunteerRegister: '/operations/volunteers',
    tasks: '/operations/tasks',
    taskAssign: (id: string) =>
      `/operations/tasks/${encodeURIComponent(id)}/assign`,
    taskCancel: (id: string) =>
      `/operations/tasks/${encodeURIComponent(id)}/cancel`,
    opportunities: '/operations/opportunities',
    opportunity: (id: string) =>
      `/operations/opportunities/${encodeURIComponent(id)}`,
    opportunityAccept: (id: string) =>
      `/operations/opportunities/${encodeURIComponent(id)}/accept`,
    opportunityAssignments: (id: string) =>
      `/operations/opportunities/${encodeURIComponent(id)}/assignments`,
    opportunitySubmitReview: (id: string) =>
      `/operations/opportunities/${encodeURIComponent(id)}/submit-review`,
    opportunityPublish: (id: string) =>
      `/operations/opportunities/${encodeURIComponent(id)}/publish`,
    opportunityClose: (id: string) =>
      `/operations/opportunities/${encodeURIComponent(id)}/close`,
    shelterAdministrators: (id: string) =>
      `/operations/shelters/${encodeURIComponent(id)}/administrators`,
    shelterAdministrator: (id: string, userId: string) =>
      `/operations/shelters/${encodeURIComponent(id)}/administrators/${encodeURIComponent(userId)}`,
    assignmentsMe: '/operations/opportunities/assignments/me',
    assignmentAccept: (id: string) =>
      `/operations/assignments/${encodeURIComponent(id)}/accept`,
    assignmentDecline: (id: string) =>
      `/operations/assignments/${encodeURIComponent(id)}/decline`,
    assignmentComplete: (id: string) =>
      `/operations/assignments/${encodeURIComponent(id)}/complete`,
    assignmentCancel: (id: string) =>
      `/operations/assignments/${encodeURIComponent(id)}/cancel`,
    assignmentConfirm: (id: string) =>
      `/operations/assignments/${encodeURIComponent(id)}/confirm`,
    assignmentReject: (id: string) =>
      `/operations/assignments/${encodeURIComponent(id)}/reject`,
    assignmentAttendance: (id: string) =>
      `/operations/assignments/${encodeURIComponent(id)}/attendance`,
    assignmentCompleteCoordinator: (id: string) =>
      `/operations/assignments/${encodeURIComponent(id)}/complete-coordinator`,
    skills: '/operations/skills',
  },

  intelligence: {
    recommendations: '/intelligence/recommendations',
    locationSearch: '/intelligence/locations/search',
  },

  notifications: {
    me: '/notifications/me',
    read: (id: string) =>
      `/notifications/${encodeURIComponent(id)}/read`,
    readAll: '/notifications/read-all',
  },
} as const;