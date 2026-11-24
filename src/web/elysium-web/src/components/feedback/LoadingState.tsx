import {
  Box,
  CircularProgress,
  Skeleton,
  Stack,
  Typography,
} from '@mui/material';

import { themeTokens } from '../../theme/tokens';
import { entranceSx } from '../../theme/motion';

interface LoadingStateProps {
  message?: string;
  /** Spinner for short waits; skeleton for route hydrate / page shells. */
  variant?: 'spinner' | 'skeleton';
}

export function LoadingState({
  message = 'Loading...',
  variant = 'spinner',
}: LoadingStateProps) {
  if (variant === 'skeleton') {
    return (
      <Box
        role="status"
        aria-live="polite"
        aria-label={message}
        sx={{
          display: 'grid',
          gap: 2,
          p: { xs: 2, md: 3 },
          ...entranceSx(0),
        }}
      >
        <Skeleton
          variant="rounded"
          height={48}
          sx={{ borderRadius: themeTokens.radius.control, maxWidth: 360 }}
        />
        <Skeleton
          variant="rounded"
          height={160}
          sx={{ borderRadius: themeTokens.radius.card }}
        />
        <Box
          sx={{
            display: 'grid',
            gridTemplateColumns: {
              xs: '1fr',
              md: '1fr 1fr',
            },
            gap: 2,
          }}
        >
          <Skeleton
            variant="rounded"
            height={120}
            sx={{ borderRadius: themeTokens.radius.card }}
          />
          <Skeleton
            variant="rounded"
            height={120}
            sx={{ borderRadius: themeTokens.radius.card }}
          />
        </Box>
        <Typography
          sx={{
            color: themeTokens.color.ink[600],
            fontSize: '0.85rem',
          }}
        >
          {message}
        </Typography>
      </Box>
    );
  }

  return (
    <Stack
      role="status"
      aria-live="polite"
      spacing={2}
      sx={{
        minHeight: 240,
        alignItems: 'center',
        justifyContent: 'center',
        ...entranceSx(0),
      }}
    >
      <CircularProgress aria-hidden="true" />

      <Typography sx={{ color: 'text.secondary' }}>{message}</Typography>
    </Stack>
  );
}
