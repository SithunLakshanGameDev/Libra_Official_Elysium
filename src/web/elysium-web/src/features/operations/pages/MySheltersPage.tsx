import { Button } from '@mui/material';
import { Link as RouterLink } from 'react-router-dom';

import { LoadingState } from '../../../components/feedback/LoadingState';
import { PageLayout } from '../../../components/layout/PageLayout';
import { PageHeader } from '../../../components/layout/PageHeader';
import { DataTable, type DataTableColumn } from '../../../components/page/DataTable';
import { PageCard } from '../../../components/page/PageCard';
import { StatusBadge } from '../../../components/page/StatusBadge';
import { shelterDetailsPath } from '../../../routes/routePaths';
import { useMyShelters } from '../api/operationsQueries';
import type { ShelterDto } from '../api/types';

export function MySheltersPage() {
  const shelters = useMyShelters();

  const columns: DataTableColumn<ShelterDto>[] = [
    {
      id: 'name',
      label: 'Shelter',
      render: (row) => row.name,
    },
    {
      id: 'status',
      label: 'Status',
      render: (row) => <StatusBadge label={row.status} tone="operational" />,
    },
    {
      id: 'occupancy',
      label: 'Occupancy',
      render: (row) => `${row.occupancy} / ${row.capacity}`,
    },
    {
      id: 'available',
      label: 'Available',
      render: (row) => row.availableSpaces,
    },
    {
      id: 'actions',
      label: '',
      align: 'right',
      render: (row) => (
        <Button
          component={RouterLink}
          to={shelterDetailsPath(row.id)}
          size="small"
        >
          Manage
        </Button>
      ),
    },
  ];

  if (shelters.isPending) {
    return <LoadingState variant="skeleton" message="Loading your shelters…" />;
  }

  return (
    <PageLayout>
      <PageCard>
        <PageHeader
          title="My shelters"
          subtitle="Shelters where you are assigned as shelter administrator."
        />
        <DataTable
          rows={shelters.data?.items ?? []}
          columns={columns}
          getRowId={(row) => row.id}
          loading={shelters.isPending}
          error={
            shelters.isError
              ? 'Could not load your shelters. Shelter Administrator role required.'
              : null
          }
          emptyTitle="No assigned shelters"
          emptyDescription="Ask an administrator to assign you to a shelter."
        />
      </PageCard>
    </PageLayout>
  );
}