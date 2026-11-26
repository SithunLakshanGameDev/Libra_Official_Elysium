import type { ReactNode } from 'react';

import { ArrowBackRounded, HelpOutlineRounded } from '@mui/icons-material';
import { Box, Button, Typography } from '@mui/material';
import { Link as RouterLink } from 'react-router-dom';

import { ElysiumBrand } from '../../../components/brand/ElysiumBrand';
import { themeTokens } from '../../../theme/tokens';
import { AuthArtwork } from './AuthArtwork';

interface AuthLayoutProps {
  /** Short lines shown over the landscape on larger screens. */
  headline: string[];
  /** Quiet supporting line under the headline. */
  subline: string;
  /** Three small words along the bottom of the landscape. */
  tags: [string, string, string];
  children: ReactNode;
}

const serif = '"Source Serif 4", "Newsreader", Georgia, "Times New Roman", serif';

/**
 * Shared frame for sign-in, sign-up and recovery. No application navigation:
 * these are the only pages where a visitor has not entered the app yet.
 *
 * On narrow screens the landscape is dropped completely so the form is the
 * first thing a person reaches.
 */
export function AuthLayout({ headline, subline, tags, children }: AuthLayoutProps) {
  return (
    <Box
      sx={{
        minHeight: '100dvh',
        display: 'flex',
        flexDirection: 'column',
        px: { xs: 1.5, sm: 3 },
        py: { xs: 1.5, sm: 2.5 },
        backgroundColor: themeTokens.color.canvas.base,
        backgroundImage: [
          themeTokens.gradient.atmospheric,
          themeTokens.gradient.application,
        ].join(','),
      }}
    >
      <Box
        component="header"
        sx={{
          display: 'flex',
          alignItems: 'center',
          justifyContent: 'space-between',
          gap: 1,
          width: '100%',
          maxWidth: 1040,
          mx: 'auto',
          mb: { xs: 1.5, sm: 2.5 },
        }}
      >
        <ElysiumBrand />

        <Box sx={{ display: 'flex', alignItems: 'center', gap: { xs: 0, sm: 1 } }}>
          <Button
            component={RouterLink}
            to="/help"
            startIcon={<HelpOutlineRounded />}
            sx={{ minHeight: 44, color: themeTokens.color.ink[800], display: { xs: 'none', sm: 'inline-flex' } }}
          >
            Help
          </Button>
          <Button
            component={RouterLink}
            to="/dashboard"
            startIcon={<ArrowBackRounded />}
            sx={{ minHeight: 44, color: themeTokens.color.focus, whiteSpace: 'nowrap' }}
          >
            Back to home
          </Button>
        </Box>
      </Box>

      <Box
        sx={{
          display: 'grid',
          gridTemplateColumns: { xs: 'minmax(0, 1fr)', md: 'minmax(0, 0.85fr) minmax(0, 1fr)' },
          width: '100%',
          maxWidth: 1040,
          mx: 'auto',
          overflow: 'hidden',
          borderRadius: { xs: '18px', md: '22px' },
          backgroundColor: '#FFFFFF',
          boxShadow: '0 24px 60px rgba(72, 62, 104, 0.14)',
          border: '1px solid rgba(255,255,255,0.9)',
        }}
      >
        {/* Decorative panel. Everything meaningful in it is real text. */}
        <Box
          sx={{
            position: 'relative',
            display: { xs: 'none', md: 'flex' },
            flexDirection: 'column',
            justifyContent: 'space-between',
            minHeight: 520,
            p: 4,
          }}
        >
          <AuthArtwork />

          <Box sx={{ position: 'relative' }}>
            <Typography
              component="p"
              sx={{
                fontFamily: serif,
                fontSize: '1.9rem',
                lineHeight: 1.18,
                color: themeTokens.color.ink[950],
              }}
            >
              {headline.map((line) => (
                <Box component="span" key={line} sx={{ display: 'block' }}>
                  {line}
                </Box>
              ))}
            </Typography>

            <Box sx={{ width: 28, height: 1, my: 2, backgroundColor: themeTokens.color.line.strong }} />

            <Typography sx={{ maxWidth: 220, fontSize: '0.92rem', lineHeight: 1.5, color: themeTokens.color.ink[800] }}>
              {subline}
            </Typography>
          </Box>

          <Typography
            sx={{
              position: 'relative',
              fontSize: '0.74rem',
              fontWeight: 650,
              color: themeTokens.color.ink[950],
              textShadow: '0 1px 2px rgba(255,255,255,0.7)',
            }}
          >
            {tags.join('  ·  ')}
          </Typography>
        </Box>

        <Box
          component="main"
          id="main-content"
          sx={{
            display: 'flex',
            flexDirection: 'column',
            justifyContent: 'center',
            minWidth: 0,
            px: { xs: 2.25, sm: 5 },
            py: { xs: 3, sm: 4.5 },
          }}
        >
          {children}
        </Box>
      </Box>

      <Typography
        sx={{
          maxWidth: 1040,
          mx: 'auto',
          mt: 2,
          textAlign: 'center',
          fontSize: '0.8rem',
          color: themeTokens.color.ink[700],
        }}
      >
        Public registration is for citizens. Staff access is invitation-only.
      </Typography>
    </Box>
  );
}
