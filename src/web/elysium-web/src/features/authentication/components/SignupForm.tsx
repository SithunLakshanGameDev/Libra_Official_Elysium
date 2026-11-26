import { useEffect, useRef } from 'react';

import { zodResolver } from '@hookform/resolvers/zod';
import { MailOutlineRounded, PersonOutlineRounded } from '@mui/icons-material';
import {
  Alert,
  AlertTitle,
  Box,
  Checkbox,
  FormControlLabel,
  FormHelperText,
  InputAdornment,
  Link,
  TextField,
  Typography,
} from '@mui/material';
import { Controller, useForm, useWatch } from 'react-hook-form';
import { Link as RouterLink } from 'react-router-dom';

import { visuallyHidden } from '../../../components/a11y/visuallyHidden';
import { themeTokens } from '../../../theme/tokens';
import type { SignupResult } from '../api/identityContracts';
import { useSignup } from '../hooks/useSignup';
import { signupSchema } from '../schemas/signupSchema';
import type { SignupFormValues } from '../schemas/signupSchema';
import { muiField } from './fieldProps';
import { FieldLabel } from './FieldLabel';
import { FormErrorSummary } from './FormErrorSummary';
import type { SummaryItem } from './FormErrorSummary';
import { PasswordField } from './PasswordField';
import { PasswordRequirements } from './PasswordRequirements';
import { SubmitButton } from './SubmitButton';

interface SignupFormProps {
  onCreated: (result: SignupResult) => void;
}

/**
 * Public registration. There is deliberately no role, permission, staff type,
 * crisis or area input here: whatever is submitted, the account is a citizen.
 */
export function SignupForm({ onCreated }: SignupFormProps) {
  const { signup, isPending, error, reset } = useSignup();
  const summaryRef = useRef<HTMLDivElement>(null);

  // After a failed submit, move focus to the summary so it is read out at once.
  const focusSummary = () => {
    setTimeout(() => summaryRef.current?.focus(), 0);
  };

  const {
    register,
    control,
    handleSubmit,
    setError,
    formState: { errors },
  } = useForm<SignupFormValues>({
    resolver: zodResolver(signupSchema),
    defaultValues: {
      displayName: '',
      email: '',
      password: '',
      confirmPassword: '',
      acceptedTerms: false,
    },
  });

  const password = useWatch({ control, name: 'password' }) ?? '';

  const summary: SummaryItem[] = [
    errors.displayName && { fieldId: 'signup-name', message: errors.displayName.message ?? '' },
    errors.email && { fieldId: 'signup-email', message: errors.email.message ?? '' },
    errors.password && { fieldId: 'signup-password', message: errors.password.message ?? '' },
    errors.confirmPassword && { fieldId: 'signup-confirm', message: errors.confirmPassword.message ?? '' },
    errors.acceptedTerms && { fieldId: 'signup-terms', message: errors.acceptedTerms.message ?? '' },
  ].filter((item): item is SummaryItem => Boolean(item));


  useEffect(() => {
    if (error?.fieldErrors) {
      for (const [field, message] of Object.entries(error.fieldErrors)) {
        if (field in signupSchema.shape || field === 'displayName' || field === 'email' || field === 'password') {
          setError(field as keyof SignupFormValues, { message });
        }
      }
    }
  }, [error, setError]);

  const onSubmit = async (values: SignupFormValues) => {
    reset();

    try {
      const result = await signup({
        displayName: values.displayName.trim(),
        email: values.email.trim(),
        password: values.password,
        acceptedTerms: values.acceptedTerms,
      });

      onCreated(result);
    } catch (caught) {
      void caught; // Shown through `error`. The typed values stay in the form.
    }
  };

  return (
    <Box component="form" noValidate onSubmit={handleSubmit(onSubmit, focusSummary)} aria-labelledby="signup-title">
      <Typography id="signup-title" component="h1" sx={{ fontFamily: '"Source Serif 4", Georgia, serif', fontSize: '1.9rem', fontWeight: 650, lineHeight: 1.15, color: themeTokens.color.ink[950] }}>
        Create your account
      </Typography>
      <Typography sx={{ mt: 0.75, color: themeTokens.color.ink[700], fontSize: '0.95rem', lineHeight: 1.5 }}>
        Request support and keep track of progress.
      </Typography>
      <Typography sx={{ mt: 1, mb: 2.25, fontSize: '0.84rem', lineHeight: 1.5, color: themeTokens.color.ink[800] }}>
        Public registration creates a citizen account. Staff access is managed by invitation.
      </Typography>

      <FormErrorSummary ref={summaryRef} items={summary} />

      {error && error.kind !== 'validation' && (
        <Alert severity={error.kind === 'network' ? 'warning' : 'error'} role="alert" sx={{ mb: 2 }}>
          <AlertTitle>{error.title}</AlertTitle>
          {error.message}
        </Alert>
      )}

      <Box sx={{ display: 'grid', gap: 1.75 }}>
        <Box>
          <FieldLabel htmlFor="signup-name">Display name</FieldLabel>
          <TextField
            {...muiField(register('displayName'), errors.displayName, 'signup-name')}
            fullWidth
            placeholder="Your name"
            autoComplete="name"
            disabled={isPending}
            slotProps={{
              htmlInput: { 'aria-invalid': Boolean(errors.displayName), 'aria-describedby': errors.displayName ? 'signup-name-error' : undefined },
              formHelperText: { id: 'signup-name-error' },
              input: { startAdornment: (<InputAdornment position="start"><PersonOutlineRounded aria-hidden="true" fontSize="small" /></InputAdornment>) },
            }}
          />
        </Box>

        <Box>
          <FieldLabel htmlFor="signup-email">Email address</FieldLabel>
          <TextField
            {...muiField(register('email'), errors.email, 'signup-email')}
            fullWidth
            placeholder="name@example.com"
            autoComplete="email"
            disabled={isPending}
            slotProps={{
              htmlInput: { 'aria-invalid': Boolean(errors.email), 'aria-describedby': errors.email ? 'signup-email-error' : undefined, inputMode: 'email', autoCapitalize: 'none', spellCheck: false },
              formHelperText: { id: 'signup-email-error' },
              input: { startAdornment: (<InputAdornment position="start"><MailOutlineRounded aria-hidden="true" fontSize="small" /></InputAdornment>) },
            }}
          />
        </Box>

        <Box>
          <FieldLabel htmlFor="signup-password">Password</FieldLabel>
          <PasswordField
            {...muiField(register('password'), errors.password, 'signup-password')}
            fullWidth
            placeholder="Create a password"
            autoComplete="new-password"
            disabled={isPending}
            describedBy={errors.password ? 'signup-password-error signup-password-rules' : 'signup-password-rules'}
            htmlInputProps={{ 'aria-invalid': Boolean(errors.password) }}
            helperSlotProps={{ id: 'signup-password-error' }}
          />
          <PasswordRequirements id="signup-password-rules" password={password} />
        </Box>

        <Box>
          <FieldLabel htmlFor="signup-confirm">Confirm password</FieldLabel>
          <PasswordField
            {...muiField(register('confirmPassword'), errors.confirmPassword, 'signup-confirm')}
            fullWidth
            placeholder="Confirm your password"
            autoComplete="new-password"
            disabled={isPending}
            describedBy={errors.confirmPassword ? 'signup-confirm-error' : undefined}
            htmlInputProps={{ 'aria-invalid': Boolean(errors.confirmPassword) }}
            helperSlotProps={{ id: 'signup-confirm-error' }}
          />
        </Box>

        <Box>
          <Controller
            control={control}
            name="acceptedTerms"
            render={({ field }) => (
              <FormControlLabel
                sx={{ alignItems: 'flex-start', m: 0 }}
                control={
                  <Checkbox
                    id="signup-terms"
                    checked={field.value}
                    onChange={(event) => field.onChange(event.target.checked)}
                    onBlur={field.onBlur}
                    inputRef={field.ref}
                    disabled={isPending}
                    slotProps={{
                      input: {
                        'aria-invalid': Boolean(errors.acceptedTerms),
                        'aria-describedby': errors.acceptedTerms ? 'signup-terms-error' : undefined,
                      },
                    }}
                    sx={{ p: 1.1 }}
                  />
                }
                label={
                  <Typography component="span" sx={{ fontSize: '0.88rem', pt: 1.1, display: 'block' }}>
                    I agree to the{' '}
                    <Link component={RouterLink} to="/help?tab=privacy" target="_blank" rel="noopener">
                      Terms and Privacy Notice
                    </Link>
                  </Typography>
                }
              />
            )}
          />
          {errors.acceptedTerms && (
            <FormHelperText id="signup-terms-error" error sx={{ ml: 1.5 }}>
              {errors.acceptedTerms.message}
            </FormHelperText>
          )}
        </Box>

        <SubmitButton pending={isPending} idleLabel="Create account" pendingLabel="Creating account…" />

        <Box role="status" aria-live="polite" sx={visuallyHidden}>
          {isPending ? 'Creating your account, please wait.' : ''}
        </Box>
      </Box>

      <Typography sx={{ mt: 2.25, textAlign: 'center', fontSize: '0.9rem', color: themeTokens.color.ink[800] }}>
        Already registered?{' '}
        <Link component={RouterLink} to="/login" sx={{ fontWeight: 700 }}>
          Sign in
        </Link>
      </Typography>
    </Box>
  );
}
