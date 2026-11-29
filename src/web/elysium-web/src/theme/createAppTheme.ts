import { createTheme } from '@mui/material/styles';

import { themeTokens } from './tokens';

type ThemeMode = 'light' | 'dark';

const headingFont = themeTokens.typography.heading;
const bodyFont = themeTokens.typography.body;
const { motion } = themeTokens;

const pressTransition = [
  `background-color ${motion.standard}ms ${motion.easeOut}`,
  `border-color ${motion.standard}ms ${motion.easeOut}`,
  `box-shadow ${motion.standard}ms ${motion.easeOut}`,
  `color ${motion.standard}ms ${motion.easeOut}`,
  `transform ${motion.immediate}ms ${motion.easeOut}`,
].join(', ');

export function createAppTheme(mode: ThemeMode = 'light') {
  const isDark = mode === 'dark';
  const canvas = isDark ? '#0B1120' : '#EEF2F8';

  return createTheme({
    palette: {
      mode,

      primary: {
        main: isDark ? '#7DD3FC' : '#0E7490',
        dark: isDark ? '#38BDF8' : '#155E75',
        light: isDark ? '#BAE6FD' : '#22A3C3',
        contrastText: isDark ? '#0B1120' : '#FFFFFF',
      },

      secondary: {
        main: isDark ? '#A5B4FC' : '#6366F1',
        contrastText: isDark ? '#0B1120' : '#FFFFFF',
      },

      background: {
        default: canvas,
        paper: 'var(--glass-fill)',
      },

      text: {
        primary: isDark ? '#F1F5F9' : '#0F172A',
        secondary: isDark ? '#94A3B8' : '#475569',
        disabled: isDark ? '#64748B' : '#94A3B8',
      },

      divider: isDark ? 'rgba(255,255,255,0.08)' : 'rgba(15,23,42,0.08)',

      success: { main: isDark ? '#5EEAD4' : '#0F766E' },
      warning: { main: '#D99024' },
      error: { main: isDark ? '#FB7185' : '#C83F4B' },
      info: { main: isDark ? '#7DD3FC' : '#0369A1' },
    },

    shape: { borderRadius: 8 },
    spacing: 8,

    typography: {
      fontFamily: bodyFont,
      h1: { fontFamily: headingFont, color: 'var(--elysium-text)', fontSize: 'clamp(1.75rem, 2.4vw, 2.25rem)', fontWeight: 700, lineHeight: 1.15, letterSpacing: '-0.02em' },
      h2: { fontFamily: headingFont, color: 'var(--elysium-text)', fontSize: 'clamp(1.25rem, 1.8vw, 1.5rem)', fontWeight: 700, lineHeight: 1.25, letterSpacing: '-0.02em' },
      h3: { fontFamily: headingFont, color: 'var(--elysium-text)', fontSize: '1.125rem', fontWeight: 700, lineHeight: 1.3, letterSpacing: '-0.02em' },
      h4: { fontFamily: headingFont, letterSpacing: '-0.02em' },
      h5: { fontFamily: headingFont, letterSpacing: '-0.02em' },
      h6: { fontFamily: headingFont, letterSpacing: '-0.01em' },
      body1: { fontFamily: bodyFont, color: 'var(--elysium-text)', fontSize: '1rem', lineHeight: 1.6 },
      body2: { fontFamily: bodyFont, color: 'var(--elysium-text-secondary)', fontSize: '0.875rem', lineHeight: 1.5 },
      button: { fontFamily: bodyFont, fontSize: '0.875rem', fontWeight: 600, lineHeight: 1.2, textTransform: 'none' },
    },

    components: {
      MuiCssBaseline: {
        styleOverrides: {
          html: {
            minWidth: themeTokens.layout.minimumWidth,
            minHeight: '100%',
            backgroundColor: canvas,
            scrollPaddingTop: '88px',
          },
          body: {
            minWidth: themeTokens.layout.minimumWidth,
            minHeight: '100vh',
            margin: 0,
            overflowX: 'clip',
            backgroundColor: canvas,
            color: isDark ? '#F1F5F9' : '#0F172A',
            fontFamily: bodyFont,
            lineHeight: 1.5,
            WebkitFontSmoothing: 'antialiased',
            MozOsxFontSmoothing: 'grayscale',
          },
          '#root': { minHeight: '100vh', minWidth: 0, overflowX: 'clip' },
          '*': { boxSizing: 'border-box' },
          '::selection': {
            color: 'var(--elysium-text)',
            backgroundColor: isDark ? 'rgba(125,211,252,0.28)' : 'rgba(14,116,144,0.18)',
          },
          '@media (prefers-reduced-motion: reduce)': {
            '*, *::before, *::after': {
              animationDuration: '0.01ms !important',
              animationIterationCount: '1 !important',
              animationDelay: '0ms !important',
              transitionDuration: '0.01ms !important',
              scrollBehavior: 'auto !important',
            },
          },
        },
      },
      MuiButtonBase: {
        styleOverrides: {
          root: {
            '&:active:not(.MuiSwitch-switchBase):not(.MuiCheckbox-root):not(.MuiRadio-root)': {
              transform: 'scale(0.98)',
            },
          },
        },
      },
      MuiButton: {
        defaultProps: { disableElevation: true },
        styleOverrides: {
          root: {
            minHeight: 44,
            paddingInline: 20,
            borderRadius: themeTokens.radius.control,
            transition: pressTransition,
          },
        },
      },
      MuiIconButton: {
        styleOverrides: {
          root: {
            transition: pressTransition,
          },
        },
      },
      MuiCard: {
        styleOverrides: {
          root: {
            border: '1px solid var(--glass-border)',
            borderRadius: themeTokens.radius.card,
            backgroundColor: 'var(--glass-fill)',
            backgroundImage: 'var(--glass-gradient)',
            backdropFilter: themeTokens.glass.filterStrong,
            WebkitBackdropFilter: themeTokens.glass.filterStrong,
            boxShadow: 'var(--glass-shadow)',
          },
        },
      },
      MuiPaper: {
        styleOverrides: {
          root: {
            backgroundColor: 'var(--glass-fill)',
            backgroundImage: 'var(--glass-gradient)',
            backdropFilter: themeTokens.glass.filter,
            WebkitBackdropFilter: themeTokens.glass.filter,
          },
        },
      },
      MuiOutlinedInput: {
        styleOverrides: {
          root: {
            borderRadius: themeTokens.radius.control,
            backgroundColor: 'var(--glass-fill)',
            transition: pressTransition,
            '&.Mui-focused': {
              boxShadow: isDark ? '0 0 0 3px rgba(125,211,252,0.16)' : '0 0 0 3px rgba(14,116,144,0.12)',
            },
          },
          notchedOutline: {
            borderColor: 'var(--glass-border)',
          },
        },
      },
      MuiTooltip: {
        styleOverrides: {
          tooltip: {
            borderRadius: 8,
            padding: '6px 10px',
            fontSize: '0.75rem',
            fontWeight: 500,
            color: '#F1F5F9',
            backgroundColor: 'rgba(15,23,42,0.92)',
            border: '1px solid rgba(255,255,255,0.08)',
            backdropFilter: 'blur(12px)',
          },
        },
      },
    },
  });
}

// Export a default for compatibility
export const appTheme = createAppTheme('light');
