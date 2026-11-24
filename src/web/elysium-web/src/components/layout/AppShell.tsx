import { useRef, useState } from 'react';

import { ChevronLeft, ChevronRight, X } from 'lucide-react';
import { Box, Drawer, IconButton, Link, Tooltip } from '@mui/material';
import { Outlet, ScrollRestoration } from 'react-router-dom';

import { useNavigationMode } from '../../hooks/useNavigationMode';
import { themeTokens } from '../../theme/tokens';
import { AppHeader } from './AppHeader';
import { AppNavigation } from './AppNavigation';

const { navigationWidth, compactNavigationWidth } = themeTokens.layout;

/**
 * Scrolling model: the document is the only page-level scroller.
 *  - The sidebar is sticky at the full viewport height and never moves.
 *  - The main column is ordinary flow, so there is one scrollbar.
 *  - Local scroll regions exist only where a list is deliberately constrained.
 */
export function AppShell() {
  const navigation = useNavigationMode();
  const [drawerOpen, setDrawerOpen] = useState(false);
  const menuButtonRef = useRef<HTMLButtonElement>(null);

  const usesDrawer = navigation.resolved === 'drawer';
  const sidebarWidth =
    navigation.resolved === 'compact' ? compactNavigationWidth : navigationWidth;

  const closeDrawer = () => setDrawerOpen(false);

  return (
    <Box
      data-navigation-mode={navigation.resolved}
      sx={{
        position: 'relative',
        minHeight: '100dvh',
        minWidth: 0,
        overflowX: 'clip',
        backgroundColor: themeTokens.color.canvas.base,
      }}
    >
      <Box
        aria-hidden="true"
        sx={{
          position: 'fixed',
          inset: 0,
          zIndex: 0,
          pointerEvents: 'none',
          backgroundImage: [
            'radial-gradient(ellipse 70% 48% at 12% 2%, var(--shader-1), transparent 62%)',
            'radial-gradient(ellipse 62% 42% at 78% -6%, var(--shader-2), transparent 65%)',
            'radial-gradient(ellipse 80% 38% at 88% 26%, var(--shader-3), transparent 66%)',
            'radial-gradient(circle at 58% 82%, var(--shader-4), transparent 55%)',
            'radial-gradient(circle at 18% 100%, var(--shader-5), transparent 60%)',
            'url(/assets/patterns/topo.svg)',
          ].join(', '),
          backgroundRepeat: 'no-repeat, no-repeat, no-repeat, no-repeat, no-repeat, repeat',
          backgroundSize: 'cover, cover, cover, cover, cover, 240px 240px',
        }}
      />

      <Link
        href="#main-content"
        sx={{
          position: 'absolute',
          left: 16,
          top: 16,
          zIndex: 2000,
          px: 1.5,
          py: 1,
          borderRadius: themeTokens.radius.control,
          backgroundColor: themeTokens.color.brand.navy,
          color: 'var(--text-inverse)',
          fontWeight: 600,
          fontSize: '0.875rem',
          textDecoration: 'none',
          transform: 'translateY(-200%)',
          transition: `transform ${themeTokens.motion.immediate}ms ${themeTokens.motion.easeOut}`,

          '&:focus': {
            transform: 'translateY(0)',
            outline: `2px solid ${themeTokens.color.focus}`,
            outlineOffset: 2,
          },
        }}
      >
        Skip to main content
      </Link>

      <Box
        sx={{
          position: 'relative',
          zIndex: 1,
          display: 'grid',
          gridTemplateColumns: usesDrawer
            ? 'minmax(0, 1fr)'
            : `${sidebarWidth} minmax(0, 1fr)`,
          width: '100%',
          maxWidth: themeTokens.layout.contentMaxWidth,
          minWidth: 0,
          minHeight: '100dvh',
          mx: 'auto',
          transition: `grid-template-columns ${themeTokens.motion.deliberate}ms ${themeTokens.motion.easeInOut}`,
        }}
      >
        {!usesDrawer && (
          <Box
            component="aside"
            aria-label="Application navigation"
            sx={{
              position: 'sticky',
              top: 0,
              alignSelf: 'start',
              width: sidebarWidth,
              height: '100dvh',
              zIndex: 3,
              overflow: 'hidden',
              backgroundColor: 'var(--sidebar-bg)',
              backgroundImage: 'url(/assets/patterns/topo.svg)',
              backgroundRepeat: 'repeat',
              backgroundSize: '240px 240px',
              borderRight: `1px solid ${themeTokens.color.line.default}`,
              transition: `width ${themeTokens.motion.deliberate}ms ${themeTokens.motion.easeInOut}`,
            }}
          >
            <Box sx={{ height: '100%', overflow: 'hidden' }}>
              <AppNavigation
                variant={navigation.resolved === 'compact' ? 'compact' : 'expanded'}
              />
            </Box>

            {navigation.canChoose && (
              <Tooltip
                title={
                  navigation.resolved === 'compact'
                    ? 'Expand navigation'
                    : 'Collapse navigation'
                }
                placement="right"
              >
                <IconButton
                  type="button"
                  onClick={navigation.toggle}
                  aria-label={
                    navigation.resolved === 'compact'
                      ? 'Expand navigation'
                      : 'Collapse navigation'
                  }
                  sx={{
                    position: 'absolute',
                    top: 28,
                    right: -12,
                    width: 24,
                    height: 24,
                    color: themeTokens.color.ink[700],
                    backgroundColor: 'var(--text-inverse)',
                    border: `1px solid ${themeTokens.color.line.default}`,
                    boxShadow: themeTokens.shadow.surface,
                    transition: [
                      `background-color ${themeTokens.motion.standard}ms ${themeTokens.motion.easeInOut}`,
                      `color ${themeTokens.motion.standard}ms ${themeTokens.motion.easeInOut}`,
                      `border-color ${themeTokens.motion.standard}ms ${themeTokens.motion.easeInOut}`,
                      `box-shadow ${themeTokens.motion.standard}ms ${themeTokens.motion.easeOut}`,
                    ].join(', '),
                    '&:hover': {
                      backgroundColor: themeTokens.color.canvas.cool,
                      color: themeTokens.color.brand.teal,
                      borderColor: themeTokens.color.line.strong,
                    },
                    '&:active': {
                      backgroundColor: themeTokens.color.brand.tealSoft,
                      boxShadow: 'none',
                    },
                    '&::after': {
                      content: '""',
                      position: 'absolute',
                      inset: -8,
                    },
                  }}
                >
                  {navigation.resolved === 'compact' ? (
                    <ChevronRight size={16} strokeWidth={2} />
                  ) : (
                    <ChevronLeft size={16} strokeWidth={2} />
                  )}
                </IconButton>
              </Tooltip>
            )}
          </Box>
        )}

        <Box
          sx={{
            minWidth: 0,
            overflowX: 'clip',
            px: { xs: 1.5, sm: 2, lg: 2.5 },
            pb: 3,
          }}
        >
          <AppHeader
            menuButtonRef={menuButtonRef}
            onOpenMenu={usesDrawer ? () => setDrawerOpen(true) : undefined}
          />

          <Box component="main" id="main-content" tabIndex={-1} sx={{ minWidth: 0 }}>
            <Outlet />
          </Box>
        </Box>
      </Box>

      <ScrollRestoration />

      {usesDrawer && (
        <Drawer
          anchor="left"
          open={drawerOpen}
          onClose={closeDrawer}
          ModalProps={{ disableRestoreFocus: false }}
          slotProps={{
            paper: {
              'aria-label': 'Application navigation',
              sx: {
                width: 'min(88vw, 300px)',
                border: 0,
                borderRight: `1px solid ${themeTokens.color.line.default}`,
                backgroundColor: 'var(--text-inverse)',
                boxShadow: themeTokens.shadow.floating,
              },
            },
          }}
          onTransitionExited={() => menuButtonRef.current?.focus()}
        >
          <Box sx={{ display: 'flex', justifyContent: 'flex-end', px: 1.5, pt: 1.5 }}>
            <IconButton
              type="button"
              aria-label="Close navigation menu"
              onClick={closeDrawer}
              sx={{ width: 44, height: 44 }}
            >
              <X size={22} strokeWidth={1.75} />
            </IconButton>
          </Box>

          <Box sx={{ flexGrow: 1, minHeight: 0 }}>
            <AppNavigation variant="drawer" onNavigate={closeDrawer} />
          </Box>
        </Drawer>
      )}
    </Box>
  );
}
