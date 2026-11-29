import { zodResolver } from '@hookform/resolvers/zod';
import { Alert, Box, Button, CircularProgress, TextField, Typography } from '@mui/material';
import { useSnackbar } from 'notistack';
import { useForm } from 'react-hook-form';

import { themeTokens } from '../../../theme/tokens';
import { useChangePassword } from '../api/settingsQueries';
import { passwordSchema, settingsRules, type PasswordFormValues } from '../schemas/settingsSchemas';
import { applyServerFieldErrors, describeSettingsError } from '../utils/applyServerErrors';

const fields = ['currentPassword', 'newPassword'] as const;

export function SecuritySettingsForm() {
  const changePassword = useChangePassword();
  const { enqueueSnackbar } = useSnackbar();
  const form = useForm<PasswordFormValues>({
    resolver: zodResolver(passwordSchema),
    defaultValues: { currentPassword: '', newPassword: '', confirmPassword: '' },
  });
  const { errors } = form.formState;

  const onSubmit = form.handleSubmit(async ({ currentPassword, newPassword }) => {
    try {
      await changePassword.mutateAsync({ currentPassword, newPassword });
      enqueueSnackbar('Password changed. Sign in again with your new password.', { variant: 'success' });
    } catch (error) {
      if (!applyServerFieldErrors(error, fields, form.setError)) {
        form.setError('root', { message: describeSettingsError(error) });
      }
    }
  });

  return (
    <Box component="form" noValidate onSubmit={onSubmit} sx={{ display: 'grid', gap: 2.5, maxWidth: 560 }}>
      <Typography sx={{ color: themeTokens.color.ink[600], fontSize: '0.9rem', lineHeight: 1.5 }}>
        Use at least {settingsRules.passwordMin} characters with upper and lower case letters, a number and a
        symbol. Changing your password signs you out everywhere, including this device.
      </Typography>

      {errors.root?.message && <Alert severity="error">{errors.root.message}</Alert>}

      <TextField
        label="Current password"
        type="password"
        autoComplete="current-password"
        required
        {...form.register('currentPassword')}
        error={Boolean(errors.currentPassword)}
        helperText={errors.currentPassword?.message}
      />

      <TextField
        label="New password"
        type="password"
        autoComplete="new-password"
        required
        {...form.register('newPassword')}
        error={Boolean(errors.newPassword)}
        helperText={errors.newPassword?.message}
      />

      <TextField
        label="Confirm new password"
        type="password"
        autoComplete="new-password"
        required
        {...form.register('confirmPassword')}
        error={Boolean(errors.confirmPassword)}
        helperText={errors.confirmPassword?.message}
      />

      <Box>
        <Button
          type="submit"
          variant="contained"
          disabled={changePassword.isPending}
          startIcon={
            changePassword.isPending ? <CircularProgress size={16} color="inherit" aria-hidden="true" /> : undefined
          }
        >
          {changePassword.isPending ? 'Changing…' : 'Change password'}
        </Button>
      </Box>
    </Box>
  );
}
