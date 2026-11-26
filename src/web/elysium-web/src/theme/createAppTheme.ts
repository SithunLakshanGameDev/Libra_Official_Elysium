import { alpha, createTheme } from '@mui/material/styles';

import { themeTokens } from './tokens';

export const appTheme = createTheme({
  palette: {
    mode: 'light',

    primary: {
      main: themeTokens.color.ink[900],
      dark: themeTokens.color.ink[950],
      light: themeTokens.color.ink[700],
      contrastText: themeTokens.color.white,
    },

    secondary: {
      main: themeTokens.color.brand.lavender,
      light: themeTokens.color.brand.lavenderSoft,
      contrastText: themeTokens.color.white,
    },

    background: {
      default: themeTokens.color.canvas.base,
      paper: themeTokens.color.surface.primary,
    },

    text: {
      primary: themeTokens.color.ink[950],
      secondary: themeTokens.color.ink[600],
      disabled: themeTokens.color.ink[500],
    },

    divider: themeTokens.color.line.default,

    success: {
      main: themeTokens.color.semantic.success,
    },

    warning: {
      main: themeTokens.color.semantic.warning,
    },

    error: {
      main: themeTokens.color.semantic.error,
    },

    info: {
      main: themeTokens.color.semantic.information,
    },
  },

  shape: {
    borderRadius: themeTokens.radius.control,
  },

  spacing: 8,

  typography: {
    fontFamily:
      'Inter, "Segoe UI", system-ui, -apple-system, BlinkMacSystemFont, sans-serif',

    h1: {
      color: themeTokens.color.ink[950],
      fontSize: 'clamp(2.15rem, 4vw, 4rem)',
      fontWeight: 600,
      lineHeight: 1.04,
      letterSpacing: '-0.04em',
    },

    h2: {
      color: themeTokens.color.ink[950],
      fontSize: 'clamp(1.5rem, 2.4vw, 2.25rem)',
      fontWeight: 650,
      lineHeight: 1.15,
      letterSpacing: '-0.025em',
    },

    h3: {
      color: themeTokens.color.ink[950],
      fontSize: '1.125rem',
      fontWeight: 700,
      lineHeight: 1.3,
    },

    body1: {
      color: themeTokens.color.ink[700],
      fontSize: '1rem',
      lineHeight: 1.6,
    },

    body2: {
      color: themeTokens.color.ink[600],
      fontSize: '0.875rem',
      lineHeight: 1.5,
    },

    button: {
      fontSize: '0.875rem',
      fontWeight: 700,
      lineHeight: 1.2,
      textTransform: 'none',
    },
  },

  components: {
    MuiCssBaseline: {
      styleOverrides: {
        html: {
          minWidth: themeTokens.layout.minimumWidth,
          minHeight: '100%',
          backgroundColor: themeTokens.color.canvas.base,
          // Keeps focused headings from sliding under the sticky mobile header.
          scrollPaddingTop: '88px',
        },

        body: {
          minWidth: themeTokens.layout.minimumWidth,
          minHeight: '100vh',
          margin: 0,
          backgroundColor: themeTokens.color.canvas.base,
          color: themeTokens.color.ink[950],
        },

        '#root': {
          minHeight: '100vh',
        },

        '*': {
          boxSizing: 'border-box',
        },

        '@media (prefers-reduced-motion: reduce)': {
          '*, *::before, *::after': {
            animationDuration: '0.01ms !important',
            animationIterationCount: '1 !important',
            scrollBehavior: 'auto !important',
            transitionDuration: '0.01ms !important',
          },
        },

        '*:focus-visible': {
          outline: `3px solid ${themeTokens.color.focus}`,
          outlineOffset: 3,
        },

        '::selection': {
          color: themeTokens.color.ink[950],
          backgroundColor: themeTokens.color.brand.roseSoft,
        },
      },
    },

    MuiButton: {
      defaultProps: {
        disableElevation: true,
      },

      variants: [
        {
          props: { variant: 'contained', color: 'primary' },
          style: {
            backgroundColor: themeTokens.color.ink[900],
            boxShadow: themeTokens.shadow.interactive,

            '&:hover': {
              backgroundColor: themeTokens.color.ink[950],
              boxShadow: themeTokens.shadow.interactive,
            },
          },
        },
      ],

      styleOverrides: {
        root: {
          minHeight: 44,
          paddingInline: 20,
          borderRadius: themeTokens.radius.pill,
        },


        outlined: {
          borderColor: themeTokens.color.line.strong,
          backgroundColor: alpha(themeTokens.color.white, 0.5),

          '&:hover': {
            borderColor: themeTokens.color.ink[600],
            backgroundColor: alpha(themeTokens.color.white, 0.78),
          },
        },
      },
    },

    MuiCard: {
      styleOverrides: {
        root: {
          border: `1px solid ${themeTokens.color.line.subtle}`,
          borderRadius: themeTokens.radius.card,
          backgroundColor: themeTokens.color.surface.elevated,
          backgroundImage: 'none',
          boxShadow: themeTokens.shadow.surface,
        },
      },
    },

    MuiPaper: {
      styleOverrides: {
        root: {
          backgroundImage: 'none',
        },
      },
    },

    MuiTooltip: {
      styleOverrides: {
        tooltip: {
          borderRadius: 8,
          backgroundColor: themeTokens.color.ink[950],
          fontSize: '0.75rem',
        },
      },
    },
  },
});