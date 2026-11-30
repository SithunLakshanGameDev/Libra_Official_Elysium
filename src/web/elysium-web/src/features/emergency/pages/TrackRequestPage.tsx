import { useState } from 'react';
import type { FormEvent } from 'react';

import { Check, Circle, Clock, Search } from 'lucide-react';
import {
  Alert,
  Box,
  Button,
  CircularProgress,
  Link,
  TextField,
  Typography,
} from '@mui/material';
import { Link as RouterLink, useSearchParams } from 'react-router-dom';

import { apiClient } from '../../../api/apiClient';
import { apiEndpoints } from '../../../api/apiEndpoints';
import { ApiError } from '../../../api/apiError';
import { PageCard } from '../../../components/page/PageCard';
import { PageHeader } from '../../../components/layout/PageHeader';
import { routePaths } from '../../../routes/routePaths';
import { primaryButtonSx } from '../../../theme/surfaces';
import { themeTokens } from '../../../theme/tokens';
import { helpCategoryById } from '../../shared/categories';

interface TimelineEntry {
  label: string;
  detail: string;
  whenLabel: string;
}

interface TrackedRequest {
  referenceNumber: string;
  status: string;
  statusLabel: string;
  requestType: string;
  district: string;
  submittedLabel: string;
  nextStep: string;
  timeline: TimelineEntry[];
}

const statusColors: Record<string, { bg: string; text: string; icon: React.ReactNode }> = {
  Submitted: {
    bg: 'var(--tone-blue-bg)',
    text: 'var(--tone-blue-solid)',
    icon: <Clock size={16} strokeWidth={2} />,
  },
  UnderReview: {
    bg: 'var(--tone-gold-bg)',
    text: 'var(--warning)',
    icon: <Circle size={16} strokeWidth={2} />,
  },
  Approved: {
    bg: 'var(--tone-teal-bg)',
    text: 'var(--success)',
    icon: <Check size={16} strokeWidth={2} />,
  },
  Assigned: {
    bg: 'var(--tone-periwinkle-bg)',
    text: 'var(--accent-periwinkle)',
    icon: <Circle size={16} strokeWidth={2} />,
  },
  InProgress: {
    bg: 'var(--tone-slate-bg)',
    text: 'var(--primary)',
    icon: <Circle size={16} strokeWidth={2} />,
  },
  Fulfilled: {
    bg: 'var(--tone-teal-bg)',
    text: 'var(--success)',
    icon: <Check size={16} strokeWidth={2} />,
  },
  Closed: {
    bg: 'var(--surface-secondary)',
    text: 'var(--text-muted)',
    icon: <Check size={16} strokeWidth={2} />,
  },
  Rejected: {
    bg: 'var(--tone-red-bg)',
    text: 'var(--critical)',
    icon: <Circle size={16} strokeWidth={2} />,
  },
  Cancelled: {
    bg: 'var(--surface-secondary)',
    text: 'var(--text-muted)',
    icon: <Circle size={16} strokeWidth={2} />,
  },
};

export function TrackRequestPage() {
  const [searchParams] = useSearchParams();
  const initialRef = searchParams.get('ref') || '';

  const [referenceNumber, setReferenceNumber] = useState(initialRef);
  const [trackingCode, setTrackingCode] = useState('');
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState('');
  const [request, setRequest] = useState<TrackedRequest | null>(null);

  async function handleSubmit(event: FormEvent) {
    event.preventDefault();
    if (busy) return;

    if (!referenceNumber.trim()) {
      setError('Please enter your reference number.');
      return;
    }

    if (!trackingCode.trim()) {
      setError('Please enter your tracking code.');
      return;
    }

    setBusy(true);
    setError('');
    setRequest(null);

    try {
      const response = await apiClient.get<{
        referenceNumber: string;
        status: string;
        submittedAtUtc: string;
        updatedAtUtc: string;
        closedAtUtc?: string | null;
      }>(
        `${apiEndpoints.public.emergencyRequest(referenceNumber.trim())}?code=${encodeURIComponent(trackingCode.trim())}`,
      );

      const submitted = new Date(response.submittedAtUtc);
      const updated = new Date(response.updatedAtUtc);
      const closed = response.closedAtUtc ? new Date(response.closedAtUtc) : null;
      const formatWhen = (value: Date) =>
        value.toLocaleString(undefined, {
          dateStyle: 'medium',
          timeStyle: 'short',
        });

      const timeline: TimelineEntry[] = [
        {
          label: 'Submitted',
          detail: 'Your emergency request was received.',
          whenLabel: formatWhen(submitted),
        },
      ];

      if (updated.getTime() !== submitted.getTime()) {
        timeline.push({
          label: response.status,
          detail: 'Latest status update from coordinators.',
          whenLabel: formatWhen(updated),
        });
      }

      if (closed) {
        timeline.push({
          label: 'Closed',
          detail: 'This request is closed.',
          whenLabel: formatWhen(closed),
        });
      }

      setRequest({
        referenceNumber: response.referenceNumber,
        status: response.status,
        statusLabel: response.status,
        requestType: '',
        district: '',
        submittedLabel: formatWhen(submitted),
        nextStep:
          response.status === 'Closed' || response.status === 'Fulfilled'
            ? 'No further action is required.'
            : 'Keep this code safe. Coordinators may contact you using the details you provided.',
        timeline,
      });
    } catch (cause) {
      if (cause instanceof ApiError) {
        if (cause.status === 404) {
          setError('Request not found. Please check your reference number and tracking code.');
        } else if (cause.status === 403) {
          setError('Invalid tracking code. Please check and try again.');
        } else if (cause.isNetworkError) {
          setError('Cannot reach the server. Please try again later.');
        } else {
          setError('Could not retrieve your request. Please try again.');
        }
      } else {
        setError('Could not retrieve your request. Please try again.');
      }
    } finally {
      setBusy(false);
    }
  }

  const statusStyle = request ? statusColors[request.status] || statusColors.Submitted : null;
  const category = request?.requestType ? helpCategoryById[request.requestType as keyof typeof helpCategoryById] : null;

  return (
    <PageCard labelledBy="track-title">
      <PageHeader
        id="track-title"
        title="Track Request"
        subtitle="Enter your reference number and tracking code to view your request status."
      />

      <Box
        component="form"
        onSubmit={handleSubmit}
        sx={{ display: 'grid', gap: 2.5, mt: 3 }}
      >
        {error && (
          <Alert severity="error">{error}</Alert>
        )}

        <TextField
          label="Reference number"
          value={referenceNumber}
          onChange={(e) => setReferenceNumber(e.target.value)}
          placeholder="e.g. ER-2026-12345"
          disabled={busy}
          fullWidth
        />

        <TextField
          label="Tracking code"
          value={trackingCode}
          onChange={(e) => setTrackingCode(e.target.value)}
          placeholder="e.g. ABC123"
          disabled={busy}
          fullWidth
        />

        <Button
          type="submit"
          variant="contained"
          disabled={busy}
          startIcon={
            busy ? (
              <CircularProgress size={16} color="inherit" aria-hidden="true" />
            ) : (
              <Search size={18} strokeWidth={1.75} />
            )
          }
          sx={primaryButtonSx}
        >
          {busy ? 'Looking up…' : 'Track request'}
        </Button>
      </Box>

      {request && (
        <Box sx={{ mt: 4 }}>
          <Box
            sx={{
              p: 3,
              borderRadius: themeTokens.radius.card,
              border: `1px solid ${themeTokens.color.line.default}`,
              backgroundColor: themeTokens.color.surface.primary,
            }}
          >
            <Box sx={{ display: 'flex', flexWrap: 'wrap', alignItems: 'flex-start', justifyContent: 'space-between', gap: 2 }}>
              <Box>
                <Typography sx={{ color: themeTokens.color.ink[600], fontSize: '0.8rem', fontWeight: 600 }}>
                  Reference
                </Typography>
                <Typography
                  sx={{
                    fontFamily: themeTokens.typography.mono,
                    fontSize: '1.1rem',
                    fontWeight: 700,
                    letterSpacing: '0.02em',
                  }}
                >
                  {request.referenceNumber}
                </Typography>
              </Box>

              {statusStyle && (
                <Box
                  sx={{
                    display: 'inline-flex',
                    alignItems: 'center',
                    gap: 0.75,
                    px: 1.5,
                    py: 0.5,
                    borderRadius: themeTokens.radius.pill,
                    backgroundColor: statusStyle.bg,
                    color: statusStyle.text,
                    fontSize: '0.85rem',
                    fontWeight: 700,
                  }}
                >
                  {statusStyle.icon}
                  {request.statusLabel}
                </Box>
              )}
            </Box>

            <Box sx={{ display: 'grid', gridTemplateColumns: { xs: '1fr', sm: '1fr 1fr' }, gap: 2, mt: 3 }}>
              <Box>
                <Typography sx={{ color: themeTokens.color.ink[600], fontSize: '0.8rem', fontWeight: 600 }}>
                  Type
                </Typography>
                <Typography sx={{ fontWeight: 600 }}>
                  {category?.label || request.requestType}
                </Typography>
              </Box>
              <Box>
                <Typography sx={{ color: themeTokens.color.ink[600], fontSize: '0.8rem', fontWeight: 600 }}>
                  District
                </Typography>
                <Typography sx={{ fontWeight: 600 }}>{request.district}</Typography>
              </Box>
              <Box>
                <Typography sx={{ color: themeTokens.color.ink[600], fontSize: '0.8rem', fontWeight: 600 }}>
                  Submitted
                </Typography>
                <Typography sx={{ fontWeight: 600 }}>{request.submittedLabel}</Typography>
              </Box>
            </Box>

            {request.nextStep && (
              <Alert severity="info" sx={{ mt: 3 }}>
                <Typography sx={{ fontWeight: 600, fontSize: '0.9rem' }}>Next step</Typography>
                <Typography sx={{ mt: 0.5, fontSize: '0.9rem' }}>{request.nextStep}</Typography>
              </Alert>
            )}
          </Box>

          {request.timeline && request.timeline.length > 0 && (
            <Box sx={{ mt: 3 }}>
              <Typography
                component="h2"
                sx={{
                  mb: 2,
                  color: themeTokens.color.ink[950],
                  fontSize: '1rem',
                  fontWeight: 700,
                }}
              >
                Timeline
              </Typography>

              <Box
                component="ol"
                sx={{
                  m: 0,
                  p: 0,
                  listStyle: 'none',
                }}
              >
                {request.timeline.map((entry, index) => (
                  <Box
                    component="li"
                    key={index}
                    sx={{
                      position: 'relative',
                      pl: 4,
                      pb: index < request.timeline.length - 1 ? 3 : 0,

                      '&::before': {
                        content: '""',
                        position: 'absolute',
                        left: 7,
                        top: 24,
                        width: 2,
                        height: index < request.timeline.length - 1 ? 'calc(100% - 8px)' : 0,
                        backgroundColor: themeTokens.color.line.default,
                      },
                    }}
                  >
                    <Box
                      sx={{
                        position: 'absolute',
                        left: 0,
                        top: 4,
                        width: 16,
                        height: 16,
                        borderRadius: '50%',
                        backgroundColor: index === 0 ? themeTokens.color.brand.teal : themeTokens.color.line.default,
                        border: `2px solid ${themeTokens.color.surface.primary}`,
                      }}
                    />
                    <Box sx={{ display: 'flex', flexWrap: 'wrap', justifyContent: 'space-between', gap: 1, mb: 0.5 }}>
                      <Typography sx={{ fontWeight: 700, fontSize: '0.9rem' }}>
                        {entry.label}
                      </Typography>
                      <Typography sx={{ color: themeTokens.color.ink[600], fontSize: '0.8rem' }}>
                        {entry.whenLabel}
                      </Typography>
                    </Box>
                    <Typography sx={{ color: themeTokens.color.ink[700], fontSize: '0.85rem', lineHeight: 1.5 }}>
                      {entry.detail}
                    </Typography>
                  </Box>
                ))}
              </Box>
            </Box>
          )}
        </Box>
      )}

      <Box
        sx={{
          mt: 4,
          pt: 3,
          borderTop: `1px solid ${themeTokens.color.line.subtle}`,
        }}
      >
        <Typography sx={{ color: themeTokens.color.ink[600], fontSize: '0.85rem' }}>
          Need help with a new situation?{' '}
          <Link
            component={RouterLink}
            to={routePaths.emergency}
            sx={{ color: themeTokens.color.brand.teal, fontWeight: 600 }}
          >
            Submit a new request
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
