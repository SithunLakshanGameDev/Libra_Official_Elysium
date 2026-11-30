import { useState } from 'react';

import {
  Alert,
  Box,
  Button,
  Stack,
  TextField,
  Typography,
} from '@mui/material';

import { LoadingState } from '../../../components/feedback/LoadingState';
import { PageLayout } from '../../../components/layout/PageLayout';
import { PageHeader } from '../../../components/layout/PageHeader';
import { DataTable, type DataTableColumn } from '../../../components/page/DataTable';
import { PageCard } from '../../../components/page/PageCard';
import { SampleDataNotice } from '../../../components/page/SampleDataNotice';
import { StatusBadge } from '../../../components/page/StatusBadge';
import { useAccount } from '../../../hooks/useAccount';
import { primaryButtonSx, softButtonSx } from '../../../theme/surfaces';
import {
  useMyAssignments,
  useMyVolunteerProfile,
  useTaskMutations,
  useVolunteerMutations,
} from '../api/operationsQueries';
import type { MyAssignmentDto } from '../api/types';

export function VolunteeringPage() {
  const { displayName } = useAccount();
  const profile = useMyVolunteerProfile();
  const assignments = useMyAssignments(Boolean(profile.data));
  const { register } = useVolunteerMutations();
  const { accept, decline, complete } = useTaskMutations();
  const [fullName, setFullName] = useState(displayName ?? '');
  const [phone, setPhone] = useState('');
  const [area, setArea] = useState('');
  const [experience, setExperience] = useState('');
  const [preferredCategories, setPreferredCategories] = useState('');
  const [emergencyContactName, setEmergencyContactName] = useState('');
  const [emergencyContactPhone, setEmergencyContactPhone] = useState('');

  const columns: DataTableColumn<MyAssignmentDto>[] = [
    {
      id: 'task',
      label: 'Task',
      render: (row) => row.taskTitle,
    },
    {
      id: 'status',
      label: 'Status',
      render: (row) => (
        <StatusBadge label={row.assignment.status} tone="info" />
      ),
    },
    {
      id: 'window',
      label: 'Window',
      render: (row) =>
        `${new Date(row.startUtc).toLocaleString()} – ${new Date(row.endUtc).toLocaleString()}`,
    },
    {
      id: 'actions',
      label: 'Actions',
      align: 'right',
      render: (row) => (
        <Stack direction="row" spacing={1} sx={{ justifyContent: 'flex-end' }}>
          <Button
            size="small"
            variant="contained"
            disabled={accept.isPending}
            onClick={() => accept.mutate(row.assignment.id)}
          >
            Accept
          </Button>
          <Button
            size="small"
            disabled={decline.isPending}
            onClick={() =>
              decline.mutate({
                assignmentId: row.assignment.id,
                reason: 'Unavailable',
              })
            }
          >
            Decline
          </Button>
          <Button
            size="small"
            color="success"
            disabled={complete.isPending}
            onClick={() =>
              complete.mutate({ assignmentId: row.assignment.id })
            }
          >
            Complete
          </Button>
        </Stack>
      ),
    },
  ];

  if (profile.isPending) {
    return <LoadingState variant="skeleton" message="Loading volunteering…" />;
  }

  const missingProfile = profile.isError || !profile.data;

  return (
    <PageLayout>
      <PageCard>
        <PageHeader
          title="Volunteering"
          subtitle="Create your volunteer profile and manage assignments from the Operations service."
        />

        {missingProfile ? (
          <Box sx={{ mt: 2, display: 'grid', gap: 1.5, maxWidth: 420 }}>
            <SampleDataNotice title="No volunteer profile yet">
              Registering creates a live volunteer profile for your signed-in
              account. There is no separate Volunteer role in Identity.
            </SampleDataNotice>
            <TextField
              label="Full name"
              value={fullName}
              onChange={(e) => setFullName(e.target.value)}
              required
            />
            <TextField
              label="Phone"
              value={phone}
              onChange={(e) => setPhone(e.target.value)}
            />
            <TextField
              label="Home area / district"
              value={area}
              onChange={(e) => setArea(e.target.value)}
            />
            <TextField
              label="Experience"
              multiline
              minRows={2}
              value={experience}
              onChange={(e) => setExperience(e.target.value)}
            />
            <TextField
              label="Preferred categories"
              placeholder="e.g. logistics, first aid"
              value={preferredCategories}
              onChange={(e) => setPreferredCategories(e.target.value)}
            />
            <TextField
              label="Emergency contact name"
              value={emergencyContactName}
              onChange={(e) => setEmergencyContactName(e.target.value)}
            />
            <TextField
              label="Emergency contact phone"
              value={emergencyContactPhone}
              onChange={(e) => setEmergencyContactPhone(e.target.value)}
            />
            <Button
              variant="contained"
              disabled={register.isPending || !fullName.trim()}
              onClick={() =>
                register.mutate({
                  fullName: fullName.trim(),
                  phone: phone.trim() || undefined,
                  area: area.trim() || undefined,
                  experience: experience.trim() || undefined,
                  preferredCategories: preferredCategories.trim() || undefined,
                  emergencyContactName: emergencyContactName.trim() || undefined,
                  emergencyContactPhone: emergencyContactPhone.trim() || undefined,
                })
              }
              sx={primaryButtonSx}
            >
              Register as volunteer
            </Button>
            {register.isError && (
              <Alert severity="error">
                Registration failed. You may already have a profile, or the
                Operations service rejected the request.
              </Alert>
            )}
          </Box>
        ) : (
          <Box sx={{ mt: 2 }}>
            <Typography sx={{ fontWeight: 700 }}>
              {profile.data.fullName}
            </Typography>
            <StatusBadge
              label={profile.data.verificationStatus}
              tone="verified"
            />
            <Typography sx={{ mt: 1 }} color="text.secondary">
              Skills:{' '}
              {profile.data.skills.map((s) => s.name).join(', ') || 'None yet'}
            </Typography>

            <Typography sx={{ mt: 3, mb: 1, fontWeight: 700 }}>
              My assignments
            </Typography>
            <DataTable
              rows={assignments.data ?? []}
              columns={columns}
              getRowId={(row) => row.assignment.id}
              loading={assignments.isPending}
              error={
                assignments.isError
                  ? 'Could not load assignments.'
                  : null
              }
              emptyTitle="No assignments"
              emptyDescription="You have no volunteer assignments yet."
            />
            <Button sx={{ mt: 2, ...softButtonSx }} disabled>
              Availability editing uses Operations availability endpoints
            </Button>
          </Box>
        )}
      </PageCard>
    </PageLayout>
  );
}
