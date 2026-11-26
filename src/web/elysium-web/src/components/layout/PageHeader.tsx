import type { ReactNode } from 'react';

import { Box, Typography } from '@mui/material';

import { themeTokens } from '../../theme/tokens';

interface PageHeaderProps {
  id?: string;
  title: string;
  subtitle?: string;
  actions?: ReactNode;
  level?: 'h1' | 'h2';
}

export function PageHeader({
  id,
  title,
  subtitle,
  actions,
  level = 'h1',
}: PageHeaderProps) {
  return (
    <Box
      sx={{
        display: 'flex',
        flexWrap: 'wrap',
        alignItems: 'flex-start',
        justifyContent: 'space-between',
        gap: 2,
      }}
    >
      <Box sx={{ minWidth: 0 }}>
        <Typography
          id={id}
          component={level}
          sx={{
            color: themeTokens.color.ink[950],
            fontSize: level === 'h1' ? '1.65rem' : '1.2rem',
            fontWeight: 750,
            letterSpacing: '-0.01em',
            lineHeight: 1.2,
            overflowWrap: 'anywhere',
          }}
        >
          {title}
        </Typography>

        {subtitle && (
          <Typography
            sx={{
              mt: 0.6,
              color: themeTokens.color.ink[600],
              fontSize: '0.9rem',
              lineHeight: 1.5,
            }}
          >
            {subtitle}
          </Typography>
        )}
      </Box>

      {actions && (
        <Box
          sx={{
            display: 'flex',
            flexWrap: 'wrap',
            alignItems: 'center',
            gap: 1,
          }}
        >
          {actions}
        </Box>
      )}
    </Box>
  );
}
