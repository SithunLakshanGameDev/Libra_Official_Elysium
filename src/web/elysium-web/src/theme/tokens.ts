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
      glass: 'var(--glass-fill)',
      glassStrong: 'var(--glass-fill-strong)',
    },

    line: {
      subtle: 'var(--border-color)',
      default: 'var(--border-color)',
      strong: 'var(--border-color)',
      glass: 'var(--glass-border)',
    },

    brand: {
      navy: 'var(--text-primary)',
      navySoft: 'var(--surface-secondary)',
      teal: 'var(--primary)',
      tealSoft: 'var(--surface-hover)',
      rose: 'var(--primary)',
      roseSoft: 'var(--surface-hover)',
      lavender: 'var(--accent-periwinkle)',
      lavenderSoft: 'var(--surface-secondary)',
      blue: 'var(--accent-ice)',
      blueSoft: 'var(--surface-secondary)',
      mint: 'var(--primary)',
      mintSoft: 'var(--surface-hover)',
      gold: 'var(--warning)',
      goldSoft: 'var(--surface-secondary)',
    },

    semantic: {
      success: 'var(--success)',
      warning: 'var(--warning)',
      error: 'var(--critical)',
      critical: 'var(--critical)',
      information: 'var(--information)',
      unknown: 'var(--text-muted)',
    },

    focus: 'var(--primary)',
    white: 'var(--text-inverse)',
  },

  glass: {
    blur: 'var(--glass-blur)',
    blurStrong: 'var(--glass-blur-strong)',
    saturate: 'var(--glass-saturate)',
    filter: 'blur(var(--glass-blur)) saturate(var(--glass-saturate))',
    filterStrong: 'blur(var(--glass-blur-strong)) saturate(var(--glass-saturate))',
  },

  gradient: {
    application: 'var(--app-bg-gradient)',
    atmospheric: 'var(--app-bg-gradient)',
    navigation: 'var(--header-bg)',
    selectedNavigation: 'var(--nav-active-bg)',
    roseAction: 'var(--primary)',
    hero: 'var(--panel-bg-strong)',
    glass: 'var(--glass-gradient)',
    chipActive: 'var(--nav-active-bg)',
  },

  shadow: {
    navigation: 'var(--glass-shadow)',
    surface: 'var(--glass-shadow)',
    hover: 'var(--glass-shadow-hover)',
    interactive: 'var(--glass-shadow-hover)',
    floating: 'var(--glass-shadow)',
  },

  radius: {
    control: '8px',
    card: '16px',
    panel: '16px',
    navigation: '12px',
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
    heading: '"Plus Jakarta Sans", Inter, "Noto Sans Sinhala", "Segoe UI", system-ui, sans-serif',
    body: 'Inter, "Noto Sans Sinhala", "Segoe UI", system-ui, sans-serif',
    mono: '"JetBrains Mono", ui-monospace, "SFMono-Regular", Consolas, monospace',
  },

  motion: {
    immediate: 140,
    standard: 220,
    deliberate: 320,
    entrance: 350,
    easeOut: 'cubic-bezier(0.16, 1, 0.3, 1)',
    easeInOut: 'cubic-bezier(0.16, 1, 0.3, 1)',
  },
};
