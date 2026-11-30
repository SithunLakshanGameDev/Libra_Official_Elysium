import { useState } from 'react';

import {
  Alert,
  Box,
  Button,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  MenuItem,
  TextField,
  Typography,
} from '@mui/material';

import { LoadingState } from '../../../components/feedback/LoadingState';
import { PageLayout } from '../../../components/layout/PageLayout';
import { PageHeader } from '../../../components/layout/PageHeader';
import { DataTable, type DataTableColumn } from '../../../components/page/DataTable';
import { PageCard } from '../../../components/page/PageCard';
import { StatusBadge } from '../../../components/page/StatusBadge';
import { primaryButtonSx, softButtonSx } from '../../../theme/surfaces';
import {
  useIncidentMutations,
  useIncidents,
  type CreateIncidentRequest,
  type IncidentDto,
} from '../../assistance/api/emergencyOpsApi';

const categories = ['Weather', 'Flood', 'Landslide', 'Fire', 'Health', 'Other'];
const severities = ['Low', 'Moderate', 'High', 'Severe', 'Critical'];

export function IncidentsPage() {
  const incidents = useIncidents();
  const { create, transition } = useIncidentMutations();
  const [open, setOpen] = useState(false);
  const [form, setForm] = useState<CreateIncidentRequest>({
    name: '',
    description: '',
    category: 'Weather',
    severity: 'Moderate',
    startedAtUtc: new Date().toISOString(),
  });
  const [statusTarget, setStatusTarget] = useState<IncidentDto | null>(null);
  const [nextStatus, setNextStatus] = useState('Active');

  const columns: DataTableColumn<IncidentDto>[] = [
    {
      id: 'name',
      label: 'Incident',
      render: (row) => row.name,
    },
    {
      id: 'status',
      label: 'Status',
      render: (row) => <StatusBadge label={row.status} tone="warning" />,
    },
    {
      id: 'severity',
      label: 'Severity',
      render: (row) => row.severity,
    },
    {
      id: 'started',
      label: 'Started',
      render: (row) => new Date(row.startedAtUtc).toLocaleString(),
    },
    {
      id: 'actions',
      label: '',
      align: 'right',
      render: (row) => (
        <Button size="small" onClick={() => setStatusTarget(row)}>
          Update status
        </Button>
      ),
    },
  ];

  if (incidents.isPending) {
    return <LoadingState variant="skeleton" message="Loading incidents…" />;
  }

  return (
    <PageLayout>
      <PageCard>
        <PageHeader
          title="Incidents"
          subtitle="Create and transition crisis incidents for emergency coordination."
        />
        <Button
          variant="contained"
          sx={{ ...primaryButtonSx, mt: 1 }}
          onClick={() => setOpen(true)}
        >
          New incident
        </Button>
        <Box sx={{ mt: 2 }}>
          <DataTable
            rows={incidents.data ?? []}
            columns={columns}
            getRowId={(row) => row.id}
            loading={incidents.isPending}
            error={incidents.isError ? 'Could not load incidents.' : null}
            emptyTitle="No incidents"
            emptyDescription="Create an incident to begin operational planning."
          />
        </Box>
      </PageCard>

      <Dialog open={open} onClose={() => setOpen(false)} fullWidth maxWidth="sm">
        <DialogTitle>Create incident</DialogTitle>
        <DialogContent sx={{ display: 'grid', gap: 1.5, pt: 1 }}>
          <TextField
            label="Name"
            value={form.name}
            onChange={(e) => setForm({ ...form, name: e.target.value })}
          />
          <TextField
            label="Description"
            multiline
            minRows={3}
            value={form.description}
            onChange={(e) => setForm({ ...form, description: e.target.value })}
          />
          <TextField
            select
            label="Category"
            value={form.category}
            onChange={(e) => setForm({ ...form, category: e.target.value })}
          >
            {categories.map((c) => (
              <MenuItem key={c} value={c}>
                {c}
              </MenuItem>
            ))}
          </TextField>
          <TextField
            select
            label="Severity"
            value={form.severity}
            onChange={(e) => setForm({ ...form, severity: e.target.value })}
          >
            {severities.map((s) => (
              <MenuItem key={s} value={s}>
                {s}
              </MenuItem>
            ))}
          </TextField>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setOpen(false)} sx={softButtonSx}>
            Cancel
          </Button>
          <Button
            variant="contained"
            sx={primaryButtonSx}
            disabled={!form.name.trim() || create.isPending}
            onClick={() =>
              create.mutate(form, { onSuccess: () => setOpen(false) })
            }
          >
            Create
          </Button>
        </DialogActions>
      </Dialog>

      <Dialog
        open={Boolean(statusTarget)}
        onClose={() => setStatusTarget(null)}
        fullWidth
        maxWidth="xs"
      >
        <DialogTitle>Transition status</DialogTitle>
        <DialogContent>
          <Typography sx={{ mb: 1 }}>
            {statusTarget?.name}: currently {statusTarget?.status}
          </Typography>
          <TextField
            select
            fullWidth
            label="Next status"
            value={nextStatus}
            onChange={(e) => setNextStatus(e.target.value)}
          >
            {['Active', 'Monitoring', 'Resolved', 'Closed'].map((s) => (
              <MenuItem key={s} value={s}>
                {s}
              </MenuItem>
            ))}
          </TextField>
          {transition.isError && (
            <Alert severity="error" sx={{ mt: 1 }}>
              Status change failed.
            </Alert>
          )}
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setStatusTarget(null)} sx={softButtonSx}>
            Cancel
          </Button>
          <Button
            variant="contained"
            disabled={!statusTarget || transition.isPending}
            onClick={() => {
              if (!statusTarget) return;
              transition.mutate(
                {
                  id: statusTarget.id,
                  body: { toStatus: nextStatus, rowVersion: statusTarget.rowVersion },
                },
                { onSuccess: () => setStatusTarget(null) },
              );
            }}
          >
            Apply
          </Button>
        </DialogActions>
      </Dialog>
    </PageLayout>
  );
}