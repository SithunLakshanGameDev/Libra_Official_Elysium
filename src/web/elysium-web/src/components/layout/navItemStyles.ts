import { themeTokens } from '../../theme/tokens';

export const NAV_ICON_SIZE = 22;
export const NAV_ICON_STROKE = 1.75;

const { motion } = themeTokens;

/** Shared list-item button styles for sidebar and footer utility links. */
export function navItemButtonSx(compact: boolean) {
  return {
    position: 'relative' as const,
    justifyContent: compact ? 'center' : 'flex-start',
    minHeight: 44,
    px: compact ? 0 : 1.5,
    borderRadius: themeTokens.radius.navigation,
    color: themeTokens.color.ink[700],
    transition: [
      `background-color ${motion.standard}ms ${motion.easeInOut}`,
      `color ${motion.standard}ms ${motion.easeInOut}`,
    ].join(', '),

    '& .MuiListItemIcon-root': {
      color: 'inherit',
      minWidth: compact ? 0 : 40,
      transition: `transform ${motion.immediate}ms ${motion.easeOut}, color ${motion.standard}ms ${motion.easeInOut}`,
    },

    '&.Mui-selected': {
      color: themeTokens.color.brand.teal,
      backgroundColor: themeTokens.color.surface.selected,
      fontWeight: 600,
    },

    '&.Mui-selected::before': {
      content: '""',
      position: 'absolute',
      left: 0,
      top: 8,
      bottom: 8,
      width: 3,
      borderRadius: '0 2px 2px 0',
      backgroundColor: themeTokens.color.brand.teal,
      opacity: 1,
      transition: `opacity ${motion.standard}ms ${motion.easeOut}, transform ${motion.standard}ms ${motion.easeOut}`,
    },

    '&:hover': {
      backgroundColor: themeTokens.color.canvas.cool,
      color: themeTokens.color.ink[900],

      ...(!compact && {
        '& .MuiListItemIcon-root': {
          transform: 'translateX(1px)',
        },
      }),
    },

    '&.Mui-selected:hover': {
      backgroundColor: 'rgba(23, 107, 104, 0.14)',
      color: themeTokens.color.brand.teal,
    },
  };
}

export const navItemLabelSx = (current: boolean) => ({
  fontFamily: themeTokens.typography.body,
  fontSize: '0.875rem',
  fontWeight: current ? 600 : 500,
  letterSpacing: '0.01em',
  lineHeight: 1.2,
  color: 'inherit',
  transition: `opacity ${themeTokens.motion.standard}ms ${themeTokens.motion.easeInOut}`,
});

export const navSectionLabelSx = {
  px: 1.5,
  pt: 1.25,
  pb: 0.5,
  color: themeTokens.color.ink[500],
  fontFamily: themeTokens.typography.body,
  fontSize: '0.68rem',
  fontWeight: 650,
  letterSpacing: '0.06em',
  textTransform: 'uppercase' as const,
  lineHeight: 1.2,
};
