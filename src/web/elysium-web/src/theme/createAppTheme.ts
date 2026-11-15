import { createTheme } from '@mui/material/styles';

import { themeTokens } from './tokens';

export const appTheme = createTheme({
  palette: {
    mode: 'light',

    primary: {
      main: themeTokens.colors.primary,
      dark: themeTokens.colors.primaryDark,
    },

    secondary: {
      main: themeTokens.colors.secondary,
    },

    background: {
      default: themeTokens.colors.background,
      paper: themeTokens.colors.surface,
    },

    text: {
      primary: themeTokens.colors.textPrimary,
      secondary: themeTokens.colors.textSecondary,
    },

    divider: themeTokens.colors.border,

    success: {
      main: themeTokens.colors.success,
    },

    warning: {
      main: themeTokens.colors.warning,
    },

    error: {
      main: themeTokens.colors.error,
    },

    info: {
      main: themeTokens.colors.info,
    },
  },

  shape: {
    borderRadius: themeTokens.shape.medium,
  },

  typography: {
    fontFamily:
      'Inter, system-ui, -apple-system, BlinkMacSystemFont, "Segoe UI", sans-serif',

    h1: {
      fontSize: '2rem',
      fontWeight: 700,
      lineHeight: 1.25,
    },

    h2: {
      fontSize: '1.5rem',
      fontWeight: 700,
      lineHeight: 1.3,
    },

    h3: {
      fontSize: '1.25rem',
      fontWeight: 600,
      lineHeight: 1.35,
    },

    body1: {
      fontSize: '1rem',
      lineHeight: 1.5,
    },

    body2: {
      fontSize: '0.875rem',
      lineHeight: 1.5,
    },

    button: {
      fontSize: '0.875rem',
      fontWeight: 600,
      textTransform: 'none',
    },
  },

  components: {
    MuiCssBaseline: {
      styleOverrides: {
        html: {
          minWidth: 320,
          backgroundColor: themeTokens.colors.background,
        },

        body: {
          minWidth: 320,
          minHeight: '100vh',
          margin: 0,
          backgroundColor: themeTokens.colors.background,
        },

        '#root': {
          minHeight: '100vh',
        },

        '*:focus-visible': {
          outline: `3px solid ${themeTokens.colors.info}`,
          outlineOffset: 2,
        },
      },
    },

    MuiButton: {
      defaultProps: {
        disableElevation: true,
      },

      styleOverrides: {
        root: {
          borderRadius: themeTokens.shape.small,
          minHeight: 40,
        },
      },
    },

    MuiCard: {
      styleOverrides: {
        root: {
          border: `1px solid ${themeTokens.colors.border}`,
          boxShadow: 'none',
        },
      },
    },
  },
});