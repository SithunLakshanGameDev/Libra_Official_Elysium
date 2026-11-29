import { useId, useState } from 'react';

import {
  Alert,
  Box,
  Button,
  Chip,
  CircularProgress,
  Dialog,
  DialogActions,
  DialogContent,
  DialogContentText,
  DialogTitle,
  List,
  ListItem,
  ListItemText,
  Skeleton,
  Stack,
} from '@mui/material';
import { useSnackbar } from 'notistack';

import { useDisplayPreferences, useRevokeAllSessions, useUserSessions } from '../api/settingsQueries';
import { describeSettingsError } from '../utils/applyServerErrors';
import { formatDateTime } from '../utils/formatDateTime';
import { settingsDefaults } from './settingsDefaults';

export function SessionsPanel() {
  const sessions = useUserSessions();
  const preferences = useDisplayPreferences();
  const revoke = useRevokeAllSessions();
  const { enqueueSnackbar } = useSnackbar();
  const [confirmOpen, setConfirmOpen] = useState(false);
  const titleId = useId();

  const dateFormat = preferences.data?.dateFormat ?? settingsDefaults.dateFormat;
  const timeZone = preferences.data?.timeZone ?? settingsDefaults.timeZone;

  async function signOutEverywhere() {
    try {
      await revoke.mutateAsync();
      setConfirmOpen(false);
      enqueueSnackbar('Signed out of every session.', { variant: 'success' });
    } catch {
      // The error is shown inside the dialog.
    }
  }

  return (
    <Stack spacing={2.5}>
      {sessions.isPending && (
        <Stack spacing={1} role="status" aria-label="Loading your sessions">
          <Skeleton variant="rounded" height={64} />
          <Skeleton variant="rounded" height={64} />
        </Stack>
      )}

      {sessions.isError && <Alert severity="error">{describeSettingsError(sessions.error)}</Alert>}

      {sessions.data && (
        <List aria-label="Active sessions" disablePadding>
          {sessions.data.map((session) => (
            <ListItem key={session.sessionId} divider disableGutters>
              <ListItemText
                primary={
                  <Box component="span" sx={{ display: 'inline-flex', gap: 1, alignItems: 'center' }}>
                    Signed in {formatDateTime(session.startedAtUtc, dateFormat, timeZone)}
                    {session.isCurrent && <Chip size="small" color="primary" label="This device" />}
                  </Box>
                }
                secondary={`Last active ${formatDateTime(session.lastRefreshedAtUtc, dateFormat, timeZone)} · expires ${formatDateTime(session.expiresAtUtc, dateFormat, timeZone)}`}
              />
            </ListItem>
          ))}
          {sessions.data.length === 0 && (
            <ListItem disableGutters>
              <ListItemText primary="No other active sessions." />
            </ListItem>
          )}
        </List>
      )}

      <Box>
        <Button variant="outlined" color="error" onClick={() => { revoke.reset(); setConfirmOpen(true); }}>
          Sign out everywhere
        </Button>
      </Box>

      <Dialog
        open={confirmOpen}
        onClose={() => { if (!revoke.isPending) setConfirmOpen(false); }}
        aria-labelledby={titleId}
      >
        <DialogTitle id={titleId}>Sign out of every session?</DialogTitle>
        <DialogContent>
          {revoke.isError && <Alert severity="error" sx={{ mb: 2 }}>{describeSettingsError(revoke.error)}</Alert>}
          <DialogContentText>
            Every device signed in to your account, including this one, will need to sign in again.
          </DialogContentText>
        </DialogContent>
        <DialogActions>
          <Button disabled={revoke.isPending} onClick={() => setConfirmOpen(false)}>Cancel</Button>
          <Button
            color="error"
            variant="contained"
            disabled={revoke.isPending}
            onClick={signOutEverywhere}
            startIcon={revoke.isPending ? <CircularProgress size={16} color="inherit" aria-hidden="true" /> : undefined}
          >
            Sign out everywhere
          </Button>
        </DialogActions>
      </Dialog>
    </Stack>
  );
}
