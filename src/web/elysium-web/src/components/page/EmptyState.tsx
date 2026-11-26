import type { ReactNode } from 'react';

import { Box, Typography } from '@mui/material';

import { themeTokens } from '../../theme/tokens';
import { AccentIcon } from './Badges';

interface EmptyStateProps {
  icon: ReactNode;
  title: string;
  message: string;
  action?: ReactNode;
}

export function EmptyState({
  icon,
  title,
  message,
  action,
}: EmptyStateProps) {
  return (
    <Box
      sx={{
        display: 'grid',
        justifyItems: 'center',
        gap: 1.25,
        px: 2,
        py: 5,
        textAlign: 'center',
      }}
    >
      <AccentIcon tone="lavender" size={56} round>
        {icon}
      </AccentIcon>

      <Typography
        component="h3"
        sx={{
          color: themeTokens.color.ink[950],
          fontSize: '1rem',
          fontWeight: 750,
        }}
      >
        {title}
      </Typography>

      <Typography
        sx={{
          maxWidth: 360,
          color: themeTokens.color.ink[600],
          fontSize: '0.86rem',
          lineHeight: 1.5,
        }}
      >
        {message}
      </Typography>

      {action}
    </Box>
  );
}
