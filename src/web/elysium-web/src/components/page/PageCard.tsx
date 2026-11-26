import type { ReactNode } from 'react';

import { Paper, Typography } from '@mui/material';
import type { SxProps, Theme } from '@mui/material/styles';

import { cardSurfaceSx } from '../../theme/surfaces';
import { themeTokens } from '../../theme/tokens';

interface PageCardProps {
  children: ReactNode;
  labelledBy?: string;
  sx?: SxProps<Theme>;
  padded?: boolean;
}

/** The frosted white panel every page content block sits in. */
export function PageCard({
  children,
  labelledBy,
  sx,
  padded = true,
}: PageCardProps) {
  return (
    <Paper
      component="section"
      elevation={0}
      aria-labelledby={labelledBy}
      sx={[
        {
          ...cardSurfaceSx,
          p: padded ? { xs: 2, md: 3 } : 0,
        },
        ...(Array.isArray(sx) ? sx : [sx]),
      ]}
    >
      {children}
    </Paper>
  );
}

/** Small heading for rail cards. */
export function RailTitle({
  id,
  children,
}: {
  id?: string;
  children: ReactNode;
}) {
  return (
    <Typography
      id={id}
      component="h2"
      sx={{
        color: themeTokens.color.ink[950],
        fontSize: '1.05rem',
        fontWeight: 750,
        lineHeight: 1.3,
      }}
    >
      {children}
    </Typography>
  );
}
