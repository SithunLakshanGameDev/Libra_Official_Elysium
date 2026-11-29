import { ArrowRight, FileText, HeartHandshake } from 'lucide-react';
import {
  Box,
  Button,
  Paper,
  Typography,
} from '@mui/material';
import { Link as RouterLink } from 'react-router-dom';

import { HeroImage } from '../../../components/media/HeroImage';
import { useAccount } from '../../../hooks/useAccount';
import { routePaths } from '../../../routes/routePaths';
import { primaryButtonSx, softButtonSx } from '../../../theme/surfaces';
import { themeTokens } from '../../../theme/tokens';

function greetingForNow() {
  const hour = new Date().getHours();
  if (hour < 12) return 'Good morning';
  if (hour < 18) return 'Good afternoon';
  return 'Good evening';
}

export function CitizenHero() {
  const { isSignedIn, displayName } = useAccount();

  return (
    <Paper
      component="section"
      elevation={0}
      aria-labelledby="citizen-hero-title"
      sx={{
        position: 'relative',
        minHeight: {
          xs: themeTokens.hero.mobileMinimumHeight,
          md: themeTokens.hero.tabletHeight,
          xl: themeTokens.hero.desktopHeight,
        },
        overflow: 'hidden',
        isolation: 'isolate',
        border: `1px solid ${themeTokens.color.line.default}`,
        borderRadius: themeTokens.radius.panel,
        backgroundColor: 'var(--dark-1)',
        boxShadow: themeTokens.shadow.surface,
      }}
    >
      <HeroAtmosphere />

      <Box
        sx={{
          position: 'relative',
          zIndex: 3,
          display: 'flex',
          alignItems: 'center',
          minHeight: 'inherit',
          px: {
            xs: 2.5,
            sm: 3,
            md: 3.5,
          },
          py: {
            xs: 3,
            md: 2.75,
          },
        }}
      >
        <Box
          sx={{
            width: '100%',
            maxWidth: {
              xs: '100%',
              md: themeTokens.hero.contentMaximumWidth,
            },
          }}
        >
          {isSignedIn && displayName ? (
            <Typography
              sx={{
                mb: 1,
                color: 'var(--dark-10)',
                fontFamily: themeTokens.typography.body,
                fontSize: '0.875rem',
                fontWeight: 600,
              }}
            >
              {greetingForNow()}, {displayName}.
            </Typography>
          ) : (
            <Typography
              sx={{
                mb: 1,
                color: 'var(--dark-10)',
                fontFamily: themeTokens.typography.body,
                fontSize: '0.875rem',
                fontWeight: 600,
              }}
            >
              Crisis coordination for communities
            </Typography>
          )}

          <Typography
            id="citizen-hero-title"
            component="h1"
            sx={{
              color: 'var(--light-1)',
              fontFamily: themeTokens.typography.heading,
              fontSize: {
                xs: '1.85rem',
                sm: '2.1rem',
                md: 'clamp(1.9rem, 2.4vw, 2.35rem)',
              },
              fontWeight: 700,
              lineHeight: 1.25,
              letterSpacing: '-0.025em',
              overflowWrap: 'anywhere',
            }}
          >
            You are not alone.
            <br />
            Help is closer than you think.
          </Typography>

          <Typography
            sx={{
              maxWidth: 420,
              mt: 1.5,
              color: 'var(--dark-10)',
              fontFamily: themeTokens.typography.body,
              fontSize: '0.95rem',
              lineHeight: 1.55,
            }}
          >
            Elysium connects people, resources and communities during the
            moments that matter most.
          </Typography>

          <Box
            sx={{
              display: 'flex',
              flexDirection: {
                xs: 'column',
                sm: 'row',
              },
              alignItems: {
                xs: 'stretch',
                sm: 'center',
              },
              gap: 1.25,
              mt: 2.5,
            }}
          >
            <Button
              component={RouterLink}
              to={routePaths.assistance.create}
              variant="contained"
              startIcon={<HeartHandshake size={18} strokeWidth={1.75} />}
              endIcon={<ArrowRight size={18} strokeWidth={1.75} />}
              sx={{
                ...primaryButtonSx,
                minHeight: 48,
                px: 3,
              }}
            >
              Request Support
            </Button>

            {isSignedIn && (
              <Button
                component={RouterLink}
                to={routePaths.assistance.root}
                variant="outlined"
                startIcon={<FileText size={18} strokeWidth={1.75} />}
                sx={{
                  ...softButtonSx,
                  minHeight: 48,
                  px: 2.75,
                  color: 'var(--text-primary)',
                  border: '1px solid var(--panel-bg-strong)',
                  backgroundColor: 'var(--panel-bg-strong)',

                  '&:hover': {
                    border: '1px solid var(--panel-bg)',
                    backgroundColor: 'var(--panel-bg)',
                  },
                }}
              >
                View My Requests
              </Button>
            )}
          </Box>
        </Box>
      </Box>
    </Paper>
  );
}

function HeroAtmosphere() {
  return (
    <Box
      aria-hidden="true"
      sx={{
        position: 'absolute',
        inset: 0,
        zIndex: 0,
        overflow: 'hidden',
        pointerEvents: 'none',
      }}
    >
      <HeroImage />

      <Box
        sx={{
          position: 'absolute',
          inset: 0,
          background: {
            xs: 'linear-gradient(180deg, rgba(1, 42, 74, 0.88) 0%, rgba(1, 58, 99, 0.72) 48%, rgba(1, 73, 124, 0.45) 100%)',
            md: 'linear-gradient(105deg, rgba(1, 42, 74, 0.92) 0%, rgba(1, 58, 99, 0.78) 34%, rgba(1, 79, 134, 0.42) 62%, rgba(42, 111, 151, 0.18) 100%)',
          },
        }}
      />
    </Box>
  );
}
