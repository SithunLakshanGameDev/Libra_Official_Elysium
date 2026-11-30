import { useState } from 'react';
import type { FormEvent } from 'react';

import { AlertTriangle, CheckCircle2, Copy, Flame } from 'lucide-react';
import {
  Alert,
  Box,
  Button,
  CircularProgress,
  FormControl,
  FormHelperText,
  IconButton,
  InputLabel,
  Link,
  MenuItem,
  Select,
  TextField,
  Tooltip,
  Typography,
} from '@mui/material';
import { Link as RouterLink } from 'react-router-dom';

import { apiClient } from '../../../api/apiClient';
import { apiEndpoints } from '../../../api/apiEndpoints';
import { ApiError } from '../../../api/apiError';
import { PageCard } from '../../../components/page/PageCard';
import { PageHeader } from '../../../components/layout/PageHeader';
import { routePaths } from '../../../routes/routePaths';
import { primaryButtonSx } from '../../../theme/surfaces';
import { themeTokens } from '../../../theme/tokens';
import {
  districts,
  helpCategories,
  type HelpCategoryId,
} from '../../shared/categories';

type EmergencyUrgency = 'high' | 'critical';

interface EmergencyForm {
  contactName: string;
  phone: string;
  email: string;
  description: string;
  peopleAffected: string;
  requestType: HelpCategoryId | '';
  district: string;
  urgency: EmergencyUrgency;
}

const emptyForm: EmergencyForm = {
  contactName: '',
  phone: '',
  email: '',
  description: '',
  peopleAffected: '1',
  requestType: '',
  district: '',
  urgency: 'high',
};

interface SubmissionResult {
  referenceNumber: string;
  trackingCode: string;
}

export function EmergencyRequestPage() {
  const [form, setForm] = useState<EmergencyForm>(emptyForm);
  const [errors, setErrors] = useState<Record<string, string>>({});
  const [busy, setBusy] = useState(false);
  const [submitError, setSubmitError] = useState('');
  const [result, setResult] = useState<SubmissionResult | null>(null);
  const [copiedRef, setCopiedRef] = useState(false);
  const [copiedCode, setCopiedCode] = useState(false);

  const update = <K extends keyof EmergencyForm>(field: K, value: EmergencyForm[K]) => {
    setForm((current) => ({ ...current, [field]: value }));
    setErrors((current) => {
      const next = { ...current };
      delete next[field];
      return next;
    });
  };

  function validate(): boolean {
    const found: Record<string, string> = {};

    if (!form.contactName.trim()) {
      found.contactName = 'Contact name is required';
    }

    if (!form.phone.trim()) {
      found.phone = 'Phone number is required';
    } else if (!/^[\d\s+()-]{7,20}$/.test(form.phone.trim())) {
      found.phone = 'Enter a valid phone number';
    }

    if (form.email.trim() && !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(form.email.trim())) {
      found.email = 'Enter a valid email address';
    }

    if (!form.description.trim()) {
      found.description = 'Please describe your situation';
    } else if (form.description.trim().length < 20) {
      found.description = 'Please provide at least 20 characters';
    }

    if (!form.requestType) {
      found.requestType = 'Select the type of help needed';
    }

    if (!form.district) {
      found.district = 'Select your district';
    }

    const people = Number(form.peopleAffected);
    if (isNaN(people) || people < 1) {
      found.peopleAffected = 'Enter at least 1 person';
    }

    setErrors(found);
    return Object.keys(found).length === 0;
  }

  async function handleSubmit(event: FormEvent) {
    event.preventDefault();
    if (busy) return;
    if (!validate()) return;

    setBusy(true);
    setSubmitError('');

    try {
      const response = await apiClient.post<
        {
          requestType: string;
          description: string;
          peopleAffected: number;
          urgency: string;
          guestContactName: string;
          guestContactPhone: string;
          guestContactEmail?: string;
          honeypot: string;
        },
        {
          referenceNumber: string;
          trackingCode: string;
          status: string;
          submittedAtUtc: string;
        }
      >(apiEndpoints.public.emergencyRequests, {
        requestType: form.requestType,
        description: [
          form.description.trim(),
          form.district ? `District: ${form.district}` : '',
        ]
          .filter(Boolean)
          .join('\n\n'),
        peopleAffected: Number(form.peopleAffected),
        urgency: form.urgency === 'critical' ? 'Critical' : 'High',
        guestContactName: form.contactName.trim(),
        guestContactPhone: form.phone.trim(),
        guestContactEmail: form.email.trim() || undefined,
        honeypot: '',
      });

      setResult({
        referenceNumber: response.referenceNumber,
        trackingCode: response.trackingCode,
      });
    } catch (cause) {
      if (cause instanceof ApiError) {
        if (cause.isNetworkError) {
          setSubmitError('Cannot reach the server. Please try again or call local emergency services.');
        } else {
          setSubmitError(cause.problem?.detail || 'Could not submit your request. Please try again.');
        }
      } else {
        setSubmitError('Could not submit your request. Please try again.');
      }
    } finally {
      setBusy(false);
    }
  }

  async function copyToClipboard(text: string, type: 'ref' | 'code') {
    try {
      await navigator.clipboard.writeText(text);
      if (type === 'ref') {
        setCopiedRef(true);
        setTimeout(() => setCopiedRef(false), 2000);
      } else {
        setCopiedCode(true);
        setTimeout(() => setCopiedCode(false), 2000);
      }
    } catch {
      // Fallback for older browsers
    }
  }

  if (result) {
    return (
      <PageCard labelledBy="emergency-success-title">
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
            id="emergency-success-title"
            component="h1"
            sx={{
              color: themeTokens.color.ink[950],
              fontFamily: themeTokens.typography.heading,
              fontSize: '1.5rem',
              fontWeight: 700,
            }}
          >
            Request submitted
          </Typography>

          <Typography sx={{ mt: 1, color: themeTokens.color.ink[600], maxWidth: 400, mx: 'auto' }}>
            Your emergency request has been received. A coordinator will review it and contact you shortly.
          </Typography>

          <Alert
            severity="warning"
            sx={{
              mt: 3,
              mx: 'auto',
              maxWidth: 440,
              textAlign: 'left',
            }}
          >
            <strong>Save these details!</strong> You will need them to track your request.
          </Alert>

          <Box
            sx={{
              mt: 3,
              p: 3,
              borderRadius: themeTokens.radius.card,
              border: `1px solid ${themeTokens.color.line.default}`,
              backgroundColor: themeTokens.color.surface.primary,
              maxWidth: 440,
              mx: 'auto',
            }}
          >
            <Box sx={{ mb: 2 }}>
              <Typography sx={{ color: themeTokens.color.ink[600], fontSize: '0.8rem', fontWeight: 600, mb: 0.5 }}>
                Reference Number
              </Typography>
              <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
                <Typography
                  sx={{
                    flexGrow: 1,
                    px: 2,
                    py: 1,
                    borderRadius: themeTokens.radius.control,
                    backgroundColor: themeTokens.color.surface.subtle,
                    fontFamily: themeTokens.typography.mono,
                    fontSize: '1.1rem',
                    fontWeight: 700,
                    letterSpacing: '0.05em',
                  }}
                >
                  {result.referenceNumber}
                </Typography>
                <Tooltip title={copiedRef ? 'Copied!' : 'Copy'}>
                  <IconButton
                    onClick={() => copyToClipboard(result.referenceNumber, 'ref')}
                    size="small"
                  >
                    <Copy size={18} strokeWidth={1.75} />
                  </IconButton>
                </Tooltip>
              </Box>
            </Box>

            <Box>
              <Typography sx={{ color: themeTokens.color.ink[600], fontSize: '0.8rem', fontWeight: 600, mb: 0.5 }}>
                Tracking Code
              </Typography>
              <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
                <Typography
                  sx={{
                    flexGrow: 1,
                    px: 2,
                    py: 1,
                    borderRadius: themeTokens.radius.control,
                    backgroundColor: themeTokens.color.surface.subtle,
                    fontFamily: themeTokens.typography.mono,
                    fontSize: '1.1rem',
                    fontWeight: 700,
                    letterSpacing: '0.05em',
                  }}
                >
                  {result.trackingCode}
                </Typography>
                <Tooltip title={copiedCode ? 'Copied!' : 'Copy'}>
                  <IconButton
                    onClick={() => copyToClipboard(result.trackingCode, 'code')}
                    size="small"
                  >
                    <Copy size={18} strokeWidth={1.75} />
                  </IconButton>
                </Tooltip>
              </Box>
            </Box>
          </Box>

          <Box sx={{ mt: 4, display: 'flex', flexWrap: 'wrap', justifyContent: 'center', gap: 2 }}>
            <Button
              component={RouterLink}
              to={`${routePaths.track}?ref=${encodeURIComponent(result.referenceNumber)}`}
              variant="contained"
              sx={primaryButtonSx}
            >
              Track your request
            </Button>
            <Button
              component={RouterLink}
              to={routePaths.map}
              variant="outlined"
            >
              View nearby shelters
            </Button>
          </Box>
        </Box>
      </PageCard>
    );
  }

  return (
    <PageCard labelledBy="emergency-title">
      <PageHeader
        id="emergency-title"
        title="Emergency Request"
        subtitle="Submit a request for urgent assistance. A coordinator will contact you."
      />

      <Alert
        severity="error"
        icon={<AlertTriangle size={20} strokeWidth={2} />}
        sx={{ mt: 2 }}
      >
        <Typography sx={{ fontWeight: 600 }}>In immediate danger?</Typography>
        <Typography sx={{ mt: 0.5, fontSize: '0.9rem' }}>
          Contact your official local emergency services first (Police, Fire, Ambulance).
          Elysium coordinates community support and is not an emergency line.
        </Typography>
      </Alert>

      {submitError && (
        <Alert severity="error" sx={{ mt: 2 }}>
          {submitError}
        </Alert>
      )}

      <Box
        component="form"
        onSubmit={handleSubmit}
        sx={{ display: 'grid', gap: 2.5, mt: 3 }}
      >
        <Typography
          component="h2"
          sx={{
            color: themeTokens.color.ink[600],
            fontSize: '0.78rem',
            fontWeight: 700,
            letterSpacing: '0.06em',
            textTransform: 'uppercase',
          }}
        >
          Contact Information
        </Typography>

        <TextField
          label="Contact name"
          value={form.contactName}
          onChange={(e) => update('contactName', e.target.value)}
          error={!!errors.contactName}
          helperText={errors.contactName}
          required
          disabled={busy}
          fullWidth
        />

        <TextField
          label="Phone number"
          value={form.phone}
          onChange={(e) => update('phone', e.target.value)}
          error={!!errors.phone}
          helperText={errors.phone || 'We will call this number to coordinate assistance'}
          required
          disabled={busy}
          fullWidth
        />

        <TextField
          label="Email (optional)"
          type="email"
          value={form.email}
          onChange={(e) => update('email', e.target.value)}
          error={!!errors.email}
          helperText={errors.email}
          disabled={busy}
          fullWidth
        />

        <Typography
          component="h2"
          sx={{
            mt: 2,
            color: themeTokens.color.ink[600],
            fontSize: '0.78rem',
            fontWeight: 700,
            letterSpacing: '0.06em',
            textTransform: 'uppercase',
          }}
        >
          Request Details
        </Typography>

        <FormControl fullWidth error={!!errors.requestType} required disabled={busy}>
          <InputLabel>Type of assistance needed</InputLabel>
          <Select
            value={form.requestType}
            onChange={(e) => update('requestType', e.target.value as HelpCategoryId)}
            label="Type of assistance needed"
          >
            {helpCategories.map((cat) => (
              <MenuItem key={cat.id} value={cat.id}>
                {cat.label}
              </MenuItem>
            ))}
          </Select>
          {errors.requestType && <FormHelperText>{errors.requestType}</FormHelperText>}
        </FormControl>

        <FormControl fullWidth error={!!errors.urgency} required disabled={busy}>
          <InputLabel>Urgency level</InputLabel>
          <Select
            value={form.urgency}
            onChange={(e) => update('urgency', e.target.value as EmergencyUrgency)}
            label="Urgency level"
            renderValue={(value) => {
              if (value === 'critical') {
                return (
                  <Box sx={{ display: 'inline-flex', alignItems: 'center', gap: 1 }}>
                    <Flame size={16} strokeWidth={2} color="var(--critical)" aria-hidden="true" />
                    <Box component="span" sx={{ color: 'var(--critical)', fontWeight: 700 }}>
                      Critical — life-threatening
                    </Box>
                  </Box>
                );
              }
              return (
                <Box sx={{ display: 'inline-flex', alignItems: 'center', gap: 1 }}>
                  <AlertTriangle size={16} strokeWidth={2} color="var(--warning)" aria-hidden="true" />
                  <Box component="span" sx={{ color: 'var(--tone-gold-fg)', fontWeight: 700 }}>
                    High — help within hours
                  </Box>
                </Box>
              );
            }}
          >
            <MenuItem value="high">
              <Box sx={{ display: 'flex', alignItems: 'flex-start', gap: 1.25, py: 0.25 }}>
                <AlertTriangle size={18} strokeWidth={2} color="var(--warning)" aria-hidden="true" />
                <Box>
                  <Typography sx={{ fontWeight: 700, color: 'var(--tone-gold-fg)' }}>
                    High
                  </Typography>
                  <Typography sx={{ fontSize: '0.8rem', color: 'var(--text-secondary)' }}>
                    Need help within hours
                  </Typography>
                </Box>
              </Box>
            </MenuItem>
            <MenuItem value="critical">
              <Box sx={{ display: 'flex', alignItems: 'flex-start', gap: 1.25, py: 0.25 }}>
                <Flame size={18} strokeWidth={2} color="var(--critical)" aria-hidden="true" />
                <Box>
                  <Typography sx={{ fontWeight: 700, color: 'var(--critical)' }}>
                    Critical
                  </Typography>
                  <Typography sx={{ fontSize: '0.8rem', color: 'var(--text-secondary)' }}>
                    Life-threatening situation
                  </Typography>
                </Box>
              </Box>
            </MenuItem>
          </Select>
        </FormControl>

        <TextField
          label="Describe your situation"
          value={form.description}
          onChange={(e) => update('description', e.target.value)}
          error={!!errors.description}
          helperText={errors.description || 'Include any important details about your situation'}
          multiline
          rows={3}
          required
          disabled={busy}
          fullWidth
        />

        <Box sx={{ display: 'grid', gridTemplateColumns: { xs: '1fr', sm: '1fr 1fr' }, gap: 2 }}>
          <FormControl fullWidth error={!!errors.district} required disabled={busy}>
            <InputLabel>District</InputLabel>
            <Select
              value={form.district}
              onChange={(e) => update('district', e.target.value)}
              label="District"
            >
              {districts.map((district) => (
                <MenuItem key={district} value={district}>
                  {district}
                </MenuItem>
              ))}
            </Select>
            {errors.district && <FormHelperText>{errors.district}</FormHelperText>}
          </FormControl>

          <TextField
            label="People affected"
            type="number"
            value={form.peopleAffected}
            onChange={(e) => update('peopleAffected', e.target.value)}
            error={!!errors.peopleAffected}
            helperText={errors.peopleAffected}
            slotProps={{ htmlInput: { min: 1 } }}
            required
            disabled={busy}
            fullWidth
          />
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
          sx={{ ...primaryButtonSx, mt: 2 }}
        >
          {busy ? 'Submitting…' : 'Submit emergency request'}
        </Button>
      </Box>

      <Box
        sx={{
          mt: 4,
          pt: 3,
          borderTop: `1px solid ${themeTokens.color.line.subtle}`,
        }}
      >
        <Typography sx={{ color: themeTokens.color.ink[600], fontSize: '0.85rem' }}>
          Already submitted a request?{' '}
          <Link
            component={RouterLink}
            to={routePaths.track}
            sx={{ color: themeTokens.color.brand.teal, fontWeight: 600 }}
          >
            Track its status
          </Link>
        </Typography>
        <Typography sx={{ mt: 1, color: themeTokens.color.ink[600], fontSize: '0.85rem' }}>
          Have an account?{' '}
          <Link
            component={RouterLink}
            to={routePaths.signIn}
            sx={{ color: themeTokens.color.brand.teal, fontWeight: 600 }}
          >
            Sign in
          </Link>{' '}
          to manage all your requests.
        </Typography>
      </Box>
    </PageCard>
  );
}
