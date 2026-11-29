import { Bell, CheckCheck, ExternalLink } from 'lucide-react';
import {
  Alert,
  Box,
  Button,
  LinearProgress,
  Paper,
  Typography,
} from '@mui/material';
import { Link as RouterLink } from 'react-router-dom';

import { LoadingState } from '../../../components/feedback/LoadingState';
import { PageLayout } from '../../../components/layout/PageLayout';
import { PageHeader } from '../../../components/layout/PageHeader';
import { EmptyState } from '../../../components/page/EmptyState';
import { PageCard } from '../../../components/page/PageCard';
import { StatusBadge } from '../../../components/page/StatusBadge';
import { interactiveTransitionSx } from '../../../theme/motion';
import { cardSurfaceSx } from '../../../theme/surfaces';
import { themeTokens } from '../../../theme/tokens';
import {
  useMarkAllNotificationsRead,
  useMarkNotificationRead,
  useNotificationsInbox,
} from '../api/notificationsApi';
import type { UserNotification } from '../types';

function formatWhen(iso: string) {
  const date = new Date(iso);
  if (Number.isNaN(date.getTime())) return iso;
  return date.toLocaleString(undefined, {
    dateStyle: 'medium',
    timeStyle: 'short',
  });
}

function notificationLinkTo(link: string | null) {
  if (!link) return null;
  if (link.startsWith('http://') || link.startsWith('https://')) {
    return link;
  }
  return link.startsWith('/') ? link : `/${link}`;
}

function NotificationRow({
  item,
  onMarkRead,
  isMarking,
}: {
  item: UserNotification;
  onMarkRead: (id: string) => void;
  isMarking: boolean;
}) {
  const destination = notificationLinkTo(item.link);

  return (
    <Paper
      component="li"
      elevation={0}
      sx={{
        ...cardSurfaceSx,
        display: 'grid',
        gap: 1,
        p: 2,
        borderColor: item.isRead
          ? themeTokens.color.line.default
          : themeTokens.color.brand.tealSoft,
        backgroundColor: item.isRead
          ? 'var(--panel-bg-strong)'
          : 'var(--text-inverse)',
      }}
    >
      <Box
        sx={{
          display: 'flex',
          flexWrap: 'wrap',
          alignItems: 'flex-start',
          justifyContent: 'space-between',
          gap: 1,
        }}
      >
        <Box sx={{ minWidth: 0, flex: '1 1 12rem' }}>
          <Typography
            sx={{
              color: themeTokens.color.ink[900],
              fontSize: '0.95rem',
              fontWeight: 700,
              lineHeight: 1.3,
            }}
          >
            {item.title}
          </Typography>
          <Typography
            sx={{
              mt: 0.5,
              color: themeTokens.color.ink[600],
              fontSize: '0.82rem',
              lineHeight: 1.45,
            }}
          >
            {item.body || '—'}
          </Typography>
        </Box>
        <Box
          sx={{
            display: 'flex',
            flexWrap: 'wrap',
            alignItems: 'center',
            gap: 1,
          }}
        >
          {!item.isRead ? (
            <StatusBadge label="Unread" tone="info" />
          ) : (
            <StatusBadge label="Read" tone="neutral" />
          )}
          <Typography
            component="time"
            dateTime={item.createdAtUtc}
            sx={{
              color: themeTokens.color.ink[500],
              fontSize: '0.72rem',
              whiteSpace: 'nowrap',
            }}
          >
            {formatWhen(item.createdAtUtc)}
          </Typography>
        </Box>
      </Box>

      <Box
        sx={{
          display: 'flex',
          flexWrap: 'wrap',
          alignItems: 'center',
          gap: 1,
        }}
      >
        {destination &&
          (destination.startsWith('http') ? (
            <Button
              component="a"
              href={destination}
              target="_blank"
              rel="noopener noreferrer"
              size="small"
              endIcon={<ExternalLink size={14} strokeWidth={1.75} />}
              sx={{ minHeight: 40, ...interactiveTransitionSx }}
            >
              Open link
            </Button>
          ) : (
            <Button
              component={RouterLink}
              to={destination}
              size="small"
              endIcon={<ExternalLink size={14} strokeWidth={1.75} />}
              sx={{ minHeight: 40, ...interactiveTransitionSx }}
            >
              Open
            </Button>
          ))}
        {!item.isRead && (
          <Button
            type="button"
            size="small"
            variant="outlined"
            disabled={isMarking}
            onClick={() => onMarkRead(item.id)}
            sx={{ minHeight: 40 }}
          >
            Mark read
          </Button>
        )}
      </Box>
    </Paper>
  );
}

export function NotificationsPage() {
  const inbox = useNotificationsInbox({ poll: false });
  const markRead = useMarkNotificationRead();
  const markAll = useMarkAllNotificationsRead();

  const items = inbox.data ?? [];
  const unread = items.filter((n) => !n.isRead).length;

  if (inbox.isPending) {
    return <LoadingState variant="skeleton" message="Loading notifications…" />;
  }

  return (
    <PageLayout>
      <PageCard>
        <PageHeader
          title="Notifications"
          subtitle="Updates about your requests, volunteer work and operational alerts."
          actions={
            unread > 0 ? (
              <Button
                type="button"
                variant="outlined"
                startIcon={<CheckCheck size={16} strokeWidth={1.75} />}
                disabled={markAll.isPending}
                onClick={() => markAll.mutate()}
                sx={{ minHeight: 44 }}
              >
                Mark all read
              </Button>
            ) : null
          }
        />

        {(markRead.isPending || markAll.isPending) && (
          <LinearProgress sx={{ mt: 2 }} aria-label="Updating notifications" />
        )}

        {inbox.isError && (
          <Alert severity="error" sx={{ mt: 2 }}>
            Notifications could not be loaded. Try again in a moment.
          </Alert>
        )}

        {items.length === 0 && !inbox.isError ? (
          <Box sx={{ mt: 3 }}>
            <EmptyState
              icon={<Bell size={22} strokeWidth={1.75} />}
              title="No notifications yet"
              message="When something needs your attention, it will appear here."
            />
          </Box>
        ) : (
          <Box
            component="ul"
            sx={{
              display: 'grid',
              gap: 1.25,
              m: 0,
              mt: 2.5,
              p: 0,
              listStyle: 'none',
            }}
          >
            {items.map((item) => (
              <NotificationRow
                key={item.id}
                item={item}
                onMarkRead={(id) => markRead.mutate(id)}
                isMarking={markRead.isPending}
              />
            ))}
          </Box>
        )}
      </PageCard>
    </PageLayout>
  );
}