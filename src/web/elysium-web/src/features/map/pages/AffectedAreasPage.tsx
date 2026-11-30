import { useMemo, useState } from 'react';

import {
  Alert,
  Box,
  Button,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  MenuItem,
  Stack,
  TextField,
  Typography,
} from '@mui/material';
import { useSearchParams } from 'react-router-dom';

import { LoadingState } from '../../../components/feedback/LoadingState';
import { PageLayout } from '../../../components/layout/PageLayout';
import { PageHeader } from '../../../components/layout/PageHeader';
import { PageCard } from '../../../components/page/PageCard';
import { StatusBadge } from '../../../components/page/StatusBadge';
import { primaryButtonSx, softButtonSx } from '../../../theme/surfaces';
import {
  useAffectedAreaMutations,
  useAffectedAreas,
  useIncidents,
  type UpsertAffectedAreaRequest,
} from '../../assistance/api/emergencyOpsApi';
import { LocationPicker, type PickedLocation } from '../components/LocationPicker';

export function AffectedAreasPage() {
  const incidents = useIncidents();
  const [searchParams, setSearchParams] = useSearchParams();
  const incidentId = searchParams.get('incidentId') ?? incidents.data?.[0]?.id ?? '';
  const areas = useAffectedAreas(incidentId || undefined);
  const { create } = useAffectedAreaMutations(incidentId);
  const [open, setOpen] = useState(false);
  const [form, setForm] = useState<
    UpsertAffectedAreaRequest & { location: PickedLocation }
  >({
    title: '',
    description: '',
    severity: 'Moderate',
    latitude: 7.8731,
    longitude: 80.7718,
    radiusMetres: 2000,
    isPublic: true,
    location: { lat: 7.8731, lng: 80.7718 },
  });

  const incidentOptions = useMemo(
    () => incidents.data ?? [],
    [incidents.data],
  );

  if (incidents.isPending) {
    return <LoadingState variant="skeleton" message="Loading incidents…" />;
  }

  return (
    <PageLayout>
      <PageCard>
        <PageHeader
          title="Affected areas"
          subtitle="Operational zones for an incident — centre point plus radius."
        />
        <TextField
          select
          label="Incident"
          value={incidentId}
          onChange={(e) => setSearchParams({ incidentId: e.target.value })}
          sx={{ mt: 1, minWidth: 280 }}
        >
          {incidentOptions.map((inc) => (
            <MenuItem key={inc.id} value={inc.id}>
              {inc.name} ({inc.status})
            </MenuItem>
          ))}
        </TextField>
        <Button
          variant="contained"
          sx={{ ...primaryButtonSx, mt: 2 }}
          disabled={!incidentId}
          onClick={() => setOpen(true)}
        >
          Add affected area
        </Button>
        {areas.isError && (
          <Alert severity="error" sx={{ mt: 2 }}>
            Could not load affected areas.
          </Alert>
        )}
        <Stack spacing={1.5} sx={{ mt: 2 }}>
          {(areas.data ?? []).map((area) => (
            <Box
              key={area.id}
              sx={{
                p: 2,
                borderRadius: 2,
                border: '1px solid var(--border-subtle)',
              }}
            >
              <Stack direction="row" spacing={1} sx={{ justifyContent: 'space-between' }}>
                <Typography sx={{ fontWeight: 700 }}>{area.title}</Typography>
                <StatusBadge label={area.status} tone="warning" />
              </Stack>
              <Typography color="text.secondary" sx={{ mt: 0.5 }}>
                {area.severity} · {area.radiusMetres} m radius ·{' '}
                {area.latitude.toFixed(4)}, {area.longitude.toFixed(4)}
              </Typography>
              <Typography sx={{ mt: 1 }}>{area.description}</Typography>
            </Box>
          ))}
          {!areas.data?.length && incidentId && (
            <Typography color="text.secondary">No zones for this incident.</Typography>
          )}
        </Stack>
      </PageCard>

      <Dialog open={open} onClose={() => setOpen(false)} fullWidth maxWidth="sm">
        <DialogTitle>Add affected area</DialogTitle>
        <DialogContent sx={{ display: 'grid', gap: 1.5, pt: 1 }}>
          <TextField
            label="Title"
            value={form.title}
            onChange={(e) => setForm({ ...form, title: e.target.value })}
          />
          <TextField
            label="Description"
            multiline
            minRows={2}
            value={form.description}
            onChange={(e) => setForm({ ...form, description: e.target.value })}
          />
          <TextField
            select
            label="Severity"
            value={form.severity}
            onChange={(e) => setForm({ ...form, severity: e.target.value })}
          >
            {['Low', 'Moderate', 'High', 'Severe'].map((s) => (
              <MenuItem key={s} value={s}>
                {s}
              </MenuItem>
            ))}
          </TextField>
          <TextField
            label="Radius (metres)"
            type="number"
            value={form.radiusMetres}
            onChange={(e) =>
              setForm({ ...form, radiusMetres: Number(e.target.value) })
            }
          />
          <LocationPicker
            value={form.location}
            onChange={(location) =>
              setForm({
                ...form,
                location,
                latitude: location.lat,
                longitude: location.lng,
              })
            }
            height={220}
          />
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setOpen(false)} sx={softButtonSx}>
            Cancel
          </Button>
          <Button
            variant="contained"
            sx={primaryButtonSx}
            disabled={!form.title.trim() || create.isPending}
            onClick={() => {
              const { location: _loc, ...body } = form;
              create.mutate(body, { onSuccess: () => setOpen(false) });
            }}
          >
            Create zone
          </Button>
        </DialogActions>
      </Dialog>
    </PageLayout>
  );
}