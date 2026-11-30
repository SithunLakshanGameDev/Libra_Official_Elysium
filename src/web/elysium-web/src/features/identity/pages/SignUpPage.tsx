import { useState } from 'react';
import type { FormEvent } from 'react';

import {
  ArrowLeft,
  Building2,
  CheckCircle2,
  Eye,
  EyeOff,
  HandHelping,
  User,
} from 'lucide-react';
import {
  Alert,
  Box,
  Button,
  ButtonBase,
  Checkbox,
  CircularProgress,
  FormControlLabel,
  IconButton,
  InputAdornment,
  LinearProgress,
  Link,
  TextField,
  Typography,
} from '@mui/material';
import { Link as RouterLink, useNavigate } from 'react-router-dom';

import { apiClient, identitySession } from '../../../api/apiClient';
import { apiEndpoints } from '../../../api/apiEndpoints';
import { ApiError } from '../../../api/apiError';
import { routePaths } from '../../../routes/routePaths';
import { primaryButtonSx, softButtonSx } from '../../../theme/surfaces';
import { themeTokens } from '../../../theme/tokens';
import { AuthLayout } from './AuthLayout';

type RegistrationPath = 'citizen' | 'volunteer' | 'organisation';

interface PathOption {
  id: RegistrationPath;
  icon: React.ReactNode;
  title: string;
  description: string;
}

const pathOptions: PathOption[] = [
  {
    id: 'citizen',
    icon: <User size={24} strokeWidth={1.75} />,
    title: 'Citizen',
    description: 'Request assistance and track your submissions.',
  },
  {
    id: 'volunteer',
    icon: <HandHelping size={24} strokeWidth={1.75} />,
    title: 'Volunteer',
    description: 'Join our volunteer network and help those in need.',
  },
  {
    id: 'organisation',
    icon: <Building2 size={24} strokeWidth={1.75} />,
    title: 'Organisation',
    description: 'Partner with Elysium to coordinate relief efforts.',
  },
];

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

export function SignUpPage() {
  const navigate = useNavigate();
  const [selectedPath, setSelectedPath] = useState<RegistrationPath | null>(null);
  const [fullName, setFullName] = useState('');
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [confirmPassword, setConfirmPassword] = useState('');
  const [showPassword, setShowPassword] = useState(false);
  const [acceptTerms, setAcceptTerms] = useState(false);
  const [organisationName, setOrganisationName] = useState('');
  const [organisationDescription, setOrganisationDescription] = useState('');
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState(false);

  const passwordStrength = calculatePasswordStrength(password);
  const passwordsMatch = password === confirmPassword || confirmPassword === '';

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (busy || !selectedPath) return;

    if (password !== confirmPassword) {
      setError('Passwords do not match.');
      return;
    }

    if (!acceptTerms) {
      setError('You must accept the terms and conditions to continue.');
      return;
    }

    setBusy(true);
    setError('');

    try {
      // 1. Register the user
      await apiClient.post<
        { fullName: string; email: string; password: string; acceptTerms: boolean },
        { accessToken: string; refreshToken: string; accessTokenExpiresAtUtc: string; refreshTokenExpiresAtUtc: string }
      >(apiEndpoints.identity.register, {
        fullName: fullName.trim(),
        email: email.trim(),
        password,
        acceptTerms,
      });

      // 2. Sign in with the new credentials
      await identitySession.signIn(email.trim(), password);

      // 3. If volunteer, register as volunteer (pending verification)
      if (selectedPath === 'volunteer') {
        try {
          await apiClient.post(apiEndpoints.operations.volunteerRegister, {
            fullName: fullName.trim(),
            phone: null,
          });
        } catch {
          // Non-blocking: volunteer registration may fail but account is created
          console.warn('Volunteer registration step failed, but account was created.');
        }
      }

      // 4. If organisation, submit application
      if (selectedPath === 'organisation') {
        try {
          await apiClient.post(apiEndpoints.identity.organisationApplications, {
            name: organisationName.trim(),
            contactEmail: email.trim(),
            description: organisationDescription.trim(),
          });
        } catch {
          // Non-blocking: application may fail but account is created
          console.warn('Organisation application failed, but account was created.');
        }
      }

      setSuccess(true);

      // Navigate to dashboard after a brief delay
      setTimeout(() => {
        navigate(routePaths.dashboard, { replace: true });
      }, 2000);
    } catch (cause) {
      if (cause instanceof ApiError) {
        if (cause.status === 409) {
          setError('An account with this email already exists. Try signing in instead.');
        } else if (cause.status === 400) {
          setError(cause.problem?.detail || 'Please check your registration details and try again.');
        } else if (cause.isNetworkError) {
          setError('Cannot reach the Identity service. Please try again later.');
        } else {
          setError('Registration failed. Please try again.');
        }
      } else {
        setError('Registration failed. Please try again.');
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
            Account created!
          </Typography>
          <Typography sx={{ mt: 1, color: themeTokens.color.ink[600] }}>
            {selectedPath === 'volunteer'
              ? 'Your volunteer application has been submitted. Redirecting to dashboard…'
              : selectedPath === 'organisation'
                ? 'Your organisation application is under review. Redirecting to dashboard…'
                : 'Welcome to Elysium! Redirecting to dashboard…'}
          </Typography>
        </Box>
      </AuthLayout>
    );
  }

  if (!selectedPath) {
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
            Create your account
          </Typography>
          <Typography
            sx={{
              mt: 1,
              color: themeTokens.color.ink[600],
              fontSize: '0.9rem',
            }}
          >
            Choose how you want to join Elysium.
          </Typography>
        </Box>

        <Box sx={{ display: 'grid', gap: 2 }}>
          {pathOptions.map((option) => (
            <ButtonBase
              key={option.id}
              onClick={() => setSelectedPath(option.id)}
              sx={{
                display: 'flex',
                alignItems: 'flex-start',
                gap: 2,
                p: 2,
                borderRadius: themeTokens.radius.card,
                border: `1px solid ${themeTokens.color.line.default}`,
                backgroundColor: themeTokens.color.surface.primary,
                textAlign: 'left',
                transition: `all ${themeTokens.motion.standard}ms ${themeTokens.motion.easeOut}`,
                '&:hover': {
                  borderColor: themeTokens.color.brand.teal,
                  backgroundColor: themeTokens.color.surface.selected,
                },
              }}
            >
              <Box
                sx={{
                  display: 'flex',
                  alignItems: 'center',
                  justifyContent: 'center',
                  width: 48,
                  height: 48,
                  flexShrink: 0,
                  borderRadius: themeTokens.radius.control,
                  backgroundColor: themeTokens.color.brand.tealSoft,
                  color: themeTokens.color.brand.teal,
                }}
              >
                {option.icon}
              </Box>
              <Box sx={{ minWidth: 0 }}>
                <Typography
                  sx={{
                    color: themeTokens.color.ink[950],
                    fontSize: '1rem',
                    fontWeight: 700,
                  }}
                >
                  {option.title}
                </Typography>
                <Typography
                  sx={{
                    mt: 0.25,
                    color: themeTokens.color.ink[600],
                    fontSize: '0.85rem',
                    lineHeight: 1.5,
                  }}
                >
                  {option.description}
                </Typography>
              </Box>
            </ButtonBase>
          ))}
        </Box>

        <Typography
          sx={{
            mt: 3,
            p: 2,
            borderRadius: themeTokens.radius.control,
            backgroundColor: themeTokens.color.surface.subtle,
            color: themeTokens.color.ink[600],
            fontSize: '0.8rem',
            lineHeight: 1.5,
          }}
        >
          <strong>Staff accounts</strong> are created by invitation only. If you&apos;re a staff member,
          contact your administrator for an invitation link.
        </Typography>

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

  const pathLabel = pathOptions.find((p) => p.id === selectedPath)?.title ?? 'User';

  return (
    <AuthLayout>
      <Box sx={{ mb: 3 }}>
        <Button
          startIcon={<ArrowLeft size={18} strokeWidth={1.75} />}
          onClick={() => setSelectedPath(null)}
          sx={softButtonSx}
        >
          Back
        </Button>
      </Box>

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
          Register as {pathLabel}
        </Typography>
        <Typography
          sx={{
            mt: 1,
            color: themeTokens.color.ink[600],
            fontSize: '0.9rem',
          }}
        >
          Fill in your details to create your account.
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
          label="Full name"
          value={fullName}
          onChange={(e) => setFullName(e.target.value)}
          autoComplete="name"
          autoFocus
          required
          disabled={busy}
          fullWidth
        />

        <TextField
          label="Email"
          type="email"
          value={email}
          onChange={(e) => setEmail(e.target.value)}
          autoComplete="email"
          required
          disabled={busy}
          fullWidth
        />

        {selectedPath === 'organisation' && (
          <>
            <TextField
              label="Organisation name"
              value={organisationName}
              onChange={(e) => setOrganisationName(e.target.value)}
              required
              disabled={busy}
              fullWidth
            />
            <TextField
              label="Brief description of your organisation"
              value={organisationDescription}
              onChange={(e) => setOrganisationDescription(e.target.value)}
              multiline
              rows={2}
              disabled={busy}
              fullWidth
            />
          </>
        )}

        <Box>
          <TextField
            label="Password"
            type={showPassword ? 'text' : 'password'}
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            autoComplete="new-password"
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

        <FormControlLabel
          control={
            <Checkbox
              checked={acceptTerms}
              onChange={(e) => setAcceptTerms(e.target.checked)}
              disabled={busy}
            />
          }
          label={
            <Typography sx={{ fontSize: '0.85rem', color: themeTokens.color.ink[700] }}>
              I accept the{' '}
              <Link href="#" sx={{ color: themeTokens.color.brand.teal }}>
                Terms of Service
              </Link>{' '}
              and{' '}
              <Link href="#" sx={{ color: themeTokens.color.brand.teal }}>
                Privacy Policy
              </Link>
            </Typography>
          }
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
          {busy ? 'Creating account…' : 'Create account'}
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
