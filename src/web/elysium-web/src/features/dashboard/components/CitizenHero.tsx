import {
  ArrowForwardRounded,
  DescriptionOutlined,
  FavoriteBorderRounded,
} from '@mui/icons-material';
import {
  Box,
  Button,
  Paper,
  Typography,
} from '@mui/material';
import { Link as RouterLink } from 'react-router-dom';

import { FallingPetal } from '../../../components/brand/BlossomArt';
import { routePaths } from '../../../routes/routePaths';
import { themeTokens } from '../../../theme/tokens';
import { HeroLandscape } from './HeroLandscape';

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
        border: '1px solid rgba(255, 255, 255, 0.7)',
        borderRadius: themeTokens.radius.panel,
        backgroundColor: '#F4DDF0',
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
            md: 3.25,
          },
          py: {
            xs: 3,
            md: 2.5,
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
              mb: 0.75,
              color: themeTokens.color.ink[900],
              fontSize: '0.88rem',
              fontWeight: 600,
            }}
          >
            Good morning, Jayasinghe.
          </Typography>

          <Typography
            id="citizen-hero-title"
            component="h1"
            sx={{
              color: themeTokens.color.ink[900],
              fontFamily:
                '"Source Serif 4", "Newsreader", Georgia, "Times New Roman", serif',
              fontSize: {
                xs: '2rem',
                sm: '2.3rem',
                md: 'clamp(2rem, 2.75vw, 2.6rem)',
              },
              fontWeight: 400,
              lineHeight: 1.08,
              letterSpacing: '-0.02em',
            }}
          >
            You are not alone.
            <br />
            Help is closer than you think.
          </Typography>

          <Typography
            sx={{
              maxWidth: 400,
              mt: 1.25,
              color: themeTokens.color.ink[700],
              fontSize: '0.9rem',
              lineHeight: 1.5,
            }}
          >
            Elysium connects people, resources and communities
            during the moments that matter most.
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
              mt: 2.25,
            }}
          >
            <Button
              component={RouterLink}
              to={routePaths.assistance.create}
              variant="contained"
              startIcon={<FavoriteBorderRounded />}
              endIcon={<ArrowForwardRounded />}
              sx={{
                minHeight: 46,
                px: 3,
                background: themeTokens.gradient.roseAction,
                boxShadow: '0 12px 25px rgba(225, 77, 125, 0.28)',

                '&:hover': {
                  background: themeTokens.gradient.roseAction,
                  filter: 'brightness(0.96)',
                  boxShadow: '0 12px 25px rgba(225, 77, 125, 0.28)',
                },
              }}
            >
              Request Support
            </Button>

            <Button
              component={RouterLink}
              to={routePaths.assistance.root}
              variant="outlined"
              startIcon={<DescriptionOutlined />}
              sx={{
                minHeight: 46,
                px: 2.75,
                color: themeTokens.color.ink[950],
                border: 0,
                backgroundColor: 'rgba(255,255,255,0.88)',
                boxShadow: '0 8px 22px rgba(80, 61, 105, 0.12)',

                '&:hover': {
                  border: 0,
                  backgroundColor: '#FFFFFF',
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
      <HeroLandscape />

      {/* Soft veil that keeps the headline readable while the painting shows on the right. */}
      <Box
        sx={{
          position: 'absolute',
          inset: 0,
          background: {
            xs: 'linear-gradient(180deg, rgba(255,247,251,0.95) 0%, rgba(255,247,251,0.86) 52%, rgba(255,247,251,0.12) 100%)',
            md: 'linear-gradient(90deg, rgba(255,247,251,0.94) 0%, rgba(255,247,251,0.82) 34%, rgba(255,247,251,0.18) 58%, rgba(255,247,251,0) 74%)',
          },
        }}
      />

      <Box
        sx={{
          // only shown when the hero is wide enough that it cannot collide with the headline
          display: {
            xs: 'none',
            xl: 'block',
          },
          position: 'absolute',
          left: '64%',
          top: '34%',
          width: 150,
          color: 'rgba(122, 104, 214, 0.9)',
          fontFamily:
            '"Dancing Script", "Segoe Script", "Snell Roundhand", "Bradley Hand", cursive',
          fontSize: '1.55rem',
          fontStyle: 'italic',
          lineHeight: 1,
          textAlign: 'center',
          transform: 'rotate(-9deg)',
          textShadow: '0 1px 12px rgba(255,255,255,0.55)',
        }}
      >
        Brighter
        <br />
        Tomorrows
        <br />
        Together.
      </Box>

      <FallingPetal size={34} rotation={-24} opacity={0.75} sx={{ left: '37%', top: '4%' }} />
      <FallingPetal size={30} rotation={40} opacity={0.7} sx={{ left: '69%', top: '17%' }} />
      <FallingPetal size={38} rotation={-18} opacity={0.8} sx={{ left: '86%', top: '14%' }} />
      <FallingPetal size={26} rotation={-50} opacity={0.65} sx={{ left: '56%', top: '41%' }} />
    </Box>
  );
}
