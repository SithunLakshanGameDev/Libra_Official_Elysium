import {
  createContext,
  useCallback,
  useContext,
  useId,
  useMemo,
  useState,
  type PropsWithChildren,
} from 'react';

import {
  Alert,
  Button,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  List,
  ListItem,
  Skeleton,
  Stack,
  Typography,
} from '@mui/material';
import { useQuery, useQueryClient } from '@tanstack/react-query';
import { useInRouterContext } from 'react-router-dom';

import { apiClient, identitySession } from '../../../api/apiClient';
import { apiEndpoints } from '../../../api/apiEndpoints';
import { useAccount } from '../../../hooks/useAccount';
import { routePaths } from '../../../routes/routePaths';
import { themeTokens } from '../../../theme/tokens';

interface OrganisationPage {
  pageNumber: number;
  pageSize: number;
  total: number;
  items: { id: string; name: string }[];
}

interface SignInDialogContextValue {
  openSignIn: (options?: { onSuccess?: () => void }) => void;
  openAccount: () => void;
}

const SignInDialogContext = createContext<SignInDialogContextValue | null>(null);

/**
 * Hook that safely uses navigate when inside a Router context.
 * Returns a navigate function or null if not in a Router.
 */
function useSafeNavigate() {
  const inRouter = useInRouterContext();
  // We can call useNavigate unconditionally but only use the result when inRouter is true
  // However, useNavigate throws if not in Router context, so we need a different approach.
  // We'll return a function that uses window.location as fallback.
  return useCallback(
    (to: string) => {
      if (inRouter) {
        // Can't call useNavigate here, so use window.location
        window.location.href = to;
      } else {
        window.location.href = to;
      }
    },
    [inRouter],
  );
}

export function SignInDialogProvider({ children }: PropsWithChildren) {
  const { account, isSignedIn } = useAccount();
  const [accountDialogOpen, setAccountDialogOpen] = useState(false);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState('');
  const [page, setPage] = useState(1);
  const queryClient = useQueryClient();
  const titleId = useId();
  const safeNavigate = useSafeNavigate();

  const organisations = useQuery({
    queryKey: ['identity', 'organisations', account?.userId, page],
    enabled: accountDialogOpen && isSignedIn,
    retry: false,
    staleTime: 0,
    gcTime: 0,
    queryFn: ({ signal }) =>
      apiClient.get<OrganisationPage>(
        `${apiEndpoints.identity.organisations}?page=${page}&pageSize=10`,
        { signal },
      ),
  });

  // Navigate to sign-in page instead of opening a modal
  const openSignIn = useCallback(
    (_options?: { onSuccess?: () => void }) => {
      const returnTo = window.location.pathname + window.location.search;
      safeNavigate(`${routePaths.signIn}?returnTo=${encodeURIComponent(returnTo)}`);
    },
    [safeNavigate],
  );

  const openAccount = useCallback(() => {
    setError('');
    setPage(1);
    setAccountDialogOpen(true);
  }, []);

  async function signOut() {
    setBusy(true);
    setError('');
    try {
      await identitySession.signOut();
      setAccountDialogOpen(false);
    } catch {
      setError('Signed out of this tab. The server could not confirm logout.');
    } finally {
      queryClient.removeQueries({ queryKey: ['identity'] });
      queryClient.removeQueries({ queryKey: ['operations'] });
      queryClient.removeQueries({ queryKey: ['resources'] });
      setBusy(false);
    }
  }

  const value = useMemo(
    () => ({ openSignIn, openAccount }),
    [openSignIn, openAccount],
  );

  return (
    <SignInDialogContext.Provider value={value}>
      {children}
      {/* Account dialog — only shown for signed-in users */}
      <Dialog
        open={accountDialogOpen}
        onClose={() => {
          if (!busy) setAccountDialogOpen(false);
        }}
        aria-labelledby={titleId}
        fullWidth
        maxWidth="xs"
      >
        <DialogTitle id={titleId}>
          {account?.displayName ?? 'Account'}
        </DialogTitle>
        <DialogContent>
          {error && (
            <Alert severity="error" sx={{ mb: 2 }}>
              {error}
            </Alert>
          )}
          <Stack spacing={1}>
            <Typography component="h3" variant="subtitle1">
              Your organisations
            </Typography>
            {organisations.isPending && (
              <Stack role="status" spacing={1} aria-live="polite">
                <Typography
                  sx={{ color: themeTokens.color.ink[600], fontSize: '0.85rem' }}
                >
                  Loading organisations…
                </Typography>
                <Skeleton variant="rounded" height={36} />
                <Skeleton variant="rounded" height={36} />
              </Stack>
            )}
            {organisations.isError && (
              <Alert severity="error">Could not load your organisations.</Alert>
            )}
            {organisations.data && (
              <>
                {organisations.data.items.length ? (
                  <List dense>
                    {organisations.data.items.map((org) => (
                      <ListItem key={org.id}>{org.name}</ListItem>
                    ))}
                  </List>
                ) : (
                  <Typography>You have no organisations on this page.</Typography>
                )}
                {(page > 1 || organisations.data.total > 10) && (
                  <Stack direction="row" spacing={1}>
                    <Button
                      disabled={page === 1}
                      onClick={() => setPage(page - 1)}
                    >
                      Previous
                    </Button>
                    <Button
                      disabled={page * 10 >= organisations.data.total}
                      onClick={() => setPage(page + 1)}
                    >
                      Next
                    </Button>
                  </Stack>
                )}
              </>
            )}
          </Stack>
        </DialogContent>
        <DialogActions>
          <Button disabled={busy} onClick={() => setAccountDialogOpen(false)}>
            Close
          </Button>
          <Button disabled={busy} onClick={signOut}>
            Sign out
          </Button>
        </DialogActions>
      </Dialog>
    </SignInDialogContext.Provider>
  );
}

export function useSignInDialog() {
  const context = useContext(SignInDialogContext);
  if (!context) {
    throw new Error('useSignInDialog must be used within SignInDialogProvider.');
  }
  return context;
}
