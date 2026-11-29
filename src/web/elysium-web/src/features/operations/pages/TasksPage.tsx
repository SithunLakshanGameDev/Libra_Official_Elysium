import { useState } from 'react';

import { Button, Stack, TextField } from '@mui/material';

import { PageLayout } from '../../../components/layout/PageLayout';
import { PageHeader } from '../../../components/layout/PageHeader';
import { DataTable, type DataTableColumn } from '../../../components/page/DataTable';
import { PageCard } from '../../../components/page/PageCard';
import { StatusBadge } from '../../../components/page/StatusBadge';
import { useTaskMutations, useTasks } from '../api/operationsQueries';
import type { TaskDto } from '../api/types';

export function TasksPage() {
  const tasks = useTasks();
  const { assign, cancel } = useTaskMutations();
  const [volunteerIds, setVolunteerIds] = useState<Record<string, string>>({});

  const columns: DataTableColumn<TaskDto>[] = [
    {
      id: 'title',
      label: 'Task',
      sortable: true,
      sortValue: (row) => row.title,
      render: (row) => row.title,
    },
    {
      id: 'status',
      label: 'Status',
      render: (row) => <StatusBadge label={row.status} tone="info" />,
    },
    {
      id: 'window',
      label: 'Window',
      render: (row) =>
        `${new Date(row.startUtc).toLocaleString()} – ${new Date(row.endUtc).toLocaleString()}`,
    },
    {
      id: 'assignment',
      label: 'Assignment',
      render: (row) =>
        row.currentAssignment
          ? `${row.currentAssignment.status} (${row.currentAssignment.volunteerId.slice(0, 8)}…)`
          : 'Unassigned',
    },
    {
      id: 'actions',
      label: 'Actions',
      align: 'right',
      render: (row) => (
        <Stack direction="row" spacing={1} sx={{ justifyContent: 'flex-end', alignItems: 'center' }}>
          <TextField
            size="small"
            placeholder="Volunteer id"
            value={volunteerIds[row.id] ?? ''}
            onChange={(e) =>
              setVolunteerIds((current) => ({
                ...current,
                [row.id]: e.target.value,
              }))
            }
            sx={{ width: 180 }}
          />
          <Button
            size="small"
            variant="contained"
            disabled={assign.isPending || !(volunteerIds[row.id] ?? '').trim()}
            onClick={() =>
              assign.mutate({
                taskId: row.id,
                volunteerId: volunteerIds[row.id],
              })
            }
          >
            Assign
          </Button>
          <Button
            size="small"
            color="warning"
            disabled={cancel.isPending}
            onClick={() => cancel.mutate(row.id)}
          >
            Cancel
          </Button>
        </Stack>
      ),
    },
  ];

  return (
    <PageLayout>
      <PageCard>
        <PageHeader
          title="Tasks"
          subtitle="Assign or cancel volunteer tasks from the Operations service."
        />
        <DataTable
          rows={tasks.data?.items ?? []}
          columns={columns}
          getRowId={(row) => row.id}
          loading={tasks.isPending}
          error={
            tasks.isError
              ? 'Could not load tasks. Volunteer Coordinator role required.'
              : null
          }
          searchPlaceholder="Search tasks…"
          searchFilter={(row, q) =>
            row.title.toLowerCase().includes(q) ||
            (row.description ?? '').toLowerCase().includes(q)
          }
          emptyTitle="No tasks"
          emptyDescription="No volunteer tasks were returned."
        />
      </PageCard>
    </PageLayout>
  );
}
