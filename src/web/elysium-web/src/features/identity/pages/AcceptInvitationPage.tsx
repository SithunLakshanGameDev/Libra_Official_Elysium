import { useEffect, useState } from 'react';
import type { FormEvent } from 'react';

import { CheckCircle2, Eye, EyeOff, XCircle } from 'lucide-react';
import {
  Alert,
  Box,
  Button,
  CircularProgress,
  IconButton,
  InputAdornment,
  LinearProgress,
  Link,
  TextField,
  Typography,
} from '@mui/material';
import { Link as RouterLink, useNavigate, useSearchParams } from 'react-router-dom';

import { apiClient, identitySession } from '../../../api/apiClient';
import { apiEndpoints } from '../../../api/apiEndpoints';
import { ApiError } from '../../../api/apiError';
import { routePaths } from '../../../routes/routePaths';
import { primaryButtonSx } from '../../../theme/surfaces';
import { themeTokens } from '../../../theme/tokens';
import { AuthLayout } from './AuthLayout';

function calculatePasswordStrength(password: string): {
  score: number;
  label: string;
  color: string;
} {
  let score = 0;
  if (password.length >= 8) score++;
  if (password.length >= 12) score++;
  if (/[a-z]/.test(password) && /[A-Z]/.test(password)) score++;
  if (/\d/.test(password)) score++;
  if (/[^a-zA-Z0-9]/.test(password)) score++;

  if (score <= 1) return { score: 20, label: 'Weak', color: themeTokens.color.semantic.error };
  if (score === 2) return { score: 40, label: 'Fair', color: themeTokens.color.semantic.warning };
  if (score === 3) return { score: 60, label: 'Good', color: themeTokens.color.semantic.information };
  if (score === 4) return { score: 80, label: 'Strong', color: themeTokens.color.semantic.success };
  return { score: 100, label: 'Excellent', color: themeTokens.color.semantic.success };
}

export function AcceptInvitationPage() {
  const navigate = useNavigate();
  const [searchParams] = useSearchParams();
  const token = searchParams.get('token');

  const [password, setPassword] = useState('');
  const [confirmPassword, setConfirmPassword] = useState('');
  const [showPassword, setShowPassword] = useState(false);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState(false);

  const passwordStrength = calculatePasswordStrength(password);
  const passwordsMatch = password === confirmPassword || confirmPassword === '';
  const hasToken = Boolean(token);

  useEffect(() => {
    if (!hasToken) {
      setError('Invalid or missing invitation token. Please use the link from your invitation email.');
    }
  }, [hasToken]);

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (busy || !token) return;

    if (password !== confirmPassword) {
      setError('Passwords do not match.');
      return;
    }

    setBusy(true);
    setError('');

    try {
      // Accept invitation and set password
      const result = await apiClient.post<
        { token: string; password: string },
        { email: string; accessToken: string; refreshToken: string }
      >(apiEndpoints.identity.acceptInvitation, {
        token,
        password,
      });

      // Sign in with the returned credentials
      if (result.email) {
        await identitySession.signIn(result.email, password);
      }

      setSuccess(true);

      // Navigate to dashboard after a brief delay
      setTimeout(() => {
        navigate(routePaths.dashboard, { replace: true });
      }, 2000);
    } catch (cause) {
      if (cause instanceof ApiError) {
        if (cause.status === 400) {
          setError(cause.problem?.detail || 'The invitation link is invalid or has expired.');
        } else if (cause.status === 404) {
          setError('This invitation could not be found. It may have already been used.');
        } else if (cause.status === 410) {
          setError('This invitation has expired. Please request a new one from your administrator.');
        } else if (cause.isNetworkError) {
          setError('Cannot reach the Identity service. Please try again later.');
        } else {
          setError('Could not accept the invitation. Please try again.');
        }
      } else {
        setError('Could not accept the invitation. Please try again.');
      }
    } finally {
      setBusy(false);
    }
  }

  if (success) {
    return (
      <AuthLayout>
        <Box sx={{ textAlign: 'center', py: 4 }}>
          <Box
            sx={{
              display: 'inline-flex',
              p: 2,
              borderRadius: '50%',
              backgroundColor: 'var(--tone-teal-bg)',
              color: themeTokens.color.semantic.success,
              mb: 3,
            }}
          >
            <CheckCircle2 size={48} strokeWidth={1.5} />
          </Box>
          <Typography
            component="h1"
            sx={{
              color: themeTokens.color.ink[950],
              fontFamily: themeTokens.typography.heading,
              fontSize: '1.5rem',
              fontWeight: 700,
            }}
          >
            Account activated!
          </Typography>
          <Typography sx={{ mt: 1, color: themeTokens.color.ink[600] }}>
            Welcome to Elysium! Redirecting to dashboard…
          </Typography>
        </Box>
      </AuthLayout>
    );
  }

  if (!hasToken) {
    return (
      <AuthLayout>
        <Box sx={{ textAlign: 'center', py: 4 }}>
          <Box
            sx={{
              display: 'inline-flex',
              p: 2,
              borderRadius: '50%',
              backgroundColor: 'var(--tone-red-bg)',
              color: themeTokens.color.semantic.error,
              mb: 3,
            }}
          >
            <XCircle size={48} strokeWidth={1.5} />
          </Box>
          <Typography
            component="h1"
            sx={{
              color: themeTokens.color.ink[950],
              fontFamily: themeTokens.typography.heading,
              fontSize: '1.5rem',
              fontWeight: 700,
            }}
          >
            Invalid invitation
          </Typography>
          <Typography sx={{ mt: 1, color: themeTokens.color.ink[600], maxWidth: 320, mx: 'auto' }}>
            {error || 'Please use the link from your invitation email.'}
          </Typography>
          <Box sx={{ mt: 3 }}>
            <Link
              component={RouterLink}
              to={routePaths.signIn}
              sx={{ color: themeTokens.color.brand.teal, fontWeight: 600 }}
            >
              Go to sign in
            </Link>
          </Box>
        </Box>
      </AuthLayout>
    );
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
          Accept invitation
        </Typography>
        <Typography
          sx={{
            mt: 1,
            color: themeTokens.color.ink[600],
            fontSize: '0.9rem',
          }}
        >
          Set your password to activate your Elysium account.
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
        <Box>
          <TextField
            label="Password"
            type={showPassword ? 'text' : 'password'}
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            autoComplete="new-password"
            autoFocus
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
          {password && (
            <Box sx={{ mt: 1 }}>
              <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
                <LinearProgress
                  variant="determinate"
                  value={passwordStrength.score}
                  sx={{
                    flexGrow: 1,
                    height: 6,
                    borderRadius: 3,
                    backgroundColor: themeTokens.color.line.subtle,
                    '& .MuiLinearProgress-bar': {
                      backgroundColor: passwordStrength.color,
                      borderRadius: 3,
                    },
                  }}
                />
                <Typography
                  sx={{
                    color: passwordStrength.color,
                    fontSize: '0.75rem',
                    fontWeight: 600,
                    minWidth: 60,
                  }}
                >
                  {passwordStrength.label}
                </Typography>
              </Box>
            </Box>
          )}
        </Box>

        <TextField
          label="Confirm password"
          type={showPassword ? 'text' : 'password'}
          value={confirmPassword}
          onChange={(e) => setConfirmPassword(e.target.value)}
          autoComplete="new-password"
          required
          disabled={busy}
          fullWidth
          error={!passwordsMatch}
          helperText={!passwordsMatch ? 'Passwords do not match' : ''}
        />

        <Button
          type="submit"
          variant="contained"
          disabled={busy || !passwordsMatch}
          startIcon={
            busy ? (
              <CircularProgress size={16} color="inherit" aria-hidden="true" />
            ) : undefined
          }
          sx={{ ...primaryButtonSx, mt: 1 }}
        >
          {busy ? 'Activating account…' : 'Activate account'}
        </Button>
      </Box>

      <Box sx={{ mt: 3, textAlign: 'center' }}>
        <Typography sx={{ color: themeTokens.color.ink[600], fontSize: '0.85rem' }}>
          Already have an account?{' '}
          <Link
            component={RouterLink}
            to={routePaths.signIn}
            sx={{ color: themeTokens.color.brand.teal, fontWeight: 600 }}
          >
            Sign in
          </Link>
        </Typography>
      </Box>
    </AuthLayout>
  );
}
