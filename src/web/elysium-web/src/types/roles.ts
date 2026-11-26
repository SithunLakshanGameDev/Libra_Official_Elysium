export const appRoles = [
  'Citizen',
  'Coordinator',
  'ResourceManager',
  'OperationsOfficer',
  'IntelligenceAnalyst',
  'Administrator',
] as const;

export type AppRole = (typeof appRoles)[number];

export const roleLabels: Record<AppRole, string> = {
  Citizen: 'Citizen',
  Coordinator: 'Coordinator',
  ResourceManager: 'Resource Manager',
  OperationsOfficer: 'Operations Officer',
  IntelligenceAnalyst: 'Intelligence Analyst',
  Administrator: 'Administrator',
};