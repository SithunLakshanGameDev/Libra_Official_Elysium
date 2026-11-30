/** Backend Identity roles (Elysium.Identity.Application.Authorization.IdentityRoles). */
export const appRoles = [
  'Citizen',
  'EmergencyCoordinator',
  'CaseManager',
  'LogisticsManager',
  'ShelterAdministrator',
  'VolunteerCoordinator',
  'PartnerOfficer',
  'SystemAdministrator',
] as const;

export type AppRole = (typeof appRoles)[number];

export const roleLabels: Record<AppRole, string> = {
  Citizen: 'Citizen',
  EmergencyCoordinator: 'Emergency Coordinator',
  CaseManager: 'Case Manager',
  LogisticsManager: 'Logistics Manager',
  ShelterAdministrator: 'Shelter Administrator',
  VolunteerCoordinator: 'Volunteer Coordinator',
  PartnerOfficer: 'Partner Officer',
  SystemAdministrator: 'System Administrator',
};

export function resolveAppRole(roles: string[] | undefined): AppRole {
  if (!roles?.length) return 'Citizen';

  const priority: AppRole[] = [
    'SystemAdministrator',
    'EmergencyCoordinator',
    'CaseManager',
    'LogisticsManager',
    'ShelterAdministrator',
    'VolunteerCoordinator',
    'PartnerOfficer',
    'Citizen',
  ];

  for (const role of priority) {
    if (roles.includes(role)) return role;
  }

  return 'Citizen';
}

export function hasAnyRole(
  accountRoles: string[] | undefined,
  required: readonly AppRole[],
): boolean {
  if (!accountRoles?.length) return false;
  return required.some((role) => accountRoles.includes(role));
}

/** Roles that can open staff operations views. */
export const staffRoles: readonly AppRole[] = [
  'EmergencyCoordinator',
  'CaseManager',
  'LogisticsManager',
  'ShelterAdministrator',
  'VolunteerCoordinator',
  'PartnerOfficer',
  'SystemAdministrator',
];

export const shelterManageRoles: readonly AppRole[] = [
  'ShelterAdministrator',
  'SystemAdministrator',
];

export const volunteerManageRoles: readonly AppRole[] = [
  'VolunteerCoordinator',
  'SystemAdministrator',
];

export const logisticsRoles: readonly AppRole[] = [
  'LogisticsManager',
  'SystemAdministrator',
  'PartnerOfficer',
  'EmergencyCoordinator',
  'CaseManager',
];

export const emergencyCoordinationRoles: readonly AppRole[] = [
  'EmergencyCoordinator',
  'SystemAdministrator',
];

/** True when every assigned role is a staff operations role (no Citizen). */
export function hasOnlyStaffRoles(accountRoles: string[] | undefined): boolean {
  if (!accountRoles?.length) return false;
  return accountRoles.every((role) =>
    staffRoles.includes(role as AppRole),
  );
}
