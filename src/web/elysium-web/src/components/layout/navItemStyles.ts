import { ICON_SIZE_MD, ICON_STROKE } from '../icons/iconDefaults';
import { themeTokens } from '../../theme/tokens';

export const NAV_ICON_SIZE = ICON_SIZE_MD;
export const NAV_ICON_STROKE = ICON_STROKE;

const { motion } = themeTokens;

/**
 * Shared list-item button styles for sidebar and footer utility links.
 * The active pill lives on ::before (behind content via `isolation`) so it can
 * fade and scale in instead of snapping.
 */
export function navItemButtonSx(compact: boolean) {
  return {
    position: 'relative' as const,
    isolation: 'isolate' as const,
    justifyContent: compact ? 'center' : 'flex-start',
    minHeight: 40,
    px: compact ? 0 : 1.25,
    borderRadius: themeTokens.radius.navigation,
    color: themeTokens.color.ink[700],
    transition: [
      `background-color ${motion.standard}ms ${motion.easeOut}`,
      `color ${motion.standard}ms ${motion.easeOut}`,
      `transform ${motion.immediate}ms ${motion.easeOut}`,
    ].join(', '),

    '&::before': {
      content: '""',
      position: 'absolute',
      inset: 0,
      zIndex: -1,
      borderRadius: 'inherit',
      background: themeTokens.gradient.selectedNavigation,
      border: '1px solid var(--nav-active-border)',
      boxShadow: 'inset 0 1px 0 rgba(255,255,255,0.06)',
      opacity: 0,
      transform: 'scale(0.94)',
      transition: `opacity ${motion.deliberate}ms ${motion.easeOut}, transform ${motion.deliberate}ms ${motion.easeOut}`,
    },

    '& .MuiListItemIcon-root': {
      color: 'inherit',
      minWidth: compact ? 0 : 34,
      transition: `transform ${motion.standard}ms ${motion.easeOut}, color ${motion.standard}ms ${motion.easeOut}`,
    },

    '&:hover': {
      backgroundColor: themeTokens.color.surface.selected,
      color: themeTokens.color.ink[900],

      ...(!compact && {
        '& .MuiListItemIcon-root': {
          transform: 'translateX(2px)',
        },
      }),
    },

    '&.Mui-selected, &.Mui-selected:hover, &.Mui-selected.Mui-focusVisible': {
      color: themeTokens.color.brand.teal,
      backgroundColor: 'transparent',
      fontWeight: 600,
    },

    '&.Mui-selected::before': {
      opacity: 1,
      transform: 'scale(1)',
    },

    '&:active': {
      transform: 'scale(0.98)',
    },

    '&.Mui-focusVisible': {
      outline: `2px solid ${themeTokens.color.focus}`,
      outlineOffset: 1,
    },
  };
}

export const navItemLabelSx = (current: boolean) => ({
  fontFamily: themeTokens.typography.body,
  fontSize: '0.875rem',
  fontWeight: current ? 600 : 500,
  letterSpacing: '0.005em',
  lineHeight: 1.2,
  color: 'inherit',
  transition: `opacity ${themeTokens.motion.standard}ms ${themeTokens.motion.easeOut}`,
});

export const navSectionLabelSx = {
  px: 1.25,
  pt: 1.5,
  pb: 0.5,
  color: themeTokens.color.ink[500],
  fontFamily: themeTokens.typography.body,
  fontSize: '0.6875rem',
  fontWeight: 600,
  letterSpacing: '0.08em',
  textTransform: 'uppercase' as const,
  lineHeight: 1.2,
};
