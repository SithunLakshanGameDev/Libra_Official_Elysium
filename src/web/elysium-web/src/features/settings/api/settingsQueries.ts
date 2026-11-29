import { useSyncExternalStore } from 'react';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';

import { apiClient, identitySession } from '../../../api/apiClient';
import { settingsEndpoints } from './settingsEndpoints';
import type {
  ChangePasswordRequest,
  DisplayPreferences,
  UpdateDisplayPreferencesRequest,
  UpdateUserProfileRequest,
  UserProfile,
  UserSession,
} from './settingsTypes';

export const settingsKeys = {
  all: (userId: string | undefined) => ['identity', 'settings', userId] as const,
  profile: (userId: string | undefined) => ['identity', 'settings', userId, 'profile'] as const,
  preferences: (userId: string | undefined) => ['identity', 'settings', userId, 'preferences'] as const,
  sessions: (userId: string | undefined) => ['identity', 'settings', userId, 'sessions'] as const,
};

export function useSignedInAccount() {
  return useSyncExternalStore(identitySession.subscribe, identitySession.getSnapshot);
}

export function useUserProfile() {
  const account = useSignedInAccount();

  return useQuery({
    queryKey: settingsKeys.profile(account?.userId),
    enabled: account !== null,
    retry: false,
    queryFn: ({ signal }) => apiClient.get<UserProfile>(settingsEndpoints.profile, { signal }),
  });
}

export function useUpdateUserProfile() {
  const account = useSignedInAccount();
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (request: UpdateUserProfileRequest) =>
      apiClient.put<UpdateUserProfileRequest, UserProfile>(settingsEndpoints.profile, request),
    onSuccess: (profile) => {
      queryClient.setQueryData(settingsKeys.profile(account?.userId), profile);
    },
  });
}

export function useDisplayPreferences() {
  const account = useSignedInAccount();

  return useQuery({
    queryKey: settingsKeys.preferences(account?.userId),
    enabled: account !== null,
    retry: false,
    queryFn: ({ signal }) => apiClient.get<DisplayPreferences>(settingsEndpoints.preferences, { signal }),
  });
}

export function useUpdateDisplayPreferences() {
  const account = useSignedInAccount();
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (request: UpdateDisplayPreferencesRequest) =>
      apiClient.put<UpdateDisplayPreferencesRequest, DisplayPreferences>(settingsEndpoints.preferences, request),
    onSuccess: (preferences) => {
      queryClient.setQueryData(settingsKeys.preferences(account?.userId), preferences);
    },
  });
}

export function useUserSessions() {
  const account = useSignedInAccount();

  return useQuery({
    queryKey: settingsKeys.sessions(account?.userId),
    enabled: account !== null,
    retry: false,
    staleTime: 0,
    queryFn: ({ signal }) => apiClient.get<UserSession[]>(settingsEndpoints.sessions, { signal }),
  });
}

/** Ends the local session after the server has invalidated every token for this account. */
async function endLocalSession(queryClient: ReturnType<typeof useQueryClient>) {
  queryClient.removeQueries({ queryKey: ['identity'] });
  await identitySession.signOut().catch(() => {});
}

export function useChangePassword() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (request: ChangePasswordRequest) =>
      apiClient.post<ChangePasswordRequest, void>(settingsEndpoints.passwordChanges, request),
    onSuccess: () => endLocalSession(queryClient),
  });
}

export function useRevokeAllSessions() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: () => apiClient.post<Record<string, never>, void>(settingsEndpoints.sessionRevocations, {}),
    onSuccess: () => endLocalSession(queryClient),
  });
}
