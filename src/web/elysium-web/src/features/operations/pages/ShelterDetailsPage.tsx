import { useState } from 'react';

import {
  Alert,
  Box,
  Button,
  MenuItem,
  Stack,
  TextField,
  Typography,
} from '@mui/material';
import { Link as RouterLink, useParams } from 'react-router-dom';

import { LoadingState } from '../../../components/feedback/LoadingState';
import { PageLayout } from '../../../components/layout/PageLayout';
import { PageHeader } from '../../../components/layout/PageHeader';
import { PageCard } from '../../../components/page/PageCard';
import { StatusBadge } from '../../../components/page/StatusBadge';
import { useAccount } from '../../../hooks/useAccount';
import { routePaths } from '../../../routes/routePaths';
import { hasAnyRole, shelterManageRoles } from '../../../types/roles';
import { primaryButtonSx, softButtonSx } from '../../../theme/surfaces';
import {
  useShelter,
  useShelterAdministratorMutations,
  useShelterAdminCandidates,
  useShelterAdministrators,
  useShelterMutations,
} from '../api/operationsQueries';

export function ShelterDetailsPage() {
  const { shelterId = '' } = useParams();
  const { roles } = useAccount();
  const canManage = hasAnyRole(roles, shelterManageRoles);
  const shelter = useShelter(shelterId);
  const mutations = useShelterMutations(shelterId);
  const administrators = useShelterAdministrators(shelterId);
  const adminCandidates = useShelterAdminCandidates(canManage);
  const adminMutations = useShelterAdministratorMutations(shelterId);
  const [capacity, setCapacity] = useState('');
  const [assignUserId, setAssignUserId] = useState('');

  if (shelter.isPending) {
    return <LoadingState variant="skeleton" message="Loading shelter…" />;
  }

  if (shelter.isError || !shelter.data) {
    return (
      <PageLayout>
        <PageCard>
          <Alert severity="error">Shelter could not be loaded.</Alert>
          <Button
            component={RouterLink}
            to={routePaths.operations.shelters}
            sx={{ mt: 2, ...softButtonSx }}
          >
            Back to shelters
          </Button>
        </PageCard>
      </PageLayout>
    );
  }

  const data = shelter.data;

  return (
    <PageLayout>
      <PageCard>
        <PageHeader
          title={data.name}
          subtitle={data.address || 'No address on record'}
        />
        <Stack direction="row" spacing={1} sx={{ mt: 1, flexWrap: 'wrap' }}>
          <StatusBadge label={data.status} tone="info" />
          <StatusBadge
            label={`${data.occupancy}/${data.capacity} occupied`}
            tone={data.availableSpaces <= 0 ? 'warning' : 'operational'}
          />
        </Stack>

        <Typography sx={{ mt: 2 }} color="text.secondary">
          Available spaces: {data.availableSpaces}
          {data.hasAccessibleFacilities ? ' · Accessible facilities available' : ''}
        </Typography>

        {canManage && (
          <Box
            sx={{
              mt: 3,
              display: 'grid',
              gap: 1.5,
              maxWidth: 420,
            }}
          >
            <Stack direction="row" spacing={1}>
              <Button
                variant="contained"
                disabled={mutations.open.isPending}
                onClick={() => mutations.open.mutate()}
                sx={primaryButtonSx}
              >
                Open
              </Button>
              <Button
                variant="outlined"
                disabled={mutations.close.isPending}
                onClick={() => mutations.close.mutate()}
                sx={softButtonSx}
              >
                Close
              </Button>
            </Stack>
            <Stack direction="row" spacing={1} sx={{ alignItems: 'center' }}>
              <TextField
                size="small"
                type="number"
                label="Capacity"
                value={capacity}
                onChange={(e) => setCapacity(e.target.value)}
                placeholder={String(data.capacity)}
              />
              <Button
                variant="contained"
                disabled={mutations.capacity.isPending || !capacity}
                onClick={() => mutations.capacity.mutate(Number(capacity))}
                sx={primaryButtonSx}
              >
                Update capacity
              </Button>
            </Stack>
            {(mutations.open.isError ||
              mutations.close.isError ||
              mutations.capacity.isError) && (
              <Alert severity="error">
                The Operations service rejected that change.
              </Alert>
            )}
          </Box>
        )}

        {canManage && (
          <Box sx={{ mt: 3, pt: 2, borderTop: '1px solid var(--border-subtle)' }}>
            <Typography sx={{ fontWeight: 700, mb: 1 }}>
              Shelter administrators
            </Typography>
            {(administrators.data ?? [])
              .filter((row) => row.isActive)
              .map((row) => (
                <Stack
                  key={row.assignmentId}
                  direction="row"
                  spacing={1}
                  sx={{ mb: 1, alignItems: 'center' }}
                >
                  <Typography variant="body2" sx={{ flex: 1 }}>
                    User {row.userId}
                  </Typography>
                  <Button
                    size="small"
                    color="error"
                    disabled={adminMutations.remove.isPending}
                    onClick={() => adminMutations.remove.mutate(row.userId)}
                  >
                    Remove
                  </Button>
                </Stack>
              ))}
            <Stack direction="row" spacing={1} sx={{ mt: 1, alignItems: 'center' }}>
              <TextField
                select
                size="small"
                label="Assign user"
                value={assignUserId}
                onChange={(e) => setAssignUserId(e.target.value)}
                sx={{ minWidth: 240 }}
              >
                <MenuItem value="">Select…</MenuItem>
                {(adminCandidates.data?.items ?? []).map((user) => (
                  <MenuItem key={user.userId} value={user.userId}>
                    {user.fullName}
                  </MenuItem>
                ))}
              </TextField>
              <Button
                variant="contained"
                size="small"
                disabled={!assignUserId || adminMutations.assign.isPending}
                onClick={() =>
                  adminMutations.assign.mutate(assignUserId, {
                    onSuccess: () => setAssignUserId(''),
                  })
                }
                sx={primaryButtonSx}
              >
                Assign
              </Button>
            </Stack>
          </Box>
        )}

        <Button
          component={RouterLink}
          to={routePaths.operations.shelters}
          sx={{ mt: 3, ...softButtonSx }}
        >
          Back to shelters
        </Button>
      </PageCard>
    </PageLayout>
  );
}
