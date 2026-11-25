import { createTheme } from '@mui/material/styles';

import { themeTokens } from './tokens';

type ThemeMode = 'light' | 'dark';

const headingFont = themeTokens.typography.heading;
const bodyFont = themeTokens.typography.body;


export function createAppTheme(mode: ThemeMode = 'light') {
  const isDark = mode === 'dark';

  return createTheme({
    palette: {
      mode,

      primary: {
        main: isDark ? '#00B5A5' : '#087F78',
        dark: isDark ? '#009688' : '#066A65',
        light: isDark ? '#19C6B5' : '#3AA8A1',
        contrastText: isDark ? '#102033' : '#FFFFFF',
      },

      secondary: {
        main: isDark ? '#00B5A5' : '#087F78',
        contrastText: isDark ? '#102033' : '#FFFFFF',
      },

      background: {
        default: isDark ? '#0B1420' : '#EEF3F8',
        paper: isDark ? 'rgba(22,38,56,0.94)' : 'var(--panel-bg)',
      },

      text: {
        primary: isDark ? '#E8F0F7' : '#172B43',
        secondary: isDark ? '#B0C0D0' : '#64748B',
        disabled: isDark ? '#8FA2B6' : '#8291A5',
      },

      divider: isDark ? '#30465A' : '#DFE7EF',

      success: { main: '#087F78' },
      warning: { main: '#D99024' },
      error: { main: '#C83F4B' },
      info: { main: '#347CC7' },
    },

    shape: { borderRadius: 8 },
    spacing: 8,

    typography: {
      fontFamily: bodyFont,
      h1: { fontFamily: headingFont, color: 'var(--elysium-text)', fontSize: 'clamp(1.75rem, 2.4vw, 2.25rem)', fontWeight: 700, lineHeight: 1.15, letterSpacing: '-0.02em' },
      h2: { fontFamily: headingFont, color: 'var(--elysium-text)', fontSize: 'clamp(1.25rem, 1.8vw, 1.5rem)', fontWeight: 700, lineHeight: 1.25, letterSpacing: '-0.015em' },
      h3: { fontFamily: headingFont, color: 'var(--elysium-text)', fontSize: '1.125rem', fontWeight: 700, lineHeight: 1.3 },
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
            backgroundColor: isDark ? '#0B1420' : '#EEF3F8',
            scrollPaddingTop: '88px',
          },
          body: {
            minWidth: themeTokens.layout.minimumWidth,
            minHeight: '100vh',
            margin: 0,
            overflowX: 'clip',
            backgroundColor: isDark ? '#0B1420' : '#EEF3F8',
            color: isDark ? '#E8F0F7' : '#172B43',
            fontFamily: bodyFont,
            lineHeight: 1.5,
          },
          '#root': { minHeight: '100vh', minWidth: 0, overflowX: 'clip' },
          '*': { boxSizing: 'border-box' },
          '::selection': { color: 'var(--elysium-text)', backgroundColor: 'var(--elysium-sidebar)' },
        },
      },
      MuiButton: {
        defaultProps: { disableElevation: true },
        styleOverrides: {
          root: {
            minHeight: 44,
            paddingInline: 20,
            borderRadius: themeTokens.radius.control,
            transition: 'background-color 200ms ease, border-color 200ms ease, box-shadow 200ms ease, color 200ms ease',
          },
        },
      },
      MuiCard: {
        styleOverrides: {
          root: {
            border: '1px solid var(--elysium-border)',
            borderRadius: themeTokens.radius.card,
            backgroundColor: 'var(--elysium-card)',
            backdropFilter: 'blur(16px)',
            boxShadow: isDark
              ? '0 2px 6px rgba(0,0,0,0.35), 0 12px 28px rgba(0,0,0,0.25)'
              : '0 1px 2px rgba(20,43,69,0.05), 0 8px 24px rgba(20,43,69,0.07)',
          },
        },
      },
      MuiPaper: {
        styleOverrides: {
          root: {
            backgroundImage: 'none',
            backgroundColor: 'var(--elysium-card)',
          },
        },
      },
      MuiOutlinedInput: {
        styleOverrides: {
          root: {
            borderRadius: themeTokens.radius.control,
            backgroundColor: 'var(--elysium-card)',
          },
          notchedOutline: {
            borderColor: 'var(--elysium-border)',
          },
        },
      },
    },
  });
}

// Export a default for compatibility
export const appTheme = createAppTheme('light');
