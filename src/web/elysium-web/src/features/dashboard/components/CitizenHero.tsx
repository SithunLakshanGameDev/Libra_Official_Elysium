import { ArrowRight, FileText, HeartHandshake } from 'lucide-react';
import {
  Box,
  Button,
  Paper,
  Typography,
} from '@mui/material';
import { Link as RouterLink } from 'react-router-dom';

import { routePaths } from '../../../routes/routePaths';
import { primaryButtonSx, softButtonSx } from '../../../theme/surfaces';
import { themeTokens } from '../../../theme/tokens';
import { HeroImage } from '../../../components/media/HeroImage';

export function CitizenHero() {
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
        backgroundColor: themeTokens.color.brand.navy,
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
          <Typography
            sx={{
              mb: 1,
              color: 'rgba(234, 242, 241, 0.88)',
              fontFamily: themeTokens.typography.body,
              fontSize: '0.875rem',
              fontWeight: 600,
            }}
          >
            Good morning, Jayasinghe.
          </Typography>

          <Typography
            id="citizen-hero-title"
            component="h1"
            sx={{
              color: 'var(--text-inverse)',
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
              color: 'rgba(234, 242, 241, 0.86)',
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
                backgroundColor: themeTokens.color.brand.teal,
                backgroundImage: 'none',
                boxShadow: '0 4px 14px rgba(0, 0, 0, 0.18)',

                '&:hover': {
                  backgroundColor: '#145A58',
                  backgroundImage: 'none',
                  filter: 'none',
                  boxShadow: '0 4px 14px rgba(0, 0, 0, 0.22)',
                },
              }}
            >
              Request Support
            </Button>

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
            xs: 'linear-gradient(180deg, rgba(20,43,69,0.92) 0%, rgba(20,43,69,0.78) 48%, rgba(20,43,69,0.35) 100%)',
            md: 'linear-gradient(90deg, rgba(20,43,69,0.94) 0%, rgba(20,43,69,0.82) 36%, rgba(20,43,69,0.28) 62%, rgba(20,43,69,0.08) 100%)',
          },
        }}
      />
    </Box>
  );
}
