import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';

import { apiClient } from '../../../api/apiClient';
import { apiEndpoints } from '../../../api/apiEndpoints';
import { useAccount } from '../../../hooks/useAccount';
import type { AssignmentDto, MyAssignmentDto, OpsPaged } from '../../operations/api/types';

export interface OpportunitySummaryDto {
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

export interface OpportunityDetailDto extends OpportunitySummaryDto {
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

export interface UpsertOpportunityRequest {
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

export interface VolunteerMeStatusDto {
  hasProfile: boolean;
  verificationStatus: string | null;
}

export interface SkillDto {
  id: string;
  name: string;
  description: string | null;
}

function buildOpportunityQuery(params: {
  search?: string;
  category?: string;
  priority?: string;
  availableOnly?: boolean;
  publishStatus?: string;
  page?: number;
  pageSize?: number;
}) {
  const q = new URLSearchParams();
  if (params.search) q.set('search', params.search);
  if (params.category) q.set('category', params.category);
  if (params.priority) q.set('priority', params.priority);
  if (params.availableOnly) q.set('availableOnly', 'true');
  if (params.publishStatus) q.set('publishStatus', params.publishStatus);
  q.set('page', String(params.page ?? 1));
  q.set('pageSize', String(params.pageSize ?? 50));
  const suffix = q.toString();
  return suffix
    ? `${apiEndpoints.operations.opportunities}?${suffix}`
    : apiEndpoints.operations.opportunities;
}

export function useVolunteerMeStatus(enabled = true) {
  const { isSignedIn } = useAccount();
  return useQuery({
    queryKey: ['operations', 'volunteers', 'me', 'status'],
    enabled: enabled && isSignedIn,
    retry: false,
    queryFn: ({ signal }) =>
      apiClient.get<VolunteerMeStatusDto>(
        apiEndpoints.operations.volunteerMeStatus,
        { signal },
      ),
  });
}

export function useOpportunities(
  filters: {
    search?: string;
    category?: string;
    priority?: string;
    availableOnly?: boolean;
    publishStatus?: string;
  },
  enabled = true,
) {
  const { isSignedIn } = useAccount();
  return useQuery({
    queryKey: ['operations', 'opportunities', filters],
    enabled: enabled && isSignedIn,
    queryFn: ({ signal }) =>
      apiClient.get<OpsPaged<OpportunitySummaryDto>>(
        buildOpportunityQuery({ ...filters, pageSize: 50 }),
        { signal },
      ),
  });
}

export function useOpportunity(opportunityId: string | undefined) {
  const { isSignedIn } = useAccount();
  return useQuery({
    queryKey: ['operations', 'opportunities', opportunityId],
    enabled: Boolean(opportunityId) && isSignedIn,
    queryFn: ({ signal }) =>
      apiClient.get<OpportunityDetailDto>(
        apiEndpoints.operations.opportunity(opportunityId!),
        { signal },
      ),
  });
}

export function useMyOpportunityAssignments(enabled = true) {
  const { isSignedIn } = useAccount();
  return useQuery({
    queryKey: ['operations', 'opportunities', 'assignments', 'me'],
    enabled: enabled && isSignedIn,
    queryFn: ({ signal }) =>
      apiClient.get<MyAssignmentDto[]>(apiEndpoints.operations.assignmentsMe, {
        signal,
      }),
  });
}

export function useOpportunityAssignments(
  opportunityId: string | undefined,
  enabled = true,
) {
  const { isSignedIn } = useAccount();
  return useQuery({
    queryKey: ['operations', 'opportunities', opportunityId, 'assignments'],
    enabled: Boolean(opportunityId) && isSignedIn && enabled,
    queryFn: ({ signal }) =>
      apiClient.get<OpsPaged<AssignmentDto>>(
        `${apiEndpoints.operations.opportunityAssignments(opportunityId!)}?page=1&pageSize=100`,
        { signal },
      ),
  });
}

export function useSkills(enabled = true) {
  const { isSignedIn } = useAccount();
  return useQuery({
    queryKey: ['operations', 'skills'],
    enabled: enabled && isSignedIn,
    queryFn: ({ signal }) =>
      apiClient.get<OpsPaged<SkillDto>>(
        `${apiEndpoints.operations.skills}?page=1&pageSize=100`,
        { signal },
      ),
  });
}

export function useOpportunityMutations() {
  const queryClient = useQueryClient();
  const invalidate = () => {
    void queryClient.invalidateQueries({ queryKey: ['operations', 'opportunities'] });
    void queryClient.invalidateQueries({
      queryKey: ['operations', 'opportunities', 'assignments', 'me'],
    });
  };

  const create = useMutation({
    mutationFn: (body: UpsertOpportunityRequest) =>
      apiClient.post(apiEndpoints.operations.opportunities, body),
    onSuccess: invalidate,
  });

  const update = useMutation({
    mutationFn: ({
      id,
      body,
    }: {
      id: string;
      body: UpsertOpportunityRequest;
    }) =>
      apiClient.put(apiEndpoints.operations.opportunity(id), body),
    onSuccess: invalidate,
  });

  const accept = useMutation({
    mutationFn: (id: string) =>
      apiClient.post(apiEndpoints.operations.opportunityAccept(id), {}),
    onSuccess: invalidate,
  });

  const submitReview = useMutation({
    mutationFn: (id: string) =>
      apiClient.post(apiEndpoints.operations.opportunitySubmitReview(id), {}),
    onSuccess: invalidate,
  });

  const publish = useMutation({
    mutationFn: (id: string) =>
      apiClient.post(apiEndpoints.operations.opportunityPublish(id), {}),
    onSuccess: invalidate,
  });

  const close = useMutation({
    mutationFn: (id: string) =>
      apiClient.post(apiEndpoints.operations.opportunityClose(id), {}),
    onSuccess: invalidate,
  });

  const cancelAssignment = useMutation({
    mutationFn: ({
      assignmentId,
      reason,
    }: {
      assignmentId: string;
      reason: string;
    }) =>
      apiClient.post(apiEndpoints.operations.assignmentCancel(assignmentId), {
        reason,
      }),
    onSuccess: invalidate,
  });

  const confirmAssignment = useMutation({
    mutationFn: (assignmentId: string) =>
      apiClient.post(apiEndpoints.operations.assignmentConfirm(assignmentId), {}),
    onSuccess: invalidate,
  });

  const rejectAssignment = useMutation({
    mutationFn: ({
      assignmentId,
      reason,
    }: {
      assignmentId: string;
      reason: string;
    }) =>
      apiClient.post(apiEndpoints.operations.assignmentReject(assignmentId), {
        reason,
      }),
    onSuccess: invalidate,
  });

  const recordAttendance = useMutation({
    mutationFn: ({
      assignmentId,
      attended,
    }: {
      assignmentId: string;
      attended: boolean;
    }) =>
      apiClient.post(
        apiEndpoints.operations.assignmentAttendance(assignmentId),
        { attended },
      ),
    onSuccess: invalidate,
  });

  const completeCoordinator = useMutation({
    mutationFn: ({
      assignmentId,
      notes,
    }: {
      assignmentId: string;
      notes?: string;
    }) =>
      apiClient.post(
        apiEndpoints.operations.assignmentCompleteCoordinator(assignmentId),
        { notes },
      ),
    onSuccess: invalidate,
  });

  return {
    create,
    update,
    accept,
    submitReview,
    publish,
    close,
    cancelAssignment,
    confirmAssignment,
    rejectAssignment,
    recordAttendance,
    completeCoordinator,
  };
}