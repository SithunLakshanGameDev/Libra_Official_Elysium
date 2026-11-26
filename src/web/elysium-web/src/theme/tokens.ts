export const themeTokens = {
  color: {
    ink: {
      950: '#111A36',
      900: '#182242',
      800: '#243052',
      700: '#394668',
      600: '#586481',
      500: '#76809A',
    },

    canvas: {
      base: '#F7F6FC',
      warm: '#FFF7F8',
      cool: '#F2F5FF',
      lavender: '#F4F0FF',
    },

    surface: {
      primary: '#FFFDFE',
      elevated: 'rgba(255, 253, 254, 0.92)',
      atmospheric: 'rgba(255, 255, 255, 0.72)',
      subtle: 'rgba(247, 246, 252, 0.82)',
      selected: 'rgba(119, 104, 232, 0.11)',
    },

    line: {
      subtle: 'rgba(31, 40, 75, 0.08)',
      default: 'rgba(31, 40, 75, 0.12)',
      strong: 'rgba(31, 40, 75, 0.20)',
    },

    brand: {
      rose: '#EB6F98',
      roseSoft: '#FCE8EF',
      lavender: '#8174E8',
      lavenderSoft: '#ECE9FF',
      blue: '#5A99DC',
      blueSoft: '#E6F1FC',
      mint: '#43B899',
      mintSoft: '#E5F7F1',
      gold: '#D79C44',
      goldSoft: '#FFF2DC',
    },

    semantic: {
      success: '#228B69',
      warning: '#B77416',
      error: '#C43C55',
      critical: '#B42336',
      information: '#2D78BD',
      unknown: '#69728A',
    },

    focus: '#4358C9',
    white: '#FFFFFF',
  },

  gradient: {
    application:
      'linear-gradient(135deg, #FFF7F8 0%, #F3F1FF 38%, #EAF3FF 70%, #FFF6F8 100%)',

    atmospheric:
      'radial-gradient(circle at 22% 12%, rgba(247, 186, 211, 0.46), transparent 33%), radial-gradient(circle at 72% 8%, rgba(151, 183, 241, 0.42), transparent 35%), radial-gradient(circle at 82% 84%, rgba(235, 173, 209, 0.28), transparent 30%)',

    navigation:
      'linear-gradient(180deg, rgba(255, 253, 254, 0.96), rgba(248, 246, 255, 0.90))',

    selectedNavigation:
      'linear-gradient(135deg, rgba(122, 105, 231, 0.17), rgba(232, 191, 224, 0.23))',

    roseAction:
      'linear-gradient(135deg, #ED789E, #E44F7E)',
  },

  shadow: {
    navigation: '0 20px 55px rgba(53, 48, 91, 0.11)',
    surface: '0 18px 45px rgba(60, 55, 94, 0.08)',
    interactive: '0 10px 26px rgba(51, 45, 88, 0.13)',
    floating: '0 16px 40px rgba(80, 61, 105, 0.17)',
  },

  radius: {
    control: '12px',
    card: '20px',
    panel: '26px',
    navigation: '30px',
    pill: '999px',
  },

  layout: {
    minimumWidth: '320px',
    navigationWidth: '228px',
    compactNavigationWidth: '84px',
    // 357px at the 1536px design width, never narrower than 300px or wider than 360px
    contextRailWidth: 'clamp(300px, 23.2vw, 360px)',
    headerHeight: '70px',
    contentMaxWidth: '1920px',
    pageGap: '14px',
  },

  hero: {
    desktopHeight: '272px',
    tabletHeight: '280px',
    mobileMinimumHeight: '420px',
    contentMaximumWidth: '560px',
  },

  motion: {
    immediate: 120,
    standard: 200,
    deliberate: 280,
  },
} as const;