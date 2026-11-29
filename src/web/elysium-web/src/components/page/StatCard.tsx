import type { ReactNode } from 'react';

import { Box, Paper, Typography } from '@mui/material';

import { themeTokens } from '../../theme/tokens';

interface StatCardProps {
  label: string;
  value: string | number;
  icon?: ReactNode;
  hint?: string;
  tone?: 'default' | 'critical' | 'warning' | 'success' | 'info';
}

const toneColor = {
  default: 'var(--primary)',
  critical: 'var(--critical)',
  warning: 'var(--warning)',
  success: 'var(--success)',
  info: 'var(--information)',
} as const;

export function StatCard({
  label,
  value,
  icon,
  hint,
  tone = 'default',
}: StatCardProps) {
  const accent = toneColor[tone];

  return (
    <Paper
      elevation={0}
      sx={{
        p: 2,
        minWidth: 0,
        border: `1px solid ${themeTokens.color.line.default}`,
        borderRadius: themeTokens.radius.card,
        backgroundColor: themeTokens.color.surface.primary,
        borderLeft: `3px solid ${accent}`,
      }}
    >
      <Box sx={{ display: 'flex', alignItems: 'flex-start', gap: 1.5 }}>
        {icon && (
          <Box
            aria-hidden="true"
            sx={{
              display: 'grid',
              placeItems: 'center',
              width: 36,
              height: 36,
              borderRadius: themeTokens.radius.control,
              color: accent,
              backgroundColor: 'var(--surface-hover)',
              flexShrink: 0,
            }}
          >
            {icon}
          </Box>
        )}
        <Box sx={{ minWidth: 0 }}>
          <Typography
            sx={{
              color: themeTokens.color.ink[600],
              fontSize: '0.75rem',
              fontWeight: 600,
              letterSpacing: '0.04em',
              textTransform: 'uppercase',
            }}
          >
            {label}
          </Typography>
          <Typography
            sx={{
              mt: 0.5,
              color: themeTokens.color.ink[950],
              fontFamily: themeTokens.typography.mono,
              fontSize: '1.35rem',
              fontWeight: 700,
              lineHeight: 1.2,
            }}
          >
            {value}
          </Typography>
          {hint && (
            <Typography
              sx={{
                mt: 0.5,
                color: themeTokens.color.ink[600],
                fontSize: '0.75rem',
              }}
            >
              {hint}
            </Typography>
          )}
        </Box>
      </Box>
    </Paper>
  );
}
