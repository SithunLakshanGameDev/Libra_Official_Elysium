import { cardHoverSx, interactiveTransitionSx, pressSx } from './motion';
import { themeTokens } from './tokens';

/** Frosted glass surface used by cards, shell chrome, and drawers. */
export const glassSurfaceSx = {
  border: '1px solid var(--glass-border)',
  backgroundColor: 'var(--glass-fill)',
  backgroundImage: themeTokens.gradient.glass,
  backdropFilter: themeTokens.glass.filter,
  WebkitBackdropFilter: themeTokens.glass.filter,
  boxShadow: 'var(--glass-shadow)',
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
      borderColor: 'var(--nav-active-border)',
      backgroundColor: 'var(--panel-bg-strong)',
    },
  },
} as const;

/** Card that responds on hover (border/background only — no scale). */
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

/** Primary call-to-action button. */
export const primaryButtonSx = {
  minHeight: 44,
  px: 2.75,
  borderRadius: themeTokens.radius.control,
  color: 'var(--text-inverse)',
  background: 'var(--primary)',
  boxShadow: 'none',
  ...interactiveTransitionSx,

  '&:hover': {
    background: 'var(--primary-hover)',
    boxShadow: 'none',
  },

  '&:active': {
    transform: 'scale(0.98)',
  },

  '&:disabled': {
    color: 'var(--text-inverse)',
    opacity: 0.45,
    boxShadow: 'none',
  },
} as const;

/** @deprecated Prefer primaryButtonSx — kept for existing imports. */
export const roseButtonSx = primaryButtonSx;

/** Quiet secondary action button. */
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
    borderColor: 'var(--nav-active-border)',
  },

  '&:active': {
    backgroundColor: themeTokens.color.surface.selected,
    transform: 'scale(0.98)',
  },

  '&:disabled': {
    opacity: 0.45,
  },
} as const;

/** Sidebar / drawer / header chrome. */
export const shellGlassSx = {
  backgroundColor: 'var(--sidebar-bg)',
  backgroundImage: themeTokens.gradient.glass,
  backdropFilter: themeTokens.glass.filter,
  WebkitBackdropFilter: themeTokens.glass.filter,
  border: '1px solid var(--glass-border)',
  boxShadow: 'var(--glass-shadow)',
} as const;
