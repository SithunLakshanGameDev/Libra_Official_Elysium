import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';

import { apiClient } from '../../../api/apiClient';
import { apiEndpoints } from '../../../api/apiEndpoints';
import { useAccount } from '../../../hooks/useAccount';

export interface IncidentDto {
  id: string;
  name: string;
  description: string;
  category: string;
  severity: string;
  status: string;
  startedAtUtc: string;
  endedAtUtc: string | null;
  createdAtUtc: string;
  updatedAtUtc: string;
  createdByUserId: string;
  rowVersion: string;
}

export interface CreateIncidentRequest {
  name: string;
  description: string;
  category: string;
  severity: string;
  startedAtUtc: string;
}

export interface TransitionIncidentStatusRequest {
  toStatus: string;
  reason?: string;
  rowVersion?: string;
}

export interface AffectedAreaDto {
  id: string;
  incidentId: string;
  title: string;
  description: string;
  severity: string;
  status: string;
  isPublic: boolean;
  latitude: number;
  longitude: number;
  radiusMetres: number;
  createdByUserId: string;
  createdAtUtc: string;
  updatedAtUtc: string;
  rowVersion: string;
}

export interface UpsertAffectedAreaRequest {
  title: string;
  description: string;
  severity: string;
  latitude: number;
  longitude: number;
  radiusMetres: number;
  isPublic: boolean;
  status?: string;
  rowVersion?: string;
}

export interface AlertDto {
  id: string;
  crisisId: string | null;
  title: string;
  body: string;
  category: string;
  severity: string;
  affectedAreaIds: string[];
  locationText: string | null;
  issuingAuthority: string | null;
  publishedAtUtc: string | null;
  expiresAtUtc: string | null;
  status: string;
  createdByUserId: string;
  createdAtUtc: string;
  updatedAtUtc: string;
  rowVersion: string;
}

export interface UpsertAlertRequest {
  crisisId?: string;
  title: string;
  body: string;
  category: string;
  severity: string;
  affectedAreaIds?: string[];
  locationText?: string;
  issuingAuthority?: string;
  expiresAtUtc?: string;
  rowVersion?: string;
}

export interface PublicAlertDto {
  id: string;
  crisisId: string | null;
  title: string;
  body: string;
  category: string;
  severity: string;
  affectedAreaIds: string[];
  locationText: string | null;
  issuingAuthority: string | null;
  publishedAtUtc: string | null;
  expiresAtUtc: string | null;
}

export function usePublicAlerts(enabled = true) {
  return useQuery({
    queryKey: ['public', 'alerts'],
    enabled,
    retry: false,
    queryFn: ({ signal }) =>
      apiClient.get<PublicAlertDto[]>(apiEndpoints.public.alerts, { signal }),
  });
}

export function useIncidents(enabled = true) {
  const { isSignedIn } = useAccount();
  return useQuery({
    queryKey: ['assistance', 'incidents'],
    enabled: enabled && isSignedIn,
    queryFn: ({ signal }) =>
      apiClient.get<IncidentDto[]>(apiEndpoints.assistance.incidents, {
        signal,
      }),
  });
}

export function useIncidentMutations() {
  const queryClient = useQueryClient();
  const invalidate = () => {
    void queryClient.invalidateQueries({ queryKey: ['assistance', 'incidents'] });
  };

  const create = useMutation({
    mutationFn: (body: CreateIncidentRequest) =>
      apiClient.post(apiEndpoints.assistance.incidents, body),
    onSuccess: invalidate,
  });

  const transition = useMutation({
    mutationFn: ({
      id,
      body,
    }: {
      id: string;
      body: TransitionIncidentStatusRequest;
    }) =>
      apiClient.post(apiEndpoints.assistance.incidentStatus(id), body),
    onSuccess: invalidate,
  });

  return { create, transition };
}

export function useAffectedAreas(incidentId: string | undefined, enabled = true) {
  const { isSignedIn } = useAccount();
  return useQuery({
    queryKey: ['assistance', 'incidents', incidentId, 'affected-areas'],
    enabled: Boolean(incidentId) && isSignedIn && enabled,
    queryFn: ({ signal }) =>
      apiClient.get<AffectedAreaDto[]>(
        apiEndpoints.assistance.incidentAffectedAreas(incidentId!),
        { signal },
      ),
  });
}

export function useAffectedAreaMutations(incidentId: string) {
  const queryClient = useQueryClient();
  const invalidate = () => {
    void queryClient.invalidateQueries({
      queryKey: ['assistance', 'incidents', incidentId, 'affected-areas'],
    });
  };

  const create = useMutation({
    mutationFn: (body: UpsertAffectedAreaRequest) =>
      apiClient.post(
        apiEndpoints.assistance.incidentAffectedAreas(incidentId),
        body,
      ),
    onSuccess: invalidate,
  });

  return { create };
}

export function useAlerts(enabled = true) {
  const { isSignedIn } = useAccount();
  return useQuery({
    queryKey: ['assistance', 'alerts'],
    enabled: enabled && isSignedIn,
    queryFn: ({ signal }) =>
      apiClient.get<AlertDto[]>(apiEndpoints.assistance.alerts, { signal }),
  });
}

export function useAlertMutations() {
  const queryClient = useQueryClient();
  const invalidate = () => {
    void queryClient.invalidateQueries({ queryKey: ['assistance', 'alerts'] });
    void queryClient.invalidateQueries({ queryKey: ['public', 'alerts'] });
  };

  const create = useMutation({
    mutationFn: (body: UpsertAlertRequest) =>
      apiClient.post(apiEndpoints.assistance.alerts, body),
    onSuccess: invalidate,
  });

  const update = useMutation({
    mutationFn: ({ id, body }: { id: string; body: UpsertAlertRequest }) =>
      apiClient.put(apiEndpoints.assistance.alert(id), body),
    onSuccess: invalidate,
  });

  const publish = useMutation({
    mutationFn: (id: string) =>
      apiClient.post(apiEndpoints.assistance.alertPublish(id), {}),
    onSuccess: invalidate,
  });

  const archive = useMutation({
    mutationFn: (id: string) =>
      apiClient.post(apiEndpoints.assistance.alertArchive(id), {}),
    onSuccess: invalidate,
  });

  return { create, update, publish, archive };
}