import { cardHoverSx, interactiveTransitionSx, pressSx } from './motion';
import { themeTokens } from './tokens';

/** Shared glass surface recipe used by cards, shell chrome, and drawers. */
export const glassSurfaceSx = {
  border: '1px solid var(--glass-border)',
  backgroundColor: 'var(--glass-fill)',
  backgroundImage: themeTokens.gradient.glass,
  backdropFilter: themeTokens.glass.filter,
  WebkitBackdropFilter: themeTokens.glass.filter,
  boxShadow: themeTokens.shadow.surface,
} as const;

/**
 * Shared card surface used by dashboard panels and feature pages.
 */
export const cardSurfaceSx = {
  minWidth: 0,
  borderRadius: themeTokens.radius.card,
  ...glassSurfaceSx,
  ...interactiveTransitionSx,

  '@media (hover: hover)': {
    '&:hover': {
      borderColor: `color-mix(in srgb, ${themeTokens.color.brand.teal} 22%, var(--glass-border))`,
      boxShadow: themeTokens.shadow.hover,
    },
  },
} as const;

/** Card that lifts slightly on hover (shadow/border only — no scale). */
export const interactiveCardSx = {
  ...cardSurfaceSx,
  ...cardHoverSx,
  ...pressSx,
} as const;

/** Tinted badge that holds a section icon next to a card title. */
export const sectionIconSx = {
  display: 'grid',
  flexShrink: 0,
  placeItems: 'center',
  width: 40,
  height: 40,
  borderRadius: themeTokens.radius.control,
  color: themeTokens.color.brand.teal,
  backgroundColor: themeTokens.color.brand.tealSoft,

  '& svg': {
    fontSize: 18,
    width: 18,
    height: 18,
  },
} as const;

/** Primary cyan → periwinkle call-to-action button. */
export const primaryButtonSx = {
  minHeight: 44,
  px: 2.75,
  borderRadius: themeTokens.radius.control,
  color: '#F8FAFC',
  background: themeTokens.gradient.roseAction,
  boxShadow: themeTokens.shadow.interactive,
  ...interactiveTransitionSx,

  '&:hover': {
    background: themeTokens.gradient.roseAction,
    filter: 'brightness(1.08) saturate(1.05)',
    boxShadow: '0 14px 34px rgba(59, 130, 196, 0.32), inset 0 1px 0 rgba(255,255,255,0.22)',
  },

  '&:active': {
    filter: 'brightness(0.96)',
    transform: 'scale(0.98)',
    boxShadow: themeTokens.shadow.surface,
  },

  '&:disabled': {
    color: '#F8FAFC',
    opacity: 0.45,
    boxShadow: 'none',
  },
} as const;

/** @deprecated Prefer primaryButtonSx — kept for existing imports. */
export const roseButtonSx = primaryButtonSx;

/** Quiet white button for secondary actions. */
export const softButtonSx = {
  minHeight: 40,
  px: 2.25,
  borderRadius: themeTokens.radius.control,
  color: themeTokens.color.ink[900],
  border: `1px solid ${themeTokens.color.line.default}`,
  backgroundColor: 'var(--glass-fill)',
  backdropFilter: themeTokens.glass.filter,
  WebkitBackdropFilter: themeTokens.glass.filter,
  ...interactiveTransitionSx,

  '&:hover': {
    backgroundColor: themeTokens.color.surface.selected,
    borderColor: `color-mix(in srgb, ${themeTokens.color.brand.teal} 35%, var(--glass-border))`,
  },

  '&:active': {
    backgroundColor: themeTokens.color.surface.selected,
    transform: 'scale(0.98)',
    boxShadow: themeTokens.shadow.surface,
  },

  '&:disabled': {
    opacity: 0.45,
  },
} as const;

/** Sidebar / drawer / header chrome glass. */
export const shellGlassSx = {
  backgroundColor: 'var(--sidebar-bg)',
  backgroundImage: themeTokens.gradient.glass,
  backdropFilter: themeTokens.glass.filterStrong,
  WebkitBackdropFilter: themeTokens.glass.filterStrong,
  borderColor: 'var(--glass-border)',
  boxShadow: themeTokens.shadow.surface,
} as const;
