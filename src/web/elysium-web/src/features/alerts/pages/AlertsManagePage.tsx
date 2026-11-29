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
  Stack,
  TextField,
  Typography,
} from '@mui/material';

import { LoadingState } from '../../../components/feedback/LoadingState';
import { PageLayout } from '../../../components/layout/PageLayout';
import { PageHeader } from '../../../components/layout/PageHeader';
import { PageCard } from '../../../components/page/PageCard';
import { StatusBadge } from '../../../components/page/StatusBadge';
import { primaryButtonSx, softButtonSx } from '../../../theme/surfaces';
import {
  useAlertMutations,
  useAlerts,
  type AlertDto,
  type UpsertAlertRequest,
} from '../../assistance/api/emergencyOpsApi';

const categories = ['Weather', 'Evacuation', 'Shelter', 'Road', 'Health', 'General'];
const severities = ['Info', 'Watch', 'Warning', 'Emergency'];

export function AlertsManagePage() {
  const alerts = useAlerts();
  const { create, publish, archive } = useAlertMutations();
  const [open, setOpen] = useState(false);
  const [form, setForm] = useState<UpsertAlertRequest>({
    title: '',
    body: '',
    category: 'General',
    severity: 'Info',
    issuingAuthority: 'Elysium Operations Centre',
  });

  if (alerts.isPending) {
    return <LoadingState variant="skeleton" message="Loading alerts…" />;
  }

  return (
    <PageLayout>
      <PageCard>
        <PageHeader
          title="Public alerts"
          subtitle="Draft alerts for review, then publish to the citizen news feed."
        />
        <Button
          variant="contained"
          sx={{ ...primaryButtonSx, mt: 1 }}
          onClick={() => setOpen(true)}
        >
          Draft alert
        </Button>
        {alerts.isError && (
          <Alert severity="error" sx={{ mt: 2 }}>
            Could not load alerts.
          </Alert>
        )}
        <Stack spacing={1.5} sx={{ mt: 2 }}>
          {(alerts.data ?? []).map((item: AlertDto) => (
            <Box
              key={item.id}
              sx={{
                p: 2,
                borderRadius: 2,
                border: '1px solid var(--border-subtle)',
              }}
            >
              <Stack direction="row" spacing={1} sx={{ justifyContent: 'space-between' }}>
                <Typography sx={{ fontWeight: 700 }}>{item.title}</Typography>
                <StatusBadge label={item.status} tone="info" />
              </Stack>
              <Typography color="text.secondary" sx={{ mt: 0.5 }}>
                {item.severity} · {item.category}
              </Typography>
              <Typography sx={{ mt: 1 }}>{item.body}</Typography>
              <Stack direction="row" spacing={1} sx={{ mt: 1 }}>
                {item.status !== 'Published' && (
                  <Button
                    size="small"
                    variant="contained"
                    onClick={() => publish.mutate(item.id)}
                    disabled={publish.isPending}
                  >
                    Publish
                  </Button>
                )}
                {item.status !== 'Archived' && (
                  <Button
                    size="small"
                    onClick={() => archive.mutate(item.id)}
                    disabled={archive.isPending}
                  >
                    Archive
                  </Button>
                )}
              </Stack>
            </Box>
          ))}
          {!alerts.data?.length && (
            <Typography color="text.secondary">No alerts yet.</Typography>
          )}
        </Stack>
      </PageCard>

      <Dialog open={open} onClose={() => setOpen(false)} fullWidth maxWidth="sm">
        <DialogTitle>Draft alert</DialogTitle>
        <DialogContent sx={{ display: 'grid', gap: 1.5, pt: 1 }}>
          <TextField
            label="Title"
            value={form.title}
            onChange={(e) => setForm({ ...form, title: e.target.value })}
          />
          <TextField
            label="Body"
            multiline
            minRows={4}
            value={form.body}
            onChange={(e) => setForm({ ...form, body: e.target.value })}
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
            disabled={!form.title.trim() || !form.body.trim() || create.isPending}
            onClick={() => create.mutate(form, { onSuccess: () => setOpen(false) })}
          >
            Save draft
          </Button>
        </DialogActions>
      </Dialog>
    </PageLayout>
  );
}