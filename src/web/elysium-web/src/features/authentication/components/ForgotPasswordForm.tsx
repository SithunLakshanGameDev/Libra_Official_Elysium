import { useEffect, useRef } from 'react';

import { zodResolver } from '@hookform/resolvers/zod';
import { MailOutlineRounded } from '@mui/icons-material';
import { Alert, AlertTitle, Box, InputAdornment, Link, TextField, Typography } from '@mui/material';
import { useForm } from 'react-hook-form';
import { Link as RouterLink } from 'react-router-dom';

import { visuallyHidden } from '../../../components/a11y/visuallyHidden';
import { themeTokens } from '../../../theme/tokens';
import { usePasswordRecovery } from '../hooks/usePasswordRecovery';
import { forgotPasswordSchema } from '../schemas/forgotPasswordSchema';
import type { ForgotPasswordFormValues } from '../schemas/forgotPasswordSchema';
import { muiField } from './fieldProps';
import { FieldLabel } from './FieldLabel';
import { FormErrorSummary } from './FormErrorSummary';
import { SubmitButton } from './SubmitButton';

/** The message is identical whether or not an account matches, so it reveals nothing. */
export const neutralRecoveryMessage =
  'If an account matches this address, reset instructions will be sent.';

export function ForgotPasswordForm() {
  const { requestReset, isPending, isDone, error } = usePasswordRecovery();
  const summaryRef = useRef<HTMLDivElement>(null);

  // After a failed submit, move focus to the summary so it is read out at once.
  const focusSummary = () => {
    setTimeout(() => summaryRef.current?.focus(), 0);
  };
  const doneRef = useRef<HTMLDivElement>(null);

  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<ForgotPasswordFormValues>({
    resolver: zodResolver(forgotPasswordSchema),
    defaultValues: { email: '' },
  });


  useEffect(() => {
    if (isDone) {
      doneRef.current?.focus();
    }
  }, [isDone]);

  const onSubmit = async (values: ForgotPasswordFormValues) => {
    try {
      await requestReset({ email: values.email.trim() });
    } catch (caught) {
      void caught; // Network or server faults appear through `error`.
    }
  };

  return (
    <Box>
      <Typography component="h1" sx={{ fontFamily: '"Source Serif 4", Georgia, serif', fontSize: '1.9rem', fontWeight: 650, lineHeight: 1.15, color: themeTokens.color.ink[950] }}>
        Reset your password
      </Typography>
      <Typography sx={{ mt: 0.75, mb: 2.5, color: themeTokens.color.ink[700], fontSize: '0.95rem', lineHeight: 1.5 }}>
        Enter the email address associated with your account.
      </Typography>

      {isDone ? (
        <Box
          ref={doneRef}
          tabIndex={-1}
          role="status"
          sx={{ p: 2.5, textAlign: 'center', borderRadius: '16px', border: `1px solid ${themeTokens.color.line.default}`, backgroundColor: 'rgba(252, 231, 238, 0.35)', '&:focus-visible': { outlineOffset: 3 } }}
        >
          <Typography component="h2" sx={{ fontSize: '1.05rem', fontWeight: 750, color: themeTokens.color.ink[950] }}>
            Check your inbox
          </Typography>
          <Typography sx={{ mt: 0.75, fontSize: '0.9rem', lineHeight: 1.5, color: themeTokens.color.ink[800] }}>
            {neutralRecoveryMessage}
          </Typography>
        </Box>
      ) : (
        <Box component="form" noValidate onSubmit={handleSubmit(onSubmit, focusSummary)}>
          <FormErrorSummary
            ref={summaryRef}
            items={errors.email ? [{ fieldId: 'recovery-email', message: errors.email.message ?? '' }] : []}
          />

          {error && (
            <Alert severity="warning" role="alert" sx={{ mb: 2 }}>
              <AlertTitle>{error.title}</AlertTitle>
              {error.message}
            </Alert>
          )}

          <Box sx={{ display: 'grid', gap: 2 }}>
            <Box>
              <FieldLabel htmlFor="recovery-email">Email address</FieldLabel>
              <TextField
                {...muiField(register('email'), errors.email, 'recovery-email')}
                fullWidth
                placeholder="name@example.com"
                autoComplete="email"
                disabled={isPending}
                slotProps={{
                  htmlInput: { 'aria-invalid': Boolean(errors.email), 'aria-describedby': errors.email ? 'recovery-email-error' : undefined, inputMode: 'email', autoCapitalize: 'none', spellCheck: false },
                  formHelperText: { id: 'recovery-email-error' },
                  input: { startAdornment: (<InputAdornment position="start"><MailOutlineRounded aria-hidden="true" fontSize="small" /></InputAdornment>) },
                }}
              />
            </Box>

            <SubmitButton pending={isPending} idleLabel="Send reset link" pendingLabel="Sending…" />

            <Box role="status" aria-live="polite" sx={visuallyHidden}>
              {isPending ? 'Sending reset instructions, please wait.' : ''}
            </Box>
          </Box>
        </Box>
      )}

      <Typography sx={{ mt: 2.5, textAlign: 'center', fontSize: '0.9rem' }}>
        <Link component={RouterLink} to="/login" sx={{ fontWeight: 700 }}>
          Back to sign in
        </Link>
      </Typography>
    </Box>
  );
}
