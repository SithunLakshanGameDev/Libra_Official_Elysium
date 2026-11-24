export const themeTokens = {
  color: {
    ink: {
      950: 'var(--text-primary)',
      900: 'var(--text-primary)',
      800: 'var(--text-primary)',
      700: 'var(--text-secondary)',
      600: 'var(--text-secondary)',
      500: 'var(--text-muted)',
    },

    canvas: {
      base: 'var(--app-bg)',
      warm: 'var(--app-bg)',
      cool: 'var(--surface-secondary)',
      lavender: 'var(--surface-secondary)',
    },

    surface: {
      primary: 'var(--panel-bg)',
      elevated: 'var(--panel-bg-strong)',
      atmospheric: 'var(--panel-bg)',
      subtle: 'var(--surface-secondary)',
      selected: 'var(--surface-hover)',
    },

    line: {
      subtle: 'var(--border-color)',
      default: 'var(--border-color)',
      strong: 'var(--border-color)',
    },

    brand: {
      navy: '#142B45',
      navySoft: 'var(--surface-secondary)',
      teal: 'var(--primary)',
      tealSoft: 'var(--surface-hover)',
      rose: 'var(--primary)',
      roseSoft: 'var(--surface-hover)',
      lavender: '#142B45',
      lavenderSoft: 'var(--surface-secondary)',
      blue: '#347CC7',
      blueSoft: 'var(--surface-secondary)',
      mint: 'var(--primary)',
      mintSoft: 'var(--surface-hover)',
      gold: '#D99024',
      goldSoft: 'var(--surface-secondary)',
    },

    semantic: {
      success: 'var(--primary)',
      warning: '#D99024',
      error: '#C83F4B',
      critical: '#C83F4B',
      information: '#347CC7',
      unknown: 'var(--text-muted)',
    },

    focus: 'var(--primary)',
    white: 'var(--text-inverse)',
  },

  gradient: {
    application: 'none',
    atmospheric: 'var(--app-bg)',
    navigation: 'var(--header-bg)',
    selectedNavigation: 'var(--surface-hover)',
    roseAction: 'linear-gradient(135deg, #142B45, var(--primary))',
    hero: 'linear-gradient(135deg, #142B45 0%, var(--primary) 72%, var(--primary) 100%)',
  },

  shadow: {
    navigation: '0 1px 0 rgba(20,43,69,0.06)',
    surface: '0 1px 2px rgba(20,43,69,0.05), 0 8px 24px rgba(20,43,69,0.07)',
    interactive: '0 2px 10px rgba(20,43,69,0.12)',
    floating: '0 12px 32px rgba(20,43,69,0.18)',
  },

  radius: {
    control: '8px',
    card: '12px',
    panel: '16px',
    navigation: '10px',
    pill: '999px',
  },

  layout: {
    minimumWidth: '320px',
    navigationWidth: '240px',
    compactNavigationWidth: '72px',
    contextRailWidth: 'clamp(300px, 23.2vw, 360px)',
    headerHeight: '64px',
    contentMaxWidth: '1920px',
    pageGap: '16px',
  },

  hero: {
    desktopHeight: '280px',
    tabletHeight: '288px',
    mobileMinimumHeight: '400px',
    contentMaximumWidth: '560px',
  },

  typography: {
    heading: 'Manrope, Inter, "Noto Sans Sinhala", "Segoe UI", system-ui, sans-serif',
    body: 'Inter, "Noto Sans Sinhala", "Segoe UI", system-ui, sans-serif',
  },

  motion: {
    immediate: 120,
    standard: 200,
    deliberate: 280,
    easeOut: 'cubic-bezier(0.22, 1, 0.36, 1)',
    easeInOut: 'cubic-bezier(0.4, 0, 0.2, 1)',
  },
};