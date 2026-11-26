import { useEffect, useRef } from 'react';
import type { ReactNode } from 'react';

import { zodResolver } from '@hookform/resolvers/zod';
import { MailOutlineRounded } from '@mui/icons-material';
import { Alert, AlertTitle, Box, Button, InputAdornment, Link, TextField, Typography } from '@mui/material';
import { useForm } from 'react-hook-form';
import { Link as RouterLink } from 'react-router-dom';

import { visuallyHidden } from '../../../components/a11y/visuallyHidden';
import { themeTokens } from '../../../theme/tokens';
import { useLogin } from '../hooks/useLogin';
import { loginSchema } from '../schemas/loginSchema';
import type { LoginFormValues } from '../schemas/loginSchema';
import { muiField } from './fieldProps';
import { FieldLabel } from './FieldLabel';
import { FormErrorSummary } from './FormErrorSummary';
import type { SummaryItem } from './FormErrorSummary';
import { PasswordField } from './PasswordField';
import { SubmitButton } from './SubmitButton';

interface LoginFormProps {
  /** Lets the page add extras (such as sample accounts in mock mode) that can fill the form. */
  renderExtras?: (api: { fill: (identifier: string, password: string) => void }) => ReactNode;
}

export function LoginForm({ renderExtras }: LoginFormProps) {
  const { login, isPending, error, reset } = useLogin();
  const summaryRef = useRef<HTMLDivElement>(null);

  // After a failed submit, move focus to the summary so it is read out at once.
  const focusSummary = () => {
    setTimeout(() => summaryRef.current?.focus(), 0);
  };

  const {
    register,
    handleSubmit,
    setValue,
    setError,
    formState: { errors },
  } = useForm<LoginFormValues>({
    resolver: zodResolver(loginSchema),
    defaultValues: { identifier: '', password: '' },
  });

  const summary: SummaryItem[] = [
    errors.identifier && { fieldId: 'login-identifier', message: errors.identifier.message ?? '' },
    errors.password && { fieldId: 'login-password', message: errors.password.message ?? '' },
  ].filter((item): item is SummaryItem => Boolean(item));


  const onSubmit = async (values: LoginFormValues) => {
    reset();

    try {
      await login({ identifier: values.identifier.trim(), password: values.password });
    } catch (caught) {
      void caught; // The hook turns this into safe wording in `error`.
    }
  };

  // Server-side field messages (422) land on their fields.
  useEffect(() => {
    if (error?.fieldErrors) {
      for (const [field, message] of Object.entries(error.fieldErrors)) {
        if (field === 'identifier' || field === 'password') {
          setError(field, { message });
        }
      }
    }
  }, [error, setError]);

  return (
    <Box component="form" noValidate onSubmit={handleSubmit(onSubmit, focusSummary)} aria-labelledby="login-title">
      <Typography id="login-title" component="h1" sx={{ fontFamily: '"Source Serif 4", Georgia, serif', fontSize: '1.9rem', fontWeight: 650, lineHeight: 1.15, color: themeTokens.color.ink[950] }}>
        Welcome back
      </Typography>
      <Typography sx={{ mt: 0.75, mb: 2.5, color: themeTokens.color.ink[700], fontSize: '0.95rem', lineHeight: 1.5 }}>
        Sign in to follow your requests and updates.
      </Typography>

      <FormErrorSummary ref={summaryRef} items={summary} />

      {error && error.kind !== 'validation' && (
        <Alert severity={error.kind === 'network' ? 'warning' : 'error'} role="alert" sx={{ mb: 2 }}>
          <AlertTitle>{error.title}</AlertTitle>
          {error.message}
          {error.showSupport && (
            <Box sx={{ mt: 0.75 }}>
              <Link component={RouterLink} to="/help?tab=contact" sx={{ fontWeight: 700 }}>
                Contact support
              </Link>
            </Box>
          )}
        </Alert>
      )}

      <Box sx={{ display: 'grid', gap: 2 }}>
        <Box>
          <FieldLabel htmlFor="login-identifier">Email address</FieldLabel>
          <TextField
            {...muiField(register('identifier'), errors.identifier, 'login-identifier')}
            fullWidth
            placeholder="name@example.com"
            autoComplete="username"
            disabled={isPending}
            slotProps={{
              htmlInput: {
                'aria-invalid': Boolean(errors.identifier),
                'aria-describedby': errors.identifier ? 'login-identifier-error' : undefined,
                inputMode: 'email',
                autoCapitalize: 'none',
                spellCheck: false,
              },
              formHelperText: { id: 'login-identifier-error' },
              input: {
                startAdornment: (
                  <InputAdornment position="start">
                    <MailOutlineRounded aria-hidden="true" fontSize="small" />
                  </InputAdornment>
                ),
              },
            }}
          />
        </Box>

        <Box>
          <FieldLabel htmlFor="login-password">Password</FieldLabel>
          <PasswordField
            {...muiField(register('password'), errors.password, 'login-password')}
            fullWidth
            placeholder="Enter your password"
            autoComplete="current-password"
            disabled={isPending}
            describedBy={errors.password ? 'login-password-error' : undefined}
            htmlInputProps={{ 'aria-invalid': Boolean(errors.password) }}
            helperSlotProps={{ id: 'login-password-error' }}
          />
          <Box sx={{ display: 'flex', justifyContent: 'flex-end', mt: 0.5 }}>
            <Button component={RouterLink} to="/forgot-password" size="small" sx={{ minHeight: 44, color: themeTokens.color.focus }}>
              Forgot password?
            </Button>
          </Box>
        </Box>

        <SubmitButton pending={isPending} idleLabel="Sign in" pendingLabel="Signing in…" />

        <Box role="status" aria-live="polite" sx={visuallyHidden}>
          {isPending ? 'Signing in, please wait.' : ''}
        </Box>
      </Box>

      <Typography sx={{ mt: 2.5, textAlign: 'center', fontSize: '0.9rem', color: themeTokens.color.ink[800] }}>
        New to Elysium?{' '}
        <Link component={RouterLink} to="/signup" sx={{ fontWeight: 700 }}>
          Create an account
        </Link>
      </Typography>

      {renderExtras?.({
        fill: (identifier, password) => {
          setValue('identifier', identifier, { shouldValidate: false });
          setValue('password', password, { shouldValidate: false });
        },
      })}

      <Box sx={{ mt: 3, pt: 2, borderTop: `1px solid ${themeTokens.color.line.subtle}`, textAlign: 'center', fontSize: '0.86rem', color: themeTokens.color.ink[700] }}>
        Need help?{' '}
        <Link component={RouterLink} to="/help?tab=contact" sx={{ fontWeight: 700 }}>
          Contact support
        </Link>
      </Box>
    </Box>
  );
}
