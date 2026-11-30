import { useEffect, useState } from 'react';
import type { FormEvent } from 'react';

import { Eye, EyeOff } from 'lucide-react';
import {
  Alert,
  Box,
  Button,
  CircularProgress,
  IconButton,
  InputAdornment,
  Link,
  TextField,
  Typography,
} from '@mui/material';
import { Link as RouterLink, useNavigate, useSearchParams } from 'react-router-dom';

import { identitySession } from '../../../api/apiClient';
import { useAccount } from '../../../hooks/useAccount';
import { routePaths } from '../../../routes/routePaths';
import { primaryButtonSx } from '../../../theme/surfaces';
import { themeTokens } from '../../../theme/tokens';
import { describeSignInFailure } from '../signInErrors';
import { AuthLayout } from './AuthLayout';

export function SignInPage() {
  const navigate = useNavigate();
  const [searchParams] = useSearchParams();
  const { isSignedIn } = useAccount();

  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [showPassword, setShowPassword] = useState(false);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState('');
  const [capsLock, setCapsLock] = useState(false);

  const returnTo = searchParams.get('returnTo') || routePaths.dashboard;

  // Redirect if already signed in
  useEffect(() => {
    if (isSignedIn) {
      navigate(returnTo, { replace: true });
    }
  }, [isSignedIn, navigate, returnTo]);

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (busy) return;

    setBusy(true);
    setError('');

    try {
      await identitySession.signIn(email.trim(), password);
      navigate(returnTo, { replace: true });
    } catch (cause) {
      setError(describeSignInFailure(cause));
    } finally {
      setBusy(false);
    }
  }

  function handleKeyDown(event: React.KeyboardEvent) {
    setCapsLock(event.getModifierState('CapsLock'));
  }

  return (
    <AuthLayout>
      <Box sx={{ textAlign: 'center', mb: 4 }}>
        <Typography
          component="h1"
          sx={{
            color: themeTokens.color.ink[950],
            fontFamily: themeTokens.typography.heading,
            fontSize: '1.5rem',
            fontWeight: 700,
            letterSpacing: '-0.02em',
          }}
        >
          Sign in to Elysium
        </Typography>
        <Typography
          sx={{
            mt: 1,
            color: themeTokens.color.ink[600],
            fontSize: '0.9rem',
          }}
        >
          Enter your credentials to access your account.
        </Typography>
      </Box>

      {error && (
        <Alert severity="error" sx={{ mb: 3 }}>
          {error}
        </Alert>
      )}

      <Box
        component="form"
        onSubmit={handleSubmit}
        sx={{ display: 'grid', gap: 2.5 }}
      >
        <TextField
          label="Email"
          type="email"
          value={email}
          onChange={(e) => setEmail(e.target.value)}
          autoComplete="username"
          autoFocus
          required
          disabled={busy}
          fullWidth
        />

        <Box>
          <TextField
            label="Password"
            type={showPassword ? 'text' : 'password'}
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            onKeyDown={handleKeyDown}
            autoComplete="current-password"
            required
            disabled={busy}
            fullWidth
            slotProps={{
              input: {
                endAdornment: (
                  <InputAdornment position="end">
                    <IconButton
                      aria-label={showPassword ? 'Hide password' : 'Show password'}
                      onClick={() => setShowPassword(!showPassword)}
                      edge="end"
                      size="small"
                    >
                      {showPassword ? (
                        <EyeOff size={18} strokeWidth={1.75} />
                      ) : (
                        <Eye size={18} strokeWidth={1.75} />
                      )}
                    </IconButton>
                  </InputAdornment>
                ),
              },
            }}
          />
          {capsLock && (
            <Typography
              sx={{
                mt: 0.5,
                color: themeTokens.color.semantic.warning,
                fontSize: '0.75rem',
              }}
            >
              Caps Lock is on
            </Typography>
          )}
        </Box>

        <Button
          type="submit"
          variant="contained"
          disabled={busy}
          startIcon={
            busy ? (
              <CircularProgress size={16} color="inherit" aria-hidden="true" />
            ) : undefined
          }
          sx={{ ...primaryButtonSx, mt: 1 }}
        >
          {busy ? 'Signing in…' : 'Sign in'}
        </Button>
      </Box>

      <Box sx={{ mt: 3, textAlign: 'center' }}>
        <Typography sx={{ color: themeTokens.color.ink[600], fontSize: '0.85rem' }}>
          Don&apos;t have an account?{' '}
          <Link
            component={RouterLink}
            to={routePaths.signUp}
            sx={{ color: themeTokens.color.brand.teal, fontWeight: 600 }}
          >
            Create one
          </Link>
        </Typography>
      </Box>

      <Box
        sx={{
          mt: 4,
          pt: 3,
          borderTop: `1px solid ${themeTokens.color.line.subtle}`,
          textAlign: 'center',
        }}
      >
        <Typography sx={{ color: themeTokens.color.ink[600], fontSize: '0.85rem' }}>
          Need immediate assistance?{' '}
          <Link
            component={RouterLink}
            to={routePaths.emergency}
            sx={{ color: themeTokens.color.semantic.critical, fontWeight: 600 }}
          >
            Submit emergency request
          </Link>
        </Typography>
      </Box>
    </AuthLayout>
  );
}
