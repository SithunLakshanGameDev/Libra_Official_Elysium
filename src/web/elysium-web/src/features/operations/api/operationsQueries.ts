import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';

import { apiClient } from '../../../api/apiClient';
import { apiEndpoints } from '../../../api/apiEndpoints';
import { useAccount } from '../../../hooks/useAccount';
import type {
  CreateShelterRequest,
  IdentityUsersPage,
  InventoryBalance,
  MyAssignmentDto,
  OpsPaged,
  OrganisationPage,
  ShelterAdministratorDto,
  ShelterDto,
  StockTransaction,
  TaskDto,
  VolunteerDto,
  VolunteerSummary,
} from './types';

export function useMyShelters(enabled = true) {
  const { isSignedIn } = useAccount();
  return useQuery({
    queryKey: ['operations', 'shelters', 'mine'],
    enabled: enabled && isSignedIn,
    queryFn: ({ signal }) =>
      apiClient.get<OpsPaged<ShelterDto>>(
        `${apiEndpoints.operations.sheltersMine}?page=1&pageSize=100`,
        { signal },
      ),
  });
}

export function useShelters(enabled = true) {
  const { isSignedIn } = useAccount();
  return useQuery({
    queryKey: ['operations', 'shelters'],
    enabled: enabled && isSignedIn,
    queryFn: ({ signal }) =>
      apiClient.get<OpsPaged<ShelterDto>>(
        `${apiEndpoints.operations.shelters}?page=1&pageSize=100`,
        { signal },
      ),
  });
}

export function useShelter(shelterId: string | undefined) {
  const { isSignedIn } = useAccount();
  return useQuery({
    queryKey: ['operations', 'shelters', shelterId],
    enabled: Boolean(shelterId) && isSignedIn,
    queryFn: ({ signal }) =>
      apiClient.get<ShelterDto>(
        apiEndpoints.operations.shelter(shelterId!),
        { signal },
      ),
  });
}

export function useInventory(enabled = true) {
  const { isSignedIn } = useAccount();
  return useQuery({
    queryKey: ['resources', 'inventory'],
    enabled: enabled && isSignedIn,
    queryFn: ({ signal }) =>
      apiClient.get<OpsPaged<InventoryBalance>>(
        `${apiEndpoints.resources.inventory}?page=1&pageSize=100`,
        { signal },
      ),
  });
}

export function useStockTransactions(enabled = true) {
  const { isSignedIn } = useAccount();
  return useQuery({
    queryKey: ['resources', 'stock-transactions'],
    enabled: enabled && isSignedIn,
    queryFn: ({ signal }) =>
      apiClient.get<OpsPaged<StockTransaction>>(
        `${apiEndpoints.resources.stockTransactions}?page=1&pageSize=100`,
        { signal },
      ),
  });
}

export function useVolunteers(enabled = true) {
  const { isSignedIn } = useAccount();
  return useQuery({
    queryKey: ['operations', 'volunteers'],
    enabled: enabled && isSignedIn,
    queryFn: ({ signal }) =>
      apiClient.get<OpsPaged<VolunteerSummary>>(
        `${apiEndpoints.operations.volunteers}?page=1&pageSize=100`,
        { signal },
      ),
  });
}

export function useMyVolunteerProfile(enabled = true) {
  const { isSignedIn } = useAccount();
  return useQuery({
    queryKey: ['operations', 'volunteers', 'me'],
    enabled: enabled && isSignedIn,
    retry: false,
    queryFn: ({ signal }) =>
      apiClient.get<VolunteerDto>(apiEndpoints.operations.volunteerMe, {
        signal,
      }),
  });
}

export function useMyAssignments(enabled = true) {
  const { isSignedIn } = useAccount();
  return useQuery({
    queryKey: ['operations', 'volunteers', 'me', 'assignments'],
    enabled: enabled && isSignedIn,
    retry: false,
    queryFn: ({ signal }) =>
      apiClient.get<MyAssignmentDto[]>(
        apiEndpoints.operations.volunteerAssignments,
        { signal },
      ),
  });
}

export function useTasks(enabled = true) {
  const { isSignedIn } = useAccount();
  return useQuery({
    queryKey: ['operations', 'tasks'],
    enabled: enabled && isSignedIn,
    queryFn: ({ signal }) =>
      apiClient.get<OpsPaged<TaskDto>>(
        `${apiEndpoints.operations.tasks}?page=1&pageSize=100`,
        { signal },
      ),
  });
}

export function useOrganisations(enabled = true) {
  const { isSignedIn } = useAccount();
  return useQuery({
    queryKey: ['identity', 'organisations', 'ops'],
    enabled: enabled && isSignedIn,
    queryFn: ({ signal }) =>
      apiClient.get<OrganisationPage>(
        `${apiEndpoints.identity.organisations}?page=1&pageSize=50`,
        { signal },
      ),
  });
}

export function useShelterMutations(shelterId: string) {
  const queryClient = useQueryClient();
  const invalidate = () => {
    void queryClient.invalidateQueries({ queryKey: ['operations', 'shelters'] });
  };

  const open = useMutation({
    mutationFn: () =>
      apiClient.post(apiEndpoints.operations.shelterOpen(shelterId), {}),
    onSuccess: invalidate,
  });

  const close = useMutation({
    mutationFn: () =>
      apiClient.post(apiEndpoints.operations.shelterClose(shelterId), {}),
    onSuccess: invalidate,
  });

  const capacity = useMutation({
    mutationFn: (nextCapacity: number) =>
      apiClient.put(apiEndpoints.operations.shelterCapacity(shelterId), {
        capacity: nextCapacity,
      }),
    onSuccess: invalidate,
  });

  return { open, close, capacity };
}

export function useVolunteerMutations() {
  const queryClient = useQueryClient();
  const invalidate = () => {
    void queryClient.invalidateQueries({ queryKey: ['operations', 'volunteers'] });
  };

  const review = useMutation({
    mutationFn: (id: string) =>
      apiClient.post(apiEndpoints.operations.volunteerReview(id), {}),
    onSuccess: invalidate,
  });

  const verify = useMutation({
    mutationFn: (id: string) =>
      apiClient.post(apiEndpoints.operations.volunteerVerify(id), {}),
    onSuccess: invalidate,
  });

  const suspend = useMutation({
    mutationFn: ({ id, reason }: { id: string; reason: string }) =>
      apiClient.post(apiEndpoints.operations.volunteerSuspend(id), { reason }),
    onSuccess: invalidate,
  });

  const reject = useMutation({
    mutationFn: ({ id, reason }: { id: string; reason: string }) =>
      apiClient.post(apiEndpoints.operations.volunteerReject(id), { reason }),
    onSuccess: invalidate,
  });

  const register = useMutation({
    mutationFn: (body: {
      fullName: string;
      phone?: string;
      email?: string;
      area?: string;
      experience?: string;
      preferredCategories?: string;
      emergencyContactName?: string;
      emergencyContactPhone?: string;
      additionalInfo?: string;
    }) => apiClient.post(apiEndpoints.operations.volunteers, body),
    onSuccess: () => {
      void queryClient.invalidateQueries({
        queryKey: ['operations', 'volunteers', 'me'],
      });
    },
  });

  return { review, verify, suspend, reject, register };
}

export function useShelterAdministrators(shelterId: string | undefined) {
  const { isSignedIn } = useAccount();
  return useQuery({
    queryKey: ['operations', 'shelters', shelterId, 'administrators'],
    enabled: Boolean(shelterId) && isSignedIn,
    queryFn: ({ signal }) =>
      apiClient.get<ShelterAdministratorDto[]>(
        apiEndpoints.operations.shelterAdministrators(shelterId!),
        { signal },
      ),
  });
}

export function useShelterAdminCandidates(enabled = true) {
  const { isSignedIn } = useAccount();
  return useQuery({
    queryKey: ['identity', 'users', 'ShelterAdministrator'],
    enabled: enabled && isSignedIn,
    queryFn: ({ signal }) =>
      apiClient.get<IdentityUsersPage>(
        `${apiEndpoints.identity.users}?role=ShelterAdministrator&page=1&pageSize=100`,
        { signal },
      ),
  });
}

export function useShelterCatalogMutations() {
  const queryClient = useQueryClient();
  const invalidate = () => {
    void queryClient.invalidateQueries({ queryKey: ['operations', 'shelters'] });
  };

  const create = useMutation({
    mutationFn: (body: CreateShelterRequest) =>
      apiClient.post(apiEndpoints.operations.shelters, body),
    onSuccess: invalidate,
  });

  return { create };
}

export function useShelterAdministratorMutations(shelterId: string) {
  const queryClient = useQueryClient();
  const invalidate = () => {
    void queryClient.invalidateQueries({
      queryKey: ['operations', 'shelters', shelterId, 'administrators'],
    });
  };

  const assign = useMutation({
    mutationFn: (userId: string) =>
      apiClient.post(apiEndpoints.operations.shelterAdministrators(shelterId), {
        userId,
      }),
    onSuccess: invalidate,
  });

  const remove = useMutation({
    mutationFn: (userId: string) =>
      apiClient.delete(
        apiEndpoints.operations.shelterAdministrator(shelterId, userId),
      ),
    onSuccess: invalidate,
  });

  return { assign, remove };
}

export function useTaskMutations() {
  const queryClient = useQueryClient();
  const invalidate = () => {
    void queryClient.invalidateQueries({ queryKey: ['operations', 'tasks'] });
    void queryClient.invalidateQueries({
      queryKey: ['operations', 'volunteers', 'me', 'assignments'],
    });
  };

  const assign = useMutation({
    mutationFn: ({ taskId, volunteerId }: { taskId: string; volunteerId: string }) =>
      apiClient.post(apiEndpoints.operations.taskAssign(taskId), { volunteerId }),
    onSuccess: invalidate,
  });

  const cancel = useMutation({
    mutationFn: (taskId: string) =>
      apiClient.post(apiEndpoints.operations.taskCancel(taskId), {}),
    onSuccess: invalidate,
  });

  const accept = useMutation({
    mutationFn: (assignmentId: string) =>
      apiClient.post(apiEndpoints.operations.assignmentAccept(assignmentId), {}),
    onSuccess: invalidate,
  });

  const decline = useMutation({
    mutationFn: ({
      assignmentId,
      reason,
    }: {
      assignmentId: string;
      reason: string;
    }) =>
      apiClient.post(apiEndpoints.operations.assignmentDecline(assignmentId), {
        reason,
      }),
    onSuccess: invalidate,
  });

  const complete = useMutation({
    mutationFn: ({
      assignmentId,
      notes,
    }: {
      assignmentId: string;
      notes?: string;
    }) =>
      apiClient.post(apiEndpoints.operations.assignmentComplete(assignmentId), {
        notes,
      }),
    onSuccess: invalidate,
  });

  return { assign, cancel, accept, decline, complete };
}
