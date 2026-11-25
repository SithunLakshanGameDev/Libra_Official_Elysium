import { useId, useState, useSyncExternalStore, type FormEvent } from 'react';
import {
  Alert, Box, Button, CircularProgress, Dialog, DialogActions, DialogContent, DialogTitle,
  List, ListItem, Skeleton, Stack, TextField, Typography,
} from '@mui/material';
import { useQuery, useQueryClient } from '@tanstack/react-query';

import { apiClient, identitySession } from '../../api/apiClient';
import { apiEndpoints } from '../../api/apiEndpoints';
import { ApiError } from '../../api/apiError';
import { ProfileIdentity } from '../../components/layout/ProfileIdentity';
import { appRoles, type AppRole } from '../../types/roles';
import { themeTokens } from '../../theme/tokens';

interface OrganisationPage {
  pageNumber: number;
  pageSize: number;
  total: number;
  items: { id: string; name: string }[];
}

function resolveAppRole(roles: string[] | undefined): AppRole {
  const match = roles?.find((role): role is AppRole =>
    (appRoles as readonly string[]).includes(role),
  );

  return match ?? 'Citizen';
}

export function IdentityAccount() {
  const account = useSyncExternalStore(
    identitySession.subscribe,
    identitySession.getSnapshot,
  );
  const [open, setOpen] = useState(false);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState('');
  const [page, setPage] = useState(1);
  const queryClient = useQueryClient();
  const titleId = useId();
  const formId = useId();
  const organisations = useQuery({
    queryKey: ['identity', 'organisations', account?.userId, page],
    enabled: open && account !== null,
    retry: false,
    staleTime: 0,
    gcTime: 0,
    queryFn: ({ signal }) => apiClient.get<OrganisationPage>(
      `${apiEndpoints.identity.organisations}?page=${page}&pageSize=10`, { signal }),
  });

  const openAccount = () => {
    setError('');
    setPage(1);
    setOpen(true);
  };

  async function signIn(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (busy) return;
    const form = new FormData(event.currentTarget);
    setBusy(true);
    setError('');
    try {
      await identitySession.signIn(String(form.get('email')), String(form.get('password')));
      setOpen(false);
    } catch (cause) {
      setError(cause instanceof ApiError && cause.status === 401
        ? 'Sign-in failed. Check your email and password.'
        : 'Could not sign in. Check the connection and try again.');
    } finally {
      setBusy(false);
    }
  }

  async function signOut() {
    setBusy(true);
    setError('');
    try {
      await identitySession.signOut();
      setOpen(false);
    } catch {
      setError('Signed out of this tab. The server could not confirm logout.');
    } finally {
      queryClient.removeQueries({ queryKey: ['identity'] });
      setBusy(false);
    }
  }

  return (
    <>
      {account ? (
        <ProfileIdentity
          displayName={account.displayName}
          role={resolveAppRole(account.roles)}
          onOpenAccount={openAccount}
        />
      ) : (
        <Button
          onClick={openAccount}
          aria-haspopup="dialog"
          sx={{
            minHeight: 40,
            px: 2,
            borderRadius: themeTokens.radius.control,
            color: themeTokens.color.ink[900],
            border: `1px solid ${themeTokens.color.line.default}`,
            backgroundColor: 'var(--text-inverse)',
            '&:hover': {
              backgroundColor: themeTokens.color.canvas.cool,
              borderColor: themeTokens.color.line.strong,
            },
          }}
        >
          Sign in
        </Button>
      )}

      <Dialog open={open} onClose={() => { if (!busy) setOpen(false); }}
        aria-labelledby={titleId} fullWidth maxWidth="xs">
        <DialogTitle id={titleId}>{account ? account.displayName : 'Sign in to Elysium'}</DialogTitle>
        <DialogContent>
          {error && <Alert severity="error" sx={{ mb: 2 }}>{error}</Alert>}
          {account ? (
            <Stack spacing={1}>
              <Typography component="h3" variant="subtitle1">Your organisations</Typography>
              {organisations.isPending && (
                <Stack role="status" spacing={1} aria-live="polite">
                  <Typography sx={{ color: themeTokens.color.ink[600], fontSize: '0.85rem' }}>
                    Loading organisations…
                  </Typography>
                  <Skeleton variant="rounded" height={36} />
                  <Skeleton variant="rounded" height={36} />
                </Stack>
              )}
              {organisations.isError && <Alert severity="error">Could not load your organisations.</Alert>}
              {organisations.data && (
                <>
                  {organisations.data.items.length
                    ? <List dense>{organisations.data.items.map((org) => <ListItem key={org.id}>{org.name}</ListItem>)}</List>
                    : <Typography>You have no organisations on this page.</Typography>}
                  {(page > 1 || organisations.data.total > 10) && (
                    <Stack direction="row" spacing={1}>
                      <Button disabled={page === 1} onClick={() => setPage(page - 1)}>Previous</Button>
                      <Button disabled={page * 10 >= organisations.data.total} onClick={() => setPage(page + 1)}>Next</Button>
                    </Stack>
                  )}
                </>
              )}
            </Stack>
          ) : (
            <Box component="form" id={formId} onSubmit={signIn} sx={{ display: 'grid', gap: 2, pt: 1 }}>
              <TextField name="email" label="Email" type="email" autoComplete="username" required disabled={busy} />
              <TextField name="password" label="Password" type="password" autoComplete="current-password" required disabled={busy} />
            </Box>
          )}
        </DialogContent>
        <DialogActions>
          <Button disabled={busy} onClick={() => setOpen(false)}>Close</Button>
          {account
            ? <Button disabled={busy} onClick={signOut}>Sign out</Button>
            : <Button
                variant="contained"
                type="submit"
                form={formId}
                disabled={busy}
                startIcon={
                  busy ? (
                    <CircularProgress size={16} color="inherit" aria-hidden="true" />
                  ) : undefined
                }
              >
                {busy ? 'Signing in…' : 'Sign in'}
              </Button>}
        </DialogActions>
      </Dialog>
    </>
  );
}
