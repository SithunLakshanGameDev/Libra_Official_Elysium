import { cardHoverSx, interactiveTransitionSx } from './motion';
import { themeTokens } from './tokens';

/**
 * Shared card surface used by dashboard panels and feature pages.
 */
export const cardSurfaceSx = {
  minWidth: 0,
  border: '1px solid var(--elysium-border)',
  borderRadius: themeTokens.radius.card,
  backgroundColor: 'var(--elysium-card)',
  backdropFilter: 'blur(16px)',
  boxShadow: '0 1px 2px rgba(20,43,69,0.05), 0 8px 24px rgba(20,43,69,0.07)',
  ...interactiveTransitionSx,
} as const;

/** Card that lifts slightly on hover (shadow/border only — no scale). */
export const interactiveCardSx = {
  ...cardSurfaceSx,
  ...cardHoverSx,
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
    fontSize: 21,
    width: 21,
    height: 21,
  },
} as const;

/** Primary navy/teal call-to-action button. */
export const primaryButtonSx = {
  minHeight: 44,
  px: 2.75,
  borderRadius: themeTokens.radius.control,
  color: 'var(--text-inverse)',
  background: themeTokens.gradient.roseAction,
  boxShadow: themeTokens.shadow.interactive,
  ...interactiveTransitionSx,

  '&:hover': {
    background: themeTokens.gradient.roseAction,
    filter: 'brightness(1.06)',
    boxShadow: themeTokens.shadow.interactive,
  },

  '&:active': {
    filter: 'brightness(0.96)',
    boxShadow: themeTokens.shadow.surface,
  },

  '&:disabled': {
    color: 'var(--text-inverse)',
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
  backgroundColor: 'var(--text-inverse)',
  ...interactiveTransitionSx,

  '&:hover': {
    backgroundColor: themeTokens.color.canvas.cool,
    borderColor: themeTokens.color.line.strong,
  },

  '&:active': {
    backgroundColor: themeTokens.color.canvas.cool,
    boxShadow: themeTokens.shadow.surface,
  },

  '&:disabled': {
    opacity: 0.45,
  },
} as const;
