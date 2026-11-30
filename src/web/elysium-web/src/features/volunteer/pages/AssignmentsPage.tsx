import { useMemo, useState } from 'react';

import {
  Alert,
  Box,
  Button,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  Stack,
  Tab,
  Tabs,
  TextField,
  Typography,
} from '@mui/material';

import { LoadingState } from '../../../components/feedback/LoadingState';
import { PageLayout } from '../../../components/layout/PageLayout';
import { PageHeader } from '../../../components/layout/PageHeader';
import { PageCard } from '../../../components/page/PageCard';
import { StatusBadge } from '../../../components/page/StatusBadge';
import { softButtonSx } from '../../../theme/surfaces';
import type { MyAssignmentDto } from '../../operations/api/types';
import {
  useMyOpportunityAssignments,
  useOpportunityMutations,
} from '../api/volunteerApi';

type TabKey = 'pending' | 'confirmed' | 'history';

const pendingStatuses = new Set([
  'PendingConfirmation',
  'InfoRequested',
]);

const confirmedStatuses = new Set(['Confirmed', 'Attended']);

function filterAssignments(rows: MyAssignmentDto[], tab: TabKey) {
  return rows.filter((row) => {
    const status = row.assignment.status;
    if (tab === 'pending') return pendingStatuses.has(status);
    if (tab === 'confirmed') return confirmedStatuses.has(status);
    return (
      !pendingStatuses.has(status) && !confirmedStatuses.has(status)
    );
  });
}

function canVolunteerCancel(row: MyAssignmentDto) {
  return pendingStatuses.has(row.assignment.status) || row.assignment.status === 'Confirmed';
}

export function AssignmentsPage() {
  const [tab, setTab] = useState<TabKey>('pending');
  const [cancelTarget, setCancelTarget] = useState<MyAssignmentDto | null>(null);
  const [cancelReason, setCancelReason] = useState('');

  const assignments = useMyOpportunityAssignments();
  const { cancelAssignment } = useOpportunityMutations();

  const rows = useMemo(
    () => filterAssignments(assignments.data ?? [], tab),
    [assignments.data, tab],
  );

  if (assignments.isPending) {
    return <LoadingState variant="skeleton" message="Loading assignments…" />;
  }

  return (
    <PageLayout>
      <PageCard>
        <PageHeader
          title="My assignments"
          subtitle="Track pending confirmations, active shifts, and history."
        />
        <Tabs
          value={tab}
          onChange={(_e, value: TabKey) => setTab(value)}
          sx={{ mt: 1, mb: 2 }}
        >
          <Tab value="pending" label="Pending" />
          <Tab value="confirmed" label="Confirmed" />
          <Tab value="history" label="History" />
        </Tabs>

        {assignments.isError && (
          <Alert severity="error">Could not load your assignments.</Alert>
        )}

        <Stack spacing={1.5}>
          {rows.map((row) => (
            <Box
              key={row.assignment.id}
              sx={{
                p: 2,
                borderRadius: 2,
                border: '1px solid var(--border-subtle)',
              }}
            >
              <Stack direction="row" spacing={1} sx={{ justifyContent: 'space-between' }}>
                <Typography sx={{ fontWeight: 700 }}>{row.taskTitle}</Typography>
                <StatusBadge label={row.assignment.status} tone="info" />
              </Stack>
              {row.category && (
                <Typography variant="body2" color="text.secondary">
                  {row.category}
                </Typography>
              )}
              <Typography variant="body2" sx={{ mt: 0.5 }}>
                {new Date(row.startUtc).toLocaleString()} –{' '}
                {new Date(row.endUtc).toLocaleString()}
              </Typography>
              <Typography variant="caption" color="text.secondary">
                Ref: {row.reference ?? row.assignment.reference}
              </Typography>
              {canVolunteerCancel(row) && (
                <Button
                  size="small"
                  color="warning"
                  sx={{ mt: 1 }}
                  onClick={() => {
                    setCancelTarget(row);
                    setCancelReason('');
                  }}
                >
                  Cancel assignment
                </Button>
              )}
            </Box>
          ))}
          {!rows.length && (
            <Typography color="text.secondary">
              No assignments in this tab.
            </Typography>
          )}
        </Stack>
      </PageCard>

      <Dialog
        open={Boolean(cancelTarget)}
        onClose={() => setCancelTarget(null)}
        fullWidth
        maxWidth="xs"
      >
        <DialogTitle>Cancel assignment</DialogTitle>
        <DialogContent>
          <Typography sx={{ mb: 1.5 }}>
            Tell coordinators why you cannot attend. This is required.
          </Typography>
          <TextField
            label="Reason"
            multiline
            minRows={3}
            value={cancelReason}
            onChange={(e) => setCancelReason(e.target.value)}
            fullWidth
            required
          />
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setCancelTarget(null)} sx={softButtonSx}>
            Keep assignment
          </Button>
          <Button
            color="warning"
            variant="contained"
            disabled={!cancelReason.trim() || cancelAssignment.isPending}
            onClick={() => {
              if (!cancelTarget) return;
              cancelAssignment.mutate(
                {
                  assignmentId: cancelTarget.assignment.id,
                  reason: cancelReason.trim(),
                },
                { onSuccess: () => setCancelTarget(null) },
              );
            }}
          >
            Confirm cancel
          </Button>
        </DialogActions>
      </Dialog>
    </PageLayout>
  );
}