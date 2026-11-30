import { useState } from 'react';

import { Button, Stack, TextField } from '@mui/material';

import { PageLayout } from '../../../components/layout/PageLayout';
import { PageHeader } from '../../../components/layout/PageHeader';
import { DataTable, type DataTableColumn } from '../../../components/page/DataTable';
import { PageCard } from '../../../components/page/PageCard';
import { StatusBadge } from '../../../components/page/StatusBadge';
import {
  useVolunteerMutations,
  useVolunteers,
} from '../api/operationsQueries';
import type { VolunteerSummary } from '../api/types';

export function VolunteersPage() {
  const volunteers = useVolunteers();
  const { review, verify, suspend, reject } = useVolunteerMutations();
  const [rejectReason, setRejectReason] = useState<Record<string, string>>({});
  const [suspendReason, setSuspendReason] = useState<Record<string, string>>({});

  const columns: DataTableColumn<VolunteerSummary>[] = [
    {
      id: 'name',
      label: 'Name',
      sortable: true,
      sortValue: (row) => row.fullName,
      render: (row) => row.fullName,
    },
    {
      id: 'phone',
      label: 'Phone',
      render: (row) => row.maskedPhone ?? '—',
    },
    {
      id: 'status',
      label: 'Status',
      render: (row) => (
        <StatusBadge label={row.verificationStatus} tone="info" />
      ),
    },
    {
      id: 'skills',
      label: 'Skills',
      render: (row) => row.skills.join(', ') || '—',
    },
    {
      id: 'actions',
      label: 'Actions',
      align: 'right',
      render: (row) => (
        <Stack direction="row" spacing={1} sx={{ justifyContent: 'flex-end', alignItems: 'center', flexWrap: 'wrap' }}>
          <Button
            size="small"
            disabled={review.isPending}
            onClick={() => review.mutate(row.id)}
          >
            Review
          </Button>
          <Button
            size="small"
            variant="contained"
            disabled={verify.isPending}
            onClick={() => verify.mutate(row.id)}
          >
            Verify
          </Button>
          <TextField
            size="small"
            placeholder="Reject reason"
            value={rejectReason[row.id] ?? ''}
            onChange={(e) =>
              setRejectReason((current) => ({
                ...current,
                [row.id]: e.target.value,
              }))
            }
            sx={{ width: 140 }}
          />
          <Button
            size="small"
            color="error"
            disabled={reject.isPending || !(rejectReason[row.id] ?? '').trim()}
            onClick={() =>
              reject.mutate({
                id: row.id,
                reason: rejectReason[row.id],
              })
            }
          >
            Reject
          </Button>
          <TextField
            size="small"
            placeholder="Suspend reason"
            value={suspendReason[row.id] ?? ''}
            onChange={(e) =>
              setSuspendReason((current) => ({
                ...current,
                [row.id]: e.target.value,
              }))
            }
            sx={{ width: 140 }}
          />
          <Button
            size="small"
            color="warning"
            disabled={suspend.isPending || !(suspendReason[row.id] ?? '').trim()}
            onClick={() =>
              suspend.mutate({
                id: row.id,
                reason: suspendReason[row.id],
              })
            }
          >
            Suspend
          </Button>
        </Stack>
      ),
    },
  ];

  return (
    <PageLayout>
      <PageCard>
        <PageHeader
          title="Volunteers"
          subtitle="Verify or reject volunteer registrations (Volunteer Coordinator)."
        />
        <DataTable
          rows={volunteers.data?.items ?? []}
          columns={columns}
          getRowId={(row) => row.id}
          loading={volunteers.isPending}
          error={
            volunteers.isError
              ? 'Could not load volunteers. Volunteer Coordinator role required.'
              : null
          }
          searchPlaceholder="Search volunteers…"
          searchFilter={(row, q) =>
            row.fullName.toLowerCase().includes(q) ||
            row.skills.some((skill) => skill.toLowerCase().includes(q))
          }
          emptyTitle="No volunteers"
          emptyDescription="No volunteer profiles were returned."
        />
      </PageCard>
    </PageLayout>
  );
}
