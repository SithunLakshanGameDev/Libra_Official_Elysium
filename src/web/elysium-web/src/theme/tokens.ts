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
      navy: '#0F172A',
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

  glass: {
    blur: 'var(--glass-blur)',
    blurStrong: 'var(--glass-blur-strong)',
    saturate: 'var(--glass-saturate)',
    filter: 'blur(var(--glass-blur)) saturate(var(--glass-saturate))',
    filterStrong: 'blur(var(--glass-blur-strong)) saturate(var(--glass-saturate))',
  },

  gradient: {
    application: 'none',
    atmospheric: 'var(--app-bg)',
    navigation: 'var(--header-bg)',
    selectedNavigation: 'var(--nav-active-bg)',
    roseAction: 'linear-gradient(135deg, #0E7490 0%, #3B82C4 55%, #5B67D8 100%)',
    hero: 'linear-gradient(135deg, rgba(11, 17, 32, 0.86) 0%, rgba(14, 75, 104, 0.82) 62%, rgba(67, 76, 170, 0.78) 100%)',
    glass: 'var(--glass-gradient)',
    chipActive: 'var(--nav-active-bg)',
  },

  shadow: {
    navigation: '0 10px 30px rgba(15, 23, 42, 0.08)',
    surface: 'var(--glass-shadow)',
    hover: 'var(--glass-shadow-hover)',
    interactive: '0 10px 28px rgba(14, 116, 144, 0.22), inset 0 1px 0 rgba(255,255,255,0.18)',
    floating: '0 24px 56px rgba(2, 6, 23, 0.28), inset 0 1px 0 rgba(255,255,255,0.06)',
  },

  radius: {
    control: '10px',
    card: '16px',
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
