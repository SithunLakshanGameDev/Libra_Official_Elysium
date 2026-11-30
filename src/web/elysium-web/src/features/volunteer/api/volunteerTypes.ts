import type { AssignmentDto, MyAssignmentDto, OpsPaged } from '../../operations/api/types';

export type { AssignmentDto, MyAssignmentDto, OpsPaged };

export interface OpportunitySummary {
  id: string;
  title: string;
  category: string | null;
  priority: string;
  capacity: number;
  heldCount: number;
  availableSeats: number;
  startUtc: string;
  endUtc: string;
  publishStatus: string;
  locationName: string | null;
  shelterId: string | null;
  requiredSkillId: string | null;
}

export interface OpportunityDetail extends OpportunitySummary {
  description: string | null;
  source: string;
  latitude: number | null;
  longitude: number | null;
  reportingInstructions: string | null;
  requiredSkillIds: string[];
  organisationId: string | null;
  crisisId: string | null;
  coordinatorUserId: string | null;
  legacyStatus: string | null;
}

export interface VolunteerMeStatus {
  hasProfile: boolean;
  verificationStatus: string | null;
}

export interface UpsertOpportunityBody {
  title: string;
  description?: string;
  category?: string;
  priority: string;
  capacity: number;
  requiredSkillId?: string;
  requiredSkillIds?: string[];
  shelterId?: string;
  startUtc: string;
  endUtc: string;
  locationName?: string;
  latitude?: number;
  longitude?: number;
  reportingInstructions?: string;
  organisationId?: string;
  crisisId?: string;
}

export interface SkillOption {
  id: string;
  name: string;
  description: string | null;
}

export interface RegisterVolunteerBody {
  fullName: string;
  phone?: string;
  email?: string;
  area?: string;
  experience?: string;
  preferredCategories?: string;
  emergencyContactName?: string;
  emergencyContactPhone?: string;
  additionalInfo?: string;
}

export type AssignmentTab = 'pending' | 'confirmed' | 'history';

const pendingStatuses = new Set([
  'PendingConfirmation',
  'InfoRequested',
]);

const confirmedStatuses = new Set(['Confirmed']);

export function assignmentTabForStatus(status: string): AssignmentTab {
  if (pendingStatuses.has(status)) return 'pending';
  if (confirmedStatuses.has(status)) return 'confirmed';
  return 'history';
}

export function assignmentCanVolunteerCancel(
  status: string,
  startUtc: string,
  now: Date = new Date(),
): boolean {
  if (!pendingStatuses.has(status) && status !== 'Confirmed') {
    return false;
  }
  return new Date(startUtc) > now;
}