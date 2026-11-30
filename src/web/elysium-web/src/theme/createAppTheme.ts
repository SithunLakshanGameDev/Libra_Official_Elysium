import { createTheme } from '@mui/material/styles';

import { themeTokens } from './tokens';

type ThemeMode = 'light' | 'dark';

const headingFont = themeTokens.typography.heading;
const bodyFont = themeTokens.typography.body;
const { motion } = themeTokens;

const pressTransition = [
  `background-color ${motion.standard}ms ${motion.easeOut}`,
  `border-color ${motion.standard}ms ${motion.easeOut}`,
  `color ${motion.standard}ms ${motion.easeOut}`,
  `transform ${motion.immediate}ms ${motion.easeOut}`,
].join(', ');

export function createAppTheme(mode: ThemeMode = 'dark') {
  const isDark = mode === 'dark';
  const canvas = isDark ? '#012a4a' : '#edf2fb';
  const primary = '#2a6f97';
  const primaryHover = '#2c7da0';
  const textPrimary = isDark ? '#a9d6e5' : '#012a4a';
  const textSecondary = isDark ? '#89c2d9' : '#013a63';
  const paper = isDark ? '#013a63' : '#edf2fb';
  const contrastText = isDark ? '#a9d6e5' : '#edf2fb';

  return createTheme({
    palette: {
      mode,

      primary: {
        main: primary,
        dark: primaryHover,
        light: isDark ? '#468faf' : '#2c7da0',
        contrastText,
      },

      secondary: {
        main: isDark ? '#468faf' : '#01497c',
        contrastText,
      },

      background: {
        default: canvas,
        paper,
      },

      text: {
        primary: textPrimary,
        secondary: textSecondary,
        disabled: isDark ? '#61a5c2' : '#01497c',
      },

      divider: isDark ? '#014f86' : '#ccdbfd',

      success: { main: isDark ? '#61a5c2' : '#01497c' },
      warning: { main: '#f48c06' },
      error: { main: '#d00000' },
      info: { main: '#ffba08' },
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
            color: textPrimary,
            fontFamily: bodyFont,
            lineHeight: 1.5,
            WebkitFontSmoothing: 'antialiased',
            MozOsxFontSmoothing: 'grayscale',
          },
          '#root': { minHeight: '100vh', minWidth: 0, overflowX: 'clip' },
          '*': { boxSizing: 'border-box' },
          '::selection': {
            color: textPrimary,
            backgroundColor: isDark ? '#014f86' : '#b6ccfe',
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
            '&:focus-visible': {
              outline: `2px solid ${primary}`,
              outlineOffset: 2,
            },
          },
        },
      },
      MuiButton: {
        defaultProps: { disableElevation: true },
        styleOverrides: {
          root: {
            minHeight: 40,
            paddingInline: 16,
            borderRadius: themeTokens.radius.control,
            transition: pressTransition,
            '@media (pointer: coarse)': { minHeight: 44 },
          },
          contained: {
            '&.MuiButton-colorPrimary': {
              backgroundColor: primary,
              color: contrastText,
              '&:hover': { backgroundColor: primaryHover },
            },
          },
          outlined: {
            borderColor: 'var(--border-color)',
            color: 'var(--text-primary)',
            '&:hover': {
              borderColor: primary,
              backgroundColor: 'var(--surface-hover)',
            },
          },
        },
      },
      MuiIconButton: {
        styleOverrides: {
          root: {
            width: 40,
            height: 40,
            color: 'var(--icon-color)',
            transition: pressTransition,
            '@media (pointer: coarse)': { width: 44, height: 44 },
          },
        },
      },
      MuiCard: {
        styleOverrides: {
          root: {
            border: '1px solid var(--border-color)',
            borderRadius: themeTokens.radius.card,
            backgroundColor: 'var(--panel-bg)',
            backgroundImage: 'none',
            boxShadow: 'none',
          },
        },
      },
      MuiPaper: {
        styleOverrides: {
          root: {
            backgroundColor: 'var(--panel-bg)',
            backgroundImage: 'none',
            boxShadow: 'none',
          },
        },
      },
      MuiOutlinedInput: {
        styleOverrides: {
          root: {
            minHeight: 40,
            borderRadius: themeTokens.radius.control,
            backgroundColor: 'var(--input-bg)',
            color: 'var(--input-text)',
            transition: pressTransition,
            '&.Mui-focused': {
              outline: `2px solid ${primary}`,
              outlineOffset: 0,
            },
            '@media (pointer: coarse)': { minHeight: 44 },
          },
          notchedOutline: {
            borderColor: 'var(--border-color)',
          },
        },
      },
      MuiDialog: {
        styleOverrides: {
          paper: {
            borderRadius: themeTokens.radius.panel,
            border: '1px solid var(--border-color)',
            backgroundColor: 'var(--panel-bg-strong)',
          },
        },
      },
      MuiTableCell: {
        styleOverrides: {
          root: {
            borderColor: 'var(--border-color)',
          },
          head: {
            fontWeight: 700,
            color: 'var(--text-secondary)',
            backgroundColor: 'var(--surface-secondary)',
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
            color: '#a9d6e5',
            backgroundColor: '#013a63',
            border: '1px solid #014f86',
          },
        },
      },
      MuiAlert: {
        styleOverrides: {
          root: ({ ownerState }) => ({
            ...(ownerState.severity === 'error' && {
              backgroundColor: isDark ? '#370617' : '#e2eafc',
              color: isDark ? '#ffba08' : '#9d0208',
              border: '1px solid #d00000',
            }),
            ...(ownerState.severity === 'warning' && {
              backgroundColor: isDark ? '#01497c' : '#e2eafc',
              color: isDark ? '#ffba08' : '#6a040f',
              border: '1px solid #f48c06',
            }),
            ...(ownerState.severity === 'info' && {
              backgroundColor: isDark ? '#01497c' : '#d7e3fc',
              color: isDark ? '#a9d6e5' : '#012a4a',
              border: '1px solid #ffba08',
            }),
            ...(ownerState.severity === 'success' && {
              backgroundColor: isDark ? '#01497c' : '#d7e3fc',
              color: isDark ? '#89c2d9' : '#01497c',
              border: '1px solid #2a6f97',
            }),
          }),
        },
      },
    },
  });
}

export const appTheme = createAppTheme('dark');
