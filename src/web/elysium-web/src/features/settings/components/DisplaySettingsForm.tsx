import { useState } from 'react';

import { zodResolver } from '@hookform/resolvers/zod';
import {
  Alert,
  Box,
  Button,
  CircularProgress,
  FormControl,
  FormControlLabel,
  FormLabel,
  Radio,
  RadioGroup,
  TextField,
  Typography,
} from '@mui/material';
import { useSnackbar } from 'notistack';
import { Controller, useForm, useWatch } from 'react-hook-form';

import { themeTokens } from '../../../theme/tokens';
import { useThemeMode, type ThemePreference } from '../../../theme/ThemeModeContext';
import { useDisplayPreferences, useSignedInAccount, useUpdateDisplayPreferences } from '../api/settingsQueries';
import { displaySchema, settingsRules, timeZoneOptions, type DisplayFormValues } from '../schemas/settingsSchemas';
import { applyServerFieldErrors, describeSettingsError } from '../utils/applyServerErrors';
import { formatDateTime } from '../utils/formatDateTime';
import { settingsDefaults } from './settingsDefaults';

const themeLabels: Record<ThemePreference, string> = {
  light: 'Light',
  dark: 'Dark',
  system: 'Match my device',
};

const fields = ['theme', 'timeZone', 'dateFormat'] as const;

export function DisplaySettingsForm() {
  const account = useSignedInAccount();
  const preferences = useDisplayPreferences();
  const update = useUpdateDisplayPreferences();
  const { preference, setPreference } = useThemeMode();
  const { enqueueSnackbar } = useSnackbar();
  const [previewAt] = useState(() => new Date());

  // Theme follows what this device shows; time zone and date format come from the account when signed in.
  const values: DisplayFormValues = {
    theme: preference,
    timeZone: preferences.data?.timeZone ?? settingsDefaults.timeZone,
    dateFormat: (settingsRules.dateFormats as readonly string[]).includes(preferences.data?.dateFormat ?? '')
      ? (preferences.data!.dateFormat as DisplayFormValues['dateFormat'])
      : settingsDefaults.dateFormat,
  };

  const form = useForm<DisplayFormValues>({
    resolver: zodResolver(displaySchema),
    values,
    resetOptions: { keepDirtyValues: true },
  });
  const { errors } = form.formState;
  const [timeZone, dateFormat] = useWatch({ control: form.control, name: ['timeZone', 'dateFormat'] });
  const zones = (timeZoneOptions as readonly string[]).includes(timeZone)
    ? timeZoneOptions
    : [timeZone, ...timeZoneOptions];

  const onSubmit = form.handleSubmit(async (data) => {
    try {
      await update.mutateAsync(data);
      enqueueSnackbar('Display preferences saved to your account.', { variant: 'success' });
    } catch (error) {
      if (!applyServerFieldErrors(error, fields, form.setError)) {
        form.setError('root', { message: describeSettingsError(error) });
      }
    }
  });

  return (
    <Box component="form" noValidate onSubmit={onSubmit} sx={{ display: 'grid', gap: 2.5, maxWidth: 560 }}>
      {errors.root?.message && <Alert severity="error">{errors.root.message}</Alert>}

      <Controller
        control={form.control}
        name="theme"
        render={({ field }) => (
          <FormControl>
            <FormLabel id="settings-theme-label">Theme</FormLabel>
            <RadioGroup
              row
              aria-labelledby="settings-theme-label"
              value={field.value}
              onChange={(_, next) => {
                const theme = next as ThemePreference;
                field.onChange(theme);
                setPreference(theme);
              }}
            >
              {settingsRules.themes.map((theme) => (
                <FormControlLabel key={theme} value={theme} control={<Radio />} label={themeLabels[theme]} />
              ))}
            </RadioGroup>
          </FormControl>
        )}
      />

      {account ? (
        <>
          <TextField
            select
            label="Time zone"
            {...form.register('timeZone')}
            disabled={preferences.isPending}
            slotProps={{ select: { native: true }, inputLabel: { shrink: true } }}
            error={Boolean(errors.timeZone)}
            helperText={errors.timeZone?.message}
          >
            {zones.map((zone) => <option key={zone} value={zone}>{zone}</option>)}
          </TextField>

          <TextField
            select
            label="Date format"
            {...form.register('dateFormat')}
            disabled={preferences.isPending}
            slotProps={{ select: { native: true }, inputLabel: { shrink: true } }}
            error={Boolean(errors.dateFormat)}
            helperText={errors.dateFormat?.message}
          >
            {settingsRules.dateFormats.map((format) => (
              <option key={format} value={format}>{formatDateTime(previewAt, format, timeZone)}</option>
            ))}
          </TextField>

          <Typography sx={{ color: themeTokens.color.ink[600], fontSize: '0.86rem' }}>
            Preview: {formatDateTime(previewAt, dateFormat, timeZone)}
          </Typography>

          {preferences.isError && <Alert severity="warning">{describeSettingsError(preferences.error)}</Alert>}

          <Box>
            <Button
              type="submit"
              variant="contained"
              disabled={update.isPending || preferences.isPending}
              startIcon={update.isPending ? <CircularProgress size={16} color="inherit" aria-hidden="true" /> : undefined}
            >
              {update.isPending ? 'Saving…' : 'Save to my account'}
            </Button>
          </Box>
        </>
      ) : (
        <Typography sx={{ color: themeTokens.color.ink[600], fontSize: '0.86rem' }}>
          Theme changes apply to this device straight away. Sign in to save your time zone and date format.
        </Typography>
      )}
    </Box>
  );
}
