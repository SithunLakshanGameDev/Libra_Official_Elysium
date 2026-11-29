import type { ReactNode } from 'react';

import { Box, Typography } from '@mui/material';

import { sectionIconSx } from '../../theme/surfaces';
import { themeTokens } from '../../theme/tokens';

interface SectionHeaderProps {
  icon?: ReactNode;
  title: string;
  subtitle?: string;
  badge?: ReactNode;
  action?: ReactNode;
  id?: string;
}

export function SectionHeader({
  icon,
  title,
  subtitle,
  badge,
  action,
  id,
}: SectionHeaderProps) {
  return (
    <Box
      sx={{
        display: 'flex',
        flexWrap: 'wrap',
        alignItems: 'center',
        justifyContent: 'space-between',
        gap: 1.5,
      }}
    >
      <Box sx={{ display: 'flex', alignItems: 'center', gap: 1.5, minWidth: 0 }}>
        {icon && (
          <Box aria-hidden="true" sx={sectionIconSx}>
            {icon}
          </Box>
        )}
        <Box sx={{ minWidth: 0 }}>
          <Box sx={{ display: 'flex', alignItems: 'center', gap: 1.25 }}>
            <Typography
              id={id}
              component="h2"
              sx={{
                color: themeTokens.color.ink[900],
                fontFamily: themeTokens.typography.heading,
                fontSize: '1.125rem',
                fontWeight: 700,
                lineHeight: 1.35,
                overflowWrap: 'anywhere',
              }}
            >
              {title}
            </Typography>
            {badge}
          </Box>
          {subtitle && (
            <Typography
              sx={{
                mt: 0.25,
                color: themeTokens.color.ink[600],
                fontSize: '0.8rem',
              }}
            >
              {subtitle}
            </Typography>
          )}
        </Box>
      </Box>
      {action}
    </Box>
  );
}
