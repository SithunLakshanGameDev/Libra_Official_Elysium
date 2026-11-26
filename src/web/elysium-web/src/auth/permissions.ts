/**
 * Operation-level permissions. These strings are TEMPORARY frontend names: the
 * Identity Service owns the final list (see CONTRACT_NOTES.md). The interface
 * only uses them to decide what to show; the backend authorises every call.
 */
export const permissions = {
  // Citizen
  assistanceCreate: 'assistance.requests.create',
  assistanceReadOwn: 'assistance.requests.read.own',

  // Coordinator
  assistanceReadQueue: 'assistance.requests.read.queue',
  assistanceReview: 'assistance.requests.review',
  assistanceAssign: 'assistance.requests.assign',

  // Resource manager
  resourcesInventoryRead: 'resources.inventory.read',
  resourcesInventoryManage: 'resources.inventory.manage',
  resourcesAllocationsReview: 'resources.allocations.review',
  resourcesShortagesManage: 'resources.shortages.manage',

  // Operations officer
  operationsSheltersManage: 'operations.shelters.manage',
  operationsVolunteersManage: 'operations.volunteers.manage',
  operationsAssignmentsManage: 'operations.assignments.manage',
  operationsUpdatesPublish: 'operations.updates.publish',

  // Intelligence analyst
  intelligenceRecommendationsRead: 'intelligence.recommendations.read',
  intelligenceInsightsRead: 'intelligence.insights.read',
  intelligenceNotificationsRead: 'intelligence.notifications.read',

  // Shared and administrative
  auditRead: 'audit.read',
  adminUsersManage: 'admin.users.manage',
  adminRolesManage: 'admin.roles.manage',
  adminContentGovern: 'admin.content.govern',
  adminSystemConfigure: 'admin.system.configure',
  newsManage: 'news.manage',
} as const;

export type AppPermission = (typeof permissions)[keyof typeof permissions];

const knownPermissions = new Set<string>(Object.values(permissions));

export function isAppPermission(value: string): value is AppPermission {
  return knownPermissions.has(value);
}
