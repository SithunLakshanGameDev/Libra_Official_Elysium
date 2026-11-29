import { ArrowRight, FileText } from 'lucide-react';
import {
  Box,
  Button,
  Paper,
  Typography,
} from '@mui/material';
import { Link as RouterLink } from 'react-router-dom';

import { cardSurfaceSx, sectionIconSx } from '../../../theme/surfaces';
import { assistanceDetailsPath, routePaths } from '../../../routes/routePaths';
import { themeTokens } from '../../../theme/tokens';

import { statusMeta } from '../statusMeta';
import { useRequests } from '../state/requestsStore';
import { ongoingStatuses } from '../types';
import { RequestStatusChip } from './RequestStatusChip';
interface YourSupportSummaryProps {
  /** Session state arrives with LEAD-007. Until then the citizen is treated as signed in. */
  signedIn?: boolean;
}

/** Private module: it never blocks the public parts of Home and can fail on its own. */
export function YourSupportSummary({ signedIn = true }: YourSupportSummaryProps) {
  const requests = useRequests();
  const active = signedIn
    ? requests.filter((request) => ongoingStatuses.includes(request.status))
    : [];

  return (
    <Paper
      component="section"
      elevation={0}
      aria-labelledby="your-support-title"
      sx={{ ...cardSurfaceSx, p: 2 }}
    >
      <Box sx={{ display: 'flex', alignItems: 'center', gap: 1.5 }}>
        <Box aria-hidden="true" sx={sectionIconSx}>
          <FileText size={18} strokeWidth={1.75} aria-hidden="true" />
        </Box>

        <Typography
          id="your-support-title"
          component="h2"
          sx={{
            color: themeTokens.color.ink[900],
            fontFamily: themeTokens.typography.heading,
            fontSize: '1.125rem',
            fontWeight: 700,
            lineHeight: 1.25,
          }}
        >
          Your Support
        </Typography>
      </Box>

      {!signedIn ? (
        <SupportPanel
          title="Sign in to see your support"
          message="Your requests and their progress are private, so they only appear when you are signed in."
        />
      ) : active.length === 0 ? (
        <SupportPanel
          title="No active requests yet"
          message="When you submit a request, you’ll see its status, updates and next steps here."
          action={<RequestSupportButton />}
        />
      ) : (
        <Box sx={{ display: 'grid', gap: 1.25, mt: 1.5 }}>
          <Box
            component="ul"
            sx={{ display: 'grid', gap: 1, m: 0, p: 0, listStyle: 'none' }}
          >
            {active.slice(0, 2).map((request) => (
              <Box
                component="li"
                key={request.id}
                sx={{
                  display: 'grid',
                  gap: 0.5,
                  p: 1.5,
                  borderRadius: '14px',
                  backgroundColor: 'var(--panel-bg)',
                  border: `1px solid ${themeTokens.color.line.subtle}`,
                }}
              >
                <Typography sx={{ color: themeTokens.color.ink[600], fontSize: '0.7rem', fontWeight: 650 }}>
                  {request.id}
                </Typography>
                <Typography sx={{ color: themeTokens.color.ink[950], fontSize: '0.9rem', fontWeight: 750 }}>
                  {request.title}
                </Typography>
                <Box>
                  <RequestStatusChip status={request.status} />
                </Box>
                <Typography sx={{ color: themeTokens.color.ink[700], fontSize: '0.76rem', lineHeight: 1.4 }}>
                  {statusMeta[request.status].helper}
                </Typography>
                <Button
                  component={RouterLink}
                  to={assistanceDetailsPath(request.id)}
                  size="small"
                  endIcon={<ArrowRight size={16} strokeWidth={1.75} />}
                  aria-label={`View ${request.title}, ${request.id}`}
                  sx={{ justifySelf: 'start', minHeight: 44, color: themeTokens.color.focus }}
                >
                  View
                </Button>
              </Box>
            ))}
          </Box>

          <Button
            component={RouterLink}
            to={routePaths.assistance.root}
            size="small"
            sx={{ justifySelf: 'start', minHeight: 44, color: themeTokens.color.focus }}
          >
            All my requests ({requests.length})
          </Button>
        </Box>
      )}
    </Paper>
  );
}

function RequestSupportButton() {
  return (
    <Button
      component={RouterLink}
      to={routePaths.assistance.create}
      variant="contained"
      endIcon={<ArrowRight size={16} strokeWidth={1.75} />}
      sx={{
        minHeight: 44,
        px: 3,
        background: themeTokens.gradient.roseAction,
        boxShadow: '0 10px 22px rgba(225, 77, 125, 0.26)',
        '&:hover': {
          background: themeTokens.gradient.roseAction,
          filter: 'brightness(0.96)',
        },
      }}
    >
      Request Support
    </Button>
  );
}

function SupportPanel({
  title,
  message,
  action,
}: {
  title: string;
  message: string;
  action?: React.ReactNode;
}) {
  return (
      <Box
        sx={{
          display: 'grid',
          justifyItems: 'center',
          gap: 1.5,
          mt: 1.5,
          p: 2,
          borderRadius: '16px',
          background:
            'linear-gradient(135deg, rgba(253,231,240,0.95), rgba(250,232,244,0.8))',
          border: '1px solid rgba(236, 111, 152, 0.14)',
        }}
      >
        <Box
          sx={{
            display: 'grid',
            gridTemplateColumns: 'auto minmax(0, 1fr)',
            alignItems: 'center',
            gap: 1.75,
          }}
        >
          <Box
            aria-hidden="true"
            sx={{
              display: 'grid',
              placeItems: 'center',
              width: 58,
              height: 58,
              borderRadius: '50%',
              color: themeTokens.color.brand.rose,
              backgroundColor: 'rgba(246, 160, 190, 0.35)',

              '& svg': {
                fontSize: 28,
              },
            }}
          >
            <FileText size={18} strokeWidth={1.75} aria-hidden="true" />
          </Box>

          <Box sx={{ minWidth: 0 }}>
            <Typography
              sx={{
                color: themeTokens.color.ink[950],
                fontSize: '0.9rem',
                fontWeight: 750,
                lineHeight: 1.3,
              }}
            >
              {title}
            </Typography>

            <Typography
              sx={{
                mt: 0.4,
                color: themeTokens.color.ink[600],
                fontSize: '0.74rem',
                lineHeight: 1.45,
              }}
            >
              {message}
            </Typography>
          </Box>
        </Box>

        {action}
      </Box>
  );
}
