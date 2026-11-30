import { zodResolver } from '@hookform/resolvers/zod';
import { Alert, Box, Button, CircularProgress, Skeleton, Stack, TextField } from '@mui/material';
import { useSnackbar } from 'notistack';
import { useForm } from 'react-hook-form';

import { useUpdateUserProfile, useUserProfile } from '../api/settingsQueries';
import {
  languageLabels,
  profileSchema,
  settingsRules,
  type ProfileFormValues,
} from '../schemas/settingsSchemas';
import { applyServerFieldErrors, describeSettingsError } from '../utils/applyServerErrors';

const fields = ['fullName', 'contactEmail', 'phoneNumber', 'preferredLanguage'] as const;

export function ProfileSettingsForm() {
  const profile = useUserProfile();
  const update = useUpdateUserProfile();
  const { enqueueSnackbar } = useSnackbar();

  const values: ProfileFormValues | undefined = profile.data && {
    fullName: profile.data.fullName,
    contactEmail: profile.data.contactEmail ?? '',
    phoneNumber: profile.data.phoneNumber ?? '',
    preferredLanguage: (settingsRules.languages as readonly string[]).includes(profile.data.preferredLanguage)
      ? (profile.data.preferredLanguage as ProfileFormValues['preferredLanguage'])
      : 'en',
  };

  const form = useForm<ProfileFormValues>({
    resolver: zodResolver(profileSchema),
    values,
    resetOptions: { keepDirtyValues: true },
  });
  const { errors, isDirty } = form.formState;

  if (profile.isPending) {
    return (
      <Stack spacing={2} role="status" aria-label="Loading your profile">
        <Skeleton variant="rounded" height={56} />
        <Skeleton variant="rounded" height={56} />
        <Skeleton variant="rounded" height={56} />
      </Stack>
    );
  }

  if (profile.isError) {
    return <Alert severity="error">{describeSettingsError(profile.error)}</Alert>;
  }

  const onSubmit = form.handleSubmit(async (data) => {
    try {
      await update.mutateAsync({
        fullName: data.fullName,
        contactEmail: data.contactEmail === '' ? null : data.contactEmail,
        phoneNumber: data.phoneNumber === '' ? null : data.phoneNumber,
        preferredLanguage: data.preferredLanguage,
      });
      enqueueSnackbar('Profile saved.', { variant: 'success' });
    } catch (error) {
      if (!applyServerFieldErrors(error, fields, form.setError)) {
        form.setError('root', { message: describeSettingsError(error) });
      }
    }
  });

  return (
    <Box component="form" noValidate onSubmit={onSubmit} sx={{ display: 'grid', gap: 2.5, maxWidth: 560 }}>
      {errors.root?.message && <Alert severity="error">{errors.root.message}</Alert>}

      <TextField
        label="Full name"
        autoComplete="name"
        required
        {...form.register('fullName')}
        error={Boolean(errors.fullName)}
        helperText={errors.fullName?.message}
      />

      <TextField
        label="Sign-in email"
        value={profile.data.loginEmail}
        disabled
        helperText="Used to sign in. Ask an administrator if it needs to change."
      />

      <TextField
        label="Contact email (optional)"
        type="email"
        autoComplete="email"
        {...form.register('contactEmail')}
        error={Boolean(errors.contactEmail)}
        helperText={errors.contactEmail?.message ?? 'Where responders can reach you, if different from your sign-in email.'}
      />

      <TextField
        label="Phone number (optional)"
        type="tel"
        autoComplete="tel"
        {...form.register('phoneNumber')}
        error={Boolean(errors.phoneNumber)}
        helperText={errors.phoneNumber?.message}
      />

      <TextField
        select
        label="Preferred language"
        {...form.register('preferredLanguage')}
        slotProps={{ select: { native: true }, inputLabel: { shrink: true } }}
        error={Boolean(errors.preferredLanguage)}
        helperText={errors.preferredLanguage?.message}
      >
        {settingsRules.languages.map((language) => (
          <option key={language} value={language}>{languageLabels[language]}</option>
        ))}
      </TextField>

      <Box>
        <Button
          type="submit"
          variant="contained"
          disabled={update.isPending || !isDirty}
          startIcon={update.isPending ? <CircularProgress size={16} color="inherit" aria-hidden="true" /> : undefined}
        >
          {update.isPending ? 'Saving…' : 'Save profile'}
        </Button>
      </Box>
    </Box>
  );
}
