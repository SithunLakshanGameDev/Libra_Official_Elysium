import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';

import { apiClient } from '../../../api/apiClient';
import { apiEndpoints } from '../../../api/apiEndpoints';
import { useAccount } from '../../../hooks/useAccount';
import type { UserNotification } from '../types';

export const notificationKeys = {
  all: ['notifications'] as const,
  inbox: (userId: string | null) => ['notifications', 'inbox', userId] as const,
};

interface NotificationDto {
  id: string;
  type: string;
  title: string;
  body: string;
  link: string | null;
  createdAtUtc: string;
  isRead: boolean;
}

function mapNotification(dto: NotificationDto): UserNotification {
  return {
    id: dto.id,
    type: dto.type,
    title: dto.title,
    body: dto.body,
    link: dto.link,
    createdAtUtc: dto.createdAtUtc,
    isRead: dto.isRead,
  };
}

export function useNotificationsInbox(options?: { poll?: boolean }) {
  const { isSignedIn, userId } = useAccount();
  const poll = options?.poll !== false;

  return useQuery({
    queryKey: notificationKeys.inbox(userId),
    enabled: isSignedIn,
    queryFn: async ({ signal }) => {
      const rows = await apiClient.get<NotificationDto[]>(
        apiEndpoints.notifications.me,
        { signal },
      );
      return rows.map(mapNotification);
    },
    refetchInterval: poll && isSignedIn ? 60_000 : false,
  });
}

export function useUnreadNotificationCount() {
  const inbox = useNotificationsInbox();
  const unread = inbox.data?.filter((item) => !item.isRead).length ?? 0;

  return {
    unreadCount: unread,
    hasUnread: unread > 0,
    isLoading: inbox.isLoading,
  };
}

export function useMarkNotificationRead() {
  const queryClient = useQueryClient();
  const { userId } = useAccount();

  return useMutation({
    mutationFn: (id: string) =>
      apiClient.post(apiEndpoints.notifications.read(id), {}),
    onSuccess: () => {
      void queryClient.invalidateQueries({
        queryKey: notificationKeys.inbox(userId),
      });
    },
  });
}

export function useMarkAllNotificationsRead() {
  const queryClient = useQueryClient();
  const { userId } = useAccount();

  return useMutation({
    mutationFn: () =>
      apiClient.post(apiEndpoints.notifications.readAll, {}),
    onSuccess: () => {
      void queryClient.invalidateQueries({
        queryKey: notificationKeys.inbox(userId),
      });
    },
  });
}