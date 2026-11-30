import type { PropsWithChildren } from 'react';

import { Box, Typography } from '@mui/material';

import { ElysiumMark } from '../../../components/brand/ElysiumMark';
import { themeTokens } from '../../../theme/tokens';

/**
 * Split-panel layout for auth pages (sign-in, sign-up, accept-invitation).
 * Left panel: brand with topo pattern on larger screens.
 * Right panel: form card.
 * Mobile: single-column, brand above form.
 */
export function AuthLayout({ children }: PropsWithChildren) {
  return (
    <Box
      sx={{
        minHeight: '100dvh',
        display: 'grid',
        gridTemplateColumns: { xs: '1fr', md: '1fr 1fr' },
        backgroundColor: themeTokens.color.canvas.base,
      }}
    >
      {/* Brand panel */}
      <Box
        sx={{
          display: 'flex',
          flexDirection: 'column',
          alignItems: 'center',
          justifyContent: 'center',
          gap: 3,
          px: 4,
          py: { xs: 4, md: 6 },
          backgroundColor: '#012a4a',
          borderRight: { md: '1px solid #014f86' },
          position: 'relative',
          overflow: 'hidden',
          minHeight: { xs: 180, md: 'auto' },
        }}
      >
        {/* Topo pattern overlay */}
        <Box
          sx={{
            position: 'absolute',
            inset: 0,
            backgroundImage: 'url(/assets/patterns/topo.svg)',
            backgroundSize: '600px',
            backgroundRepeat: 'repeat',
            opacity: 0.08,
            pointerEvents: 'none',
          }}
        />

        <Box
          sx={{
            position: 'relative',
            zIndex: 1,
            display: 'flex',
            flexDirection: 'column',
            alignItems: 'center',
            gap: 2,
          }}
        >
          <ElysiumMark size={80} />

          <Typography
            component="span"
            sx={{
              color: '#a9d6e5',
              fontFamily: themeTokens.typography.heading,
              fontSize: { xs: '1.5rem', md: '2rem' },
              fontWeight: 700,
              letterSpacing: '-0.02em',
              textAlign: 'center',
            }}
          >
            Elysium
          </Typography>

          <Typography
            sx={{
              color: '#89c2d9',
              fontSize: { xs: '0.9rem', md: '1rem' },
              textAlign: 'center',
              maxWidth: 320,
              lineHeight: 1.6,
              display: { xs: 'none', md: 'block' },
            }}
          >
            Coordinating community support in times of crisis.
          </Typography>
        </Box>
      </Box>

      {/* Form panel */}
      <Box
        sx={{
          display: 'flex',
          flexDirection: 'column',
          alignItems: 'center',
          justifyContent: 'center',
          px: { xs: 2, sm: 4, md: 6 },
          py: { xs: 4, md: 6 },
        }}
      >
        <Box sx={{ width: '100%', maxWidth: 420 }}>{children}</Box>
      </Box>
    </Box>
  );
}
