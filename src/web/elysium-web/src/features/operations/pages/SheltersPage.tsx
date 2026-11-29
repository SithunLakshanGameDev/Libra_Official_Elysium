import { useState } from 'react';

import {
  Button,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  Stack,
  TextField,
} from '@mui/material';
import { Link as RouterLink } from 'react-router-dom';

import { PageLayout } from '../../../components/layout/PageLayout';
import { PageHeader } from '../../../components/layout/PageHeader';
import { DataTable, type DataTableColumn } from '../../../components/page/DataTable';
import { PageCard } from '../../../components/page/PageCard';
import { StatusBadge } from '../../../components/page/StatusBadge';
import { useAccount } from '../../../hooks/useAccount';
import { shelterDetailsPath } from '../../../routes/routePaths';
import { hasAnyRole, shelterManageRoles } from '../../../types/roles';
import { LocationPicker, type PickedLocation } from '../../map/components/LocationPicker';
import { useShelterCatalogMutations, useShelters } from '../api/operationsQueries';
import type { CreateShelterRequest, ShelterDto } from '../api/types';
import { primaryButtonSx, softButtonSx } from '../../../theme/surfaces';

function statusTone(status: string) {
  const s = status.toLowerCase();
  if (s.includes('open')) return 'operational' as const;
  if (s.includes('full') || s.includes('closed')) return 'warning' as const;
  return 'neutral' as const;
}

export function SheltersPage() {
  const { roles } = useAccount();
  const canManage = hasAnyRole(roles, shelterManageRoles);
  const shelters = useShelters();
  const { create } = useShelterCatalogMutations();
  const [createOpen, setCreateOpen] = useState(false);
  const [form, setForm] = useState<
    CreateShelterRequest & { location: PickedLocation | null }
  >({
    name: '',
    address: '',
    capacity: 50,
    location: null,
  });

  const columns: DataTableColumn<ShelterDto>[] = [
    {
      id: 'name',
      label: 'Shelter',
      sortable: true,
      sortValue: (row) => row.name,
      render: (row) => row.name,
    },
    {
      id: 'status',
      label: 'Status',
      render: (row) => (
        <StatusBadge label={row.status} tone={statusTone(row.status)} />
      ),
    },
    {
      id: 'occupancy',
      label: 'Occupancy',
      sortable: true,
      sortValue: (row) => row.occupancy,
      render: (row) => `${row.occupancy} / ${row.capacity}`,
    },
    {
      id: 'available',
      label: 'Available',
      sortable: true,
      sortValue: (row) => row.availableSpaces,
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
          {canManage ? 'Manage' : 'View'}
        </Button>
      ),
    },
  ];

  return (
    <PageLayout>
      <PageCard>
        <PageHeader
          title="Shelters"
          subtitle="Live shelter capacity from the Operations service."
        />
        {canManage && (
          <Button
            variant="contained"
            sx={{ ...primaryButtonSx, mt: 1 }}
            onClick={() => setCreateOpen(true)}
          >
            Create shelter
          </Button>
        )}
        <Stack sx={{ mt: 2 }}>
          <DataTable
            rows={shelters.data?.items ?? []}
            columns={columns}
            getRowId={(row) => row.id}
            loading={shelters.isPending}
            error={
              shelters.isError
                ? 'Could not load shelters. Sign in with a role that can read Operations.'
                : null
            }
            searchPlaceholder="Search shelters…"
            searchFilter={(row, q) =>
              row.name.toLowerCase().includes(q) ||
              row.address.toLowerCase().includes(q)
            }
            emptyTitle="No shelters"
            emptyDescription="No shelters were returned by the Operations service."
          />
        </Stack>
      </PageCard>

      <Dialog open={createOpen} onClose={() => setCreateOpen(false)} fullWidth maxWidth="sm">
        <DialogTitle>Create shelter</DialogTitle>
        <DialogContent sx={{ display: 'grid', gap: 1.5, pt: 1 }}>
          <TextField
            label="Name"
            value={form.name}
            onChange={(e) => setForm({ ...form, name: e.target.value })}
          />
          <TextField
            label="Address"
            value={form.address ?? ''}
            onChange={(e) => setForm({ ...form, address: e.target.value })}
          />
          <TextField
            label="Capacity"
            type="number"
            value={form.capacity}
            onChange={(e) => setForm({ ...form, capacity: Number(e.target.value) })}
          />
          <LocationPicker
            value={form.location}
            onChange={(location) =>
              setForm({
                ...form,
                location,
                address: location.label || form.address,
                latitude: location.lat,
                longitude: location.lng,
              })
            }
            height={200}
          />
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setCreateOpen(false)} sx={softButtonSx}>
            Cancel
          </Button>
          <Button
            variant="contained"
            sx={primaryButtonSx}
            disabled={!form.name.trim() || create.isPending}
            onClick={() => {
              const { location: _loc, ...body } = form;
              create.mutate(body, { onSuccess: () => setCreateOpen(false) });
            }}
          >
            Create
          </Button>
        </DialogActions>
      </Dialog>
    </PageLayout>
  );
}
