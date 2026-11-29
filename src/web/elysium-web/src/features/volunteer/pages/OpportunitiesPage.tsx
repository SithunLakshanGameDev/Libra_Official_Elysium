import { useMemo, useState } from 'react';

import {
  Alert,
  Box,
  Button,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  Drawer,
  MenuItem,
  Stack,
  TextField,
  Typography,
} from '@mui/material';

import { LoadingState } from '../../../components/feedback/LoadingState';
import { PageLayout } from '../../../components/layout/PageLayout';
import { PageHeader } from '../../../components/layout/PageHeader';
import { StatusBadge } from '../../../components/page/StatusBadge';
import { PageCard } from '../../../components/page/PageCard';
import { useAccount } from '../../../hooks/useAccount';
import { primaryButtonSx, softButtonSx } from '../../../theme/surfaces';
import { hasAnyRole, volunteerManageRoles } from '../../../types/roles';
import { LocationPicker, type PickedLocation } from '../../map/components/LocationPicker';
import { getOpportunityAcceptDisabledReason } from '../api/opportunityAccept';
import {
  useOpportunities,
  useOpportunity,
  useOpportunityAssignments,
  useOpportunityMutations,
  useSkills,
  useVolunteerMeStatus,
  type OpportunitySummaryDto,
  type UpsertOpportunityRequest,
} from '../api/volunteerApi';

function OpportunityCard({
  item,
  onOpen,
}: {
  item: OpportunitySummaryDto;
  onOpen: () => void;
}) {
  return (
    <Box
      role="button"
      tabIndex={0}
      onClick={onOpen}
      onKeyDown={(e) => {
        if (e.key === 'Enter' || e.key === ' ') onOpen();
      }}
      sx={{
        p: 2,
        borderRadius: 2,
        border: '1px solid var(--border-subtle)',
        cursor: 'pointer',
        '&:hover': { borderColor: 'var(--accent-border)' },
      }}
    >
      <Stack direction="row" spacing={1} sx={{ alignItems: 'flex-start', justifyContent: 'space-between' }}>
        <Typography sx={{ fontWeight: 700 }}>{item.title}</Typography>
        <StatusBadge label={item.priority} tone="info" />
      </Stack>
      <Typography sx={{ mt: 0.5, color: 'text.secondary', fontSize: '0.9rem' }}>
        {item.locationName ?? 'Location TBC'}
        {item.category ? ` · ${item.category}` : ''}
      </Typography>
      <Typography sx={{ mt: 1, fontSize: '0.85rem' }}>
        {item.heldCount}/{item.capacity} held · {item.availableSeats} remaining
      </Typography>
      <Typography sx={{ mt: 0.5, fontSize: '0.85rem', color: 'text.secondary' }}>
        {new Date(item.startUtc).toLocaleString()} –{' '}
        {new Date(item.endUtc).toLocaleString()}
      </Typography>
      <StatusBadge label={item.publishStatus} tone="operational" />
    </Box>
  );
}

const emptyForm = (): UpsertOpportunityRequest & { location: PickedLocation | null } => ({
  title: '',
  description: '',
  category: '',
  priority: 'Normal',
  capacity: 5,
  startUtc: new Date(Date.now() + 86_400_000).toISOString(),
  endUtc: new Date(Date.now() + 172_800_000).toISOString(),
  reportingInstructions: '',
  locationName: '',
  latitude: undefined,
  longitude: undefined,
  location: null,
});

export function OpportunitiesPage() {
  const { roles } = useAccount();
  const canManage = hasAnyRole(roles, volunteerManageRoles);
  const [search, setSearch] = useState('');
  const [category, setCategory] = useState('');
  const [priority, setPriority] = useState('');
  const [selectedId, setSelectedId] = useState<string | null>(null);
  const [editorOpen, setEditorOpen] = useState(false);
  const [form, setForm] = useState(emptyForm);

  const meStatus = useVolunteerMeStatus();
  const opportunities = useOpportunities({
    search: search.trim() || undefined,
    category: category || undefined,
    priority: priority || undefined,
    availableOnly: !canManage,
    publishStatus: canManage ? undefined : 'Published',
  });
  const detail = useOpportunity(selectedId ?? undefined);
  const assignments = useOpportunityAssignments(selectedId ?? undefined, canManage);
  const skills = useSkills(canManage);
  const mutations = useOpportunityMutations();

  const items = useMemo(
    () => opportunities.data?.items ?? [],
    [opportunities.data?.items],
  );

  const acceptReason =
    detail.data && meStatus.data
      ? getOpportunityAcceptDisabledReason(
          {
            ...detail.data,
            availableSeats: Math.max(
              0,
              detail.data.capacity - detail.data.heldCount,
            ),
          },
          meStatus.data.verificationStatus,
        )
      : meStatus.isLoading
        ? 'Loading volunteer status…'
        : 'Sign in and register as a verified volunteer.';

  if (opportunities.isPending && !opportunities.data) {
    return <LoadingState variant="skeleton" message="Loading opportunities…" />;
  }

  return (
    <PageLayout>
      <PageCard>
        <PageHeader
          title="Volunteer opportunities"
          subtitle="Browse published shifts and accept seats when you are verified."
        />
        <Stack direction={{ xs: 'column', md: 'row' }} spacing={1.5} sx={{ mt: 2 }}>
          <TextField
            label="Search"
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            sx={{ flex: 1 }}
          />
          <TextField
            label="Category"
            value={category}
            onChange={(e) => setCategory(e.target.value)}
          />
          <TextField
            select
            label="Priority"
            value={priority}
            onChange={(e) => setPriority(e.target.value)}
            sx={{ minWidth: 140 }}
          >
            <MenuItem value="">All</MenuItem>
            {['Low', 'Normal', 'High', 'Critical'].map((p) => (
              <MenuItem key={p} value={p}>
                {p}
              </MenuItem>
            ))}
          </TextField>
          {canManage && (
            <Button
              variant="contained"
              sx={primaryButtonSx}
              onClick={() => {
                setForm(emptyForm());
                setEditorOpen(true);
              }}
            >
              New opportunity
            </Button>
          )}
        </Stack>

        {opportunities.isError && (
          <Alert severity="error" sx={{ mt: 2 }}>
            Could not load opportunities.
          </Alert>
        )}

        <Box
          sx={{
            mt: 2,
            display: 'grid',
            gap: 1.5,
            gridTemplateColumns: { xs: '1fr', md: '1fr 1fr' },
          }}
        >
          {items.map((item) => (
            <OpportunityCard
              key={item.id}
              item={item}
              onOpen={() => setSelectedId(item.id)}
            />
          ))}
          {!items.length && !opportunities.isPending && (
            <Typography color="text.secondary">No opportunities match your filters.</Typography>
          )}
        </Box>
      </PageCard>

      <Drawer
        anchor="right"
        open={Boolean(selectedId)}
        onClose={() => setSelectedId(null)}
        slotProps={{ paper: { sx: { width: { xs: '100%', sm: 420 }, p: 2 } } }}
      >
        {detail.isPending && <LoadingState message="Loading details…" />}
        {detail.data && (
          <Stack spacing={1.5}>
            <Typography variant="h6" sx={{ fontWeight: 800 }}>
              {detail.data.title}
            </Typography>
            <Typography color="text.secondary">
              {detail.data.description ?? 'No description provided.'}
            </Typography>
            <Typography>
              <strong>When:</strong>{' '}
              {new Date(detail.data.startUtc).toLocaleString()} –{' '}
              {new Date(detail.data.endUtc).toLocaleString()}
            </Typography>
            <Typography>
              <strong>Where:</strong>{' '}
              {detail.data.locationName ?? 'See reporting instructions'}
            </Typography>
            <Typography>
              <strong>Capacity:</strong> {detail.data.heldCount}/{detail.data.capacity} (
              {Math.max(0, detail.data.capacity - detail.data.heldCount)} left)
            </Typography>
            {detail.data.reportingInstructions && (
              <Alert severity="info">{detail.data.reportingInstructions}</Alert>
            )}
            <Button
              variant="contained"
              disabled={Boolean(acceptReason) || mutations.accept.isPending}
              title={acceptReason ?? undefined}
              onClick={() => mutations.accept.mutate(detail.data.id)}
              sx={primaryButtonSx}
            >
              Accept opportunity
            </Button>
            {acceptReason && (
              <Typography variant="caption" color="text.secondary">
                {acceptReason}
              </Typography>
            )}
            {canManage && (
              <Box sx={{ mt: 2, pt: 2, borderTop: '1px solid var(--border-subtle)' }}>
                <Typography sx={{ fontWeight: 700, mb: 1 }}>Coordinator actions</Typography>
                <Stack direction="row" spacing={1} sx={{ flexWrap: 'wrap' }}>
                  <Button size="small" onClick={() => mutations.submitReview.mutate(detail.data.id)}>
                    Submit review
                  </Button>
                  <Button size="small" onClick={() => mutations.publish.mutate(detail.data.id)}>
                    Publish
                  </Button>
                  <Button size="small" onClick={() => mutations.close.mutate(detail.data.id)}>
                    Close
                  </Button>
                </Stack>
                <Typography sx={{ mt: 2, fontWeight: 600 }}>Assignments</Typography>
                {(assignments.data?.items ?? []).map((row) => (
                  <Stack
                    key={row.id}
                    direction="row"
                    spacing={1}
                    sx={{ mt: 1, alignItems: 'center', justifyContent: 'space-between' }}
                  >
                    <Typography variant="body2">{row.status}</Typography>
                    <Stack direction="row" spacing={0.5}>
                      <Button
                        size="small"
                        onClick={() => mutations.confirmAssignment.mutate(row.id)}
                      >
                        Confirm
                      </Button>
                      <Button
                        size="small"
                        onClick={() =>
                          mutations.recordAttendance.mutate({
                            assignmentId: row.id,
                            attended: true,
                          })
                        }
                      >
                        Attended
                      </Button>
                      <Button
                        size="small"
                        onClick={() =>
                          mutations.completeCoordinator.mutate({ assignmentId: row.id })
                        }
                      >
                        Complete
                      </Button>
                    </Stack>
                  </Stack>
                ))}
              </Box>
            )}
          </Stack>
        )}
      </Drawer>

      <Dialog open={editorOpen} onClose={() => setEditorOpen(false)} fullWidth maxWidth="sm">
        <DialogTitle>Create opportunity</DialogTitle>
        <DialogContent sx={{ display: 'grid', gap: 1.5, pt: 1 }}>
          <TextField
            label="Title"
            value={form.title}
            onChange={(e) => setForm({ ...form, title: e.target.value })}
            required
          />
          <TextField
            label="Description"
            multiline
            minRows={3}
            value={form.description ?? ''}
            onChange={(e) => setForm({ ...form, description: e.target.value })}
          />
          <TextField
            label="Category"
            value={form.category ?? ''}
            onChange={(e) => setForm({ ...form, category: e.target.value })}
          />
          <TextField
            select
            label="Priority"
            value={form.priority}
            onChange={(e) => setForm({ ...form, priority: e.target.value })}
          >
            {['Low', 'Normal', 'High', 'Critical'].map((p) => (
              <MenuItem key={p} value={p}>
                {p}
              </MenuItem>
            ))}
          </TextField>
          <TextField
            label="Capacity"
            type="number"
            value={form.capacity}
            onChange={(e) => setForm({ ...form, capacity: Number(e.target.value) })}
          />
          <TextField
            select
            label="Required skill"
            value={form.requiredSkillId ?? ''}
            onChange={(e) =>
              setForm({
                ...form,
                requiredSkillId: e.target.value || undefined,
              })
            }
          >
            <MenuItem value="">None</MenuItem>
            {(skills.data?.items ?? []).map((s) => (
              <MenuItem key={s.id} value={s.id}>
                {s.name}
              </MenuItem>
            ))}
          </TextField>
          <LocationPicker
            value={form.location}
            onChange={(location) =>
              setForm({
                ...form,
                location,
                locationName: location.label ?? form.locationName,
                latitude: location.lat,
                longitude: location.lng,
              })
            }
            height={220}
          />
          <TextField
            label="Start (local ISO)"
            value={form.startUtc}
            onChange={(e) => setForm({ ...form, startUtc: e.target.value })}
          />
          <TextField
            label="End (local ISO)"
            value={form.endUtc}
            onChange={(e) => setForm({ ...form, endUtc: e.target.value })}
          />
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setEditorOpen(false)} sx={softButtonSx}>
            Cancel
          </Button>
          <Button
            variant="contained"
            disabled={!form.title.trim() || mutations.create.isPending}
            sx={primaryButtonSx}
            onClick={() => {
              const { location: _loc, ...body } = form;
              mutations.create.mutate(body, {
                onSuccess: () => setEditorOpen(false),
              });
            }}
          >
            Save draft
          </Button>
        </DialogActions>
      </Dialog>
    </PageLayout>
  );
}