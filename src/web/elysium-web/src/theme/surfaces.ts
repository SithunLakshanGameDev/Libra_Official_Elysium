import { themeTokens } from './tokens';

/**
 * Shared "frosted card" look used by every dashboard panel, so cards stay visually
 * consistent and only need changing in one place.
 */
export const cardSurfaceSx = {
  minWidth: 0,
  border: '1px solid rgba(255, 255, 255, 0.8)',
  borderRadius: themeTokens.radius.card,
  backgroundColor: 'rgba(255, 255, 255, 0.8)',
  // Blur is costly on phones, so it is reserved for larger screens.
  backdropFilter: { xs: 'none', md: 'blur(14px)' },
  boxShadow: themeTokens.shadow.surface,
} as const;

/** Round tinted badge that holds a section icon next to a card title. */
export const sectionIconSx = {
  display: 'grid',
  flexShrink: 0,
  placeItems: 'center',
  width: 40,
  height: 40,
  borderRadius: '50%',
  color: themeTokens.color.brand.lavender,
  backgroundColor: themeTokens.color.brand.lavenderSoft,

  '& svg': {
    fontSize: 21,
  },
} as const;

/** Primary rose call-to-action button (same look as the home hero). */
export const roseButtonSx = {
  minHeight: 44,
  px: 2.75,
  background: themeTokens.gradient.roseAction,
  boxShadow: '0 10px 22px rgba(225, 77, 125, 0.26)',

  '&:hover': {
    background: themeTokens.gradient.roseAction,
    filter: 'brightness(0.96)',
    boxShadow: '0 10px 22px rgba(225, 77, 125, 0.26)',
  },
} as const;

/** Quiet white pill button for secondary actions. */
export const softButtonSx = {
  minHeight: 40,
  px: 2.25,
  color: themeTokens.color.ink[950],
  border: `1px solid ${themeTokens.color.line.default}`,
  backgroundColor: 'rgba(255,255,255,0.95)',

  '&:hover': {
    backgroundColor: '#FFFFFF',
    borderColor: themeTokens.color.line.strong,
  },
} as const;
