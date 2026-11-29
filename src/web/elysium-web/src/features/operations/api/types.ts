export interface OpsPaged<T> {
  items: T[];
  page: number;
  pageSize: number;
  total?: number;
  totalCount?: number;
}

export function pagedTotal<T>(page: OpsPaged<T> | undefined): number {
  if (!page) return 0;
  return page.totalCount ?? page.total ?? page.items.length;
}

export interface ShelterDto {
  id: string;
  name: string;
  address: string;
  latitude: number | null;
  longitude: number | null;
  capacity: number;
  occupancy: number;
  availableSpaces: number;
  status: string;
  crisisEventId: string | null;
  hasAccessibleFacilities: boolean;
  facilities: { id: string; type: string; notes: string | null; isAccessible: boolean }[];
}

export interface InventoryBalance {
  resourceItemId: string;
  inventoryLocationId: string;
  quantityOnHand: number;
  quantityReserved: number;
  availableQuantity: number;
}

export interface StockTransaction {
  id: string;
  resourceItemId: string;
  inventoryLocationId: string;
  transactionType: string | number;
  signedQuantity: number;
  reference: string;
  reason: string | null;
  recordedByUserId: string;
  recordedAtUtc: string;
}

export interface VolunteerSummary {
  id: string;
  fullName: string;
  maskedPhone: string | null;
  verificationStatus: string;
  skills: string[];
}

export interface VolunteerDto {
  id: string;
  userId: string;
  fullName: string;
  email?: string | null;
  phone: string | null;
  verificationStatus: string;
  verifiedAtUtc: string | null;
  area?: string | null;
  experience?: string | null;
  preferredCategories?: string | null;
  emergencyContactName?: string | null;
  emergencyContactPhone?: string | null;
  additionalInfo?: string | null;
  skills: { skillId: string; name: string }[];
  availability: { id: string; fromUtc: string; toUtc: string }[];
}

export interface TaskDto {
  id: string;
  title: string;
  description: string | null;
  requiredSkillId: string | null;
  shelterId: string | null;
  startUtc: string;
  endUtc: string;
  status: string;
  currentAssignment: AssignmentDto | null;
}

export interface AssignmentDto {
  id: string;
  taskId: string;
  volunteerId: string;
  status: string;
  assignedByUserId: string;
  assignedAtUtc: string;
  respondedAtUtc: string | null;
  declineReason: string | null;
  completedAtUtc: string | null;
  completedByUserId: string | null;
  completionNotes: string | null;
  completionEvidenceReference: string | null;
  reference?: string;
  cancelReason?: string | null;
}

export interface MyAssignmentDto {
  assignment: AssignmentDto;
  taskTitle: string;
  startUtc: string;
  endUtc: string;
  category?: string | null;
  reference?: string;
}

export interface ShelterAdministratorDto {
  assignmentId: string;
  shelterId: string;
  userId: string;
  assignedByUserId: string;
  assignedAtUtc: string;
  removedAtUtc: string | null;
  isActive: boolean;
}

export interface IdentityUserListItem {
  userId: string;
  fullName: string;
  email: string | null;
}

export interface IdentityUsersPage {
  pageNumber: number;
  pageSize: number;
  total: number;
  items: IdentityUserListItem[];
}

export interface CreateShelterRequest {
  name: string;
  address?: string;
  latitude?: number;
  longitude?: number;
  capacity: number;
}

export interface OrganisationItem {
  id: string;
  name: string;
}

export interface OrganisationPage {
  pageNumber: number;
  pageSize: number;
  total: number;
  items: OrganisationItem[];
}
