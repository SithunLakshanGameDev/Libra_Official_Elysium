import type { ReactNode } from 'react';

import { Box } from '@mui/material';

import { railFromWidth } from '../../theme/layoutBreakpoints';
import { staggerChildrenSx } from '../../theme/motion';
import { themeTokens } from '../../theme/tokens';

interface PageLayoutProps {
  children: ReactNode;
  /** Optional context column beside the content on wide screens, below it otherwise. */
  rail?: ReactNode;
  /** Accessible name for the rail landmark. */
  railLabel?: string;
  /**
   * Keeps a short rail in view while the page scrolls. Only use it for rails
   * that fit comfortably inside the viewport; a tall sticky rail hides its end.
   */
  stickyRail?: boolean;
}

/**
 * Main content plus an optional context rail. The rail is a complementary
 * landmark and stacks under the content on narrow screens.
 */
export function PageLayout({
  children,
  rail,
  railLabel = 'Related information',
  stickyRail = false,
}: PageLayoutProps) {
  return (
    <Box
      sx={{
        display: 'grid',
        gridTemplateColumns: 'minmax(0, 1fr)',
        alignItems: 'start',
        gap: themeTokens.layout.pageGap,

        ...(rail
          ? {
              [`@media (min-width: ${railFromWidth}px)`]: {
                gridTemplateColumns: `minmax(0, 1fr) ${themeTokens.layout.contextRailWidth}`,
              },
            }
          : {}),
      }}
    >
      <Box
        sx={{
          display: 'grid',
          gap: {
            xs: 1.5,
            md: themeTokens.layout.pageGap,
          },
          minWidth: 0,
          ...staggerChildrenSx(),
        }}
      >
        {children}
      </Box>

      {rail && (
        <Box
          component="aside"
          aria-label={railLabel}
          sx={{
            display: 'grid',
            gap: {
              xs: 1.5,
              md: themeTokens.layout.pageGap,
            },
            minWidth: 0,
            ...staggerChildrenSx(60, 6),

            ...(stickyRail
              ? {
                  // Sticky only when there is room for it: wide and tall screens.
                  [`@media (min-width: ${railFromWidth}px) and (min-height: 760px)`]:
                    {
                      position: 'sticky',
                      top: 16,
                    },
                }
              : {}),
          }}
        >
          {rail}
        </Box>
      )}
    </Box>
  );
}
